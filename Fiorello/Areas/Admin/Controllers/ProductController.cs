using Fiorello.Data;
using Fiorello.Models;
using Fiorello.Services.Interfaces;
using Fiorello.ViewModels.Product;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Fiorello.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProductController : Controller
    {
        private readonly IProductService _productService;
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;
        public ProductController(IProductService productService, AppDbContext context, IWebHostEnvironment env)
        {
            _productService = productService;
            _context = context;
            _env = env;
        }
        public async Task<IActionResult> Index()
        {
            var products = await _productService.GetAllAdminAsync();
            return View(products);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductCreateVM model)
        {
            if (!ModelState.IsValid) return View(model);

            // Validate category exists
            var categoryExists = await _context.Categories.AnyAsync(c => c.Id == model.CategoryId);
            if (!categoryExists)
            {
                ModelState.AddModelError("CategoryId", "Selected category does not exist.");
                return View(model);
            }

            try
            {
                // Use service to create product (handles image saving and DB records)
                await _productService.CreateAsync(model);
            }
            catch (Exception ex)
            {
                // log if you have logging; show generic error to user
                ModelState.AddModelError("", "An error occurred while creating the product: " + ex.Message);
                return View(model);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Detail(int? id)
        {
            if (id is null) return BadRequest();
            var product = await _context.Products.Include(p => p.ProductImages).FirstOrDefaultAsync(p => p.Id == id.Value);
            if (product is null) return NotFound();
            var vm = new ProductDetailVM
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                ProductImages = product.ProductImages.Select(pi => new ProductImageVM { Image = pi.Image, IsMain = pi.IsMain }).ToList()
            };
            return View(vm);
        }

        [HttpGet]
        public async Task<IActionResult> Update(int? id)
        {
            if (id is null) return BadRequest();
            var product = await _context.Products.Include(p => p.ProductImages).FirstOrDefaultAsync(p => p.Id == id.Value);
            if (product is null) return NotFound();
            var vm = new ProductUpdateVM
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price,
                CategoryId = product.CategoryId,
                ExistingImage = product.ProductImages.FirstOrDefault(pi => pi.IsMain)?.Image
            };

            // expose images to the view without changing the view model structure
            ViewBag.ProductImages = product.ProductImages;

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(int? id, ProductUpdateVM model)
        {
            if (!ModelState.IsValid) return View(model);
            if (id is null) return BadRequest();
            var product = await _context.Products.Include(p => p.ProductImages).FirstOrDefaultAsync(p => p.Id == id.Value);
            if (product is null) return NotFound();
            product.Name = model.Name;
            product.Price = model.Price;
            product.CategoryId = model.CategoryId;
            if (model.MainImage != null)
            {
                var oldMain = product.ProductImages.FirstOrDefault(pi => pi.IsMain);
                if (oldMain != null)
                {
                    var oldPath = Path.Combine(_env.WebRootPath, "uploads/products", oldMain.Image);
                    if (System.IO.File.Exists(oldPath)) System.IO.File.Delete(oldPath);
                    _context.ProductImages.Remove(oldMain);
                }
                var uploads = Path.Combine(_env.WebRootPath, "uploads/products");
                if (!Directory.Exists(uploads)) Directory.CreateDirectory(uploads);
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(model.MainImage.FileName);
                var filePath = Path.Combine(uploads, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await model.MainImage.CopyToAsync(stream);
                }
                await _context.ProductImages.AddAsync(new ProductImage { Image = fileName, IsMain = true, ProductId = product.Id });
            }
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // New: Upload multiple images for a product
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UploadImages(int productId, List<IFormFile> files)
        {
            if (files == null || files.Count == 0)
            {
                TempData["Error"] = "Please select at least one file.";
                return RedirectToAction("Update", new { id = productId });
            }

            var product = await _context.Products.Include(p => p.ProductImages).FirstOrDefaultAsync(p => p.Id == productId);
            if (product == null) return NotFound();

            var uploadDir = Path.Combine(_env.WebRootPath, "uploads", "products");
            if (!Directory.Exists(uploadDir)) Directory.CreateDirectory(uploadDir);

            bool hasMain = product.ProductImages.Any(pi => pi.IsMain);
            bool assignMainForFirst = !hasMain;

            foreach (var file in files)
            {
                if (file.Length <= 0) continue;
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                var path = Path.Combine(uploadDir, fileName);
                using (var stream = new FileStream(path, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                var productImage = new ProductImage
                {
                    Image = fileName,
                    IsMain = assignMainForFirst,
                    ProductId = productId
                };
                await _context.ProductImages.AddAsync(productImage);
                if (assignMainForFirst) assignMainForFirst = false;
            }

            await _context.SaveChangesAsync();
            return RedirectToAction("Update", new { id = productId });
        }

        // New: Set an image as main
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SetMain(int imageId)
        {
            var img = await _context.ProductImages.FindAsync(imageId);
            if (img == null) return NotFound();

            var productId = img.ProductId;
            var images = await _context.ProductImages.Where(pi => pi.ProductId == productId).ToListAsync();
            foreach (var i in images)
            {
                i.IsMain = false;
            }
            img.IsMain = true;
            await _context.SaveChangesAsync();
            return RedirectToAction("Update", new { id = productId });
        }

        // New: Delete an image (prevent deleting if IsMain)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteImage(int imageId)
        {
            var img = await _context.ProductImages.FindAsync(imageId);
            if (img == null) return NotFound();

            if (img.IsMain)
            {
                TempData["Error"] = "Main image cannot be deleted. Please set another image as main first.";
                return RedirectToAction("Update", new { id = img.ProductId });
            }

            var path = Path.Combine(_env.WebRootPath, "uploads", "products", img.Image);
            if (System.IO.File.Exists(path)) System.IO.File.Delete(path);

            _context.ProductImages.Remove(img);
            await _context.SaveChangesAsync();
            return RedirectToAction("Update", new { id = img.ProductId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id is null) return BadRequest();
            var product = await _context.Products.Include(p => p.ProductImages).FirstOrDefaultAsync(p => p.Id == id.Value);
            if (product is null) return NotFound();
            foreach (var img in product.ProductImages)
            {
                var path = Path.Combine(_env.WebRootPath, "uploads/products", img.Image);
                if (System.IO.File.Exists(path)) System.IO.File.Delete(path);
            }
            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}

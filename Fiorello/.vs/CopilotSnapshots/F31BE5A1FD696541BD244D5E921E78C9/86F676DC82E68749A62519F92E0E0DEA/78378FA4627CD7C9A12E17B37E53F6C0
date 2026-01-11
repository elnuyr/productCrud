using Fiorello.Data;
using Fiorello.Services.Interfaces;
using Fiorello.ViewModels.Product;
using Microsoft.EntityFrameworkCore;

namespace Fiorello.Services
{
    public class ProductService : IProductService
    {
        private readonly AppDbContext _context;
        private readonly IFileService _fileService;
        private const string Folder = "uploads/products";
        public ProductService(AppDbContext context, IFileService fileService)
        {
            _context = context;
            _fileService = fileService;
        }

        public async Task<IEnumerable<ProductVM>> GetAllAdminAsync()
        {
            var products = await _context.Products.Include(m => m.ProductImages).Select(p => new ProductVM
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                CategoryId = p.CategoryId,
                Image = p.ProductImages.FirstOrDefault(m => m.IsMain) != null ? p.ProductImages.FirstOrDefault(m => m.IsMain).Image : null
            }).ToListAsync();
            return products;
        }

        public async Task<IEnumerable<ProductUIVM>> GetAllAsync()
        {
            var products =await _context.Products.Include(m => m.ProductImages).Select(p => new ProductUIVM
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                CategoryId = p.CategoryId,
                Image = p.ProductImages.FirstOrDefault(m => m.IsMain).Image


            }).ToListAsync();
            return products;
        }

        public async Task<ProductDetailVM> GetByIdAsync(int? id)
        {
           var product = await _context.Products
                .Include(p => p.ProductImages)
                .FirstOrDefaultAsync(p => p.Id == id);
            if (product == null) return null;
            return new ProductDetailVM
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                CategoryId = product.CategoryId,
                ProductImages = product.ProductImages.Select(i => new ProductImageVM
                {
                    Id = i.Id,
                    Image = i.Image,
                    IsMain = i.IsMain
                }).ToList()
            };
        }

        public async Task CreateAsync(ViewModels.Product.ProductCreateVM model)
        {
            var product = new Models.Product
            {
                Name = model.Name,
                Description = model.Description,
                Price = model.Price,
                CategoryId = model.CategoryId,
                ProductImages = new List<Models.ProductImage>()
            };

            if (model.Photos != null && model.Photos.Any())
            {
                bool first = true;
                foreach (var file in model.Photos)
                {
                    var unique = _fileService.GenerateUniqueFileName(file.FileName); // just filename
                    var path = _fileService.GeneratePath(Folder, unique);
                    await _fileService.UploadAsync(file, path);
                    product.ProductImages.Add(new Models.ProductImage
                    {
                        Image = unique, // store only filename
                        IsMain = first
                    });
                    first = false;
                }
            }

            await _context.Products.AddAsync(product);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(int id, ViewModels.Product.ProductUpdateVM model)
        {
            var product = await _context.Products.Include(p => p.ProductImages).FirstOrDefaultAsync(p => p.Id == id);
            if (product is null) return;

            product.Name = model.Name;
            product.Description = model.Description;
            product.Price = model.Price;
            product.CategoryId = model.CategoryId;

            if (model.Photos != null && model.Photos.Any())
            {
                foreach (var file in model.Photos)
                {
                    var unique = _fileService.GenerateUniqueFileName(file.FileName);
                    var path = _fileService.GeneratePath(Folder, unique);
                    await _fileService.UploadAsync(file, path);
                    product.ProductImages.Add(new Models.ProductImage
                    {
                        Image = unique,
                        IsMain = false
                    });
                }
            }

            await _context.SaveChangesAsync();
        }

        public async Task SetMainImageAsync(int productId, int imageId)
        {
            var images = await _context.ProductImages.Where(pi => pi.ProductId == productId).ToListAsync();
            foreach (var img in images)
            {
                img.IsMain = img.Id == imageId;
            }
            await _context.SaveChangesAsync();
        }

        public async Task DeleteImageAsync(int imageId)
        {
            var img = await _context.ProductImages.FirstOrDefaultAsync(i => i.Id == imageId);
            if (img == null) return;
            if (img.IsMain) return; // cannot delete main
            // delete file using file service
            var path = _fileService.GeneratePath(Folder, img.Image);
            _fileService.DeleteAsync(path);
            _context.ProductImages.Remove(img);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int? id)
        {
            if (id == null) return;
            var product = await _context.Products.Include(p => p.ProductImages).FirstOrDefaultAsync(p => p.Id == id.Value);
            if (product == null) return;

            // delete image files
            foreach (var img in product.ProductImages.ToList())
            {
                var path = _fileService.GeneratePath(Folder, img.Image);
                try
                {
                    _fileService.DeleteAsync(path);
                }
                catch
                {
                }
            }

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
        }
    }
}

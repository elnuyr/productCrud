using Fiorello.Data;
using Fiorello.Models;
using Fiorello.Services.Interfaces;
using Fiorello.ViewModels.SliderInfo;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Fiorello.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class SliderInfoController : Controller
    {
        private readonly ISliderInfoService _sliderInfoService;
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;
        public SliderInfoController(ISliderInfoService sliderInfoService, AppDbContext context, IWebHostEnvironment env)
        {
            _sliderInfoService = sliderInfoService;
            _context = context;
            _env = env;
        }
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var results = await _context.SliderInfos
                .Select(si => new SliderInfoVM { Id = si.Id, Title = si.Title, Description = si.Description, SignatureImage = si.SignatureImage })
                .ToListAsync();

            return View(results);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SliderInfoVM model, IFormFile? SignatureImageFile)
        {
            if (!ModelState.IsValid) return View(model);

            string fileName = null;
            if (SignatureImageFile != null)
            {
                var uploads = Path.Combine(_env.WebRootPath, "uploads/sliderinfo");
                if (!Directory.Exists(uploads)) Directory.CreateDirectory(uploads);
                fileName = Guid.NewGuid().ToString() + Path.GetExtension(SignatureImageFile.FileName);
                var filePath = Path.Combine(uploads, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await SignatureImageFile.CopyToAsync(stream);
                }
            }

            // SignatureImage column is non-nullable in DB; ensure we set non-null value
            var sliderInfo = new SliderInfo { Title = model.Title, Description = model.Description, SignatureImage = fileName ?? string.Empty };

            try
            {
                await _context.SliderInfos.AddAsync(sliderInfo);
                await _context.SaveChangesAsync();
            }
            // This will handle any database update errors, such as constraint violations
            catch (DbUpdateException dbEx)
            {
                // Return error to view so user can see
                ModelState.AddModelError("", "Database error: " + dbEx.GetBaseException().Message);
                // If file was saved, try to delete it because DB insert failed
                if (!string.IsNullOrEmpty(fileName))
                {
                    var savedPath = Path.Combine(_env.WebRootPath, "uploads/sliderinfo", fileName);
                    if (System.IO.File.Exists(savedPath)) System.IO.File.Delete(savedPath);
                }
                return View(model);
            }
            // This will handle any other general errors
            catch (Exception ex)
            {
                ModelState.AddModelError("", "An error occurred: " + ex.Message);
                if (!string.IsNullOrEmpty(fileName))
                {
                    var savedPath = Path.Combine(_env.WebRootPath, "uploads/sliderinfo", fileName);
                    if (System.IO.File.Exists(savedPath)) System.IO.File.Delete(savedPath);
                }
                return View(model);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Update(int? id)
        {
            if (id is null) return BadRequest();
            var data = await _context.SliderInfos.FindAsync(id.Value);
            if (data is null) return NotFound();
            return View(new SliderInfoVM { Id = data.Id, Title = data.Title, Description = data.Description, SignatureImage = data.SignatureImage });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(int? id, SliderInfoVM model, IFormFile? SignatureImageFile)
        {
            if (!ModelState.IsValid) return View(model);
            if (id is null) return BadRequest();
            var data = await _context.SliderInfos.FindAsync(id.Value);
            if (data is null) return NotFound();
            data.Title = model.Title;
            data.Description = model.Description;
            if (SignatureImageFile != null)
            {
                var uploads = Path.Combine(_env.WebRootPath, "uploads/sliderinfo");
                if (!Directory.Exists(uploads)) Directory.CreateDirectory(uploads);
                // delete old
                if (!string.IsNullOrEmpty(data.SignatureImage))
                {
                    var old = Path.Combine(_env.WebRootPath, "uploads/sliderinfo", data.SignatureImage);
                    if (System.IO.File.Exists(old)) System.IO.File.Delete(old);
                }
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(SignatureImageFile.FileName);
                var filePath = Path.Combine(uploads, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await SignatureImageFile.CopyToAsync(stream);
                }
                data.SignatureImage = fileName;
            }
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException dbEx)
            {
                ModelState.AddModelError("", "Database error: " + dbEx.GetBaseException().Message);
                return View(model);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "An error occurred: " + ex.Message);
                return View(model);
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id is null) return BadRequest();
            var data = await _context.SliderInfos.FindAsync(id.Value);
            if (data is null) return NotFound();
            if (!string.IsNullOrEmpty(data.SignatureImage))
            {
                var path = Path.Combine(_env.WebRootPath, "uploads/sliderinfo", data.SignatureImage);
                if (System.IO.File.Exists(path)) System.IO.File.Delete(path);
            }
            _context.SliderInfos.Remove(data);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}

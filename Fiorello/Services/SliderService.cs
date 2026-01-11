using Fiorello.Data;
using Fiorello.Models;
using Fiorello.Services.Interfaces;
using Fiorello.ViewModels.Slider;
using Microsoft.EntityFrameworkCore;

namespace Fiorello.Services
{
    public class SliderService : ISliderService
    {
        private readonly AppDbContext _context;
        private readonly IFileService _fileService;

        public SliderService(AppDbContext context, IFileService fileService)
        {
            _context = context;
            _fileService = fileService;
        }

        public async Task CreateAsync(SliderCreateVM model)
        {
            var fileName = _fileService.GenerateUniqueFileName(model.Image.FileName);
            var path = _fileService.GeneratePath("assets/img", fileName);
            await _fileService.UploadAsync(model.Image, path);
            Slider slider = new Slider
            {
                Image = fileName
            };
            await _context.Sliders.AddAsync(slider);
            await _context.SaveChangesAsync();

        }

        public async Task DeleteAsync(int id)
        {
            var slider = await _context.Sliders.FindAsync(id);
            string oldPath = _fileService.GeneratePath("assets/img", slider.Image);

            _fileService.DeleteAsync(oldPath);
            _context.Sliders.Remove(slider);
            await _context.SaveChangesAsync();

        }

        public async Task<IEnumerable<SliderVM>> GetAllAdminAsync()
        {
            var sliders = await _context.Sliders
                .Select(s => new SliderVM
                {
                    Id = s.Id,
                    Image = s.Image,
                    CreatedDate = s.CreatedDate
                })
                .ToListAsync();
            return sliders;
        }

        public async Task<IEnumerable<SliderUIVM>> GetAllAsync()
        {
            List<SliderUIVM> sliders = await _context.Sliders
                .Select(s => new SliderUIVM
                {
                    Id = s.Id,
                    Image = s.Image
                })
                .ToListAsync();
            return sliders;
        }

        public async Task<SliderUIVM?> GetByIdAsync(int id)
        {
            var slider = await _context.Sliders
                .Where(s => s.Id == id)
                .Select(s => new SliderUIVM
                {
                    Id = s.Id,
                    Image = s.Image,
                    CreatedDate = s.CreatedDate

                })
                .FirstOrDefaultAsync();

            return slider;
        }

        public async Task UpdateAsync(int id, SliderUpdateVM model)
        {
            var slider = await _context.Sliders.FindAsync(id);
            string oldPath = _fileService.GeneratePath("assets/img", slider.Image);
            _fileService.DeleteAsync(oldPath);

            var fileName = _fileService.GenerateUniqueFileName(model.ImageFile.FileName);
            var path = _fileService.GeneratePath("assets/img", fileName);
            await _fileService.UploadAsync(model.ImageFile, path);
            slider.Image = fileName;
            await _context.SaveChangesAsync();

        }
    }
}


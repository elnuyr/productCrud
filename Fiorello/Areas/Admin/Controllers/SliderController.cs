using Fiorello.Services.Interfaces;
using Fiorello.ViewModels.Slider;
using Microsoft.AspNetCore.Mvc;

namespace Fiorello.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class SliderController : Controller
    {
        private readonly ISliderService _sliderService;
        public SliderController(ISliderService sliderService)
        {

            _sliderService = sliderService;
        }
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var slider = await _sliderService.GetAllAdminAsync();
            return View(slider);
        }

        public async Task<IActionResult> Detail(int id)
        {
            var slider = await _sliderService.GetByIdAsync(id);
            return View(slider);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]

        public async Task<IActionResult> Create(SliderCreateVM model)
        {
            if (ModelState.IsValid)
            {
                await _sliderService.CreateAsync(model);
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError("Image", "Image is required");
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            await _sliderService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Update(int? id)
        {
            if (id == null) return BadRequest();
            var slider = await _sliderService.GetByIdAsync(id.Value);
            if (slider == null) return NotFound();
            return View(new SliderUpdateVM
            {
                Id = slider.Id,
                Image = slider.Image
            });
        }

        [HttpPost]
        public async Task<IActionResult> Update(int id, SliderUpdateVM model)
        {
            if (id == null) return BadRequest();
            var slider = await _sliderService.GetByIdAsync(id);
            if (slider == null) return NotFound();
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            await _sliderService.UpdateAsync(id, model);
            return RedirectToAction(nameof(Index));
        }
    }
}

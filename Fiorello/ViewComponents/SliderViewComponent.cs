using Fiorello.Services.Interfaces;
using Fiorello.ViewModels.Slider;
using Fiorello.ViewModels.SliderInfo;
using Microsoft.AspNetCore.Mvc;

namespace Fiorello.ViewComponents
{
    public class SliderViewComponent : ViewComponent
    {
        private readonly ISliderInfoService _sliderInfoService;
        private readonly ISliderService _sliderService;
        public SliderViewComponent(ISliderService sliderService, ISliderInfoService sliderInfoService)
        {
            _sliderService = sliderService;
            _sliderInfoService = sliderInfoService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {

            IEnumerable<SliderUIVM> sliders = await _sliderService.GetAllAsync();
            SliderInfoUIVM sliderInfo = await _sliderInfoService.GetInfoAsync();

            SliderVMVC model = new SliderVMVC
            {
                Sliders = sliders,
                SliderInfo = sliderInfo
            };
            return View(model);
        }
    }
    public class  SliderVMVC
    {
        public IEnumerable<SliderUIVM> Sliders { get; set; }
        public SliderInfoUIVM SliderInfo { get; set; }

    }
}

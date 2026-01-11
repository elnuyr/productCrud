using Fiorello.Models;
using Fiorello.ViewModels.Slider;

namespace Fiorello.Services.Interfaces
{
    public interface ISliderService
    {
        Task<IEnumerable<SliderUIVM>> GetAllAsync();
        Task<IEnumerable<SliderVM>> GetAllAdminAsync();
        Task CreateAsync(SliderCreateVM model);

        Task<SliderUIVM> GetByIdAsync(int id);
        Task DeleteAsync(int id);
        Task UpdateAsync(int id, SliderUpdateVM model);
    }
}

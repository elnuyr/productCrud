using Fiorello.ViewModels.Product;

namespace Fiorello.Services.Interfaces
{
    public interface IProductService 
    {
        Task<IEnumerable<ProductUIVM>> GetAllAsync();
        Task<IEnumerable<ProductVM>> GetAllAdminAsync();

        Task<ProductDetailVM> GetByIdAsync(int? id);
        Task CreateAsync(ProductCreateVM model);
        Task DeleteAsync(int? id);
        Task UpdateAsync(int id, ProductUpdateVM model);
    }
}

using ProductCrud.Models.ViewModels;
using ProductCrud.Domain.Entities;

namespace ProductCrud.Services.Interfaces
{
    public interface IProductService
    {
        Task<ProductListViewModel> GetProductsAsync(string? searchTerm, int? categoryFilter, int page = 1, int pageSize = 10);
        Task<ProductViewModel?> GetProductByIdAsync(int id);
        Task<bool> CreateProductAsync(ProductViewModel productViewModel);
        Task<bool> UpdateProductAsync(ProductViewModel productViewModel);
        Task<bool> DeleteProductAsync(int id);
        Task<List<Category>> GetAllCategoriesAsync();
        Task<bool> IsSkuUniqueAsync(string sku, int excludeId = 0);
    }
} 
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ProductCrud.Domain.Entities;
using ProductCrud.Models.ViewModels;
using ProductCrud.Services.Interfaces;

namespace ProductCrud.Services
{
    public class ProductService : IProductService
    {
        private readonly ProductRepository _productRepository;
        private readonly CategoryRepository _categoryRepository;

        public ProductService(ProductRepository productRepository, CategoryRepository categoryRepository)
        {
            _productRepository = productRepository;
            _categoryRepository = categoryRepository;
        }

        public async Task<ProductListViewModel> GetProductsAsync(string? searchTerm, int? categoryFilter, int page = 1, int pageSize = 10)
        {
            var products = await _productRepository.GetFilteredAsync(searchTerm, categoryFilter, page, pageSize);
            var totalItems = await _productRepository.GetTotalCountAsync(searchTerm, categoryFilter);
            var categories = await _categoryRepository.GetAllAsync();
            
            return new ProductListViewModel
            {
                Products = products.Select(MapToViewModel).ToList(),
                Categories = categories.ToList(),
                SearchTerm = searchTerm,
                CategoryFilter = categoryFilter,
                CurrentPage = page,
                PageSize = pageSize,
                TotalItems = totalItems
            };
        }

        public async Task<ProductViewModel?> GetProductByIdAsync(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null) return null;
            
            var categories = await _categoryRepository.GetAllAsync();
            var vm = MapToViewModel(product);
            vm.Categories = categories.ToList();
            return vm;
        }

        public async Task<bool> CreateProductAsync(ProductViewModel productViewModel)
        {
            var product = MapToEntity(productViewModel);
            product.CreatedDate = System.DateTime.Now;
            product.LastModified = null;
            var id = await _productRepository.AddAsync(product);
            return id > 0;
        }

        public async Task<bool> UpdateProductAsync(ProductViewModel productViewModel)
        {
            var product = MapToEntity(productViewModel);
            product.LastModified = System.DateTime.Now;
            await _productRepository.UpdateAsync(product);
            return true;
        }

        public async Task<bool> DeleteProductAsync(int id)
        {
            await _productRepository.DeleteAsync(id);
            return true;
        }

        public async Task<List<Category>> GetAllCategoriesAsync()
        {
            var categories = await _categoryRepository.GetAllAsync();
            return categories.ToList();
        }

        public async Task<bool> IsSkuUniqueAsync(string sku, int excludeId = 0)
        {
            return await _productRepository.IsSkuUniqueAsync(sku, excludeId);
        }

        private static ProductViewModel MapToViewModel(Product product)
        {
            return new ProductViewModel
            {
                Id = product.Id,
                ProductName = product.ProductName,
                SKU = product.SKU,
                Price = product.Price,
                CategoryId = product.CategoryId,
                Status = product.Status,
                Photo = product.Photo,
                CreatedDate = product.CreatedDate,
                LastModified = product.LastModified,
                CategoryName = product.Category?.Name ?? string.Empty
            };
        }

        private static Product MapToEntity(ProductViewModel vm)
        {
            return new Product
            {
                Id = vm.Id,
                ProductName = vm.ProductName,
                SKU = vm.SKU,
                Price = vm.Price,
                CategoryId = vm.CategoryId,
                Status = vm.Status,
                Photo = vm.Photo,
                CreatedDate = vm.CreatedDate,
                LastModified = vm.LastModified
            };
        }
    }
} 
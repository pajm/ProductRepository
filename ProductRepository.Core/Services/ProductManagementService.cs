using ProductRepository.Core.Interfaces;
using ProductRepository.Core.Models;

namespace ProductRepository.Core.Services
{
    public class ProductManagementService : IProductManagementService
    {
        private readonly IProductRepository _productRepository;
        public ProductManagementService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<Result<Product>> AddProductAsync(string name, decimal price, string category)
        {
            if (string.IsNullOrWhiteSpace(name) || price <= 0 || string.IsNullOrWhiteSpace(category)) return Result<Product>.Fail("Input invalid");

            var product = new Product(0, name, price, category);
            var newProduct = await _productRepository.AddAsync(product);
            return Result<Product>.Ok(newProduct);
        }

        public async Task<Result<bool>> DeleteProductAsync(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null) return Result<bool>.Fail("Product null");

            return Result<bool>.Ok(await _productRepository.DeleteAsync(id));
        }

        public async Task<Result<IEnumerable<Product>>> GetByCategoryAsync(string category)
        {
            var data = await _productRepository.GetAllAsync();
            var products = data.Where(a => a.Category == category);
            if (products == null) return Result<IEnumerable<Product>>.Fail("Category not found");
            return Result<IEnumerable<Product>>.Ok(products);
        }

        public async Task<Result<Product>> GetProductAsync(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null) return Result<Product>.Fail("Product null");
            return Result<Product>.Ok(product);
        }
    }
}

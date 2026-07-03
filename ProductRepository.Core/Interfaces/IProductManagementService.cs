using ProductRepository.Core.Models;

namespace ProductRepository.Core.Interfaces
{
    public interface IProductManagementService
    {
        public Task<Result<Product>> GetProductAsync(int id);
        public Task<Result<IEnumerable<Product>>> GetByCategoryAsync(string category);
        public Task<Result<Product>> AddProductAsync(string name, decimal price, string category);
        public Task<Result<bool>> DeleteProductAsync(int id);
    }
}

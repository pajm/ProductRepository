using ProductRepository.Core.Models;

namespace ProductRepository.Core.Interfaces
{
    public interface IProductRepository
    {
        Task<Product?> GetByIdAsync(int id);
        Task<IEnumerable<Product>> GetAllAsync();
        Task<Product> AddAsync(Product product);
        Task<bool> DeleteAsync(int id);
    }
}

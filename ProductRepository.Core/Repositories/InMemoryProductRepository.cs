using ProductRepository.Core.Interfaces;
using ProductRepository.Core.Models;

namespace ProductRepository.Core.Repositories
{
    public class InMemoryProductRepository : IProductRepository
    {
        private List<Product> _data = new List<Product> {
            new Product(1, "Laptop", 999.99m, "Electronics"),
            new Product(2, "T-Shirt", 19.99m, "Clothing"),
            new Product(3, "Coffee Maker", 49.99m, "Kitchen"),
            new Product(4, "Headphones", 149.99m, "Electronics"),
            new Product(5, "Jeans", 39.99m, "Clothing"),
        };

        public async Task<Product> AddAsync(Product product)
        {
            int newId = _data.Any() ? _data.Max(p => p.Id) + 1 : 1;
            var newProduct = new Product(newId, product.Name, product.Price, product.Category);
            _data.Add(newProduct);
            return newProduct;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var toDelete = _data.Where(a => a.Id == id).FirstOrDefault();
            if (toDelete == null) return false;

            _data.Remove(toDelete);
            return true;
        }

        public async Task<IEnumerable<Product>> GetAllAsync()
        {
            return _data;
        }

        public async Task<Product?> GetByIdAsync(int id)
        {
            return _data.Where(a => a.Id == id).FirstOrDefault();
        }
    }
}

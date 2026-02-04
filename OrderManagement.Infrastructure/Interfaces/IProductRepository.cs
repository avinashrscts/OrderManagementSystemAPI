using OrderManagement.Domain.Entities;

namespace OrderManagement.Infrastructure.Interfaces
{
    public interface IProductRepository
    {
        Task<Product> AddAsync(Product product);
        Task UpdateAsync(Product product);
        Task<Product?> GetByIdAsync(int id);
        Task<IEnumerable<Product>> GetAllAsync();
        Task<IEnumerable<Product>> GetLowStockAsync(int threshold);
        Task<bool> ExistsBySKUAsync(string sku);
    }

}

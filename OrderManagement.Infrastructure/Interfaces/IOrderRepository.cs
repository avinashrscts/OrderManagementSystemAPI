using OrderManagement.Domain.Entities;

namespace OrderManagement.Infrastructure.Interfaces
{ 
    public interface IOrderRepository
    {
        Task<Order> AddAsync(Order order);
        Task UpdateAsync(Order order);
        Task<Order?> GetByIdAsync(int id);
        Task<IEnumerable<Order>> GetFilteredAsync(string? status, DateTime? date, int? customerId);
    }

}

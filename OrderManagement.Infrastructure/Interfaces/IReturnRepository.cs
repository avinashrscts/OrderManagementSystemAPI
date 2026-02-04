using OrderManagement.Domain.Entities;

namespace OrderManagement.Infrastructure.Interfaces
{ 
    public interface IReturnRepository
    {
        Task<ReturnRequest> AddAsync(ReturnRequest request);
        Task UpdateAsync(ReturnRequest request);
        Task<ReturnRequest?> GetByIdAsync(int id);
        Task<IEnumerable<ReturnRequest>> GetAllAsync();
        Task<IEnumerable<ReturnRequest>> GetByCustomerAsync(int customerId);
    }

}

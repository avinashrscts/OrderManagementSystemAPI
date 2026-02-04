using OrderManagement.Domain.Entities;

namespace OrderManagement.Infrastructure.Interfaces
{

    public interface ICustomerRepository
    {
        Task<Customer> AddAsync(Customer customer);
        Task UpdateAsync(Customer customer);
        Task<Customer?> GetByIdAsync(int id);
        Task<IEnumerable<Customer>> GetAllAsync();
        Task<bool> ExistsByEmailOrPhoneAsync(string email, string phone);
    }
}


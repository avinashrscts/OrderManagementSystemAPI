using OrderManagement.Application.DTOs;

namespace OrderManagement.Application.Interfaces
{
    public interface ICustomerService
    {
        Task<CustomerDto> AddCustomerAsync(CustomerDto customer);
        Task<CustomerDto?> UpdateCustomerAsync(CustomerDto customer);
        Task<bool> DeactivateCustomerAsync(int id);
        Task<CustomerDto?> GetCustomerByIdAsync(int id);
        Task<IEnumerable<CustomerDto>> GetAllCustomersAsync();
    }



}

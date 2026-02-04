using OrderManagement.Domain.Entities;
using OrderManagement.Application.DTOs;
using OrderManagement.Application.Interfaces;
using OrderManagement.Infrastructure.Interfaces;

namespace OrderManagement.Application.Services
{
  
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _customerRepo;

        public CustomerService(ICustomerRepository customerRepo)
        {
            _customerRepo = customerRepo;
        }

        public async Task<CustomerDto> AddCustomerAsync(CustomerDto dto)
        {
            // Validate uniqueness
            if (await _customerRepo.ExistsByEmailOrPhoneAsync(dto.Email, dto.Phone))
                throw new Exception("Email or phone already exists");

            var entity = new Customer
            {
                Name = dto.Name,
                Email = dto.Email,
                Phone = dto.Phone,
                IsActive = true
            };

            var created = await _customerRepo.AddAsync(entity);
            return new CustomerDto(created);
        }

        public async Task<CustomerDto?> UpdateCustomerAsync(CustomerDto dto)
        {
            var entity = await _customerRepo.GetByIdAsync(dto.Id);
            if (entity == null) return null;

            entity.Name = dto.Name;
            entity.Email = dto.Email;
            entity.Phone = dto.Phone;

            await _customerRepo.UpdateAsync(entity);
            return new CustomerDto(entity);
        }

        public async Task<bool> DeactivateCustomerAsync(int id)
        {
            var entity = await _customerRepo.GetByIdAsync(id);
            if (entity == null) return false;

            entity.IsActive = false;
            await _customerRepo.UpdateAsync(entity);
            return true;
        }

        public async Task<CustomerDto?> GetCustomerByIdAsync(int id)
        {
            var entity = await _customerRepo.GetByIdAsync(id);
            return entity == null ? null : new CustomerDto(entity);
        }

        public async Task<IEnumerable<CustomerDto>> GetAllCustomersAsync()
        {
            var entities = await _customerRepo.GetAllAsync();
            return entities.Select(e => new CustomerDto(e));
        }
    }

}

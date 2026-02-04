using OrderManagement.Domain.Entities;

namespace OrderManagement.Application.DTOs
{
    public class CustomerDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public bool IsActive { get; set; }

        public CustomerDto() { }

        public CustomerDto(Customer entity)
        {
            Id = entity.Id;
            Name = entity.Name;
            Email = entity.Email;
            Phone = entity.Phone;
            IsActive = entity.IsActive;
        }
    }
}

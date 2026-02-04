using OrderManagement.Application.DTOs;

namespace OrderManagement.Application.Interfaces
{
    public interface IReturnService
    {
        Task<ReturnRequestDto> RaiseReturnRequestAsync(ReturnRequestDto dto);
        Task<bool> ProcessReturnAsync(int id);
        Task<ReturnRequestDto?> GetReturnByIdAsync(int id);
        Task<IEnumerable<ReturnRequestDto>> GetAllReturnsAsync();
        Task<IEnumerable<ReturnRequestDto>> GetReturnsByCustomerAsync(int customerId);
    }

}

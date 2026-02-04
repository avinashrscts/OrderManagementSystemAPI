using OrderManagement.Application.Interfaces;
using OrderManagement.Domain.Entities;
using OrderManagement.Application.DTOs;
using OrderManagement.Domain.Enums;
using OrderManagement.Infrastructure.Interfaces;

namespace OrderManagement.Application.Services
{
    public class ReturnService : IReturnService
    {
        private readonly IReturnRepository _returnRepo;
        private readonly IProductRepository _productRepo;
        private readonly IOrderRepository _orderRepo;

        public ReturnService(IReturnRepository returnRepo, IProductRepository productRepo, IOrderRepository orderRepo)
        {
            _returnRepo = returnRepo;
            _productRepo = productRepo;
            _orderRepo = orderRepo;
        }

        public async Task<ReturnRequestDto> RaiseReturnRequestAsync(ReturnRequestDto dto)
        {
            var order = await _orderRepo.GetByIdAsync(dto.OrderId);
            if (order == null) throw new Exception("Order not found");

            var request = new ReturnRequest
            {
                OrderId = dto.OrderId,
                CustomerId = dto.CustomerId,
                Reason = dto.Reason,
                Status = ReturnStatus.Pending,
                CreatedAt = DateTime.UtcNow
            };

            var created = await _returnRepo.AddAsync(request);
            return new ReturnRequestDto(created);
        }

        public async Task<bool> ProcessReturnAsync(int id)
        {
            var request = await _returnRepo.GetByIdAsync(id);
            if (request == null) return false;

            request.Status = ReturnStatus.Approved;
            request.ProcessedAt = DateTime.UtcNow;

            // Restock items
            var order = await _orderRepo.GetByIdAsync(request.OrderId);
            if (order != null)
            {
                foreach (var item in order.Items)
                {
                    var product = await _productRepo.GetByIdAsync(item.ProductId);
                    if (product != null)
                    {
                        product.Stock += item.Quantity;
                        await _productRepo.UpdateAsync(product);
                    }
                }
            }

            await _returnRepo.UpdateAsync(request);
            return true;
        }

        public async Task<ReturnRequestDto?> GetReturnByIdAsync(int id)
        {
            var request = await _returnRepo.GetByIdAsync(id);
            return request == null ? null : new ReturnRequestDto(request);
        }

        public async Task<IEnumerable<ReturnRequestDto>> GetAllReturnsAsync()
        {
            var requests = await _returnRepo.GetAllAsync();
            return requests.Select(r => new ReturnRequestDto(r));
        }

        public async Task<IEnumerable<ReturnRequestDto>> GetReturnsByCustomerAsync(int customerId)
        {
            var requests = await _returnRepo.GetByCustomerAsync(customerId);
            return requests.Select(r => new ReturnRequestDto(r));
        }
    }

}

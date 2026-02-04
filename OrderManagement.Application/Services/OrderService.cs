using OrderManagement.Application.DTOs;
using OrderManagement.Application.Interfaces;
using OrderManagement.Domain.Entities;
using OrderManagement.Domain.Enums;
using OrderManagement.Infrastructure.Interfaces;

namespace OrderManagement.Application.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepo;
        private readonly IProductRepository _productRepo;

        public OrderService(IOrderRepository orderRepo, IProductRepository productRepo)
        {
            _orderRepo = orderRepo;
            _productRepo = productRepo;
        }

        public async Task<OrderDto> PlaceOrderAsync(OrderDto dto)
        {
            var order = new Order
            {
                CustomerId = dto.CustomerId,
                Status = OrderStatus.Pending,
                Items = new List<OrderItem>(),
                CreatedAt = DateTime.UtcNow
            };

            decimal subtotal = 0;

            foreach (var itemDto in dto.Items)
            {
                var product = await _productRepo.GetByIdAsync(itemDto.ProductId);
                if (product == null) throw new Exception("Product not found");
                if (product.Stock < itemDto.Quantity) throw new Exception("Insufficient stock");

                // Deduct stock
                product.Stock -= itemDto.Quantity;
                await _productRepo.UpdateAsync(product);

                var orderItem = new OrderItem
                {
                    ProductId = product.Id,
                    Quantity = itemDto.Quantity,
                    UnitPrice = product.Price
                };

                subtotal += orderItem.Quantity * orderItem.UnitPrice;
                order.Items.Add(orderItem);
            }

            // Apply tax and discount
            var tax = subtotal * 0.10m; // 10% tax
            var discount = subtotal > 1000 ? subtotal * 0.05m : 0; // 5% discount if subtotal > 1000

            order.TotalAmount = subtotal + tax - discount;

            var created = await _orderRepo.AddAsync(order);
            return new OrderDto(created);
        }

        public async Task<OrderDto?> GetOrderByIdAsync(int id)
        {
            var order = await _orderRepo.GetByIdAsync(id);
            return order == null ? null : new OrderDto(order);
        }

        public async Task<IEnumerable<OrderDto>> GetOrdersAsync(string? status, DateTime? date, int? customerId)
        {
            var orders = await _orderRepo.GetFilteredAsync(status, date, customerId);
            return orders.Select(o => new OrderDto(o));
        }

        public async Task<bool> UpdateOrderStatusAsync(int id, string status)
        {
            var order = await _orderRepo.GetByIdAsync(id);
            if (order == null) return false;

            if (!Enum.TryParse<OrderStatus>(status, true, out var newStatus))
                throw new Exception("Invalid status");

            order.Status = newStatus;
            if (newStatus == OrderStatus.Delivered)
                order.DeliveredAt = DateTime.UtcNow;

            await _orderRepo.UpdateAsync(order);
            return true;
        }

        public async Task<bool> CancelOrderAsync(int id)
        {
            var order = await _orderRepo.GetByIdAsync(id);
            if (order == null) return false;

            if (order.Status == OrderStatus.Cancelled) return false;

            order.Status = OrderStatus.Cancelled;

            // Restock inventory
            foreach (var item in order.Items)
            {
                var product = await _productRepo.GetByIdAsync(item.ProductId);
                if (product != null)
                {
                    product.Stock += item.Quantity;
                    await _productRepo.UpdateAsync(product);
                }
            }

            await _orderRepo.UpdateAsync(order);
            return true;
        }

        public async Task<OrderTrackingDto?> GetOrderTrackingAsync(int id)
        {
            var order = await _orderRepo.GetByIdAsync(id);
            if (order == null) return null;

            return new OrderTrackingDto
            {
                OrderId = order.OrderId,
                Status = order.Status.ToString(),
                CreatedAt = order.CreatedAt,
                DeliveredAt = order.DeliveredAt
            };
        }
    }

}

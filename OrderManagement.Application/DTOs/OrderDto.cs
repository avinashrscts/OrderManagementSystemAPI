using OrderManagement.Domain.Entities;

namespace OrderManagement.Application.DTOs
{
    public class OrderDto
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public List<OrderItemDto> Items { get; set; } = new();
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = "Pending";

        public OrderDto() { } // 👇 Constructor that takes an Order entity
        public OrderDto(Order entity)
        {
            Id = entity.OrderId;
            CustomerId = entity.CustomerId; TotalAmount = entity.TotalAmount;
            Status = entity.Status.ToString();
            Items = entity.Items.Select(i => new OrderItemDto
            {
                ProductId = i.ProductId,
                Quantity = i.Quantity
            }).ToList();
        }
    }

    public class OrderItemDto
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }

    public class OrderTrackingDto
    {
        public int OrderId { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime? DeliveredAt { get; set; }
    }

}

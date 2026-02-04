using OrderManagement.Domain.Entities;

namespace OrderManagement.Application.DTOs
{
    public class ReturnRequestDto
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public int CustomerId { get; set; }
        public string Reason { get; set; } = string.Empty;
        public string Status { get; set; } = "Pending";
        public DateTime CreatedAt { get; set; }
        public DateTime? ProcessedAt { get; set; }

        public ReturnRequestDto() { }

        public ReturnRequestDto(ReturnRequest entity)
        {
            Id = entity.Id;
            OrderId = entity.OrderId;
            CustomerId = entity.CustomerId;
            Reason = entity.Reason;
            Status = entity.Status.ToString();
            CreatedAt = entity.CreatedAt;
            ProcessedAt = entity.ProcessedAt;
        }
    }

}

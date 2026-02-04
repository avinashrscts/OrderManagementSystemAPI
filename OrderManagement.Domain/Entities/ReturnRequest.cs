using OrderManagement.Domain.Enums;

namespace OrderManagement.Domain.Entities
{
    public class ReturnRequest
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public int CustomerId { get; set; }
        public string Reason { get; set; } = string.Empty;
        public ReturnStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? ProcessedAt { get; set; }
    }

}

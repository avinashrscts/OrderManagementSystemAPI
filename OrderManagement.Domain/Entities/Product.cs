namespace OrderManagement.Domain.Entities
{
    public class Product
    {
        public int Id { get; set; }
        public string SKU { get; set; } // Unique
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
    }
}

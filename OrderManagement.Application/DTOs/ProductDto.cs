using OrderManagement.Domain.Entities;

namespace OrderManagement.Application.DTOs
{
    public class ProductDto
    {
        public int Id { get; set; }
        public string SKU { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Stock { get; set; }

        public ProductDto() { }

        public ProductDto(Product entity)
        {
            Id = entity.Id;
            SKU = entity.SKU;
            Name = entity.Name;
            Price = entity.Price;
            Stock = entity.Stock;
        }
    }

}

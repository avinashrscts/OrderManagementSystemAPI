 using OrderManagement.Application.DTOs;

namespace OrderManagement.Application.Interfaces
{
    public interface IProductService
    {
        Task<ProductDto> AddProductAsync(ProductDto dto);
        Task<ProductDto?> UpdateProductAsync(ProductDto dto);
        Task<ProductDto?> GetProductByIdAsync(int id);
        Task<IEnumerable<ProductDto>> GetAllProductsAsync();
        Task<IEnumerable<ProductDto>> GetLowStockProductsAsync(int threshold);
    }

}

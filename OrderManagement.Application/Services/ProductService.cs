using OrderManagement.Application.DTOs;
using OrderManagement.Domain.Entities;
using OrderManagement.Infrastructure.Interfaces;
using OrderManagement.Application.Interfaces;

namespace OrderManagement.Application.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepo;

        public ProductService(IProductRepository productRepo)
        {
            _productRepo = productRepo;
        }

        public async Task<ProductDto> AddProductAsync(ProductDto dto)
        {
            if (await _productRepo.ExistsBySKUAsync(dto.SKU))
                throw new Exception("SKU already exists");

            var entity = new Product
            {
                Name = dto.Name,
                SKU = dto.SKU,
                Price = dto.Price,
                Stock = dto.Stock
            };

            var created = await _productRepo.AddAsync(entity);
            return new ProductDto(created);
        }

        public async Task<ProductDto?> UpdateProductAsync(ProductDto dto)
        {
            var entity = await _productRepo.GetByIdAsync(dto.Id);
            if (entity == null) return null;

            entity.Name = dto.Name;
            entity.Price = dto.Price;
            entity.Stock = dto.Stock;

            await _productRepo.UpdateAsync(entity);
            return new ProductDto(entity);
        }

        public async Task<ProductDto?> GetProductByIdAsync(int id)
        {
            var entity = await _productRepo.GetByIdAsync(id);
            return entity == null ? null : new ProductDto(entity);
        }

        public async Task<IEnumerable<ProductDto>> GetAllProductsAsync()
        {
            var entities = await _productRepo.GetAllAsync();
            return entities.Select(e => new ProductDto(e));
        }

        public async Task<IEnumerable<ProductDto>> GetLowStockProductsAsync(int threshold)
        {
            var entities = await _productRepo.GetLowStockAsync(threshold);
            return entities.Select(e => new ProductDto(e));
        }
    }

}

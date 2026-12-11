using StockFlow.Application.DTOs.Products;
using StockFlow.Application.Interfaces;
using StockFlow.Domain.Entities;

namespace StockFlow.Application.Services
{
    public class ProductService
    {
        private readonly IProductRepository _repository;

        public ProductService(IProductRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<ProductResponse>> GetAllAsync()
        {
            var products = await _repository.GetAllAsync();

            return products.Select(MapToResponse).ToList();
        }

        public async Task<ProductResponse?> GetByIdAsync(int id)
        {
            var product = await _repository.GetByIdAsync(id);

            return product == null ? null : MapToResponse(product);
        }

        public async Task<ProductResponse> CreateAsync(CreateProductRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Code) ||
                string.IsNullOrWhiteSpace(request.Name) ||
                string.IsNullOrWhiteSpace(request.UnitOfMeasure))
            {
                throw new InvalidOperationException(
                    "Código, nombre y unidad de medida son obligatorios.");
            }

            if (request.MinimumStock < 0)
                throw new InvalidOperationException("El stock mínimo no puede ser negativo.");

            var code = request.Code.Trim();

            if (await _repository.ExistsByCodeAsync(code))
                throw new InvalidOperationException("El código del producto ya existe.");

            var product = new Product
            {
                Code = code,
                Name = request.Name.Trim(),
                Description = request.Description,
                UnitOfMeasure = request.UnitOfMeasure.Trim(),
                CurrentStock = 0m,
                MinimumStock = request.MinimumStock,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            await _repository.AddAsync(product);
            await _repository.SaveChangesAsync();

            return MapToResponse(product);
        }

        public async Task<ProductResponse?> UpdateAsync(
            int id, UpdateProductRequest request)
        {
            var product = await _repository.GetByIdAsync(id);

            if (product == null || !product.IsActive)
                return null;

            if (request.MinimumStock < 0)
                throw new InvalidOperationException("El stock mínimo no puede ser negativo.");

            var code = request.Code.Trim();

            if (await _repository.ExistsByCodeAsync(code, id))
                throw new InvalidOperationException("El código del producto ya existe.");

            product.Code = code;
            product.Name = request.Name.Trim();
            product.Description = request.Description;
            product.UnitOfMeasure = request.UnitOfMeasure.Trim();
            product.MinimumStock = request.MinimumStock;
            product.UpdatedAt = DateTime.UtcNow;

            await _repository.SaveChangesAsync();

            return MapToResponse(product);
        }

        public async Task<bool> DeactivateAsync(int id)
        {
            var product = await _repository.GetByIdAsync(id);

            if (product == null || !product.IsActive)
                return false;

            product.IsActive = false;
            product.UpdatedAt = DateTime.UtcNow;

            await _repository.SaveChangesAsync();

            return true;
        }

        private static ProductResponse MapToResponse(Product product)
        {
            return new ProductResponse
            {
                Id = product.Id,
                Code = product.Code,
                Name = product.Name,
                Description = product.Description,
                UnitOfMeasure = product.UnitOfMeasure,
                CurrentStock = product.CurrentStock,
                MinimumStock = product.MinimumStock,
                IsActive = product.IsActive,
                CreatedAt = product.CreatedAt,
                UpdatedAt = product.UpdatedAt
            };
        }
    }
}

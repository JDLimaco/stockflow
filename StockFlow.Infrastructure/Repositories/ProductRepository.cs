using Microsoft.EntityFrameworkCore;
using StockFlow.Application.DTOs.Products;
using StockFlow.Application.Interfaces;
using StockFlow.Domain.Entities;
using StockFlow.Infrastructure.Data;

namespace StockFlow.Infrastructure.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly ApplicationDbContext _context;

        public ProductRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Product>> GetAllAsync()
        {
            return await _context.Products
                .Where(p => p.IsActive)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Product?> GetByIdAsync(int id)
        {
            return await _context.Products
                .FirstOrDefaultAsync(p => p.Id == id && p.IsActive);
        }

        public async Task<bool> ExistsByCodeAsync(
            string code, int? excludeId = null)
        {
            return await _context.Products.AnyAsync(p =>
                p.Code == code &&
                (!excludeId.HasValue || p.Id != excludeId.Value));
        }


        public async Task<List<Product>> ExistWithStock(decimal minimunStock)
        {
            return await _context.Products.
                Where(p => 
                    p.CurrentStock >= minimunStock
                )
                .ToListAsync();
        }

        public async Task<List<Product>> GetProductsWithSpecificStock(decimal minimunStock)
        {
            return await _context.Products.
                Where(p =>
                    p.CurrentStock >= minimunStock
                )
                .ToListAsync();
        }

        public async Task<List<Product>> GetProductsWithStockMinimun()
        {
            return await _context.Products.
                Where(p =>
                    p.CurrentStock >= p.MinimumStock
                    && p.IsActive
                )
                .ToListAsync();
        }

        public async Task<List<ProductStock>> GetProductsOrderColumn()
        {
            return await _context.Products
                .OrderByDescending(p => p.CurrentStock)
                .Take(3)
                .Select(p => new ProductStock
                {
                    Name = p.Name,
                    Code = p.Code,
                    CurrentStock = p.CurrentStock,
                })
                .ToListAsync();
        }



        public async Task AddAsync(Product product)
        {
            await _context.Products.AddAsync(product);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}

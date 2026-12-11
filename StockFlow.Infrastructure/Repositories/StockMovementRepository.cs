using Microsoft.EntityFrameworkCore;
using StockFlow.Application.Interfaces;
using StockFlow.Domain.Entities;
using StockFlow.Infrastructure.Data;


namespace StockFlow.Infrastructure.Repositories
{
    public class StockMovementRepository : IStockMovementRepository
    {
        private readonly ApplicationDbContext _context;

        public StockMovementRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Product?> GetActiveProductByIdAsync(int productId)
        {
            return await _context.Products
                .FirstOrDefaultAsync(p => p.Id == productId && p.IsActive);
        }

        public async Task<bool> UserExistsAsync(int userId)
        {
            return await _context.Users
                .AnyAsync(u => u.Id == userId && u.IsActive);
        }

        public async Task AddMovementAndUpdateStockAsync(
            Product product,
            StockMovement movement)
        {
            await using var transaction =
        await _context.Database.BeginTransactionAsync();

            try
            {
                product.CurrentStock = movement.StockAfter;

                await _context.StockMovements.AddAsync(movement);

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<List<StockMovement>> GetAllAsync()
        {
            return await _context.StockMovements
                .Include(m => m.Product)
                .AsNoTracking()
                .OrderByDescending(m => m.CreatedAt)
                .ToListAsync();
        }

        public async Task<List<StockMovement>> GetByProductIdAsync(int productId)
        {
            return await _context.StockMovements
                .Include(m => m.Product)
                .Where(m => m.ProductId == productId)
                .AsNoTracking()
                .OrderByDescending(m => m.CreatedAt)
                .ToListAsync();
        }
    }
}

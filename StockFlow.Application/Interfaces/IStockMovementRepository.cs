using StockFlow.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace StockFlow.Application.Interfaces
{
    public interface IStockMovementRepository
    {
        Task<Product?> GetActiveProductByIdAsync(int productId);

        Task<bool> UserExistsAsync(int userId);

        Task AddMovementAndUpdateStockAsync(
            Product product,
            StockMovement movement);

        Task<List<StockMovement>> GetAllAsync();

        Task<List<StockMovement>> GetByProductIdAsync(int productId);
    }
}

using StockFlow.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace StockFlow.Application.Interfaces
{
    public interface IProductRepository
    {
        Task<List<Product>> GetAllAsync();

        Task<Product?> GetByIdAsync(int id);

        Task<bool> ExistsByCodeAsync(string code, int? excludeId = null);

        Task AddAsync(Product product);

        Task SaveChangesAsync();
    }
}

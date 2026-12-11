using System;
using System.Collections.Generic;
using System.Text;
using StockFlow.Domain.Enums;

namespace StockFlow.Domain.Entities
{
    public class StockMovement
    {
        public long Id { get; set; }

        public int ProductId { get; set; }

        public int UserId { get; set; }

        public MovementType MovementType { get; set; }

        public decimal Quantity { get; set; }

        public decimal StockBefore { get; set; }

        public decimal StockAfter { get; set; }

        public string? Description { get; set; }

        public DateTime CreatedAt { get; set; }

        // Navigation Properties
        public Product Product { get; set; } = null!;

        public User User { get; set; } = null!;
    }
}

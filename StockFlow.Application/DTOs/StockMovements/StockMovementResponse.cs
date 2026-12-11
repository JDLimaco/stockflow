using System;
using System.Collections.Generic;
using System.Text;

namespace StockFlow.Application.DTOs.StockMovements
{
    public class StockMovementResponse
    {
        public long Id { get; set; }

        public int ProductId { get; set; }

        public string ProductName { get; set; } = string.Empty;

        public int UserId { get; set; }

        public string MovementType { get; set; } = string.Empty;

        public decimal Quantity { get; set; }

        public decimal StockBefore { get; set; }

        public decimal StockAfter { get; set; }

        public string? Description { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}

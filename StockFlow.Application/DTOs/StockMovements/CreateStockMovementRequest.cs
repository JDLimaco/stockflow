using System;
using System.Collections.Generic;
using System.Text;

namespace StockFlow.Application.DTOs.StockMovements
{
    public class CreateStockMovementRequest
    {
        public int ProductId { get; set; }

        public string MovementType { get; set; } = string.Empty;

        public decimal Quantity { get; set; }

        public string? Description { get; set; }
    }
}

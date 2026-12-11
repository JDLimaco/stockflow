using System;
using System.Collections.Generic;
using System.Text;

namespace StockFlow.Application.DTOs.Products
{
    public class UpdateProductRequest
    {
        public string Code { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public string UnitOfMeasure { get; set; } = string.Empty;

        public decimal MinimumStock { get; set; }
    }
}

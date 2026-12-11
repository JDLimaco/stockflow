using System;
using System.Collections.Generic;
using System.Text;

namespace StockFlow.Application.DTOs.Products
{
    public class ProductStock
    {
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public decimal CurrentStock {  get; set; }
    }
}

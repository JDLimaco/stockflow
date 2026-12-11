using StockFlow.Application.DTOs.StockMovements;
using StockFlow.Application.Interfaces;
using StockFlow.Domain.Entities;
using StockFlow.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace StockFlow.Application.Services
{
    public class StockMovementService
    {
        private readonly IStockMovementRepository _repository;

        public StockMovementService(IStockMovementRepository repository)
        {
            _repository = repository;
        }

        public async Task<StockMovementResponse> CreateAsync(
            CreateStockMovementRequest request,
            int userId
        ) {
            // VALIDAR CANTIDAD
            if (request.Quantity <= 0)
                throw new InvalidOperationException(
                    "La cantidad debe ser mayor que cero.");

            // VALIDAR TIPO DE MOVIMIENTO
            MovementType movementType;

            if (request.MovementType.Equals(
                "ENTRY", StringComparison.OrdinalIgnoreCase))
            {
                movementType = MovementType.Entry;
            }
            else if (request.MovementType.Equals(
                "EXIT", StringComparison.OrdinalIgnoreCase))
            {
                movementType = MovementType.Exit;
            }
            else
            {
                throw new InvalidOperationException(
                    "El tipo de movimiento debe ser ENTRY o EXIT.");
            }

            // BUSCAR PRODUCTO
            var product = await _repository.GetActiveProductByIdAsync(
                request.ProductId);

            if (product == null)
                throw new InvalidOperationException(
                    "El producto no existe o está inactivo.");

            // VALIDAR USUARIO
            var userExists = await _repository.UserExistsAsync(userId);

            if (!userExists)
                throw new InvalidOperationException(
                    "El usuario no existe o está inactivo.");

            // CALCULAR STOCK
            decimal stockBefore = product.CurrentStock;
            decimal stockAfter;

            if (movementType == MovementType.Entry)
            {
                stockAfter = stockBefore + request.Quantity;
            }
            else
            {
                if (request.Quantity > stockBefore)
                    throw new InvalidOperationException(
                        "Stock insuficiente para realizar la salida.");

                stockAfter = stockBefore - request.Quantity;
            }

            // CREAR MOVIMIENTO
            var movement = new StockMovement
            {
                ProductId = product.Id,
                UserId = userId,
                MovementType = movementType,
                Quantity = request.Quantity,
                StockBefore = stockBefore,
                StockAfter = stockAfter,
                Description = request.Description,
                CreatedAt = DateTime.UtcNow
            };

            // GUARDAR MOVIMIENTO Y ACTUALIZAR STOCK
            await _repository.AddMovementAndUpdateStockAsync(
                product, movement);

            return MapToResponse(movement, product.Name);
        }

        public async Task<List<StockMovementResponse>> GetAllAsync()
        {
            var movements = await _repository.GetAllAsync();

            return movements.Select(m =>
                MapToResponse(m, m.Product.Name)).ToList();
        }

        public async Task<List<StockMovementResponse>> GetByProductIdAsync(
            int productId)
        {
            var movements = await _repository.GetByProductIdAsync(productId);

            return movements.Select(m =>
                MapToResponse(m, m.Product.Name)).ToList();
        }

        private static StockMovementResponse MapToResponse(
            StockMovement movement, string productName)
        {
            return new StockMovementResponse
            {
                Id = movement.Id,
                ProductId = movement.ProductId,
                ProductName = productName,
                UserId = movement.UserId,
                MovementType = movement.MovementType.ToString().ToUpper(),
                Quantity = movement.Quantity,
                StockBefore = movement.StockBefore,
                StockAfter = movement.StockAfter,
                Description = movement.Description,
                CreatedAt = movement.CreatedAt
            };
        }
    }
}

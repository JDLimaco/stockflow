using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StockFlow.Application.DTOs.StockMovements;
using StockFlow.Application.Services;
using System.Security.Claims;

namespace StockFlow.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class StockMovementsController: ControllerBase
    {
        private readonly StockMovementService _service;

        public StockMovementsController(StockMovementService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<ActionResult<StockMovementResponse>> Create(
            CreateStockMovementRequest request)
        {
            // Obtener ID del usuario desde el JWT
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(userIdClaim, out int userId))
            {
                return Unauthorized(new
                {
                    message = "No se pudo identificar al usuario."
                });
            }

            try
            {
                var movement = await _service.CreateAsync(request, userId);

                return StatusCode(201, movement);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<ActionResult<List<StockMovementResponse>>> GetAll()
        {
            var movements = await _service.GetAllAsync();

            return Ok(movements);
        }

        [HttpGet("product/{productId}")]
        public async Task<ActionResult<List<StockMovementResponse>>> GetByProduct(
            int productId)
        {
            var movements = await _service.GetByProductIdAsync(productId);

            return Ok(movements);
        }
    }
}

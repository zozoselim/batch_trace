
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using BatchTrace.API.Constants;
using BatchTrace.API.DTOs;
using BatchTrace.API.Services;

namespace BatchTrace.API.Controllers;

// Handles production order requests from the client.
// Only administrators and production staff can manage orders.
[ApiController]
[Route("api/production-orders")]
[Authorize(Roles = UserRoles.Administrator + "," + UserRoles.ProductionStaff)]
public class ProductionOrdersController : ControllerBase
{
    private readonly ProductionService _productionService;

    public ProductionOrdersController(ProductionService productionService)
    {
        _productionService = productionService;
    }

    // Returns all production orders with their material usage details.
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var orders = await _productionService.GetAllAsync();

        return Ok(orders);
    }

    // Creates a production order and deducts the required materials.
    [HttpPost]
    public async Task<IActionResult> Create(
        ProductionOrderRequestDto request)
    {
        try
        {
            var order = await _productionService.CreateAsync(request);

            return StatusCode(201, order);
        }
        catch (ArgumentException ex)
        {
            // Handles invalid input and insufficient stock.
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            // Prevents duplicate production order numbers.
            return Conflict(new { message = ex.Message });
        }
    }

    // Updates the production stage without deducting stock again.
    [HttpPut("{id}/status")]
    public async Task<IActionResult> UpdateStatus(
        int id, UpdateProductionStatusDto request)
    {
        try
        {
            var updated = await _productionService
                .UpdateStatusAsync(id, request);

            // Returns 404 when the requested order does not exist.
            if (!updated)
            {
                return NotFound(new
                {
                    message = "Production order not found."
                });
            }

            return Ok(new
            {
                message = "Production status updated successfully."
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            // Rejects invalid transitions between production stages.
            return Conflict(new { message = ex.Message });
        }
    }
}

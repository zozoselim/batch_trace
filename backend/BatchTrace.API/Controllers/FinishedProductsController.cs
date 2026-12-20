
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using BatchTrace.API.Constants;
using BatchTrace.API.DTOs;
using BatchTrace.API.Services;

namespace BatchTrace.API.Controllers;

// Handles finished product batch requests.
[ApiController]
[Route("api/finished-products")]
[Authorize]
public class FinishedProductsController : ControllerBase
{
    private readonly FinishedProductService _finishedProductService;

    public FinishedProductsController(
        FinishedProductService finishedProductService)
    {
        _finishedProductService = finishedProductService;
    }

    // Returns finished product batches to all authorized staff.
    [HttpGet]
    [Authorize(Roles = UserRoles.Administrator + "," +
                       UserRoles.ProductionStaff + "," +
                       UserRoles.QualityControlStaff + "," +
                       UserRoles.ShipmentStaff)]
    public async Task<IActionResult> GetAll()
    {
        var finishedProducts = await _finishedProductService.GetAllAsync();

        return Ok(finishedProducts);
    }

    // Only administrators and production staff can register new batches.
    [HttpPost]
    [Authorize(Roles = UserRoles.Administrator + "," +
                       UserRoles.ProductionStaff)]
    public async Task<IActionResult> Create(
        FinishedProductRequestDto request)
    {
        try
        {
            var finishedProduct = await _finishedProductService
                .CreateAsync(request);

            return StatusCode(201, finishedProduct);
        }
        catch (ArgumentException ex)
        {
            // Handles invalid quantities, dates and production order IDs.
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            // Handles duplicate batches and incomplete production orders.
            return Conflict(new { message = ex.Message });
        }
    }
}

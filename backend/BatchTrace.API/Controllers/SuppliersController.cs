
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using BatchTrace.API.Constants;
using BatchTrace.API.DTOs;
using BatchTrace.API.Services;
using System.Security.Claims;

namespace BatchTrace.API.Controllers;

[ApiController]
[Route("api/suppliers")]
[Authorize(Roles = UserRoles.Administrator + "," + UserRoles.ProductionStaff)]
public class SuppliersController : ControllerBase
{
    private readonly SupplierService _supplierService;

    public SuppliersController(SupplierService supplierService)
    {
        _supplierService = supplierService;
    }

    // Returns all suppliers.
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var suppliers = await _supplierService.GetAllAsync();

        return Ok(suppliers);
    }

    // Creates a new supplier.
    [HttpPost]
    public async Task<IActionResult> Create(SupplierRequestDto request)
    {
        var supplier = await _supplierService.CreateAsync(request);

        return StatusCode(201, supplier);
    }


// Updates supplier information and records who made the correction.
[HttpPut("{id}")]
public async Task<IActionResult> Update(
    int id, UpdateSupplierRequestDto request)
{
    // Get the user ID from the authenticated user's token.
    var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

    if (!int.TryParse(userId, out int currentUserId))
    {
        return Unauthorized();
    }

    try
    {
        var supplier = await _supplierService.UpdateAsync(
            id, request, currentUserId);

        if (supplier == null)
        {
            return NotFound(new
            {
                message = "Supplier not found."
            });
        }

        return Ok(supplier);
    }
    catch (ArgumentException ex)
    {
        return BadRequest(new { message = ex.Message });
    }
    catch (InvalidOperationException ex)
    {
        return Conflict(new { message = ex.Message });
    }
}

}

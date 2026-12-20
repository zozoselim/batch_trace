
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using BatchTrace.API.Constants;
using BatchTrace.API.DTOs;
using BatchTrace.API.Services;

namespace BatchTrace.API.Controllers;

// Handles shipment requests and restricts access to authorized staff.
[ApiController]
[Route("api/shipments")]
[Authorize(Roles = UserRoles.Administrator + "," + UserRoles.ShipmentStaff)]
public class ShipmentsController : ControllerBase
{
    private readonly ShipmentService _shipmentService;

    public ShipmentsController(ShipmentService shipmentService)
    {
        _shipmentService = shipmentService;
    }

    // Returns shipment records with customer and batch information.
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var shipments = await _shipmentService.GetAllAsync();

        return Ok(shipments);
    }

    // Creates a shipment after checking quality status and stock.
    [HttpPost]
    public async Task<IActionResult> Create(ShipmentRequestDto request)
    {
        try
        {
            var shipment = await _shipmentService.CreateAsync(request);

            return StatusCode(201, shipment);
        }
        catch (ArgumentException ex)
        {
            // Handles invalid batch IDs, customer IDs, dates and quantities.
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            // Prevents shipments of unapproved batches or insufficient stock.
            return Conflict(new { message = ex.Message });
        }
    }
}


using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using BatchTrace.API.Constants;
using BatchTrace.API.DTOs;
using BatchTrace.API.Services;
using System.Security.Claims;
namespace BatchTrace.API.Controllers;

// Handles customer management requests.
[ApiController]
[Route("api/customers")]
[Authorize(Roles = UserRoles.Administrator + "," + UserRoles.ShipmentStaff)]
public class CustomersController : ControllerBase
{
    private readonly CustomerService _customerService;

    public CustomersController(CustomerService customerService)
    {
        _customerService = customerService;
    }

    // Returns all registered customers.
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var customers = await _customerService.GetAllAsync();

        return Ok(customers);
    }

    // Registers a new customer for shipment operations.
    [HttpPost]
    public async Task<IActionResult> Create(CustomerRequestDto request)
    {
        var customer = await _customerService.CreateAsync(request);

        return StatusCode(201, customer);
    }


// Updates customer information and records who made the correction.
[HttpPut("{id}")]
public async Task<IActionResult> Update(
    int id, UpdateCustomerRequestDto request)
{
    // Get the user ID from the authenticated user's token.
    var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

    if (!int.TryParse(userId, out int currentUserId))
    {
        return Unauthorized();
    }

    try
    {
        var customer = await _customerService.UpdateAsync(
            id, request, currentUserId);

        if (customer == null)
        {
            return NotFound(new
            {
                message = "Customer not found."
            });
        }

        return Ok(customer);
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

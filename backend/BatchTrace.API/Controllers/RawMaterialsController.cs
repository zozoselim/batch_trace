
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using BatchTrace.API.Constants;
using BatchTrace.API.DTOs;
using BatchTrace.API.Services;

namespace BatchTrace.API.Controllers;

// Handles API requests related to raw material batches.
[ApiController]
[Route("api/raw-materials")]
[Authorize(Roles = UserRoles.Administrator + "," + UserRoles.ProductionStaff)]
public class RawMaterialsController : ControllerBase
{
    private readonly RawMaterialService _rawMaterialService;

    // Receives the service through dependency injection.
    public RawMaterialsController(RawMaterialService rawMaterialService)
    {
        _rawMaterialService = rawMaterialService;
    }

    // Returns all raw material batches with their supplier information.
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var rawMaterials = await _rawMaterialService.GetAllAsync();

        return Ok(rawMaterials);
    }

    // Registers a new raw material batch.
    [HttpPost]
    public async Task<IActionResult> Create(RawMaterialRequestDto request)
    {
        try
        {
            var rawMaterial = await _rawMaterialService.CreateAsync(request);

            return StatusCode(201, rawMaterial);
        }
        catch (ArgumentException ex)
        {
            // Returns an error when the entered data is invalid.
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            // Returns a conflict when the batch number already exists.
            return Conflict(new { message = ex.Message });
        }
    }
}

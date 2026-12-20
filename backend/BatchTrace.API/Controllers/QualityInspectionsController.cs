
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using BatchTrace.API.Constants;
using BatchTrace.API.DTOs;
using BatchTrace.API.Services;

namespace BatchTrace.API.Controllers;

// Handles quality inspection requests and protects inspection operations
// from users who do not have the required role.
[ApiController]
[Route("api/quality-inspections")]
[Authorize(Roles = UserRoles.Administrator + "," + UserRoles.QualityControlStaff)]
public class QualityInspectionsController : ControllerBase
{
    private readonly QualityInspectionService _qualityInspectionService;

    public QualityInspectionsController(
        QualityInspectionService qualityInspectionService)
    {
        _qualityInspectionService = qualityInspectionService;
    }

    // Returns previous inspections with batch and inspector details.
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var inspections = await _qualityInspectionService.GetAllAsync();

        return Ok(inspections);
    }

    // Registers an inspection and updates the quality status of the batch.
    [HttpPost]
    public async Task<IActionResult> Create(
        QualityInspectionRequestDto request)
    {
        // Get the inspector ID from the authenticated user's token
        // instead of trusting an ID provided by the client.
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdClaim, out int userId))
        {
            return Unauthorized(new
            {
                message = "Invalid user identity."
            });
        }

        try
        {
            var inspection = await _qualityInspectionService
                .CreateAsync(request, userId);

            return StatusCode(201, inspection);
        }
        catch (ArgumentException ex)
        {
            // Handles invalid inspection results, dates and batch IDs.
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            // Rejects repeated inspections of an already inspected batch.
            return Conflict(new { message = ex.Message });
        }
    }
}

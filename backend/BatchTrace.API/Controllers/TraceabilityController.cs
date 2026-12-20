
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using BatchTrace.API.Services;

namespace BatchTrace.API.Controllers;

// Handles forward and backward traceability requests.
[ApiController]
[Route("api/traceability")]
[Authorize]
public class TraceabilityController : ControllerBase
{
    private readonly TraceabilityService _traceabilityService;

    public TraceabilityController(
        TraceabilityService traceabilityService)
    {
        _traceabilityService = traceabilityService;
    }

    // Executes the selected traceability strategy.
    [HttpGet]
    public async Task<IActionResult> Trace(
        [FromQuery] string traceType,
        [FromQuery] string batchNumber)
    {
        try
        {
            // The service selects and executes the appropriate strategy.
            var result = await _traceabilityService
                .TraceAsync(traceType, batchNumber);

            // Return 404 if the requested batch does not exist.
            if (result == null)
            {
                return NotFound(new
                {
                    message = "Batch not found."
                });
            }

            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            // Handles invalid trace types and empty batch numbers.
            return BadRequest(new { message = ex.Message });
        }
    }
}

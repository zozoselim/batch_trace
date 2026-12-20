
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using BatchTrace.API.Services;
using BatchTrace.API.Constants;

namespace BatchTrace.API.Controllers;

// Provides access to the history of data corrections.
[ApiController]
[Route("api/correction-history")]
[Authorize(Roles = UserRoles.Administrator)]
public class CorrectionHistoryController : ControllerBase
{
    private readonly CorrectionHistoryService _correctionHistoryService;

    public CorrectionHistoryController(
        CorrectionHistoryService correctionHistoryService)
    {
        _correctionHistoryService = correctionHistoryService;
    }

    // Allows administrators to review all recorded corrections.
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var corrections = await _correctionHistoryService.GetAllAsync();

        return Ok(corrections);
    }
}

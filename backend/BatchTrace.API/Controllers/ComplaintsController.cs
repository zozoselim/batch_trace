
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using BatchTrace.API.Services;
using BatchTrace.API.DTOs;
using BatchTrace.API.Constants;

namespace BatchTrace.API.Controllers;

// Provides API endpoints for customer complaint management.
[ApiController]
[Route("api/complaints")]
[Authorize]
public class ComplaintsController : ControllerBase
{
    private readonly ComplaintService _complaintService;

    public ComplaintsController(ComplaintService complaintService)
    {
        _complaintService = complaintService;
    }

    // All authenticated staff can view customer complaints.
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var complaints = await _complaintService.GetAllAsync();

        return Ok(complaints);
    }

    // Only administrators and shipment staff can register complaints.
    [HttpPost]
    [Authorize(Roles = UserRoles.Administrator + "," +
        UserRoles.ShipmentStaff)]
    public async Task<IActionResult> Create(
        ComplaintRequestDto request)
    {
        try
        {
            var complaint = await _complaintService.CreateAsync(request);

            return StatusCode(201, complaint);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // Only administrators and quality control staff can resolve complaints.
    [HttpPut("{id}/status")]
    [Authorize(Roles = UserRoles.Administrator + "," +
        UserRoles.QualityControlStaff)]
    public async Task<IActionResult> UpdateStatus(
        int id, UpdateComplaintStatusDto request)
    {
        try
        {
            bool updated = await _complaintService
                .UpdateStatusAsync(id, request);

            if (!updated)
            {
                return NotFound(new
                {
                    message = "Complaint not found."
                });
            }

            return Ok(new
            {
                message = "Complaint status updated successfully."
            });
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

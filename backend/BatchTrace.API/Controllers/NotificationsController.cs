
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using BatchTrace.API.Services;

namespace BatchTrace.API.Controllers;

// Provides authenticated users with access to their own notifications.
[ApiController]
[Route("api/notifications")]
[Authorize]
public class NotificationsController : ControllerBase
{
    private readonly NotificationService _notificationService;

    public NotificationsController(
        NotificationService notificationService)
    {
        _notificationService = notificationService;
    }

    // Returns only the notifications belonging to the current user.
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        // Read the user ID from the token to prevent access
        // to another user's notifications.
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdClaim, out int userId))
        {
            return Unauthorized(new
            {
                message = "Invalid user identity."
            });
        }

        var notifications = await _notificationService
            .GetAllAsync(userId);

        return Ok(notifications);
    }

    // Marks a notification as read while preserving its history.
    [HttpPut("{id}/read")]
    public async Task<IActionResult> MarkAsRead(int id)
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdClaim, out int userId))
        {
            return Unauthorized(new
            {
                message = "Invalid user identity."
            });
        }

        var updated = await _notificationService
            .MarkAsReadAsync(id, userId);

        // Return the same response for missing notifications
        // and notifications belonging to another user.
        if (!updated)
        {
            return NotFound(new
            {
                message = "Notification not found."
            });
        }

        return Ok(new
        {
            message = "Notification marked as read."
        });
    }
}

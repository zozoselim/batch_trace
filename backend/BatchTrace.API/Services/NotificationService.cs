
using Microsoft.EntityFrameworkCore;
using BatchTrace.API.Data;
using BatchTrace.API.DTOs;

namespace BatchTrace.API.Services;

// Manages user notifications created by the observer.
public class NotificationService
{
    private readonly BatchTraceDbContext _context;

    public NotificationService(BatchTraceDbContext context)
    {
        _context = context;
    }

    // Returns notifications that belong to the authenticated user.
    public async Task<List<NotificationResponseDto>> GetAllAsync(int userId)
    {
        return await _context.Notifications

            // Prevents users from viewing other users' notifications.
            .Where(n => n.UserId == userId)

            // Displays the most recent notifications first.
            .OrderByDescending(n => n.CreatedAt)
            .Select(n => new NotificationResponseDto
            {
                Id = n.Id,
                QualityInspectionId = n.QualityInspectionId,
                Message = n.Message,
                CreatedAt = n.CreatedAt,
                IsRead = n.IsRead
            })
            .ToListAsync();
    }

    // Marks a notification as read without deleting its history.
    public async Task<bool> MarkAsReadAsync(int id, int userId)
    {
        // Checks both the notification ID and its owner for security.
        var notification = await _context.Notifications
            .FirstOrDefaultAsync(n => n.Id == id &&
                                      n.UserId == userId);

        if (notification == null)
        {
            return false;
        }

        // Keeps the original notification and updates only its read status.
        notification.IsRead = true;

        await _context.SaveChangesAsync();

        return true;
    }
}

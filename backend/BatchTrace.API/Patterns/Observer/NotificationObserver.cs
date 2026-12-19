
using BatchTrace.API.Data;
using BatchTrace.API.Models;
using BatchTrace.API.Constants;

namespace BatchTrace.API.Patterns.Observer;

// Listens for failed quality inspections and creates notifications.
public class NotificationObserver
{
    private readonly BatchTraceDbContext _context;

    public NotificationObserver(BatchTraceDbContext context)
    {
        _context = context;
    }

    // This method is called when the InspectionFailed event is raised.
    public void OnInspectionFailed(
        object? sender, InspectionFailedEventArgs e)
    {
        // Notify administrators and production staff about rejected batches.
        var recipients = _context.Users
            .Where(u => u.Role == UserRoles.Administrator ||
                        u.Role == UserRoles.ProductionStaff)
            .ToList();

        // Create a separate notification for each recipient.
        foreach (var recipient in recipients)
        {
            var notification = new Notification
            {
                UserId = recipient.Id,

                // Links the notification to the failed inspection.
                QualityInspection = e.Inspection,

                Message = $"Quality inspection failed for batch {e.BatchNumber}.",
                CreatedAt = DateTime.UtcNow,
                IsRead = false
            };

            _context.Notifications.Add(notification);
        }

        // Changes are saved by QualityInspectionService so that
        // inspection results and notifications are stored together.
    }
}

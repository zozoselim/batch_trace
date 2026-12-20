
namespace BatchTrace.API.Models;

// Stores notifications created by the system.
public class Notification
{
    public int Id { get; set; }

    // Identifies the user who receives the notification.
    public int UserId { get; set; }

    public User User { get; set; } = null!;

    // Connects the notification to a quality inspection.
    public int QualityInspectionId { get; set; }

    public QualityInspection QualityInspection { get; set; } = null!;

    // Message displayed to the user.
    public string Message { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // A new notification is unread by default.
    public bool IsRead { get; set; } = false;
}

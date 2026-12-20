
namespace BatchTrace.API.DTOs;

// Returns notification details to the authenticated user.
public class NotificationResponseDto
{
    public int Id { get; set; }

    // Identifies the failed quality inspection that caused the notification.
    public int QualityInspectionId { get; set; }

    public string Message { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    // Allows the frontend to distinguish read and unread notifications.
    public bool IsRead { get; set; }
}

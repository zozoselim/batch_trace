
namespace BatchTrace.API.Models;

// Keeps a history of corrections made to existing records.
public class CorrectionHistory
{
    public int Id { get; set; }

    // Identifies the user who made the correction.
    public int UserId { get; set; }

    public User User { get; set; } = null!;

    // Type and ID of the corrected record.
    public string RecordType { get; set; } = string.Empty;

    public int RecordId { get; set; }

    // Values before and after the correction.
    public string OldValue { get; set; } = string.Empty;

    public string NewValue { get; set; } = string.Empty;

    // Explains why the record was corrected.
    public string Reason { get; set; } = string.Empty;

    // Date and time of the correction.
    public DateTime CorrectionDate { get; set; } = DateTime.UtcNow;
}

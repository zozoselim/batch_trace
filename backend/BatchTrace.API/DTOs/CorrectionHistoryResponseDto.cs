
namespace BatchTrace.API.DTOs;

// Returns the details of a correction made to an existing record.
public class CorrectionHistoryResponseDto
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public string UserName { get; set; } = string.Empty;

    public string RecordType { get; set; } = string.Empty;

    public int RecordId { get; set; }

    public string OldValue { get; set; } = string.Empty;

    public string NewValue { get; set; } = string.Empty;

    public string Reason { get; set; } = string.Empty;

    public DateTime CorrectionDate { get; set; }
}


namespace BatchTrace.API.Models;

// Stores the quality inspection results of a finished batch.
public class QualityInspection
{
    public int Id { get; set; }

    // Identifies the batch being inspected.
    public int FinishedProductBatchId { get; set; }

    public FinishedProductBatch FinishedProductBatch { get; set; } = null!;

    // Identifies the staff member who performed the inspection.
    public int UserId { get; set; }

    public User User { get; set; } = null!;

    public DateTime InspectionDate { get; set; }

    // Shows whether the inspection passed or failed.
    public string Result { get; set; } = string.Empty;

    // Additional notes about the inspection.
    public string Notes { get; set; } = string.Empty;
}

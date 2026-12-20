
namespace BatchTrace.API.DTOs;

// Returns quality inspection details with batch and inspector information.
public class QualityInspectionResponseDto
{
    public int Id { get; set; }

    public int FinishedProductBatchId { get; set; }

    // Helps the user identify the inspected product batch.
    public string BatchNumber { get; set; } = string.Empty;

    public int UserId { get; set; }

    // Identifies the staff member responsible for the inspection.
    public string InspectorName { get; set; } = string.Empty;

    public DateTime InspectionDate { get; set; }

    public string Result { get; set; } = string.Empty;

    public string Notes { get; set; } = string.Empty;

    // Shows the product status after the quality inspection.
    public string BatchStatus { get; set; } = string.Empty;
}


using System.ComponentModel.DataAnnotations;

namespace BatchTrace.API.DTOs;

// Contains the information submitted during a quality inspection.
public class QualityInspectionRequestDto
{
    // Identifies the finished product batch being inspected.
    [Range(1, int.MaxValue)]
    public int FinishedProductBatchId { get; set; }

    [Required]
    public string Result { get; set; } = string.Empty;

    public DateTime InspectionDate { get; set; }

    // Stores additional findings or reasons for rejection.
    public string Notes { get; set; } = string.Empty;
}

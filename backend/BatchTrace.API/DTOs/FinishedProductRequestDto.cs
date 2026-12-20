
using System.ComponentModel.DataAnnotations;

namespace BatchTrace.API.DTOs;

// Contains the information needed to register a finished product batch.
public class FinishedProductRequestDto
{
    [Required]
    public string BatchNumber { get; set; } = string.Empty;

    // Identifies the production order that produced this batch.
    [Range(1, int.MaxValue)]
    public int ProductionOrderId { get; set; }

    public DateTime ProductionDate { get; set; }

    // Prevents zero or negative finished product quantities.
    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }
}

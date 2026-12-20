
using System.ComponentModel.DataAnnotations;

namespace BatchTrace.API.DTOs;

// Contains the information needed to create a production order.
public class ProductionOrderRequestDto
{
    [Required]
    public string OrderNumber { get; set; } = string.Empty;

    public DateTime ProductionDate { get; set; }

    // A production order can use multiple raw material batches.
    [Required]
    [MinLength(1)]
    public List<MaterialUsageRequestDto> Materials { get; set; } = new();
}

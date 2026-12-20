
using System.ComponentModel.DataAnnotations;

namespace BatchTrace.API.DTOs;

// Contains the selected material batch and its usage quantity.
public class MaterialUsageRequestDto
{
    // Identifies the batch that will be used in production.
    [Range(1, int.MaxValue)]
    public int RawMaterialBatchId { get; set; }

    // The service checks this amount against the available stock.
    public decimal QuantityUsed { get; set; }
}

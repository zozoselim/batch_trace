
namespace BatchTrace.API.DTOs;

// Returns the details of a material used in production.
public class MaterialUsageResponseDto
{
    public int RawMaterialBatchId { get; set; }

    // Batch number helps trace the source of the material.
    public string BatchNumber { get; set; } = string.Empty;

    public string MaterialName { get; set; } = string.Empty;

    public decimal QuantityUsed { get; set; }
}

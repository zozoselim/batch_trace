
namespace BatchTrace.API.DTOs;

// Represents a raw material used in a production order.
public class TraceMaterialDto
{
    public int RawMaterialBatchId { get; set; }

    public string BatchNumber { get; set; } = string.Empty;

    public string MaterialName { get; set; } = string.Empty;

    // Identifies the supplier of the raw material.
    public string SupplierName { get; set; } = string.Empty;

    public int ProductionOrderId { get; set; }

    // Shows the amount used in the production order.
    public decimal QuantityUsed { get; set; }
}

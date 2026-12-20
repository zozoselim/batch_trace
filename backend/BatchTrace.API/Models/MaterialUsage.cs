
namespace BatchTrace.API.Models;

// Records the raw materials used in a production order.
public class MaterialUsage
{
    public int Id { get; set; }

    // Connects the material usage to a production order.
    public int ProductionOrderId { get; set; }

    public ProductionOrder ProductionOrder { get; set; } = null!;

    // Identifies the raw material batch used in production.
    public int RawMaterialBatchId { get; set; }

    public RawMaterialBatch RawMaterialBatch { get; set; } = null!;

    // Amount of raw material used.
    public decimal QuantityUsed { get; set; }
}


namespace BatchTrace.API.Models;

// Represents a batch of raw materials received by the factory.
public class RawMaterialBatch
{
    public int Id { get; set; }

    // Unique batch number used for traceability.
    public string BatchNumber { get; set; } = string.Empty;

    // Name of the raw material, such as flour or yeast.
    public string MaterialName { get; set; } = string.Empty;

    // Available quantity of the raw material.
    public decimal Quantity { get; set; }

    // Date when the material was received.
    public DateTime ReceivedDate { get; set; }

    // Connects the batch to its supplier.
    public int SupplierId { get; set; }

    public Supplier Supplier { get; set; } = null!;
}

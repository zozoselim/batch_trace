
namespace BatchTrace.API.Models;

// Represents a batch of bread produced in the factory.
public class FinishedProductBatch
{
    public int Id { get; set; }

    // Unique number used to track the finished batch.
    public string BatchNumber { get; set; } = string.Empty;

    // Connects the finished batch to its production order.
    public int ProductionOrderId { get; set; }

    public ProductionOrder ProductionOrder { get; set; } = null!;

    public DateTime ProductionDate { get; set; }

    // Number of bread units produced.
    public int Quantity { get; set; }

    // Shows the quality control status of the batch.
    public string Status { get; set; } = "Pending";
}

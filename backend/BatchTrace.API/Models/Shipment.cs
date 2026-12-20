
namespace BatchTrace.API.Models;

// Represents a shipment of finished products to a customer.
public class Shipment
{
    public int Id { get; set; }

    // Identifies the finished batch being shipped.
    public int FinishedProductBatchId { get; set; }

    public FinishedProductBatch FinishedProductBatch { get; set; } = null!;

    // Identifies the customer receiving the products.
    public int CustomerId { get; set; }

    public Customer Customer { get; set; } = null!;

    // Date when the products are shipped.
    public DateTime ShipmentDate { get; set; }

    // Number of bread units sent to the customer.
    public int Quantity { get; set; }
}

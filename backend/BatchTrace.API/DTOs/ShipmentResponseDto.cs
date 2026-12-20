
namespace BatchTrace.API.DTOs;

// Returns shipment details with batch and customer information.
public class ShipmentResponseDto
{
    public int Id { get; set; }

    public int FinishedProductBatchId { get; set; }

    // Helps identify the shipped batch during traceability operations.
    public string BatchNumber { get; set; } = string.Empty;

    public int CustomerId { get; set; }

    public string CustomerName { get; set; } = string.Empty;

    public DateTime ShipmentDate { get; set; }

    // Number of bread units delivered to the customer.
    public int Quantity { get; set; }
}

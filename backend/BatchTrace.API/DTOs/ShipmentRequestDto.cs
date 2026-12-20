
using System.ComponentModel.DataAnnotations;

namespace BatchTrace.API.DTOs;

// Contains the information required to create a shipment.
public class ShipmentRequestDto
{
    // Identifies the finished product batch to be shipped.
    [Range(1, int.MaxValue)]
    public int FinishedProductBatchId { get; set; }

    // Identifies the customer receiving the products.
    [Range(1, int.MaxValue)]
    public int CustomerId { get; set; }

    public DateTime ShipmentDate { get; set; }

    // Prevents zero or negative shipment quantities.
    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }
}

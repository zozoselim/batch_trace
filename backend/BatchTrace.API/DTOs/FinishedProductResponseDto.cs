
namespace BatchTrace.API.DTOs;

// Returns finished product details with production order information.
public class FinishedProductResponseDto
{
    public int Id { get; set; }

    public string BatchNumber { get; set; } = string.Empty;

    public int ProductionOrderId { get; set; }

    // Displays the order number instead of only the database ID.
    public string OrderNumber { get; set; } = string.Empty;

    public DateTime ProductionDate { get; set; }

    public int Quantity { get; set; }

    public string Status { get; set; } = string.Empty;
}

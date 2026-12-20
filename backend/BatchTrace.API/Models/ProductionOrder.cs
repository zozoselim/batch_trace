
namespace BatchTrace.API.Models;

// Represents a production order for bread.
public class ProductionOrder
{
    public int Id { get; set; }

    // Unique number used to identify the production order.
    public string OrderNumber { get; set; } = string.Empty;

    // Date of production.
    public DateTime ProductionDate { get; set; }

    // Shows the current status of the production order.
    public string Status { get; set; } = "Pending";
}

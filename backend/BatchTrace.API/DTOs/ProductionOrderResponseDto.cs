
namespace BatchTrace.API.DTOs;

// Returns production order details to the client.
public class ProductionOrderResponseDto
{
    public int Id { get; set; }

    public string OrderNumber { get; set; } = string.Empty;

    public DateTime ProductionDate { get; set; }

    public string Status { get; set; } = string.Empty;

    // Includes all material batches used in the order.
    public List<MaterialUsageResponseDto> Materials { get; set; } = new();
}

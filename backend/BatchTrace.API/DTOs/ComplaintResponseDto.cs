
namespace BatchTrace.API.DTOs;

// Returns complaint details together with customer and batch information.
public class ComplaintResponseDto
{
    public int Id { get; set; }

    public int CustomerId { get; set; }

    public string CustomerName { get; set; } = string.Empty;

    public int FinishedProductBatchId { get; set; }

    public string BatchNumber { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public DateTime ComplaintDate { get; set; }

    public string Status { get; set; } = string.Empty;
}

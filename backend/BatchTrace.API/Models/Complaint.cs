
namespace BatchTrace.API.Models;

// Stores customer complaints about finished products.
public class Complaint
{
    public int Id { get; set; }

    // Identifies the customer who made the complaint.
    public int CustomerId { get; set; }

    public Customer Customer { get; set; } = null!;

    // Identifies the batch related to the complaint.
    public int FinishedProductBatchId { get; set; }

    public FinishedProductBatch FinishedProductBatch { get; set; } = null!;

    // Details of the customer's complaint.
    public string Description { get; set; } = string.Empty;

    public DateTime ComplaintDate { get; set; }

    // Shows whether the complaint has been resolved.
    public string Status { get; set; } = "Open";
}


namespace BatchTrace.API.Constants;

// Defines the quality control statuses of finished product batches.
public static class FinishedProductStatuses
{
    // The batch is waiting for quality inspection.
    public const string Pending = "Pending";

    // The batch passed inspection and can be shipped.
    public const string Approved = "Approved";

    // The batch failed inspection and cannot be shipped.
    public const string Rejected = "Rejected";
}

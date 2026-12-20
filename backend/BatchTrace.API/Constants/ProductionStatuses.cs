
namespace BatchTrace.API.Constants;

// Defines the stages of a production order.
public static class ProductionStatuses
{
    public const string Pending = "Pending";
    public const string InProgress = "InProgress";
    public const string Completed = "Completed";

    // Prevents the use of undefined production statuses.
    public static bool IsValid(string status)
    {
        return status == Pending ||
               status == InProgress ||
               status == Completed;
    }
}

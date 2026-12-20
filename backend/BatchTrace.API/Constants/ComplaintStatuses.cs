
namespace BatchTrace.API.Constants;

// Defines the possible statuses of a customer complaint.
public static class ComplaintStatuses
{
    public const string Open = "Open";
    public const string Resolved = "Resolved";

    // Checks whether the provided complaint status is valid.
    public static bool IsValid(string status)
    {
        return status == Open || status == Resolved;
    }
}

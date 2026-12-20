
namespace BatchTrace.API.Constants;

// Defines the possible results of a quality inspection.
public static class InspectionResults
{
    public const string Passed = "Passed";
    public const string Failed = "Failed";

    // Ensures that only supported inspection results are accepted.
    public static bool IsValid(string result)
    {
        return result == Passed || result == Failed;
    }
}

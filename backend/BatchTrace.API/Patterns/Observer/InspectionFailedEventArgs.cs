
using BatchTrace.API.Models;

namespace BatchTrace.API.Patterns.Observer;

// Carries the information needed by observers
// when a quality inspection fails.
public class InspectionFailedEventArgs : EventArgs
{
    // Keeps the notification linked to the failed inspection.
    public QualityInspection Inspection { get; }

    // Identifies the rejected batch in the notification message.
    public string BatchNumber { get; }

    public InspectionFailedEventArgs(
        QualityInspection inspection,
        string batchNumber)
    {
        Inspection = inspection;
        BatchNumber = batchNumber;
    }
}


using BatchTrace.API.DTOs;

namespace BatchTrace.API.Patterns.Strategy;

// Defines a common contract for forward and backward tracing.
public interface ITraceabilityStrategy
{
    // Identifies the type of traceability strategy.
    string TraceType { get; }

    // Traces a batch using the selected algorithm.
    // Returns null when the requested batch does not exist.
    Task<TraceabilityResponseDto?> TraceAsync(string batchNumber);
}

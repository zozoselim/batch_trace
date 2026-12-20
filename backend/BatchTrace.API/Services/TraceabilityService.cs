
using BatchTrace.API.DTOs;
using BatchTrace.API.Patterns.Strategy;

namespace BatchTrace.API.Services;

// Selects and executes the appropriate traceability strategy.
public class TraceabilityService
{
    private readonly IEnumerable<ITraceabilityStrategy> _strategies;

    // Receives all available strategies through dependency injection.
    public TraceabilityService(
        IEnumerable<ITraceabilityStrategy> strategies)
    {
        _strategies = strategies;
    }

    // Executes the strategy selected by the user.
    public async Task<TraceabilityResponseDto?> TraceAsync(
        string traceType, string batchNumber)
    {
        // Reject empty trace types and batch numbers.
        if (string.IsNullOrWhiteSpace(traceType))
        {
            throw new ArgumentException("Trace type is required.");
        }

        if (string.IsNullOrWhiteSpace(batchNumber))
        {
            throw new ArgumentException("Batch number is required.");
        }

        // Find the strategy that matches the requested trace type.
        var strategy = _strategies.FirstOrDefault(s =>
            string.Equals(
                s.TraceType,
                traceType.Trim(),
                StringComparison.OrdinalIgnoreCase));

        // Reject unsupported traceability types.
        if (strategy == null)
        {
            throw new ArgumentException("Invalid trace type.");
        }

        // Delegate the tracing operation to the selected strategy.
        return await strategy.TraceAsync(batchNumber);
    }
}

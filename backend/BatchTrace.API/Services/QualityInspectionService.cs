
using Microsoft.EntityFrameworkCore;
using BatchTrace.API.Data;
using BatchTrace.API.Models;
using BatchTrace.API.DTOs;
using BatchTrace.API.Constants;
using BatchTrace.API.Patterns.Observer;

namespace BatchTrace.API.Services;

// Manages quality inspections and publishes failed inspection events.
public class QualityInspectionService
{
    private readonly BatchTraceDbContext _context;

    // Observers are notified through this event when an inspection fails.
    public event EventHandler<InspectionFailedEventArgs>? InspectionFailed;

    public QualityInspectionService(
        BatchTraceDbContext context,
        NotificationObserver notificationObserver)
    {
        _context = context;

        // Subscribe the notification observer to failed inspection events.
        InspectionFailed += notificationObserver.OnInspectionFailed;
    }

    // Returns inspection records with batch and inspector information.
    public async Task<List<QualityInspectionResponseDto>> GetAllAsync()
    {
        return await _context.QualityInspections
            .Select(q => new QualityInspectionResponseDto
            {
                Id = q.Id,
                FinishedProductBatchId = q.FinishedProductBatchId,
                BatchNumber = q.FinishedProductBatch.BatchNumber,
                UserId = q.UserId,
                InspectorName = q.User.Name,
                InspectionDate = q.InspectionDate,
                Result = q.Result,
                Notes = q.Notes,
                BatchStatus = q.FinishedProductBatch.Status
            })
            .ToListAsync();
    }

    // Creates a quality inspection and updates the finished batch status.
    public async Task<QualityInspectionResponseDto> CreateAsync(
        QualityInspectionRequestDto request, int userId)
    {
        // Only Passed and Failed are accepted as inspection results.
        if (!InspectionResults.IsValid(request.Result))
        {
            throw new ArgumentException("Invalid inspection result.");
        }

        if (request.InspectionDate == default ||
            request.InspectionDate.Date > DateTime.Today)
        {
            throw new ArgumentException("Invalid inspection date.");
        }

        // Keeps the inspection, batch status and notifications consistent.
        await using var transaction =
            await _context.Database.BeginTransactionAsync();

        var finishedProduct = await _context.FinishedProductBatches
            .FindAsync(request.FinishedProductBatchId);

        if (finishedProduct == null)
        {
            throw new ArgumentException(
                "Finished product batch not found.");
        }

        // Only batches waiting for inspection can be inspected.
        // This prevents changing an already approved or rejected batch.
        if (finishedProduct.Status != FinishedProductStatuses.Pending)
        {
            throw new InvalidOperationException(
                "This batch has already been inspected.");
        }

        // A batch cannot be inspected before its production date.
        if (request.InspectionDate.Date <
            finishedProduct.ProductionDate.Date)
        {
            throw new ArgumentException(
                "Inspection date cannot be before the production date.");
        }

        // The inspector ID comes from the authenticated user's token.
        var inspector = await _context.Users.FindAsync(userId);

        if (inspector == null)
        {
            throw new ArgumentException("Inspector not found.");
        }

        var inspection = new QualityInspection
        {
            FinishedProductBatchId = finishedProduct.Id,
            UserId = inspector.Id,
            InspectionDate = request.InspectionDate,
            Result = request.Result,
            Notes = request.Notes.Trim()
        };

        _context.QualityInspections.Add(inspection);

        if (request.Result == InspectionResults.Passed)
        {
            // Approved batches become eligible for shipment.
            finishedProduct.Status = FinishedProductStatuses.Approved;
        }
        else
        {
            // Rejected batches must not be shipped.
            finishedProduct.Status = FinishedProductStatuses.Rejected;

            // Notify all subscribed observers about the failed inspection.
            InspectionFailed?.Invoke(
                this,
                new InspectionFailedEventArgs(
                    inspection,
                    finishedProduct.BatchNumber));
        }

        // Save the inspection, updated batch and observer notifications
        // together to prevent incomplete database records.
        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return new QualityInspectionResponseDto
        {
            Id = inspection.Id,
            FinishedProductBatchId = finishedProduct.Id,
            BatchNumber = finishedProduct.BatchNumber,
            UserId = inspector.Id,
            InspectorName = inspector.Name,
            InspectionDate = inspection.InspectionDate,
            Result = inspection.Result,
            Notes = inspection.Notes,
            BatchStatus = finishedProduct.Status
        };
    }

}

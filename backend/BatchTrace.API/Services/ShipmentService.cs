
using Microsoft.EntityFrameworkCore;
using BatchTrace.API.Data;
using BatchTrace.API.Models;
using BatchTrace.API.DTOs;
using BatchTrace.API.Constants;

namespace BatchTrace.API.Services;

// Manages shipments and validates shipment business rules.
public class ShipmentService
{
    private readonly BatchTraceDbContext _context;

    public ShipmentService(BatchTraceDbContext context)
    {
        _context = context;
    }

    // Returns shipment records with batch and customer details.
    public async Task<List<ShipmentResponseDto>> GetAllAsync()
    {
        return await _context.Shipments
            .Select(s => new ShipmentResponseDto
            {
                Id = s.Id,
                FinishedProductBatchId = s.FinishedProductBatchId,
                BatchNumber = s.FinishedProductBatch.BatchNumber,
                CustomerId = s.CustomerId,
                CustomerName = s.Customer.Name,
                ShipmentDate = s.ShipmentDate,
                Quantity = s.Quantity
            })
            .ToListAsync();
    }

    // Creates a shipment after checking quality status and stock.
    public async Task<ShipmentResponseDto> CreateAsync(
        ShipmentRequestDto request)
    {
        if (request.Quantity <= 0)
        {
            throw new ArgumentException(
                "Shipment quantity must be greater than zero.");
        }

        if (request.ShipmentDate == default ||
            request.ShipmentDate.Date > DateTime.Today)
        {
            throw new ArgumentException("Invalid shipment date.");
        }

        // Keeps stock validation and shipment creation in one transaction.
        await using var transaction =
            await _context.Database.BeginTransactionAsync();

        var finishedProduct = await _context.FinishedProductBatches
            .FindAsync(request.FinishedProductBatchId);

        if (finishedProduct == null)
        {
            throw new ArgumentException(
                "Finished product batch not found.");
        }

        // Only batches approved by quality control can be shipped.
        if (finishedProduct.Status != FinishedProductStatuses.Approved)
        {
            throw new InvalidOperationException(
                "Only approved batches can be shipped.");
        }

        var customer = await _context.Customers
            .FindAsync(request.CustomerId);

        if (customer == null)
        {
            throw new ArgumentException("Customer not found.");
        }

        // Prevent shipments before the production date.
        if (request.ShipmentDate.Date <
            finishedProduct.ProductionDate.Date)
        {
            throw new ArgumentException(
                "Shipment date cannot be before the production date.");
        }

        // Find the successful quality inspection of the batch.
        var inspection = await _context.QualityInspections
            .FirstOrDefaultAsync(q =>
                q.FinishedProductBatchId == finishedProduct.Id &&
                q.Result == InspectionResults.Passed);

        if (inspection == null)
        {
            throw new InvalidOperationException(
                "An approved quality inspection is required.");
        }

        if (request.ShipmentDate.Date < inspection.InspectionDate.Date)
        {
            throw new ArgumentException(
                "Shipment date cannot be before the quality inspection date.");
        }

        // Calculate how many units have already been shipped.
        var shippedQuantity = await _context.Shipments
            .Where(s => s.FinishedProductBatchId == finishedProduct.Id)
            .SumAsync(s => s.Quantity);

        // Preserve the original production quantity for traceability.
        var availableQuantity =
            finishedProduct.Quantity - shippedQuantity;

        if (request.Quantity > availableQuantity)
        {
            throw new InvalidOperationException(
                "Insufficient finished product stock.");
        }

        // Create the shipment after all validations have passed.
        var shipment = new Shipment
        {
            FinishedProductBatchId = finishedProduct.Id,
            CustomerId = customer.Id,
            ShipmentDate = request.ShipmentDate,
            Quantity = request.Quantity
        };

        _context.Shipments.Add(shipment);

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return new ShipmentResponseDto
        {
            Id = shipment.Id,
            FinishedProductBatchId = finishedProduct.Id,
            BatchNumber = finishedProduct.BatchNumber,
            CustomerId = customer.Id,
            CustomerName = customer.Name,
            ShipmentDate = shipment.ShipmentDate,
            Quantity = shipment.Quantity
        };
    }
}

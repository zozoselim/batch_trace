
using Microsoft.EntityFrameworkCore;
using BatchTrace.API.Data;
using BatchTrace.API.Models;
using BatchTrace.API.DTOs;
using BatchTrace.API.Constants;

namespace BatchTrace.API.Services;

// Manages finished product batches and their production order relationships.
public class FinishedProductService
{
    private readonly BatchTraceDbContext _context;

    public FinishedProductService(BatchTraceDbContext context)
    {
        _context = context;
    }

    // Returns finished batches with their related production order numbers.
    public async Task<List<FinishedProductResponseDto>> GetAllAsync()
    {
        return await _context.FinishedProductBatches
            .Select(f => new FinishedProductResponseDto
            {
                Id = f.Id,
                BatchNumber = f.BatchNumber,
                ProductionOrderId = f.ProductionOrderId,
                OrderNumber = f.ProductionOrder.OrderNumber,
                ProductionDate = f.ProductionDate,
                Quantity = f.Quantity,
                Status = f.Status
            })
            .ToListAsync();
    }

    // Registers a finished product batch after validating its details.
    public async Task<FinishedProductResponseDto> CreateAsync(
        FinishedProductRequestDto request)
    {
        // Normalizes batch numbers to prevent case-sensitive duplicates.
        var batchNumber = request.BatchNumber.Trim().ToUpperInvariant();

        if (request.Quantity <= 0)
        {
            throw new ArgumentException(
                "Quantity must be greater than zero.");
        }

        if (request.ProductionDate == default ||
            request.ProductionDate.Date > DateTime.Today)
        {
            throw new ArgumentException("Invalid production date.");
        }

        // Serialize the batch number check and insert.
        await using var transaction = await _context.Database.BeginTransactionAsync();
        if (await _context.FinishedProductBatches
            .AnyAsync(f => f.BatchNumber == batchNumber))
        {
            throw new InvalidOperationException(
                "Batch number already exists.");
        }

        var productionOrder = await _context.ProductionOrders
            .FindAsync(request.ProductionOrderId);

        if (productionOrder == null)
        {
            throw new ArgumentException(
                "Production order not found.");
        }

        // Finished products can only be registered for completed orders.
        if (productionOrder.Status != ProductionStatuses.Completed)
        {
            throw new InvalidOperationException(
                "Production order must be completed.");
        }

        // A finished batch cannot be produced before its production order date.
        if (request.ProductionDate.Date <
            productionOrder.ProductionDate.Date)
        {
            throw new ArgumentException(
                "Invalid finished product production date.");
        }

        var finishedProduct = new FinishedProductBatch
        {
            BatchNumber = batchNumber,
            ProductionOrderId = productionOrder.Id,
            ProductionDate = request.ProductionDate,
            Quantity = request.Quantity,

            // Every new batch must wait for quality inspection.
            Status = FinishedProductStatuses.Pending
        };

        _context.FinishedProductBatches.Add(finishedProduct);
        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return new FinishedProductResponseDto
        {
            Id = finishedProduct.Id,
            BatchNumber = finishedProduct.BatchNumber,
            ProductionOrderId = finishedProduct.ProductionOrderId,
            OrderNumber = productionOrder.OrderNumber,
            ProductionDate = finishedProduct.ProductionDate,
            Quantity = finishedProduct.Quantity,
            Status = finishedProduct.Status
        };
    }
}


using Microsoft.EntityFrameworkCore;
using BatchTrace.API.Data;
using BatchTrace.API.Models;
using BatchTrace.API.DTOs;
using BatchTrace.API.Constants;

namespace BatchTrace.API.Services;

// Manages production orders, material usage and stock operations.
public class ProductionService
{
    private readonly BatchTraceDbContext _context;

    public ProductionService(BatchTraceDbContext context)
    {
        _context = context;
    }

    // Returns production orders together with the materials used.
    public async Task<List<ProductionOrderResponseDto>> GetAllAsync()
    {
        return await _context.ProductionOrders
            .Select(p => new ProductionOrderResponseDto
            {
                Id = p.Id,
                OrderNumber = p.OrderNumber,
                ProductionDate = p.ProductionDate,
                Status = p.Status,

                // Retrieves the material usage records of each order.
                Materials = _context.MaterialUsages
                    .Where(m => m.ProductionOrderId == p.Id)
                    .Select(m => new MaterialUsageResponseDto
                    {
                        RawMaterialBatchId = m.RawMaterialBatchId,
                        BatchNumber = m.RawMaterialBatch.BatchNumber,
                        MaterialName = m.RawMaterialBatch.MaterialName,
                        QuantityUsed = m.QuantityUsed
                    })
                    .ToList()
            })
            .ToListAsync();
    }

    // Creates a production order and deducts the required materials from stock.
    public async Task<ProductionOrderResponseDto> CreateAsync(
        ProductionOrderRequestDto request)
    {
        var orderNumber = request.OrderNumber.Trim().ToUpperInvariant();

        if (request.ProductionDate == default)
        {
            throw new ArgumentException("Invalid production date.");
        }

        if (request.Materials == null || request.Materials.Count == 0)
        {
            throw new ArgumentException(
                "At least one raw material is required.");
        }

        // Prevents the same batch from being counted more than once.
        if (request.Materials.Select(m => m.RawMaterialBatchId)
            .Distinct().Count() != request.Materials.Count)
        {
            throw new ArgumentException(
                "The same raw material batch cannot be selected twice.");
        }

        // Keeps stock checks and database changes in the same transaction.
        await using var transaction =
            await _context.Database.BeginTransactionAsync();

        if (await _context.ProductionOrders
            .AnyAsync(p => p.OrderNumber == orderNumber))
        {
            throw new InvalidOperationException(
                "Production order number already exists.");
        }

        var productionOrder = new ProductionOrder
        {
            OrderNumber = orderNumber,
            ProductionDate = request.ProductionDate,
            Status = ProductionStatuses.Pending
        };

        var materialUsages = new List<MaterialUsage>();
        var materialResponses = new List<MaterialUsageResponseDto>();

        // Validates each selected batch before saving any changes.
        foreach (var material in request.Materials)
        {
            if (material.QuantityUsed <= 0)
            {
                throw new ArgumentException(
                    "Used quantity must be greater than zero.");
            }

            var rawMaterial = await _context.RawMaterialBatches
                .FindAsync(material.RawMaterialBatchId);

            if (rawMaterial == null)
            {
                throw new ArgumentException(
                    "Raw material batch not found.");
            }

            // Materials cannot be used before their received date.
            if (rawMaterial.ReceivedDate.Date >
                request.ProductionDate.Date)
            {
                throw new ArgumentException(
                    "Material was received after the production date.");
            }

            // Prevents the available stock from becoming negative.
            if (rawMaterial.Quantity < material.QuantityUsed)
            {
                throw new ArgumentException(
                    $"Insufficient stock for {rawMaterial.BatchNumber}.");
            }

            rawMaterial.Quantity -= material.QuantityUsed;

            // Records the link between production and the raw material batch.
            materialUsages.Add(new MaterialUsage
            {
                ProductionOrder = productionOrder,
                RawMaterialBatchId = rawMaterial.Id,
                QuantityUsed = material.QuantityUsed
            });

            materialResponses.Add(new MaterialUsageResponseDto
            {
                RawMaterialBatchId = rawMaterial.Id,
                BatchNumber = rawMaterial.BatchNumber,
                MaterialName = rawMaterial.MaterialName,
                QuantityUsed = material.QuantityUsed
            });
        }

        _context.ProductionOrders.Add(productionOrder);
        _context.MaterialUsages.AddRange(materialUsages);

        // Saves the order, material usage and stock changes together.
        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return new ProductionOrderResponseDto
        {
            Id = productionOrder.Id,
            OrderNumber = productionOrder.OrderNumber,
            ProductionDate = productionOrder.ProductionDate,
            Status = productionOrder.Status,
            Materials = materialResponses
        };
    }

    // Updates the production status without changing material stock.
    public async Task<bool> UpdateStatusAsync(
        int id, UpdateProductionStatusDto request)
    {
        // Rejects statuses that are not defined in the system.
        if (!ProductionStatuses.IsValid(request.Status))
        {
            throw new ArgumentException("Invalid production status.");
        }

        // Validate and save the transition against the same stored status.
        await using var transaction = await _context.Database.BeginTransactionAsync();
        var productionOrder = await _context.ProductionOrders
            .FindAsync(id);

        if (productionOrder == null)
        {
            return false;
        }

        // Production stages must follow the correct order.
        bool isValidTransition =
            (productionOrder.Status == ProductionStatuses.Pending &&
             request.Status == ProductionStatuses.InProgress) ||

            (productionOrder.Status == ProductionStatuses.InProgress &&
             request.Status == ProductionStatuses.Completed);

        // Prevents skipped stages and changes to completed orders.
        if (!isValidTransition)
        {
            throw new InvalidOperationException(
                "Invalid production status transition.");
        }

        // Only the status is updated because stock was deducted
        // when the production order was created.
        productionOrder.Status = request.Status;

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return true;
    }

}

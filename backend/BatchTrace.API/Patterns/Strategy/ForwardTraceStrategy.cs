
using Microsoft.EntityFrameworkCore;
using BatchTrace.API.Data;
using BatchTrace.API.DTOs;

namespace BatchTrace.API.Patterns.Strategy;

// Traces raw material batches through production and shipment records.
public class ForwardTraceStrategy : ITraceabilityStrategy
{
    private readonly BatchTraceDbContext _context;

    public string TraceType => "Forward";

    public ForwardTraceStrategy(BatchTraceDbContext context)
    {
        _context = context;
    }

    // Finds the production and shipment records related to a raw material.
    public async Task<TraceabilityResponseDto?> TraceAsync(
        string batchNumber)
    {
        // Normalize the batch number before searching.
        batchNumber = batchNumber.Trim().ToUpperInvariant();

        // Find the starting raw material and its supplier.
        var rawMaterial = await _context.RawMaterialBatches
            .AsNoTracking()
            .Where(r => r.BatchNumber == batchNumber)
            .Select(r => new RawMaterialResponseDto
            {
                Id = r.Id,
                BatchNumber = r.BatchNumber,
                MaterialName = r.MaterialName,
                Quantity = r.Quantity,
                ReceivedDate = r.ReceivedDate,
                SupplierId = r.SupplierId,
                SupplierName = r.Supplier.Name
            })
            .FirstOrDefaultAsync();

        // Return null if the requested raw material does not exist.
        if (rawMaterial == null)
        {
            return null;
        }


// Find where the selected raw material was used.
var materialUsages = await _context.MaterialUsages
    .AsNoTracking()
    .Where(m => m.RawMaterialBatchId == rawMaterial.Id)
    .Select(m => new TraceMaterialDto
    {
        RawMaterialBatchId = m.RawMaterialBatchId,
        BatchNumber = m.RawMaterialBatch.BatchNumber,
        MaterialName = m.RawMaterialBatch.MaterialName,
        SupplierName = m.RawMaterialBatch.Supplier.Name,
        ProductionOrderId = m.ProductionOrderId,
        QuantityUsed = m.QuantityUsed
    })
    .ToListAsync();

// Collect unique production order IDs.
var productionOrderIds = materialUsages
    .Select(m => m.ProductionOrderId)
    .Distinct()
    .ToList();

// Find production orders that used the raw material.
var productionOrders = await _context.ProductionOrders
    .AsNoTracking()
    .Where(p => productionOrderIds.Contains(p.Id))
    .Select(p => new ProductionOrderResponseDto
    {
        Id = p.Id,
        OrderNumber = p.OrderNumber,
        ProductionDate = p.ProductionDate,
        Status = p.Status,

        // Include the materials used in each production order.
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

// Find all finished batches produced by these orders.
var finishedProducts = await _context.FinishedProductBatches
    .AsNoTracking()
    .Where(f => productionOrderIds.Contains(f.ProductionOrderId))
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

var finishedProductIds = finishedProducts
    .Select(f => f.Id)
    .ToList();

// Find where the affected finished products were shipped.
var shipments = await _context.Shipments
    .AsNoTracking()
    .Where(s => finishedProductIds.Contains(s.FinishedProductBatchId))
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

// Combine all related records into a single traceability response.
return new TraceabilityResponseDto
{
    TraceType = TraceType,
    BatchNumber = batchNumber,
    SourceRawMaterial = rawMaterial,
    RawMaterials = materialUsages,
    ProductionOrders = productionOrders,
    FinishedProducts = finishedProducts,
    Shipments = shipments
};

    }
}

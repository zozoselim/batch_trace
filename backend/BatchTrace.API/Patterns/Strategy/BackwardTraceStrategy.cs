
using Microsoft.EntityFrameworkCore;
using BatchTrace.API.Data;
using BatchTrace.API.DTOs;

namespace BatchTrace.API.Patterns.Strategy;

// Traces a finished product back to its production order and raw materials.
public class BackwardTraceStrategy : ITraceabilityStrategy
{
    private readonly BatchTraceDbContext _context;

    public string TraceType => "Backward";

    public BackwardTraceStrategy(BatchTraceDbContext context)
    {
        _context = context;
    }

    // Finds the original production records of a finished product.
    public async Task<TraceabilityResponseDto?> TraceAsync(
        string batchNumber)
    {
        // Normalize the batch number before searching.
        batchNumber = batchNumber.Trim().ToUpperInvariant();

        // Find the finished product and its production order.
        var finishedProduct = await _context.FinishedProductBatches
            .AsNoTracking()
            .Where(f => f.BatchNumber == batchNumber)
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
            .FirstOrDefaultAsync();

        // Return null if the finished product does not exist.
        if (finishedProduct == null)
        {
            return null;
        }


// Find the production order of the selected finished product.
var productionOrders = await _context.ProductionOrders
    .AsNoTracking()
    .Where(p => p.Id == finishedProduct.ProductionOrderId)
    .Select(p => new ProductionOrderResponseDto
    {
        Id = p.Id,
        OrderNumber = p.OrderNumber,
        ProductionDate = p.ProductionDate,
        Status = p.Status,

        // Include the raw materials used during production.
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

// Find the raw material batches and their suppliers.
var materialUsages = await _context.MaterialUsages
    .AsNoTracking()
    .Where(m => m.ProductionOrderId ==
                finishedProduct.ProductionOrderId)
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

// Combine the finished product with its production history.
return new TraceabilityResponseDto
{
    TraceType = TraceType,
    BatchNumber = batchNumber,
    FinishedProducts = new List<FinishedProductResponseDto>
    {
        finishedProduct
    },
    ProductionOrders = productionOrders,
    RawMaterials = materialUsages
};

    }
}

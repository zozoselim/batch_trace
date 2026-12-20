
using Microsoft.EntityFrameworkCore;
using BatchTrace.API.Data;
using BatchTrace.API.Models;
using BatchTrace.API.DTOs;
using BatchTrace.API.Constants;

namespace BatchTrace.API.Services;

public class RawMaterialService
{
    private readonly BatchTraceDbContext _context;

    public RawMaterialService(BatchTraceDbContext context)
    {
        _context = context;
    }

    // Returns all raw material batches.
    public async Task<List<RawMaterialResponseDto>> GetAllAsync()
    {
        return await _context.RawMaterialBatches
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
            .ToListAsync();
    }

    // Creates a new raw material batch.
    public async Task<RawMaterialResponseDto> CreateAsync(
        RawMaterialRequestDto request)
    {
        var batchNumber = request.BatchNumber.Trim().ToUpperInvariant();

        if (!MaterialTypes.IsValid(request.MaterialName))
        {
            throw new ArgumentException("Invalid material type.");
        }

        if (request.Quantity <= 0)
        {
            throw new ArgumentException(
                "Quantity must be greater than zero.");
        }

        if (request.ReceivedDate == default ||
            request.ReceivedDate.Date > DateTime.Today)
        {
            throw new ArgumentException("Invalid received date.");
        }

        // Keep the batch number check and insert in the same transaction.
        await using var transaction = await _context.Database.BeginTransactionAsync();
        if (await _context.RawMaterialBatches
            .AnyAsync(r => r.BatchNumber == batchNumber))
        {
            throw new InvalidOperationException(
                "Batch number already exists.");
        }

        // Checks if the supplier exists.
        var supplier = await _context.Suppliers
            .FindAsync(request.SupplierId);

        if (supplier == null)
        {
            throw new ArgumentException("Supplier not found.");
        }

        var rawMaterial = new RawMaterialBatch
        {
            BatchNumber = batchNumber,
            MaterialName = request.MaterialName,
            Quantity = request.Quantity,
            ReceivedDate = request.ReceivedDate,
            SupplierId = request.SupplierId
        };

        _context.RawMaterialBatches.Add(rawMaterial);
        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return new RawMaterialResponseDto
        {
            Id = rawMaterial.Id,
            BatchNumber = rawMaterial.BatchNumber,
            MaterialName = rawMaterial.MaterialName,
            Quantity = rawMaterial.Quantity,
            ReceivedDate = rawMaterial.ReceivedDate,
            SupplierId = rawMaterial.SupplierId,
            SupplierName = supplier.Name
        };
    }
}

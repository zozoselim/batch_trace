
using Microsoft.EntityFrameworkCore;
using BatchTrace.API.Data;
using BatchTrace.API.Models;
using BatchTrace.API.DTOs;
using System.Text.Json;
namespace BatchTrace.API.Services;

public class SupplierService
{
    private readonly BatchTraceDbContext _context;
private readonly CorrectionHistoryService _correctionHistoryService;

public SupplierService(
    BatchTraceDbContext context,
    CorrectionHistoryService correctionHistoryService)
{
    _context = context;
    _correctionHistoryService = correctionHistoryService;
}

    // Returns all suppliers.
    public async Task<List<SupplierResponseDto>> GetAllAsync()
    {
        return await _context.Suppliers
            .Select(s => new SupplierResponseDto
            {
                Id = s.Id,
                Name = s.Name,
                Phone = s.Phone
            })
            .ToListAsync();
    }

    // Creates a new supplier.
    public async Task<SupplierResponseDto> CreateAsync(
        SupplierRequestDto request)
    {
        var supplier = new Supplier
        {
            Name = request.Name.Trim(),
            Phone = request.Phone.Trim()
        };

        _context.Suppliers.Add(supplier);
        await _context.SaveChangesAsync();

        return new SupplierResponseDto
        {
            Id = supplier.Id,
            Name = supplier.Name,
            Phone = supplier.Phone
        };
    }


// Updates a supplier and records the correction history.
public async Task<SupplierResponseDto?> UpdateAsync(
    int id, UpdateSupplierRequestDto request, int userId)
{
    // Read the old values inside the transaction that saves the correction.
    await using var transaction = await _context.Database.BeginTransactionAsync();
    var supplier = await _context.Suppliers.FindAsync(id);

    if (supplier == null)
    {
        return null;
    }

    if (string.IsNullOrWhiteSpace(request.Reason))
    {
        throw new ArgumentException(
            "Correction reason is required.");
    }

    string newName = request.Name.Trim();
    string newPhone = request.Phone.Trim();

    // Do not create a history record if nothing has changed.
    if (supplier.Name == newName &&
        supplier.Phone == newPhone)
    {
        throw new InvalidOperationException(
            "No changes were made.");
    }

    // Store the original values before updating the supplier.
    string oldValue = JsonSerializer.Serialize(new
    {
        supplier.Name,
        supplier.Phone
    });

    string newValue = JsonSerializer.Serialize(new
    {
        Name = newName,
        Phone = newPhone
    });

    // Prepare the correction record with the responsible user.
    _correctionHistoryService.AddCorrection(
        userId,
        "Supplier",
        supplier.Id,
        oldValue,
        newValue,
        request.Reason);

    supplier.Name = newName;
    supplier.Phone = newPhone;

    // Save the supplier and its correction history together.
    await _context.SaveChangesAsync();
    await transaction.CommitAsync();

    return new SupplierResponseDto
    {
        Id = supplier.Id,
        Name = supplier.Name,
        Phone = supplier.Phone
    };
}

}

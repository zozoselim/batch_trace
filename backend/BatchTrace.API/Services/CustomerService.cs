
using Microsoft.EntityFrameworkCore;
using BatchTrace.API.Data;
using BatchTrace.API.Models;
using BatchTrace.API.DTOs;
using System.Text.Json;

namespace BatchTrace.API.Services;

// Manages customer records used in shipment operations.
public class CustomerService
{
    private readonly BatchTraceDbContext _context;
private readonly CorrectionHistoryService _correctionHistoryService;

public CustomerService(
    BatchTraceDbContext context,
    CorrectionHistoryService correctionHistoryService)
{
    _context = context;
    _correctionHistoryService = correctionHistoryService;
}

    // Returns all registered customers.
    public async Task<List<CustomerResponseDto>> GetAllAsync()
    {
        return await _context.Customers
            .Select(c => new CustomerResponseDto
            {
                Id = c.Id,
                Name = c.Name,
                Phone = c.Phone,
                Address = c.Address
            })
            .ToListAsync();
    }

    // Creates a new customer record.
    public async Task<CustomerResponseDto> CreateAsync(
        CustomerRequestDto request)
    {
        // Remove unnecessary spaces before storing customer information.
        var customer = new Customer
        {
            Name = request.Name.Trim(),
            Phone = request.Phone.Trim(),
            Address = request.Address.Trim()
        };

        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();

        return new CustomerResponseDto
        {
            Id = customer.Id,
            Name = customer.Name,
            Phone = customer.Phone,
            Address = customer.Address
        };
    }


// Updates customer information and records the correction history.
public async Task<CustomerResponseDto?> UpdateAsync(
    int id, UpdateCustomerRequestDto request, int userId)
{
    // Read the old values inside the transaction that saves the correction.
    await using var transaction = await _context.Database.BeginTransactionAsync();
    var customer = await _context.Customers.FindAsync(id);

    if (customer == null)
    {
        return null;
    }

    // A correction must include a valid reason.
    if (string.IsNullOrWhiteSpace(request.Reason))
    {
        throw new ArgumentException(
            "Correction reason is required.");
    }

    string newName = request.Name.Trim();
    string newPhone = request.Phone.Trim();
    string newAddress = request.Address.Trim();

    // Prevent unnecessary history records when no values have changed.
    if (customer.Name == newName &&
        customer.Phone == newPhone &&
        customer.Address == newAddress)
    {
        throw new InvalidOperationException(
            "No changes were made.");
    }

    // Store customer information before the correction.
    string oldValue = JsonSerializer.Serialize(new
    {
        customer.Name,
        customer.Phone,
        customer.Address
    });

    string newValue = JsonSerializer.Serialize(new
    {
        Name = newName,
        Phone = newPhone,
        Address = newAddress
    });

    // Prepare the correction history before updating the customer.
    _correctionHistoryService.AddCorrection(
        userId,
        "Customer",
        customer.Id,
        oldValue,
        newValue,
        request.Reason);

    customer.Name = newName;
    customer.Phone = newPhone;
    customer.Address = newAddress;

    // Save both changes together to maintain data integrity.
    await _context.SaveChangesAsync();
    await transaction.CommitAsync();

    return new CustomerResponseDto
    {
        Id = customer.Id,
        Name = customer.Name,
        Phone = customer.Phone,
        Address = customer.Address
    };
}

}


using Microsoft.EntityFrameworkCore;
using BatchTrace.API.Data;
using BatchTrace.API.Models;
using BatchTrace.API.DTOs;
using BatchTrace.API.Constants;

namespace BatchTrace.API.Services;

// Handles customer complaints and their status updates.
public class ComplaintService
{
    private readonly BatchTraceDbContext _context;

    public ComplaintService(BatchTraceDbContext context)
    {
        _context = context;
    }

    // Returns complaints with their customer and product details.
    public async Task<List<ComplaintResponseDto>> GetAllAsync()
    {
        return await _context.Complaints
            .AsNoTracking()
            .OrderByDescending(c => c.ComplaintDate)
            .Select(c => new ComplaintResponseDto
            {
                Id = c.Id,
                CustomerId = c.CustomerId,
                CustomerName = c.Customer.Name,
                FinishedProductBatchId = c.FinishedProductBatchId,
                BatchNumber = c.FinishedProductBatch.BatchNumber,
                Description = c.Description,
                ComplaintDate = c.ComplaintDate,
                Status = c.Status
            })
            .ToListAsync();
    }

// Creates a complaint after validating the related records.
public async Task<ComplaintResponseDto> CreateAsync(
    ComplaintRequestDto request)
{
    // Reject empty complaint descriptions.
    if (string.IsNullOrWhiteSpace(request.Description))
    {
        throw new ArgumentException(
            "Complaint description is required.");
    }

    // Prevent missing or future complaint dates.
    if (request.ComplaintDate == default ||
        request.ComplaintDate.Date > DateTime.Today)
    {
        throw new ArgumentException("Invalid complaint date.");
    }

    // Check whether the customer exists.
    var customer = await _context.Customers
        .FindAsync(request.CustomerId);

    if (customer == null)
    {
        throw new ArgumentException("Customer not found.");
    }

    // Check whether the finished product exists.
    var finishedProduct = await _context.FinishedProductBatches
        .FindAsync(request.FinishedProductBatchId);

    if (finishedProduct == null)
    {
        throw new ArgumentException(
            "Finished product batch not found.");
    }

    // Check whether the customer received the selected batch.
    bool validShipment = await _context.Shipments.AnyAsync(s =>
        s.CustomerId == request.CustomerId &&
        s.FinishedProductBatchId == request.FinishedProductBatchId &&
        s.ShipmentDate.Date <= request.ComplaintDate.Date);

    if (!validShipment)
    {
        throw new ArgumentException(
            "No matching shipment exists on or before the complaint date.");
    }

// Create a new complaint with the default Open status.
var complaint = new Complaint
{
    CustomerId = request.CustomerId,
    FinishedProductBatchId = request.FinishedProductBatchId,
    Description = request.Description.Trim(),
    ComplaintDate = request.ComplaintDate,
    Status = ComplaintStatuses.Open
};

// Save the complaint to the database.
_context.Complaints.Add(complaint);
await _context.SaveChangesAsync();

// Return the saved complaint with related customer and batch details.
return new ComplaintResponseDto
{
    Id = complaint.Id,
    CustomerId = complaint.CustomerId,
    CustomerName = customer.Name,
    FinishedProductBatchId = complaint.FinishedProductBatchId,
    BatchNumber = finishedProduct.BatchNumber,
    Description = complaint.Description,
    ComplaintDate = complaint.ComplaintDate,
    Status = complaint.Status
};


}

// Updates the status of an existing complaint.
public async Task<bool> UpdateStatusAsync(
    int id, UpdateComplaintStatusDto request)
{
    // Check whether the requested status is valid.
    if (!ComplaintStatuses.IsValid(request.Status))
    {
        throw new ArgumentException("Invalid complaint status.");
    }

    // Serialize the status check and save so only one request can resolve an open complaint.
    await using var transaction = await _context.Database.BeginTransactionAsync();
    var complaint = await _context.Complaints.FindAsync(id);

    if (complaint == null)
    {
        return false;
    }

    // Only allow the transition from Open to Resolved.
    if (complaint.Status != ComplaintStatuses.Open ||
        request.Status != ComplaintStatuses.Resolved)
    {
        throw new InvalidOperationException(
            "Only open complaints can be marked as resolved.");
    }

    // Update the complaint without changing related product records.
    complaint.Status = ComplaintStatuses.Resolved;

    await _context.SaveChangesAsync();
    await transaction.CommitAsync();

    return true;
}


}

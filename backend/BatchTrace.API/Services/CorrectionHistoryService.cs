
using Microsoft.EntityFrameworkCore;
using BatchTrace.API.Data;
using BatchTrace.API.Models;
using BatchTrace.API.DTOs;

namespace BatchTrace.API.Services;

// Manages the history of corrections made to existing records.
public class CorrectionHistoryService
{
    private readonly BatchTraceDbContext _context;

    public CorrectionHistoryService(BatchTraceDbContext context)
    {
        _context = context;
    }

    // Returns correction records with the responsible user's name.
    public async Task<List<CorrectionHistoryResponseDto>> GetAllAsync()
    {
        return await _context.CorrectionHistory
            .AsNoTracking()
            .OrderByDescending(c => c.CorrectionDate)
            .Select(c => new CorrectionHistoryResponseDto
            {
                Id = c.Id,
                UserId = c.UserId,
                UserName = c.User.Name,
                RecordType = c.RecordType,
                RecordId = c.RecordId,
                OldValue = c.OldValue,
                NewValue = c.NewValue,
                Reason = c.Reason,
                CorrectionDate = c.CorrectionDate
            })
            .ToListAsync();
    }

    // Prepares a history record for an actual data correction.
    public void AddCorrection(
        int userId,
        string recordType,
        int recordId,
        string oldValue,
        string newValue,
        string reason)
    {
        // Every correction must have a reason.
        if (string.IsNullOrWhiteSpace(reason))
        {
            throw new ArgumentException(
                "Correction reason is required.");
        }

        var correction = new CorrectionHistory
        {
            UserId = userId,
            RecordType = recordType,
            RecordId = recordId,
            OldValue = oldValue,
            NewValue = newValue,
            Reason = reason.Trim(),
            CorrectionDate = DateTime.UtcNow
        };

        // The history and corrected record will be saved together.
        _context.CorrectionHistory.Add(correction);
    }
}

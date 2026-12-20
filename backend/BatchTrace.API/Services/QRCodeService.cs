
using Microsoft.EntityFrameworkCore;
using BatchTrace.API.Data;
using QRCoder;

namespace BatchTrace.API.Services;

// Generates QR codes for existing finished product batches.
public class QRCodeService
{
    private readonly BatchTraceDbContext _context;

    public QRCodeService(BatchTraceDbContext context)
    {
        _context = context;
    }

    public async Task<byte[]?> GenerateAsync(string batchNumber)
    {
        // Normalize the batch number before searching.
        batchNumber = batchNumber.Trim().ToUpperInvariant();

        // Check whether the finished product exists.
        bool exists = await _context.FinishedProductBatches
            .AnyAsync(f => f.BatchNumber == batchNumber);

        if (!exists)
        {
            return null;
        }

        // Generate a QR code containing only the batch number.
        using var generator = new QRCodeGenerator();

        using var qrData = generator.CreateQrCode(
            batchNumber, QRCodeGenerator.ECCLevel.M);

        // Convert the QR code into a PNG image.
        using var qrCode = new PngByteQRCode(qrData);

        return qrCode.GetGraphic(10);
    }
}


using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using BatchTrace.API.Services;

namespace BatchTrace.API.Controllers;

// Handles QR code generation requests.
[ApiController]
[Route("api/qr-code")]
[Authorize]
public class QRCodeController : ControllerBase
{
    private readonly QRCodeService _qrCodeService;

    public QRCodeController(QRCodeService qrCodeService)
    {
        _qrCodeService = qrCodeService;
    }

    [HttpGet]
    public async Task<IActionResult> Generate(
        [FromQuery] string batchNumber)
    {
        // Reject empty batch numbers.
        if (string.IsNullOrWhiteSpace(batchNumber))
        {
            return BadRequest(new
            {
                message = "Batch number is required."
            });
        }

        var qrCode = await _qrCodeService.GenerateAsync(batchNumber);

        // Return 404 if the finished product does not exist.
        if (qrCode == null)
        {
            return NotFound(new
            {
                message = "Finished product batch not found."
            });
        }

        // Return the generated QR code as a downloadable PNG file.
        return File(qrCode, "image/png", "qr-code.png");
    }
}

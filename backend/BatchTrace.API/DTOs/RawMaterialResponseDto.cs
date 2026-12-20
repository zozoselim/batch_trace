
namespace BatchTrace.API.DTOs;

// Contains the raw material information returned by the API.
public class RawMaterialResponseDto
{
    public int Id { get; set; }

    public string BatchNumber { get; set; } = string.Empty;

    public string MaterialName { get; set; } = string.Empty;

    public decimal Quantity { get; set; }

    public DateTime ReceivedDate { get; set; }

    public int SupplierId { get; set; }

    public string SupplierName { get; set; } = string.Empty;
}

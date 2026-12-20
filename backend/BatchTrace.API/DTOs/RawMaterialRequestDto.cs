
using System.ComponentModel.DataAnnotations;

namespace BatchTrace.API.DTOs;

// Contains the information needed to register a raw material batch.
public class RawMaterialRequestDto
{
    [Required]
    public string BatchNumber { get; set; } = string.Empty;

    [Required]
    public string MaterialName { get; set; } = string.Empty;

    public decimal Quantity { get; set; }

    public DateTime ReceivedDate { get; set; }

    [Range(1, int.MaxValue)]
    public int SupplierId { get; set; }
}

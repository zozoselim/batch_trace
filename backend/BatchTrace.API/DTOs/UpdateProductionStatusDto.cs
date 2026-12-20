
using System.ComponentModel.DataAnnotations;

namespace BatchTrace.API.DTOs;

// Contains the requested new status of a production order.
public class UpdateProductionStatusDto
{
    [Required]
    public string Status { get; set; } = string.Empty;
}

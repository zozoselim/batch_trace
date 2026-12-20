
using System.ComponentModel.DataAnnotations;

namespace BatchTrace.API.DTOs;

// Extends supplier information with a required correction reason.
public class UpdateSupplierRequestDto : SupplierRequestDto
{
    [Required]
    public string Reason { get; set; } = string.Empty;
}

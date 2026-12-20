
using System.ComponentModel.DataAnnotations;

namespace BatchTrace.API.DTOs;

// Requires a reason when existing customer information is corrected.
public class UpdateCustomerRequestDto : CustomerRequestDto
{
    [Required]
    public string Reason { get; set; } = string.Empty;
}

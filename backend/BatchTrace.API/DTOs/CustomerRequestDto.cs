
using System.ComponentModel.DataAnnotations;

namespace BatchTrace.API.DTOs;

// Contains the information required to create or update a customer.
public class CustomerRequestDto
{
    [Required]
    public string Name { get; set; } = string.Empty;

    // Validates the customer's contact number.
    [Required]
    [Phone]
    public string Phone { get; set; } = string.Empty;

    // Stores the delivery address of the customer.
    [Required]
    public string Address { get; set; } = string.Empty;
}


using System.ComponentModel.DataAnnotations;

namespace BatchTrace.API.DTOs;

// Contains the requested status of an existing complaint.
public class UpdateComplaintStatusDto
{
    [Required]
    public string Status { get; set; } = string.Empty;
}

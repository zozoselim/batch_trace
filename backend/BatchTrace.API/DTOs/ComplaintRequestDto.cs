
using System.ComponentModel.DataAnnotations;

namespace BatchTrace.API.DTOs;

// Contains the information required to create a complaint.
public class ComplaintRequestDto
{
    [Range(1, int.MaxValue)]
    public int CustomerId { get; set; }

    [Range(1, int.MaxValue)]
    public int FinishedProductBatchId { get; set; }

    [Required]
    public string Description { get; set; } = string.Empty;

    public DateTime ComplaintDate { get; set; }
}

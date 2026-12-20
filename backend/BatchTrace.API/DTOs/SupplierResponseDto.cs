
namespace BatchTrace.API.DTOs;

// Contains the supplier information returned by the API.
public class SupplierResponseDto
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Phone { get; set; } = string.Empty;
}

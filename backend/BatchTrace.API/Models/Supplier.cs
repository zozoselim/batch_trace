
namespace BatchTrace.API.Models;

// Represents a supplier that provides raw materials.
public class Supplier
{
    // Unique ID of the supplier.
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    // Contact number of the supplier.
    public string Phone { get; set; } = string.Empty;
}

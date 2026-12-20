
namespace BatchTrace.API.Models;

// Represents a customer who receives finished products.
public class Customer
{
    public int Id { get; set; }

    // Name of the customer.
    public string Name { get; set; } = string.Empty;

    // Contact number of the customer.
    public string Phone { get; set; } = string.Empty;

    // Address where the products will be delivered.
    public string Address { get; set; } = string.Empty;
}

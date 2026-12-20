
namespace BatchTrace.API.Models;

// Represents a user account in the system.
public class User
{
    // Unique ID of the user.
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    // Email used to log in to the system.
    public string Email { get; set; } = string.Empty;

    // Stores the hashed password instead of the plain password.
    public string PasswordHash { get; set; } = string.Empty;

    // Determines what the user can do in the system.
    public string Role { get; set; } = string.Empty;
}

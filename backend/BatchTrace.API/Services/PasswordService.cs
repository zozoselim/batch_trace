
using Microsoft.AspNetCore.Identity;
using BatchTrace.API.Models;

namespace BatchTrace.API.Services;

// Handles password hashing and verification.
public class PasswordService
{
    private readonly PasswordHasher<User> _passwordHasher = new();

    // Converts a password into a secure hash.
    public string HashPassword(User user, string password)
    {
        return _passwordHasher.HashPassword(user, password);
    }

    // Checks if the entered password is correct.
    public bool VerifyPassword(User user, string password)
    {
        var result = _passwordHasher.VerifyHashedPassword(
            user, user.PasswordHash, password);

        return result != PasswordVerificationResult.Failed;
    }
}

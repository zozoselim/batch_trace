
using Microsoft.EntityFrameworkCore;
using BatchTrace.API.Models;
using BatchTrace.API.Constants;
using BatchTrace.API.Services;

namespace BatchTrace.API.Data;

public static class DatabaseSeeder
{
    public static async Task SeedAdminAsync(
        BatchTraceDbContext context,
        PasswordService passwordService,
        IConfiguration configuration)
    {
        const string email = "admin@batchtrace.com";

        // Check if the admin already exists.
        if (await context.Users.AnyAsync(u => u.Email == email))
        {
            return;
        }

        var password = configuration["Admin:Password"];

        if (string.IsNullOrWhiteSpace(password) || password.Length < 12)
        {
            throw new InvalidOperationException(
                "Admin password must contain at least 12 characters.");
        }

        var admin = new User
        {
            Name = "System Administrator",
            Email = email,
            Role = UserRoles.Administrator
        };

        // Hash the password before saving.
        admin.PasswordHash = passwordService.HashPassword(admin, password);

        context.Users.Add(admin);
        await context.SaveChangesAsync();
    }
}

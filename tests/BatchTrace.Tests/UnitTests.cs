using Xunit;
using BatchTrace.API.Models;
using BatchTrace.API.Services;
using BatchTrace.API.Constants;

namespace BatchTrace.Tests;

public class UnitTests
{
    // UT-01: Verifies that a correct password is accepted.
    [Fact]
    public void VerifyPassword_CorrectPassword_ReturnsTrue()
    {
        // Arrange
        var passwordService = new PasswordService();
        var user = new User();
        string password = "TestPassword2026!";

        user.PasswordHash = passwordService.HashPassword(user, password);

        // Act
        bool result = passwordService.VerifyPassword(user, password);

        // Assert
        Assert.True(result);
    }

    // UT-02: Verifies that an incorrect password is rejected.
    [Fact]
    public void VerifyPassword_WrongPassword_ReturnsFalse()
    {
        // Arrange
        var passwordService = new PasswordService();
        var user = new User();

        user.PasswordHash = passwordService.HashPassword(
            user, "TestPassword2026!");

        // Act
        bool result = passwordService.VerifyPassword(
            user, "WrongPassword2026!");

        // Assert
        Assert.False(result);
    }

    // UT-03: Checks that a supported user role is accepted.
    [Fact]
    public void IsValid_ValidRole_ReturnsTrue()
    {
        // Arrange
        string role = UserRoles.ProductionStaff;

        // Act
        bool result = UserRoles.IsValid(role);

        // Assert
        Assert.True(result);
    }

    // UT-04: Checks that an unsupported user role is rejected.
    [Fact]
    public void IsValid_InvalidRole_ReturnsFalse()
    {
        // Arrange
        string role = "Manager";

        // Act
        bool result = UserRoles.IsValid(role);

        // Assert
        Assert.False(result);
    }
}
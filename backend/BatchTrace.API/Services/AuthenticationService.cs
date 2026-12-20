
using Microsoft.EntityFrameworkCore;
using BatchTrace.API.Data;
using BatchTrace.API.DTOs;

namespace BatchTrace.API.Services;

// Handles user login.
public class AuthenticationService
{
    private readonly BatchTraceDbContext _context;
    private readonly PasswordService _passwordService;
    private readonly TokenService _tokenService;

    public AuthenticationService(
        BatchTraceDbContext context,
        PasswordService passwordService,
        TokenService tokenService)
    {
        _context = context;
        _passwordService = passwordService;
        _tokenService = tokenService;
    }

    public async Task<LoginResponseDto?> LoginAsync(
        LoginRequestDto request)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Email == email);

        // Check the user and password.
        if (user == null ||
            !_passwordService.VerifyPassword(user, request.Password))
        {
            return null;
        }

        return new LoginResponseDto
        {
            Token = _tokenService.GenerateToken(user),
            UserId = user.Id,
            Name = user.Name,
            Email = user.Email,
            Role = user.Role
        };
    }
}

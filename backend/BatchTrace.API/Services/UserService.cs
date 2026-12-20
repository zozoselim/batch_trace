
using Microsoft.EntityFrameworkCore;
using BatchTrace.API.Data;
using BatchTrace.API.Models;
using BatchTrace.API.DTOs;
using BatchTrace.API.Constants;

namespace BatchTrace.API.Services;

public class UserService
{
    private readonly BatchTraceDbContext _context;
    private readonly PasswordService _passwordService;
    private readonly TokenService _tokenService;

    public UserService(
        BatchTraceDbContext context,
        PasswordService passwordService,
        TokenService tokenService)
    {
        _context = context;
        _passwordService = passwordService;
        _tokenService = tokenService;
    }

    // Returns all users without passwords.
    public async Task<List<UserResponseDto>> GetAllAsync()
    {
        return await _context.Users
            .Select(u => new UserResponseDto
            {
                Id = u.Id,
                Name = u.Name,
                Email = u.Email,
                Role = u.Role
            })
            .ToListAsync();
    }

    // Creates a new user.
    public async Task<UserResponseDto> CreateAsync(
        CreateUserRequestDto request)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        if (!UserRoles.IsValid(request.Role))
        {
            throw new ArgumentException("Invalid user role.");
        }

        // Serialize the uniqueness check with the insert.
        await using var transaction = await _context.Database.BeginTransactionAsync();
        if (await _context.Users.AnyAsync(u => u.Email == email))
        {
            throw new InvalidOperationException("Email already exists.");
        }

        var user = new User
        {
            Name = request.Name.Trim(),
            Email = email,
            Role = request.Role
        };

        user.PasswordHash = _passwordService.HashPassword(
            user, request.Password);

        _context.Users.Add(user);
        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return new UserResponseDto
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email,
            Role = user.Role
        };
    }

    // Updates the role of an existing user.
    public async Task<UserResponseDto?> UpdateRoleAsync(
        int id, UpdateUserRoleDto request)
    {
        if (!UserRoles.IsValid(request.Role))
        {
            throw new ArgumentException("Invalid user role.");
        }

        var user = await _context.Users.FindAsync(id);

        if (user == null)
        {
            return null;
        }

        // Protects the initial administrator account.
        if (user.Email == "admin@batchtrace.com")
        {
            throw new InvalidOperationException(
                "The main administrator role cannot be changed.");
        }

        if (user.Role != request.Role)
        {
            user.Role = request.Role;
            await _context.SaveChangesAsync();
            _tokenService.InvalidateRoleTokens(user.Id);
        }

        return new UserResponseDto
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email,
            Role = user.Role
        };
    }

}

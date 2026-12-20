
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Extensions.Caching.Memory;
using BatchTrace.API.Models;

namespace BatchTrace.API.Services;

// Generates JWT tokens for users.
public class TokenService
{
    public const string RoleVersionClaim = "role_version";
    private readonly IConfiguration _configuration;
    private readonly IMemoryCache _cache;

    public TokenService(IConfiguration configuration, IMemoryCache cache)
    {
        _configuration = configuration;
        _cache = cache;
    }

    public string? GetRoleVersion(int userId) => _cache.Get<string>($"role_version_{userId}");

    public void InvalidateRoleTokens(int userId)
    {
        // Retain the version until all tokens issued before the role change have expired.
        var lifetime = TimeSpan.FromMinutes(_configuration.GetValue<int>("Jwt:ExpirationMinutes"));
        _cache.Set($"role_version_{userId}", Guid.NewGuid().ToString(),
            lifetime + TokenValidationParameters.DefaultClockSkew);
    }

    public string GenerateToken(User user)
    {
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Name),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role),
            new Claim(RoleVersionClaim, GetRoleVersion(user.Id) ?? string.Empty)
        };

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));

        var credentials = new SigningCredentials(
            key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(
                _configuration.GetValue<int>("Jwt:ExpirationMinutes")),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}

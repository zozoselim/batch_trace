using Microsoft.Extensions.Caching.Memory;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using BatchTrace.API.DTOs;
using BatchTrace.API.Services;
using System.Security.Claims;
using BatchTrace.API.Constants;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;

namespace BatchTrace.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthenticationController : ControllerBase
{
    private readonly AuthenticationService _authenticationService;

    public AuthenticationController(
        AuthenticationService authenticationService)
    {
        _authenticationService = authenticationService;
    }

    // Handles login requests.
    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequestDto request)
    {
        var response = await _authenticationService.LoginAsync(request);

        if (response == null)
        {
            return Unauthorized(new
            {
                message = "Invalid email or password."
            });
        }

        return Ok(response);
    }
    // Returns the information of the logged-in user.
[Authorize]
[HttpGet("me")]
public IActionResult GetCurrentUser()
{
    return Ok(new
    {
        userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value,
        name = User.FindFirst(ClaimTypes.Name)?.Value,
        email = User.FindFirst(ClaimTypes.Email)?.Value,
        role = User.FindFirst(ClaimTypes.Role)?.Value
    });
}
// Allows only administrators to access this endpoint.
[Authorize(Roles = UserRoles.Administrator)]
[HttpGet("admin-check")]
public IActionResult AdminCheck()
{
    return Ok(new
    {
        message = "Administrator access granted."
    });
}

// Revokes the current token.
[Authorize]
[HttpPost("logout")]
public IActionResult Logout([FromServices] IMemoryCache cache,
    [FromServices] IOptionsMonitor<JwtBearerOptions> bearerOptions)
{
    var tokenId = User.FindFirst(JwtRegisteredClaimNames.Jti)?.Value;
    var expiration = User.FindFirst(JwtRegisteredClaimNames.Exp)?.Value;

    if (string.IsNullOrEmpty(tokenId) || !long.TryParse(expiration, out var expiresAt))
    {
        return BadRequest(new { message = "Invalid token." });
    }

    // Keep the token revoked for its entire validation window, including clock skew.
    var clockSkew = bearerOptions.Get(JwtBearerDefaults.AuthenticationScheme)
        .TokenValidationParameters.ClockSkew;
    var revokedUntil = DateTimeOffset.FromUnixTimeSeconds(expiresAt).Add(clockSkew);
    if (revokedUntil > DateTimeOffset.UtcNow)
    {
        cache.Set("revoked_" + tokenId, true, revokedUntil);
    }

    return Ok(new
    {
        message = "Logged out successfully."
    });
}

}

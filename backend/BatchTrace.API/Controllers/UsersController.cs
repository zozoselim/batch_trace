
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using BatchTrace.API.Constants;
using BatchTrace.API.DTOs;
using BatchTrace.API.Services;

namespace BatchTrace.API.Controllers;

[ApiController]
[Route("api/users")]
[Authorize(Roles = UserRoles.Administrator)]
public class UsersController : ControllerBase
{
    private readonly UserService _userService;

    public UsersController(UserService userService)
    {
        _userService = userService;
    }

    // Returns all users.
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var users = await _userService.GetAllAsync();

        return Ok(users);
    }

    // Creates a new user.
    [HttpPost]
    public async Task<IActionResult> Create(
        CreateUserRequestDto request)
    {
        try
        {
            var user = await _userService.CreateAsync(request);

            return StatusCode(201, user);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    // Updates a user's role.
    [HttpPut("{id}/role")]
    public async Task<IActionResult> UpdateRole(
        int id, UpdateUserRoleDto request)
    {
        try
        {
            var user = await _userService.UpdateRoleAsync(id, request);

            if (user == null)
            {
                return NotFound(new { message = "User not found." });
            }

            return Ok(user);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

}

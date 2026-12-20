
using System.ComponentModel.DataAnnotations;

namespace BatchTrace.API.DTOs;

// Contains the new role of a user.
public class UpdateUserRoleDto
{
    [Required]
    public string Role { get; set; } = string.Empty;
}

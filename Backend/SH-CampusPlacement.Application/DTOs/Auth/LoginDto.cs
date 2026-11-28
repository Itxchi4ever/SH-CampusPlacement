using System.ComponentModel.DataAnnotations;

namespace SH_CampusPlacement.Application.DTOs.Auth;

public class LoginDto
{
    [Required]
    [EmailAddress]
    [StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Password { get; set; } = string.Empty;
}
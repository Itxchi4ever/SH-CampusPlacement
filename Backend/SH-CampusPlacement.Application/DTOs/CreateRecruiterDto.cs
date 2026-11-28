using System.ComponentModel.DataAnnotations;

namespace SH_CampusPlacement.Application.DTOs;

public class CreateRecruiterDto
{
    [Required]
    [StringLength(100)]
    public string ContactPerson { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string CompanyName { get; set; } = string.Empty;

    [Required]
    [Phone]
    public string PhoneNumber { get; set; } = string.Empty;

    [Url]
    public string Website { get; set; } = string.Empty;
}
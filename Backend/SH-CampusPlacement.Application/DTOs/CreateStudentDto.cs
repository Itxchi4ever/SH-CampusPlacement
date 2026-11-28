using System.ComponentModel.DataAnnotations;

namespace SH_CampusPlacement.Application.DTOs;

public class CreateStudentDto
{
    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    public string UID { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Department { get; set; } = string.Empty;

    [Range(0, 10)]
    public decimal CGPA { get; set; }

    [Range(2020, 2100)]
    public int GraduationYear { get; set; }

    [Required]
    [Phone]
    public string PhoneNumber { get; set; } = string.Empty;
}
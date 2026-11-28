using System.ComponentModel.DataAnnotations;

namespace SH_CampusPlacement.Application.DTOs;

public class CreateJobDto
{
    [Required]
    [StringLength(150)]
    public string JobTitle { get; set; } = string.Empty;

    [Required]
    public string Description { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Location { get; set; } = string.Empty;

    [Range(0, 100000000)]
    public decimal Salary { get; set; }

    [Required]
    public string EligibilityCriteria { get; set; } = string.Empty;

    [Required]
    public int RecruiterId { get; set; }

    [Required]
    public DateTime Deadline { get; set; }
}
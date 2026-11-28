using System.ComponentModel.DataAnnotations;

namespace SH_CampusPlacement.Application.DTOs;

public class UpdateJobDto
{
    [Required]
    [StringLength(150)]
    public string JobTitle { get; set; } = string.Empty;

    [Required]
    [StringLength(5000)]
    public string Description { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Location { get; set; } = string.Empty;

    [Range(0, 100000000)]
    public decimal Salary { get; set; }

    [Required]
    [StringLength(2000)]
    public string EligibilityCriteria { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int RecruiterId { get; set; }

    [Required]
    [Range(typeof(DateTime), "2020-01-01", "2100-12-31")]
    public DateTime Deadline { get; set; }
}
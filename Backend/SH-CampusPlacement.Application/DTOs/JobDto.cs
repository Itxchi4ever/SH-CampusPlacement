namespace SH_CampusPlacement.Application.DTOs;

public class JobDto
{
    public int JobId { get; set; }
    public string JobTitle { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public decimal Salary { get; set; }
    public string EligibilityCriteria { get; set; } = string.Empty;
    public int RecruiterId { get; set; }
    public string CompanyName { get; set; } = string.Empty;
    public DateTime Deadline { get; set; }
}
using System.Collections.Generic;

namespace SH_CampusPlacement.Domain.Entities;

public class Job
{
    public int JobId { get; set; }
    public string JobTitle { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    
    public decimal Salary { get; set; }
    public string EligibilityCriteria { get; set; } = string.Empty;
    public int RecruiterId { get; set; }
    public DateTime Deadline { get; set; }
    public Recruiter Recruiter { get; set; } = null!;
    public List<Application> Applications { get; set; } = new();
}

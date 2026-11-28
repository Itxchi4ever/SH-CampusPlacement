using System.Collections.Generic;
namespace SH_CampusPlacement.Domain.Entities;

public class Recruiter
{
    public int RecruiterId { get; set; }
    public string ContactPerson { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string CompanyName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Website { get; set; } = string.Empty;
    public List<Job> Jobs { get; set; } = new();
    public string? IdentityUserId { get; set; }

}
using SH_CampusPlacement.Domain.Enums;

namespace SH_CampusPlacement.Application.DTOs;

public class ApplicationDto
{
    public int ApplicationId { get; set; }

    public int StudentId { get; set; }
    public string StudentName { get; set; } = string.Empty;

    public int JobId { get; set; }
    public string JobTitle { get; set; } = string.Empty;
    public string CompanyName { get; set; } = string.Empty;

    public DateTime AppliedAt { get; set; }

    public ApplicationStatus Status { get; set; }
}
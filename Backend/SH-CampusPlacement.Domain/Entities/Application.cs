using System;
using SH_CampusPlacement.Domain.Enums;
namespace SH_CampusPlacement.Domain.Entities;


public class Application
{
    public int ApplicationId { get; set; }
    public int StudentId { get; set; }
    public int JobId { get; set; }
    public DateTime AppliedAt { get; set; }
    public ApplicationStatus Status { get; set; } = ApplicationStatus.Applied;
}


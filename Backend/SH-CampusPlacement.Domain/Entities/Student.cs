using System.Collections.Generic;

namespace SH_CampusPlacement.Domain.Entities;

public class Student
{
    public int StudentId { get; set; }

    public string Name { get; set; } = string.Empty;
    public string UID { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    
    public decimal CGPA { get; set; }
    public int GraduationYear { get; set; }

    public string PhoneNumber { get; set; } = string.Empty;
    public List<Application> Applications { get; set; } = new();
    public string? ResumePath { get; set; }
    public string? IdentityUserId { get; set; }
    
}
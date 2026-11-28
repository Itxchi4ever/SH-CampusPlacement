using Microsoft.AspNetCore.Identity;

namespace SH_CampusPlacement.Infrastructure.Identity;

public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;
}
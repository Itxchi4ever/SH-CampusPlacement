using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SH_CampusPlacement.Domain.Enums;
using SH_CampusPlacement.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;

namespace SH_CampusPlacement.Api.Controllers;


[Authorize(Roles = "PlacementOfficer")]
[ApiController]
[Route("api/[controller]")]
public class DashboardController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public DashboardController(ApplicationDbContext context)
    {
        _context = context;
    }

    // TOP 5 COMPANIES BY APPLICATIONS
    [HttpGet("top-companies")]
    public async Task<IActionResult> GetTopCompanies()
    {
        var result = await _context.Applications
            .GroupBy(a => a.Job.Recruiter.CompanyName)
            .Select(g => new
            {
                CompanyName = g.Key,
                TotalApplications = g.Count()
            })
            .OrderByDescending(x => x.TotalApplications)
            .Take(5)
            .ToListAsync();

        return Ok(result);
    }

    // OVERALL PLACEMENT STATISTICS
    [HttpGet("statistics")]
    public async Task<IActionResult> GetStatistics()
    {
        var totalApplications = await _context.Applications.CountAsync();

        var applied = await _context.Applications
            .CountAsync(a => a.Status == ApplicationStatus.Applied);

        var shortlisted = await _context.Applications
            .CountAsync(a => a.Status == ApplicationStatus.Shortlisted);

        var selected = await _context.Applications
            .CountAsync(a => a.Status == ApplicationStatus.Selected);

        var rejected = await _context.Applications
            .CountAsync(a => a.Status == ApplicationStatus.Rejected);

        return Ok(new
        {
            TotalApplications = totalApplications,
            Applied = applied,
            Shortlisted = shortlisted,
            Selected = selected,
            Rejected = rejected
        });
    }

    // DEPARTMENT-WISE APPLICATION STATISTICS
    [HttpGet("department-wise")]
    public async Task<IActionResult> GetDepartmentWiseApplications()
    {
        var result = await _context.Applications
            .GroupBy(a => a.Student.Department)
            .Select(g => new
            {
                Department = g.Key,
                TotalApplications = g.Count(),
                Selected = g.Count(a =>
                    a.Status == ApplicationStatus.Selected),
                Shortlisted = g.Count(a =>
                    a.Status == ApplicationStatus.Shortlisted)
            })
            .OrderByDescending(x => x.TotalApplications)
            .ToListAsync();

        return Ok(result);
    }
}
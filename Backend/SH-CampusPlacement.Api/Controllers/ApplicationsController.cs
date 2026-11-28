using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SH_CampusPlacement.Application.DTOs;
using SH_CampusPlacement.Domain.Entities;
using SH_CampusPlacement.Infrastructure.Data;

namespace SH_CampusPlacement.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ApplicationsController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public ApplicationsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: api/applications
    [HttpGet]
    public async Task<ActionResult<List<ApplicationDto>>> GetApplications()
    {
        var applications = await _context.Applications
            .Select(a => new ApplicationDto
            {
                ApplicationId = a.ApplicationId,
                StudentId = a.StudentId,
                StudentName = a.Student.Name,
                JobId = a.JobId,
                JobTitle = a.Job.JobTitle,
                CompanyName = a.Job.Recruiter.CompanyName,
                AppliedAt = a.AppliedAt,
                Status = a.Status
            })
            .ToListAsync();

        return Ok(applications);
    }

    // GET: api/applications/1
    [HttpGet("{id}")]
    public async Task<ActionResult<ApplicationDto>> GetApplication(int id)
    {
        var application = await _context.Applications
            .Where(a => a.ApplicationId == id)
            .Select(a => new ApplicationDto
            {
                ApplicationId = a.ApplicationId,
                StudentId = a.StudentId,
                StudentName = a.Student.Name,
                JobId = a.JobId,
                JobTitle = a.Job.JobTitle,
                CompanyName = a.Job.Recruiter.CompanyName,
                AppliedAt = a.AppliedAt,
                Status = a.Status
            })
            .FirstOrDefaultAsync();

        if (application == null)
        {
            return NotFound();
        }

        return Ok(application);
    }

    // GET: api/applications/student/1
    [HttpGet("student/{studentId}")]
    public async Task<ActionResult<List<ApplicationDto>>> GetStudentApplications(int studentId)
    {
        var applications = await _context.Applications
            .Where(a => a.StudentId == studentId)
            .Select(a => new ApplicationDto
            {
                ApplicationId = a.ApplicationId,
                StudentId = a.StudentId,
                StudentName = a.Student.Name,
                JobId = a.JobId,
                JobTitle = a.Job.JobTitle,
                CompanyName = a.Job.Recruiter.CompanyName,
                AppliedAt = a.AppliedAt,
                Status = a.Status
            })
            .ToListAsync();

        return Ok(applications);
    }

    // GET: api/applications/job/1
    [HttpGet("job/{jobId}")]
    public async Task<ActionResult<List<ApplicationDto>>> GetJobApplications(int jobId)
    {
        var applications = await _context.Applications
            .Where(a => a.JobId == jobId)
            .Select(a => new ApplicationDto
            {
                ApplicationId = a.ApplicationId,
                StudentId = a.StudentId,
                StudentName = a.Student.Name,
                JobId = a.JobId,
                JobTitle = a.Job.JobTitle,
                CompanyName = a.Job.Recruiter.CompanyName,
                AppliedAt = a.AppliedAt,
                Status = a.Status
            })
            .ToListAsync();

        return Ok(applications);
    }

    // POST: api/applications
    [HttpPost]
    public async Task<ActionResult<ApplicationDto>> CreateApplication(
        CreateApplicationDto applicationDto)
    {
        var studentExists = await _context.Students
            .AnyAsync(s => s.StudentId == applicationDto.StudentId);

        if (!studentExists)
        {
            return BadRequest("Student does not exist.");
        }

        var jobExists = await _context.Jobs
            .AnyAsync(j => j.JobId == applicationDto.JobId);

        if (!jobExists)
        {
            return BadRequest("Job does not exist.");
        }

        var alreadyApplied = await _context.Applications
            .AnyAsync(a =>
                a.StudentId == applicationDto.StudentId &&
                a.JobId == applicationDto.JobId);

        if (alreadyApplied)
        {
            return BadRequest("Student has already applied for this job.");
        }

        var application = new SH_CampusPlacement.Domain.Entities.Application
        {
            StudentId = applicationDto.StudentId,
            JobId = applicationDto.JobId,
            AppliedAt = DateTime.UtcNow
        };

        _context.Applications.Add(application);
        await _context.SaveChangesAsync();

        var createdApplication = await _context.Applications
            .Where(a => a.ApplicationId == application.ApplicationId)
            .Select(a => new ApplicationDto
            {
                ApplicationId = a.ApplicationId,
                StudentId = a.StudentId,
                StudentName = a.Student.Name,
                JobId = a.JobId,
                JobTitle = a.Job.JobTitle,
                CompanyName = a.Job.Recruiter.CompanyName,
                AppliedAt = a.AppliedAt,
                Status = a.Status
            })
            .FirstAsync();

        return CreatedAtAction(
            nameof(GetApplication),
            new { id = application.ApplicationId },
            createdApplication);
    }

    // PATCH: api/applications/1/status
    [HttpPatch("{id}/status")]
    public async Task<IActionResult> UpdateApplicationStatus(
        int id, UpdateApplicationStatusDto statusDto)
    {
        var application = await _context.Applications.FindAsync(id);

        if (application == null)
        {
            return NotFound();
        }

        application.Status = statusDto.Status;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/applications/1
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteApplication(int id)
    {
        var application = await _context.Applications.FindAsync(id);

        if (application == null)
        {
            return NotFound();
        }

        _context.Applications.Remove(application);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
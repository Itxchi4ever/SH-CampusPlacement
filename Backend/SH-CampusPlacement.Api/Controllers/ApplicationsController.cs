
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using SH_CampusPlacement.Application.DTOs;
using SH_CampusPlacement.Infrastructure.Data;
using SH_CampusPlacement.Domain.Enums;
using System.Security.Claims;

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
    [Authorize(Roles = "PlacementOfficer")]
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
    [Authorize(Roles = "Student,Recruiter,PlacementOfficer")]
    [HttpGet("{id}")]
    public async Task<ActionResult<ApplicationDto>> GetApplication(int id)
    {
        var application = await _context.Applications
            .FirstOrDefaultAsync(a => a.ApplicationId == id);

        if (application == null)
        {
            return NotFound();
        }

        // Student can only view their own application
        if (User.IsInRole("Student"))
        {
            var identityUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var student = await _context.Students
                .FirstOrDefaultAsync(s => s.IdentityUserId == identityUserId);

            if (student == null || application.StudentId != student.StudentId)
            {
                return Forbid();
            }
        }

        // Recruiter can only view applications for their own jobs
        if (User.IsInRole("Recruiter"))
        {
            var identityUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var recruiter = await _context.Recruiters
                .FirstOrDefaultAsync(r => r.IdentityUserId == identityUserId);

            if (recruiter == null ||
                application.Job.RecruiterId != recruiter.RecruiterId)
            {
                return Forbid();
            }
        }

        var applicationDto = await _context.Applications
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
            .FirstAsync();

        return Ok(applicationDto);
    }

    // GET: api/applications/student/1
    [Authorize(Roles = "Student,PlacementOfficer")]
    [HttpGet("student/{studentId}")]
    public async Task<ActionResult<List<ApplicationDto>>> GetStudentApplications(
        int studentId)
    {
        if (User.IsInRole("Student"))
        {
            var identityUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var student = await _context.Students
                .FirstOrDefaultAsync(s => s.IdentityUserId == identityUserId);

            if (student == null || student.StudentId != studentId)
            {
                return Forbid();
            }
        }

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
    [Authorize(Roles = "Recruiter,PlacementOfficer")]
    [HttpGet("job/{jobId}")]
    public async Task<ActionResult<List<ApplicationDto>>> GetJobApplications(
        int jobId)
    {
        if (User.IsInRole("Recruiter"))
        {
            var identityUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var recruiter = await _context.Recruiters
                .FirstOrDefaultAsync(r => r.IdentityUserId == identityUserId);

            if (recruiter == null)
            {
                return NotFound("Recruiter profile not found.");
            }

            var jobBelongsToRecruiter = await _context.Jobs
                .AnyAsync(j =>
                    j.JobId == jobId &&
                    j.RecruiterId == recruiter.RecruiterId);

            if (!jobBelongsToRecruiter)
            {
                return Forbid();
            }
        }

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
    [Authorize(Roles = "Student")]
    [HttpPost]
    public async Task<ActionResult<ApplicationDto>> CreateApplication(
        CreateApplicationDto applicationDto)
    {
        var identityUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        var student = await _context.Students
            .FirstOrDefaultAsync(s => s.IdentityUserId == identityUserId);

        if (student == null)
        {
            return NotFound("Student profile not found.");
        }

        var jobExists = await _context.Jobs
            .AnyAsync(j => j.JobId == applicationDto.JobId);

        if (!jobExists)
        {
            return BadRequest("Job does not exist.");
        }

        var alreadyApplied = await _context.Applications
            .AnyAsync(a =>
                a.StudentId == student.StudentId &&
                a.JobId == applicationDto.JobId);

        if (alreadyApplied)
        {
            return BadRequest("Student has already applied for this job.");
        }

        var application = new SH_CampusPlacement.Domain.Entities.Application
        {
            StudentId = student.StudentId,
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
    [Authorize(Roles = "Recruiter,PlacementOfficer")]
    [HttpPatch("{id}/status")]
    public async Task<IActionResult> UpdateStatus(
        int id,
        UpdateApplicationStatusDto dto)
    {
        var application = await _context.Applications
            .Include(a => a.Job)
            .FirstOrDefaultAsync(a => a.ApplicationId == id);

        if (application == null)
        {
            return NotFound("Application not found.");
        }

        // Recruiters can only update applications for their own jobs
        if (User.IsInRole("Recruiter"))
        {
            var identityUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var recruiter = await _context.Recruiters
                .FirstOrDefaultAsync(r => r.IdentityUserId == identityUserId);

            if (recruiter == null)
            {
                return NotFound("Recruiter profile not found.");
            }

            if (application.Job.RecruiterId != recruiter.RecruiterId)
            {
                return Forbid();
            }
        }

        // Validate status transitions
        if (application.Status == ApplicationStatus.Applied &&
            dto.Status != ApplicationStatus.Shortlisted &&
            dto.Status != ApplicationStatus.Rejected)
        {
            return BadRequest(
                "An Applied application can only be Shortlisted or Rejected.");
        }

        if (application.Status == ApplicationStatus.Shortlisted &&
            dto.Status != ApplicationStatus.Selected &&
            dto.Status != ApplicationStatus.Rejected)
        {
            return BadRequest(
                "A Shortlisted application can only be Selected or Rejected.");
        }

        if (application.Status != ApplicationStatus.Applied &&
            application.Status != ApplicationStatus.Shortlisted)
        {
            return BadRequest(
                "This application cannot be updated further.");
        }

        application.Status = dto.Status;

        await _context.SaveChangesAsync();

        return Ok(new
        {
            message = "Application status updated successfully.",
            applicationId = application.ApplicationId,
            status = application.Status
        });
    }

    // DELETE: api/applications/1
    [Authorize(Roles = "Student,PlacementOfficer")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteApplication(int id)
    {
        var application = await _context.Applications
            .FirstOrDefaultAsync(a => a.ApplicationId == id);

        if (application == null)
        {
            return NotFound();
        }

        // Students can only delete their own application
        if (User.IsInRole("Student"))
        {
            var identityUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var student = await _context.Students
                .FirstOrDefaultAsync(s => s.IdentityUserId == identityUserId);

            if (student == null || application.StudentId != student.StudentId)
            {
                return Forbid();
            }
        }

        _context.Applications.Remove(application);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}

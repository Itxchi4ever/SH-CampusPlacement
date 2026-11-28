
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using SH_CampusPlacement.Application.DTOs;
using SH_CampusPlacement.Domain.Entities;
using SH_CampusPlacement.Infrastructure.Data;
using System.Security.Claims;

namespace SH_CampusPlacement.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class JobsController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public JobsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: api/jobs
    [HttpGet]
    public async Task<ActionResult<List<JobDto>>> GetJobs()
    {
        var jobs = await _context.Jobs
            .Select(j => new JobDto
            {
                JobId = j.JobId,
                JobTitle = j.JobTitle,
                Description = j.Description,
                Location = j.Location,
                Salary = j.Salary,
                EligibilityCriteria = j.EligibilityCriteria,
                RecruiterId = j.RecruiterId,
                CompanyName = j.Recruiter.CompanyName,
                Deadline = j.Deadline
            })
            .ToListAsync();

        return Ok(jobs);
    }

    // GET: api/jobs/1
    [HttpGet("{id}")]
    public async Task<ActionResult<JobDto>> GetJob(int id)
    {
        var job = await _context.Jobs
            .Where(j => j.JobId == id)
            .Select(j => new JobDto
            {
                JobId = j.JobId,
                JobTitle = j.JobTitle,
                Description = j.Description,
                Location = j.Location,
                Salary = j.Salary,
                EligibilityCriteria = j.EligibilityCriteria,
                RecruiterId = j.RecruiterId,
                CompanyName = j.Recruiter.CompanyName,
                Deadline = j.Deadline
            })
            .FirstOrDefaultAsync();

        if (job == null)
        {
            return NotFound();
        }

        return Ok(job);
    }

    // POST: api/jobs
    [Authorize(Roles = "Recruiter,PlacementOfficer")]
    [HttpPost]
    public async Task<ActionResult<JobDto>> CreateJob(CreateJobDto jobDto)
    {
        int recruiterId;

        // Recruiters must use their own profile
        if (User.IsInRole("Recruiter"))
        {
            var identityUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var recruiter = await _context.Recruiters
                .FirstOrDefaultAsync(r => r.IdentityUserId == identityUserId);

            if (recruiter == null)
            {
                return NotFound("Recruiter profile not found.");
            }

            recruiterId = recruiter.RecruiterId;
        }
        else
        {
            // Placement Officer can select a recruiter
            recruiterId = jobDto.RecruiterId;

            var recruiterExists = await _context.Recruiters
                .AnyAsync(r => r.RecruiterId == recruiterId);

            if (!recruiterExists)
            {
                return BadRequest("Invalid RecruiterId. Recruiter does not exist.");
            }
        }

        var job = new Job
        {
            JobTitle = jobDto.JobTitle,
            Description = jobDto.Description,
            Location = jobDto.Location,
            Salary = jobDto.Salary,
            EligibilityCriteria = jobDto.EligibilityCriteria,
            RecruiterId = recruiterId,
            Deadline = jobDto.Deadline
        };

        _context.Jobs.Add(job);
        await _context.SaveChangesAsync();

        var createdJobDto = await _context.Jobs
            .Where(j => j.JobId == job.JobId)
            .Select(j => new JobDto
            {
                JobId = j.JobId,
                JobTitle = j.JobTitle,
                Description = j.Description,
                Location = j.Location,
                Salary = j.Salary,
                EligibilityCriteria = j.EligibilityCriteria,
                RecruiterId = j.RecruiterId,
                CompanyName = j.Recruiter.CompanyName,
                Deadline = j.Deadline
            })
            .FirstAsync();

        return CreatedAtAction(
            nameof(GetJob),
            new { id = job.JobId },
            createdJobDto);
    }

    // PUT: api/jobs/1
    [Authorize(Roles = "Recruiter,PlacementOfficer")]
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateJob(int id, UpdateJobDto jobDto)
    {
        var existingJob = await _context.Jobs.FindAsync(id);

        if (existingJob == null)
        {
            return NotFound();
        }

        // Recruiters can only update their own jobs
        if (User.IsInRole("Recruiter"))
        {
            var identityUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var recruiter = await _context.Recruiters
                .FirstOrDefaultAsync(r => r.IdentityUserId == identityUserId);

            if (recruiter == null)
            {
                return NotFound("Recruiter profile not found.");
            }

            if (existingJob.RecruiterId != recruiter.RecruiterId)
            {
                return Forbid();
            }
        }
        else
        {
            // Placement Officer can change the assigned recruiter
            var recruiterExists = await _context.Recruiters
                .AnyAsync(r => r.RecruiterId == jobDto.RecruiterId);

            if (!recruiterExists)
            {
                return BadRequest("Invalid RecruiterId. Recruiter does not exist.");
            }

            existingJob.RecruiterId = jobDto.RecruiterId;
        }

        existingJob.JobTitle = jobDto.JobTitle;
        existingJob.Description = jobDto.Description;
        existingJob.Location = jobDto.Location;
        existingJob.Salary = jobDto.Salary;
        existingJob.EligibilityCriteria = jobDto.EligibilityCriteria;
        existingJob.Deadline = jobDto.Deadline;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/jobs/1
    [Authorize(Roles = "Recruiter,PlacementOfficer")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteJob(int id)
    {
        var job = await _context.Jobs.FindAsync(id);

        if (job == null)
        {
            return NotFound();
        }

        // Recruiters can only delete their own jobs
        if (User.IsInRole("Recruiter"))
        {
            var identityUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var recruiter = await _context.Recruiters
                .FirstOrDefaultAsync(r => r.IdentityUserId == identityUserId);

            if (recruiter == null)
            {
                return NotFound("Recruiter profile not found.");
            }

            if (job.RecruiterId != recruiter.RecruiterId)
            {
                return Forbid();
            }
        }

        _context.Jobs.Remove(job);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}

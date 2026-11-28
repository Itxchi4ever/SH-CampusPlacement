using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SH_CampusPlacement.Application.DTOs;
using SH_CampusPlacement.Domain.Entities;
using SH_CampusPlacement.Infrastructure.Data;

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
    [HttpPost]
    public async Task<ActionResult<JobDto>> CreateJob(CreateJobDto jobDto)
    {
        var recruiterExists = await _context.Recruiters
            .AnyAsync(r => r.RecruiterId == jobDto.RecruiterId);

        if (!recruiterExists)
        {
            return BadRequest("Invalid RecruiterId. Recruiter does not exist.");
        }

        var job = new Job
        {
            JobTitle = jobDto.JobTitle,
            Description = jobDto.Description,
            Location = jobDto.Location,
            Salary = jobDto.Salary,
            EligibilityCriteria = jobDto.EligibilityCriteria,
            RecruiterId = jobDto.RecruiterId,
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
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateJob(int id, UpdateJobDto jobDto)
    {
        var existingJob = await _context.Jobs.FindAsync(id);

        if (existingJob == null)
        {
            return NotFound();
        }

        var recruiterExists = await _context.Recruiters
            .AnyAsync(r => r.RecruiterId == jobDto.RecruiterId);

        if (!recruiterExists)
        {
            return BadRequest("Invalid RecruiterId. Recruiter does not exist.");
        }

        existingJob.JobTitle = jobDto.JobTitle;
        existingJob.Description = jobDto.Description;
        existingJob.Location = jobDto.Location;
        existingJob.Salary = jobDto.Salary;
        existingJob.EligibilityCriteria = jobDto.EligibilityCriteria;
        existingJob.RecruiterId = jobDto.RecruiterId;
        existingJob.Deadline = jobDto.Deadline;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/jobs/1
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteJob(int id)
    {
        var job = await _context.Jobs.FindAsync(id);

        if (job == null)
        {
            return NotFound();
        }

        _context.Jobs.Remove(job);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
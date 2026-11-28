using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SH_CampusPlacement.Domain.Entities;
using SH_CampusPlacement.Application.DTOs;
using SH_CampusPlacement.Infrastructure.Data;

namespace SH_CampusPlacement.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class RecruitersController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public RecruitersController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: api/recruiters
    [HttpGet]
    public async Task<ActionResult<List<RecruiterDto>>> GetRecruiters()
    {
        var recruiters = await _context.Recruiters
            .Select(r => new RecruiterDto
            {
                RecruiterId = r.RecruiterId,
                ContactPerson = r.ContactPerson,
                Email = r.Email,
                CompanyName = r.CompanyName,
                PhoneNumber = r.PhoneNumber,
                Website = r.Website
            })
            .ToListAsync();

        return Ok(recruiters);
    }

    // GET: api/recruiters/1
    [HttpGet("{id}")]
    public async Task<ActionResult<RecruiterDto>> GetRecruiter(int id)
    {
        var recruiter = await _context.Recruiters.FindAsync(id);

        if (recruiter == null)
        {
            return NotFound();
        }

        var recruiterDto = new RecruiterDto
        {
            RecruiterId = recruiter.RecruiterId,
            ContactPerson = recruiter.ContactPerson,
            Email = recruiter.Email,
            CompanyName = recruiter.CompanyName,
            PhoneNumber = recruiter.PhoneNumber,
            Website = recruiter.Website
        };

        return Ok(recruiterDto);
    }

    // POST: api/recruiters
    [HttpPost]
    public async Task<ActionResult<RecruiterDto>> CreateRecruiter(
        CreateRecruiterDto recruiterDto)
    {
        var recruiter = new Recruiter
        {
            ContactPerson = recruiterDto.ContactPerson,
            Email = recruiterDto.Email,
            CompanyName = recruiterDto.CompanyName,
            PhoneNumber = recruiterDto.PhoneNumber,
            Website = recruiterDto.Website
        };

        _context.Recruiters.Add(recruiter);
        await _context.SaveChangesAsync();

        var createdRecruiterDto = new RecruiterDto
        {
            RecruiterId = recruiter.RecruiterId,
            ContactPerson = recruiter.ContactPerson,
            Email = recruiter.Email,
            CompanyName = recruiter.CompanyName,
            PhoneNumber = recruiter.PhoneNumber,
            Website = recruiter.Website
        };

        return CreatedAtAction(
            nameof(GetRecruiter),
            new { id = recruiter.RecruiterId },
            createdRecruiterDto);
    }

    // PUT: api/recruiters/1
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateRecruiter(
        int id, UpdateRecruiterDto recruiterDto)
    {
        var existingRecruiter = await _context.Recruiters.FindAsync(id);

        if (existingRecruiter == null)
        {
            return NotFound();
        }

        existingRecruiter.ContactPerson = recruiterDto.ContactPerson;
        existingRecruiter.Email = recruiterDto.Email;
        existingRecruiter.CompanyName = recruiterDto.CompanyName;
        existingRecruiter.PhoneNumber = recruiterDto.PhoneNumber;
        existingRecruiter.Website = recruiterDto.Website;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/recruiters/1
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteRecruiter(int id)
    {
        var recruiter = await _context.Recruiters.FindAsync(id);

        if (recruiter == null)
        {
            return NotFound();
        }

        _context.Recruiters.Remove(recruiter);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
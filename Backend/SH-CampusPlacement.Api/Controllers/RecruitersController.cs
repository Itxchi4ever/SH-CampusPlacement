
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using SH_CampusPlacement.Domain.Entities;
using SH_CampusPlacement.Application.DTOs;
using SH_CampusPlacement.Infrastructure.Data;
using System.Security.Claims;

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
    [Authorize(Roles = "PlacementOfficer")]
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
    [Authorize(Roles = "Recruiter,PlacementOfficer")]
    [HttpGet("{id}")]
    public async Task<ActionResult<RecruiterDto>> GetRecruiter(int id)
    {
        var recruiter = await _context.Recruiters.FindAsync(id);

        if (recruiter == null)
        {
            return NotFound();
        }

        // Recruiters can only access their own profile
        if (User.IsInRole("Recruiter"))
        {
            var identityUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (recruiter.IdentityUserId != identityUserId)
            {
                return Forbid();
            }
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
    [Authorize(Roles = "PlacementOfficer")]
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
    [Authorize(Roles = "Recruiter,PlacementOfficer")]
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateRecruiter(
        int id,
        UpdateRecruiterDto recruiterDto)
    {
        var existingRecruiter = await _context.Recruiters.FindAsync(id);

        if (existingRecruiter == null)
        {
            return NotFound();
        }

        // Recruiters can only update their own profile
        if (User.IsInRole("Recruiter"))
        {
            var identityUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (existingRecruiter.IdentityUserId != identityUserId)
            {
                return Forbid();
            }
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
    [Authorize(Roles = "PlacementOfficer")]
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

    // GET: api/recruiters/me
    [Authorize(Roles = "Recruiter")]
    [HttpGet("me")]
    public async Task<IActionResult> GetMyProfile()
    {
        var identityUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        var recruiter = await _context.Recruiters
            .FirstOrDefaultAsync(r => r.IdentityUserId == identityUserId);

        if (recruiter == null)
        {
            return NotFound("Recruiter profile not found.");
        }

        return Ok(recruiter);
    }
}

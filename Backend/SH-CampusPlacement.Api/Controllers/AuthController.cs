using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using SH_CampusPlacement.Application.DTOs.Auth;
using SH_CampusPlacement.Domain.Entities;
using SH_CampusPlacement.Infrastructure.Data;
using SH_CampusPlacement.Infrastructure.Identity;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.RateLimiting;
using System.Security.Claims;
using System.Text;

namespace SH_CampusPlacement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ApplicationDbContext _context;
    private readonly IConfiguration _configuration;

    public AuthController(
        UserManager<ApplicationUser> userManager,
        ApplicationDbContext context,
        IConfiguration configuration)
    {
        _userManager = userManager;
        _context = context;
        _configuration = configuration;
    }

    // REGISTER'

    [HttpPost("register")]
    [EnableRateLimiting("RegistrationPolicy")]
    public async Task<IActionResult> Register(RegisterDto dto)
    {
        if (dto.Role != "Student" && dto.Role != "Recruiter")
            return BadRequest("Invalid role.");

        var existingUser = await _userManager.FindByEmailAsync(dto.Email);

        if (existingUser != null)
            return BadRequest("Email already registered.");

        var user = new ApplicationUser
        {
            UserName = dto.Email,
            Email = dto.Email,
            FullName = dto.FullName
        };

        var result = await _userManager.CreateAsync(user, dto.Password);

        if (!result.Succeeded)
            return BadRequest(result.Errors);

        var roleResult = await _userManager.AddToRoleAsync(user, dto.Role);

        if (!roleResult.Succeeded)
        {
            await _userManager.DeleteAsync(user);
            return BadRequest(roleResult.Errors);
        }

        // Create Student profile
        if (dto.Role == "Student")
        {
            var student = new Student
            {
                Name = dto.FullName,
                Email = dto.Email,
                IdentityUserId = user.Id,
                UID = "",
                Department = "",
                CGPA = 0,
                GraduationYear = 0,
                PhoneNumber = ""
            };

            _context.Students.Add(student);
        }

        // Create Recruiter profile
        else if (dto.Role == "Recruiter")
        {
            var recruiter = new Recruiter
            {
                ContactPerson = dto.FullName,
                Email = dto.Email,
                IdentityUserId = user.Id,
                CompanyName = "",
                PhoneNumber = "",
                Website = ""
            };

            _context.Recruiters.Add(recruiter);
        }

        await _context.SaveChangesAsync();

        return Ok(new
        {
            message = "Registration successful."
        });
    }

    // LOGIN
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email);

        if (user == null ||
            !await _userManager.CheckPasswordAsync(user, dto.Password))
        {
            return Unauthorized("Invalid email or password.");
        }

        var roles = await _userManager.GetRolesAsync(user);

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id),
            new Claim(ClaimTypes.Name, user.FullName),
            new Claim(ClaimTypes.Email, user.Email!)
        };

        foreach (var role in roles)
        {
            claims.Add(new Claim(ClaimTypes.Role, role));
        }

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));

        var credentials = new SigningCredentials(
            key,
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(
                Convert.ToDouble(_configuration["Jwt:ExpiryMinutes"])),
            signingCredentials: credentials
        );

        var jwtToken = new JwtSecurityTokenHandler().WriteToken(token);

        return Ok(new
        {
            token = jwtToken,
            expiration = token.ValidTo,
            name = user.FullName,
            email = user.Email,
            roles = roles
        });
    }
}
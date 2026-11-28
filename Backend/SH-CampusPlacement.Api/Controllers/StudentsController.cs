
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using SH_CampusPlacement.Domain.Entities;
using SH_CampusPlacement.Application.DTOs;
using SH_CampusPlacement.Infrastructure.Data;
using Microsoft.AspNetCore.Hosting;
using System.Security.Claims;

[Route("api/[controller]")]
[ApiController]
public class StudentsController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly IWebHostEnvironment _environment;

    public StudentsController(
        ApplicationDbContext context,
        IWebHostEnvironment environment)
    {
        _environment = environment;
        _context = context;
    }

    // GET: api/students
    [Authorize(Roles = "PlacementOfficer")]
    [HttpGet]
    public async Task<ActionResult<List<StudentDto>>> GetStudents()
    {
        var students = await _context.Students
            .Select(s => new StudentDto
            {
                StudentId = s.StudentId,
                Name = s.Name,
                UID = s.UID,
                Email = s.Email,
                Department = s.Department,
                CGPA = s.CGPA,
                GraduationYear = s.GraduationYear,
                PhoneNumber = s.PhoneNumber
            })
            .ToListAsync();

        return Ok(students);
    }

    // GET: api/students/1
    [Authorize(Roles = "Student,PlacementOfficer")]
    [HttpGet("{id}")]
    public async Task<ActionResult<StudentDto>> GetStudent(int id)
    {
        var student = await _context.Students.FindAsync(id);

        if (student == null)
        {
            return NotFound();
        }

        // Students can only access their own profile
        if (User.IsInRole("Student"))
        {
            var identityUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (student.IdentityUserId != identityUserId)
            {
                return Forbid();
            }
        }

        var studentDto = new StudentDto
        {
            StudentId = student.StudentId,
            Name = student.Name,
            UID = student.UID,
            Email = student.Email,
            Department = student.Department,
            CGPA = student.CGPA,
            GraduationYear = student.GraduationYear,
            PhoneNumber = student.PhoneNumber
        };

        return Ok(studentDto);
    }

    // POST: api/students
    [Authorize(Roles = "PlacementOfficer")]
    [HttpPost]
    public async Task<ActionResult<StudentDto>> CreateStudent(CreateStudentDto studentDto)
    {
        var student = new Student
        {
            Name = studentDto.Name,
            UID = studentDto.UID,
            Email = studentDto.Email,
            Department = studentDto.Department,
            CGPA = studentDto.CGPA,
            GraduationYear = studentDto.GraduationYear,
            PhoneNumber = studentDto.PhoneNumber
        };

        _context.Students.Add(student);
        await _context.SaveChangesAsync();

        var createdStudentDto = new StudentDto
        {
            StudentId = student.StudentId,
            Name = student.Name,
            UID = student.UID,
            Email = student.Email,
            Department = student.Department,
            CGPA = student.CGPA,
            GraduationYear = student.GraduationYear,
            PhoneNumber = student.PhoneNumber
        };

        return CreatedAtAction(
            nameof(GetStudent),
            new { id = student.StudentId },
            createdStudentDto);
    }

    // PUT: api/students/1
    [Authorize(Roles = "Student,PlacementOfficer")]
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateStudent(
        int id,
        UpdateStudentDto studentDto)
    {
        var existingStudent = await _context.Students.FindAsync(id);

        if (existingStudent == null)
        {
            return NotFound();
        }

        // Students can only update their own profile
        if (User.IsInRole("Student"))
        {
            var identityUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (existingStudent.IdentityUserId != identityUserId)
            {
                return Forbid();
            }
        }

        existingStudent.Name = studentDto.Name;
        existingStudent.Email = studentDto.Email;
        existingStudent.Department = studentDto.Department;
        existingStudent.CGPA = studentDto.CGPA;
        existingStudent.GraduationYear = studentDto.GraduationYear;
        existingStudent.PhoneNumber = studentDto.PhoneNumber;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/students/1
    [Authorize(Roles = "PlacementOfficer")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteStudent(int id)
    {
        var student = await _context.Students.FindAsync(id);

        if (student == null)
        {
            return NotFound();
        }

        _context.Students.Remove(student);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    // POST: api/students/1/resume
    [Authorize(Roles = "Student,PlacementOfficer")]
    [HttpPost("{id}/resume")]
    public async Task<IActionResult> UploadResume(int id, IFormFile file)
    {
        var student = await _context.Students.FindAsync(id);

        if (student == null)
        {
            return NotFound("Student not found.");
        }

        // Students can only upload their own resume
        if (User.IsInRole("Student"))
        {
            var identityUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (student.IdentityUserId != identityUserId)
            {
                return Forbid();
            }
        }

        if (file == null || file.Length == 0)
        {
            return BadRequest("Please upload a file.");
        }

        if (file.Length > 5 * 1024 * 1024)
        {
            return BadRequest("File size cannot exceed 5 MB.");
        }

        if (!Path.GetExtension(file.FileName)
            .Equals(".pdf", StringComparison.OrdinalIgnoreCase))
        {
            return BadRequest("Only PDF files are allowed.");
        }

        // Verify PDF file signature
        var header = new byte[5];

        using (var stream = file.OpenReadStream())
        {
            var bytesRead = await stream.ReadAsync(header, 0, header.Length);

            if (bytesRead != 5 ||
                System.Text.Encoding.ASCII.GetString(header) != "%PDF-")
            {
                return BadRequest("Invalid PDF file.");
            }
        }

        var folderPath = Path.Combine(
            _environment.ContentRootPath,
            "Resumes");

        Directory.CreateDirectory(folderPath);

        var fileName = $"{Guid.NewGuid()}.pdf";
        var filePath = Path.Combine(folderPath, fileName);

        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        student.ResumePath = fileName;

        await _context.SaveChangesAsync();

        return Ok(new
        {
            message = "Resume uploaded successfully.",
            fileName
        });
    }

    // GET: api/students/me
    [Authorize(Roles = "Student")]
    [HttpGet("me")]
    public async Task<IActionResult> GetMyProfile()
    {
        var identityUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        var student = await _context.Students
            .FirstOrDefaultAsync(s => s.IdentityUserId == identityUserId);

        if (student == null)
        {
            return NotFound("Student profile not found.");
        }

        return Ok(student);
    }
}

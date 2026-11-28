using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SH_CampusPlacement.Domain.Entities;
using SH_CampusPlacement.Application.DTOs;
using SH_CampusPlacement.Infrastructure.Data;

[Route("api/[controller]")]
[ApiController]
public class StudentsController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public StudentsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: api/students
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
    [HttpGet("{id}")]
    public async Task<ActionResult<StudentDto>> GetStudent(int id)
    {
        var student = await _context.Students.FindAsync(id);

        if (student == null)
        {
            return NotFound();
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
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateStudent(int id, UpdateStudentDto studentDto)
    {
        var existingStudent = await _context.Students.FindAsync(id);

        if (existingStudent == null)
        {
            return NotFound();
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
}
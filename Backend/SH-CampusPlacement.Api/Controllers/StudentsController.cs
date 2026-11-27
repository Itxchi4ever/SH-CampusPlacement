using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SH_CampusPlacement.Domain.Entities;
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

	[HttpGet]
	public async Task<ActionResult<List<Student>>> GetStudents()
	{
		var students = await _context.Students.ToListAsync();
		return Ok(students);
	}

	[HttpGet("{id}")]
	public async Task<ActionResult<Student>> GetStudent(int id)
	{
		var student = await _context.Students.FindAsync(id);
		if(student == null)
		{
			return NotFound();
		}
        return Ok(student);

    }

	[HttpPost]
	public async Task<ActionResult<Student>> CreateStudent(Student student)
	{
		_context.Students.Add(student);
		await _context.SaveChangesAsync();
		return CreatedAtAction(nameof(GetStudent), new { id = student.StudentId }, student);
	}

	[HttpPut("{id}")]
	public async Task<IActionResult> UpdateStudent(int id, Student student)
	{
        
        if (id != student.StudentId)
		{
			return BadRequest();
		}

        var existingStudent = await _context.Students.FindAsync(id);

		if(existingStudent == null)
		{
			return NotFound();
		}

		existingStudent.Name = student.Name;
		existingStudent.Email = student.Email;
		existingStudent.CGPA = student.CGPA;
		existingStudent.Department = student.Department;
		existingStudent.GraduationYear = student.GraduationYear;
		existingStudent.PhoneNumber = student.PhoneNumber;
		existingStudent.UID = student.UID;

		await _context.SaveChangesAsync();
		return NoContent();
    }

	[HttpDelete("{id}")]
	public async Task<IActionResult> DeleteStudent(int id)
	{
		var student = await _context.Students.FindAsync(id);
		if(student == null)
		{
			return NotFound();
        }
		_context.Students.Remove(student);
		await _context.SaveChangesAsync();
		return NoContent();
    }
}	

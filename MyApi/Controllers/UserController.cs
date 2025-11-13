using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyApi.Data;
using MyApi.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MyApi.Controllers
{
    [Route("api/user")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly AppDbContext _context;
        public UserController(AppDbContext context)
        {
            _context = context;
        }

        // ✅ Get all students
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Student>>> GetStudents()
        {
            return await _context.students.ToListAsync();
        }

        // ✅ Add student
        [HttpPost]
        public async Task<ActionResult<Student>> AddStudent(Student student)
        {
            student.Id = Guid.NewGuid();
            _context.students.Add(student);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetStudents), new { id = student.Id }, student);
        }

        // ✅ Update student
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateStudent(Guid id, Student student)
        {
            if (id != student.Id)
                return BadRequest("ID mismatch");

            _context.Entry(student).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return Ok("Updated successfully");
        }

        // ✅ Delete student
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStudent(Guid id)
        {
            var student = await _context.students.FindAsync(id);
            if (student == null)
                return NotFound("Student not found");

            _context.students.Remove(student);
            await _context.SaveChangesAsync();
            return Ok("Deleted successfully");
        }
    }
}

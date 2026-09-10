using AssignmentPortal.API.Interfaces;
using AssignmentPortal.API.Models;
using Microsoft.AspNetCore.Mvc;

namespace AssignmentPortal.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentController : ControllerBase
    {
        private readonly IStudentService _studentService;

        public StudentController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var students = await _studentService.GetAllAsync();

            return Ok(students);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(long id)
        {
            var student = await _studentService.GetByIdAsync(id);

            if (student == null)
                return NotFound("Student not found.");

            return Ok(student);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Student student)
        {
            var result = await _studentService.CreateAsync(student);

            return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(
            long id,
            Student student)
        {
            var result = await _studentService.UpdateAsync(id, student);

            if (!result)
                return NotFound("Student not found.");

            return Ok("Student updated successfully.");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            var result = await _studentService.DeleteAsync(id);

            if (!result)
                return NotFound("Student not found.");

            return Ok("Student deleted successfully.");
        }
    }
}
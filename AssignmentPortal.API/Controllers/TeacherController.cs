using AssignmentPortal.API.Interfaces;
using AssignmentPortal.API.Models;
using Microsoft.AspNetCore.Mvc;

namespace AssignmentPortal.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TeacherController : ControllerBase
    {
        private readonly ITeacherService _teacherService;

        public TeacherController(ITeacherService teacherService)
        {
            _teacherService = teacherService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var teachers = await _teacherService.GetAllAsync();

            return Ok(teachers);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(long id)
        {
            var teacher = await _teacherService.GetByIdAsync(id);

            if (teacher == null)
                return NotFound("Teacher not found.");

            return Ok(teacher);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Teacher teacher)
        {
            var result = await _teacherService.CreateAsync(teacher);

            return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(
            long id,
            Teacher teacher)
        {
            var result = await _teacherService.UpdateAsync(id, teacher);

            if (!result)
                return NotFound("Teacher not found.");

            return Ok("Teacher updated successfully.");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            var result = await _teacherService.DeleteAsync(id);

            if (!result)
                return NotFound("Teacher not found.");

            return Ok("Teacher deleted successfully.");
        }
    }
}
using AssignmentPortal.API.Interfaces;
using AssignmentPortal.API.Models;
using Microsoft.AspNetCore.Mvc;

namespace AssignmentPortal.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AssignmentController : ControllerBase
    {
        private readonly IAssignmentService _assignmentService;

        public AssignmentController(IAssignmentService assignmentService)
        {
            _assignmentService = assignmentService;
        }

        // GET: api/Assignment
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var assignments = await _assignmentService.GetAllAsync();

            return Ok(assignments);
        }

        // GET: api/Assignment/teacher/1
        [HttpGet("teacher/{teacherId}")]
        public async Task<IActionResult> GetByTeacher(long teacherId)
        {
            var assignments = await _assignmentService
                .GetByTeacherAsync(teacherId);

            return Ok(assignments);
        }

        // GET: api/Assignment/1
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(long id)
        {
            var assignment = await _assignmentService
                .GetByIdAsync(id);

            if (assignment == null)
                return NotFound("Assignment not found.");

            return Ok(assignment);
        }

        // POST: api/Assignment
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromForm] long teacherId,
            [FromForm] string title,
            [FromForm] string? description,
            [FromForm] DateTime dueDate,
            [FromForm] decimal totalMarks)
        {
            var assignment = new Assignment
            {
                TeacherId = teacherId,
                Title = title,
                Description = description,
                DueDate = dueDate,
                TotalMarks = totalMarks,
                IsActive = true
            };

            var result = await _assignmentService.CreateAsync(assignment);

            return Ok(result);
        }

        // PUT: api/Assignment/1
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(
            long id,
            [FromForm] long teacherId,
            [FromForm] string title,
            [FromForm] string? description,
            [FromForm] DateTime dueDate,
            [FromForm] decimal totalMarks,
            [FromForm] bool isActive)
        {
            var existingAssignment =
                await _assignmentService.GetByIdAsync(id);

            if (existingAssignment == null)
            {
                return NotFound("Assignment not found.");
            }

            var assignment = new Assignment
            {
                Id = id,
                TeacherId = teacherId,
                Title = title,
                Description = description,
                DueDate = dueDate,
                TotalMarks = totalMarks,
                IsActive = isActive
            };

            var result =
                await _assignmentService.UpdateAsync(id, assignment);

            if (!result)
            {
                return NotFound("Assignment not found.");
            }

            return Ok("Assignment updated successfully.");
        }

        // DELETE: api/Assignment/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            var result = await _assignmentService
                .DeleteAsync(id);

            if (!result)
                return NotFound("Assignment not found.");

            return Ok("Assignment deleted successfully.");
        }
    }
}
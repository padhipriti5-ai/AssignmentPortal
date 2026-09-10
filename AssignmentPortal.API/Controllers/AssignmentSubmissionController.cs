using AssignmentPortal.API.Interfaces;
using AssignmentPortal.API.Models;
using Microsoft.AspNetCore.Mvc;

namespace AssignmentPortal.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AssignmentSubmissionController : ControllerBase
    {
        private readonly IAssignmentSubmissionService _submissionService;

        public AssignmentSubmissionController(
            IAssignmentSubmissionService submissionService)
        {
            _submissionService = submissionService;
        }

        // GET: api/AssignmentSubmission/assignment/1
        // Teacher can see all submissions of an assignment
        [HttpGet("assignment/{assignmentId}")]
        public async Task<IActionResult> GetByAssignment(long assignmentId)
        {
            var submissions = await _submissionService
                .GetByAssignmentAsync(assignmentId);

            return Ok(submissions);
        }

        // GET: api/AssignmentSubmission/student/1/assignment/1
        // Student can see his/her submission
        [HttpGet("student/{studentId}/assignment/{assignmentId}")]
        public async Task<IActionResult> GetByStudent(
            long studentId,
            long assignmentId)
        {
            var submission = await _submissionService
                .GetByStudentAsync(assignmentId, studentId);

            if (submission == null)
                return NotFound("Submission not found.");

            return Ok(submission);
        }

        // POST: api/AssignmentSubmission
        // Student submits or resubmits assignment
        [HttpPost]
        public async Task<IActionResult> Submit(
            [FromForm] long assignmentId,
            [FromForm] long studentId,
            [FromForm] string? submissionText)
        {
            var submission = new AssignmentSubmission
            {
                AssignmentId = assignmentId,
                StudentId = studentId,
                SubmissionText = submissionText
            };

            try
            {
                var result = await _submissionService
                    .SubmitAsync(submission);

                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // PUT: api/AssignmentSubmission/review/1
        // Teacher gives marks and feedback
        [HttpPut("review/{id}")]
        public async Task<IActionResult> Review(
            long id,
            [FromBody] ReviewRequest request)
        {
            var result = await _submissionService
                .ReviewAsync(id, request.Marks, request.Feedback);

            if (!result)
                return NotFound("Submission not found.");

            return Ok("Submission reviewed successfully.");
        }
        [HttpPost("ai-review/{id}")]
        public async Task<IActionResult> ReviewWithAI(long id)
        {
            try
            {
                var result = await _submissionService
    .ReviewWithAIAsync(id);

                return Ok(new
                {
                    message = "AI review completed successfully.",
                    aiMarks = result.SuggestedMarks,
                    aiFeedback = result.Feedback
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }
    }

    public class ReviewRequest
    {
        public decimal Marks { get; set; }
        public string? Feedback { get; set; }
    }
}
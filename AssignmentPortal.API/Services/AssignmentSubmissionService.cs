using AssignmentPortal.API.Data;
using AssignmentPortal.API.Interfaces;
using AssignmentPortal.API.Models;
using Microsoft.EntityFrameworkCore;

namespace AssignmentPortal.API.Services
{
    public class AssignmentSubmissionService : IAssignmentSubmissionService
    {
        private readonly ApplicationDbContext _context;
        private readonly IAIService _aiService;

        public AssignmentSubmissionService(ApplicationDbContext context, IAIService aiService)
        {
            _context = context;
            _aiService = aiService;
        }

        public async Task<List<AssignmentSubmission>> GetByAssignmentAsync(long assignmentId)
        {
            return await _context.AssignmentSubmissions
                .Where(x => x.AssignmentId == assignmentId)
                .OrderByDescending(x => x.SubmittedDate)
                .ToListAsync();
        }

        public async Task<AssignmentSubmission?> GetByStudentAsync(
            long assignmentId,
            long studentId)
        {
            return await _context.AssignmentSubmissions
                .FirstOrDefaultAsync(x =>
                    x.AssignmentId == assignmentId &&
                    x.StudentId == studentId);
        }

        public async Task<AssignmentSubmission> SubmitAsync(
            AssignmentSubmission submission)
        {
            var assignment = await _context.Assignments
                .FirstOrDefaultAsync(x =>
                    x.Id == submission.AssignmentId &&
                    x.IsActive);

            if (assignment == null)
                throw new Exception("Assignment not found.");

            if (DateTime.Now > assignment.DueDate)
                throw new Exception("Assignment submission deadline has passed.");

            var existingSubmission = await _context.AssignmentSubmissions
                .FirstOrDefaultAsync(x =>
                    x.AssignmentId == submission.AssignmentId &&
                    x.StudentId == submission.StudentId);

            if (existingSubmission != null)
            {
                existingSubmission.SubmissionText = submission.SubmissionText;
                existingSubmission.SubmittedDate = DateTime.Now;
                existingSubmission.ModifiedDate = DateTime.Now;
                existingSubmission.Status = "Submitted";
            }
            else
            {
                submission.SubmittedDate = DateTime.Now;
                submission.CreatedDate = DateTime.Now;
                submission.Status = "Submitted";
                submission.IsLate = false;

                _context.AssignmentSubmissions.Add(submission);
            }

            await _context.SaveChangesAsync();

            return existingSubmission ?? submission;
        }

        public async Task<bool> ReviewAsync(
            long id,
            decimal marks,
            string? feedback)
        {
            var submission = await _context.AssignmentSubmissions
                .FirstOrDefaultAsync(x => x.Id == id);

            if (submission == null)
                return false;

            submission.Marks = marks;
            submission.Feedback = feedback;
            submission.Status = "Reviewed";
            submission.ModifiedDate = DateTime.Now;

            await _context.SaveChangesAsync();

            return true;
        }
        public async Task<AIReviewResult> ReviewWithAIAsync(long id)
        {
            var submission = await _context.AssignmentSubmissions
                .FirstOrDefaultAsync(x => x.Id == id);

            if (submission == null)
                throw new Exception("Submission not found.");

            if (string.IsNullOrWhiteSpace(submission.SubmissionText))
                throw new Exception("Student submission text is empty.");

            var assignment = await _context.Assignments
                .FirstOrDefaultAsync(x => x.Id == submission.AssignmentId);

            if (assignment == null)
                throw new Exception("Assignment not found.");

            var aiResult = await _aiService.ReviewAssignmentAsync(
                assignment.Title,
                assignment.Description ?? "",
                assignment.TotalMarks,
                submission.SubmissionText
            );

            submission.AIMarks = aiResult.SuggestedMarks;
            submission.AIFeedback = aiResult.Feedback;

            submission.ModifiedDate = DateTime.Now;

            await _context.SaveChangesAsync();

            return aiResult;
        }
    }
}
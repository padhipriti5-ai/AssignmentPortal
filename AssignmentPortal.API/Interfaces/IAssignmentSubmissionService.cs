using AssignmentPortal.API.Models;

namespace AssignmentPortal.API.Interfaces
{
    public interface IAssignmentSubmissionService
    {
        Task<List<AssignmentSubmission>> GetByAssignmentAsync(long assignmentId);

        Task<AssignmentSubmission?> GetByStudentAsync(
            long assignmentId,
            long studentId);

        Task<AssignmentSubmission> SubmitAsync(
            AssignmentSubmission submission);

        Task<bool> ReviewAsync(
            long id,
            decimal marks,
            string? feedback);

        Task<AIReviewResult> ReviewWithAIAsync(long id);
    }
}
using AssignmentPortal.API.Models;

namespace AssignmentPortal.API.Interfaces
{
    public interface IAIService
    {
        Task<AIReviewResult> ReviewAssignmentAsync(
            string assignmentTitle,
            string assignmentDescription,
            decimal totalMarks,
            string studentSubmission);
    }

    public class AIReviewResult
    {
        public decimal SuggestedMarks { get; set; }

        public string Feedback { get; set; } = string.Empty;
    }
}
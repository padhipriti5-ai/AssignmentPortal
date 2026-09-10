namespace AssignmentPortal.API.Models
{
    public class AssignmentSubmission
    {
        public long Id { get; set; }

        public long AssignmentId { get; set; }

        public long StudentId { get; set; }

        public string? SubmissionText { get; set; }

        public DateTime? SubmittedDate { get; set; }

        public decimal? Marks { get; set; }

        public string? Feedback { get; set; }
        public decimal? AIMarks { get; set; }
        public string? AIFeedback { get; set; }

        public string Status { get; set; } = "Submitted";

        public bool IsLate { get; set; } = false;

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public DateTime? ModifiedDate { get; set; }
    }
}
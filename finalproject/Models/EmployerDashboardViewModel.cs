
using finalproject.Models;

namespace finalproject.Models
{
    public class EmployerDashboardViewModel
    {
        public Employer Employer { get; set; }
        public List<ApplicationCardViewModel> Applications { get; set; } = new();
        public PostJobViewModel PostJob { get; set; } = new();
        public int TotalPostings { get; set; }
        public int TotalApplicants { get; set; }
    }

    public class ApplicationCardViewModel
    {
        public int ApplicationId { get; set; }
        public string StudentName { get; set; }
        public string AppliedPosition { get; set; }
        public int? MatchScore { get; set; }
        public List<string> MatchedKeywords { get; set; } = new();
        public List<string> MissingKeywords { get; set; } = new();  // NEW
        public string Status { get; set; }
        public string? ReviewerNotes { get; set; }
        public bool HasResume { get; set; }          // NEW
        public string? ResumeFileName { get; set; }        // NEW
    }
    public class PostJobViewModel
    {
        [System.ComponentModel.DataAnnotations.Required]
        public string JobTitle { get; set; }
        public string? CompanyName { get; set; }
        public string? Location { get; set; }
        public DateTime? Deadline { get; set; }
        public string? SalaryDetails { get; set; }
        public string? JobType { get; set; }
        public string? JobDescription { get; set; }
    }
}
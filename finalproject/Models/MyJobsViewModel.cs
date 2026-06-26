using finalproject.Models;

namespace finalproject.Models
{
    public class MyJobsViewModel
    {
        public Student Student { get; set; }
        public List<MyJobCardViewModel> Applications { get; set; } = new();
        public int TotalApplications { get; set; }
        public int CurrentPage { get; set; } = 1;
        public int TotalPages { get; set; }
    }

    public class MyJobCardViewModel
    {
        public int ApplicationId { get; set; }
        public int JobId { get; set; }

        // Job Info
        public string JobTitle { get; set; }
        public string? SalaryDetails { get; set; }
        public string CompanyName { get; set; }
        public string? Location { get; set; }
        public string? LogoColor { get; set; }

        // Application Info
        public DateTime AppliedAt { get; set; }
        public string Status { get; set; }

        // Computed
        public string StatusLabel => Status switch
        {
            "Accepted" => "Accepted",
            "Rejected" => "Rejected",
            "UnderReview" => "Under Review",
            "InterviewScheduled" => "Interview Scheduled",
            "ActionRequired" => "Action Required",
            _ => "Pending"
        };

        public string StatusClass => Status switch
        {
            "Accepted" => "status-accepted",
            "Rejected" => "status-rejected",
            "UnderReview" => "status-review",
            "InterviewScheduled" => "status-interview",
            "ActionRequired" => "status-action",
            _ => "status-pending"
        };
    }
}
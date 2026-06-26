using finalproject.Models;

namespace finalproject.Models
{
    public class StudentDashboardViewModel
    {
        public Student Student { get; set; }
        public List<JobCardViewModel> Jobs { get; set; } = new();
        public int TotalJobs { get; set; }

        // Filter state
        public string? SearchQuery { get; set; }
        public List<string> SelectedJobTypes { get; set; } = new();
        public List<string> SelectedLocations { get; set; } = new();
        public List<string> SelectedIndustries { get; set; } = new();
        public string? SortBy { get; set; }
        public int CurrentPage { get; set; } = 1;
        public int TotalPages { get; set; }

        // Filter options (populated from DB)
        public List<string> AllLocations { get; set; } = new();
        public List<string> AllIndustries { get; set; } = new();
    }

    public class JobCardViewModel
    {
        public int JobId { get; set; }
        public string JobTitle { get; set; }
        public string CompanyName { get; set; }
        public string? Location { get; set; }
        public string? JobType { get; set; }
        public string? SalaryDetails { get; set; }
        public string? Industry { get; set; }
        public DateTime? Deadline { get; set; }
        public string? LogoColor { get; set; }   // for placeholder logo
        public bool AlreadyApplied { get; set; }
    }

    public class JobFilterModel
    {
        public string? SearchQuery { get; set; }
        public List<string> JobTypes { get; set; } = new();
        public List<string> Locations { get; set; } = new();
        public List<string> Industries { get; set; } = new();
        public string SortBy { get; set; } = "Relevancy";
        public int Page { get; set; } = 1;
    }
}
using System.ComponentModel.DataAnnotations;

namespace finalproject.Models
{
    public class ApplicationStepsViewModel
    {
        public int JobId { get; set; }
        public string JobTitle { get; set; }
        public string CompanyName { get; set; }
        public int CurrentStep { get; set; } = 1;
    }

    public class AppStep1ViewModel
    {
        public int JobId { get; set; }

        [Required(ErrorMessage = "First name required")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Last name required")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "Email required"), EmailAddress]
        public string Email { get; set; }

        [Phone] public string? Phone { get; set; }
        public string? Address { get; set; }
        public string? LinkedInUrl { get; set; }
        public string? PortfolioUrl { get; set; }
    }

    public class AppStep2ViewModel
    {
        public int JobId { get; set; }
        public string? University { get; set; }
        public string? Degree { get; set; }
        public string? Major { get; set; }
        public DateTime? GraduationDate { get; set; }
        public string? GPA { get; set; }

        // Experience (on same step as image)
        public string? JobTitle { get; set; }
        public string? Company { get; set; }
        public string? ExpLocation { get; set; }
        public DateTime? ExpStartDate { get; set; }
        public DateTime? ExpEndDate { get; set; }
        public string? ExpDescription { get; set; }
    }

    public class AppStep3ViewModel
    {
        public int JobId { get; set; }
        public string? JobTitleExp { get; set; }
        public string? CompanyExp { get; set; }
        public string? ExpLocation { get; set; }
        public DateTime? ExpStartDate { get; set; }
        public DateTime? ExpEndDate { get; set; }
        public string? ExpDescription { get; set; }
    }

    public class AppStep4ViewModel
    {
        public int JobId { get; set; }
        public string? CoverLetter { get; set; }
        public IFormFile? ResumeFile { get; set; }
    }
}
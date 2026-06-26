using finalproject.Models;
using System.ComponentModel.DataAnnotations;

namespace finalproject.Models
{
    public class StudentProfileViewModel
    {
        // Basic
        public int ProfileId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }

        [StringLength(150)] public string? University { get; set; }
        [StringLength(100)] public string? Major { get; set; }
        [StringLength(50)] public string? AcademicYear { get; set; }
        [StringLength(20)] public string? Phone { get; set; }
        [StringLength(255)] public string? LinkedInUrl { get; set; }
        [StringLength(255)] public string? PortfolioUrl { get; set; }
        [StringLength(2000)] public string? PersonalSummary { get; set; }

        public IFormFile? PhotoFile { get; set; }
        public string? PhotoUrl { get; set; }

        // Collections
        public List<WorkExperience> WorkExperiences { get; set; } = new();
        public List<Certification> Certifications { get; set; } = new();
        public List<PastJob> PastJobs { get; set; } = new();
    }

    // For inline add/edit forms
    public class AddExperienceViewModel
    {
        public int? Id { get; set; }
        [Required] public string JobTitle { get; set; }
        [Required] public string CompanyName { get; set; }
        public string? Location { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool IsCurrent { get; set; }
        public string? Description { get; set; }
    }

    public class AddCertificationViewModel
    {
        public int? Id { get; set; }
        [Required] public string CertificationName { get; set; }
        public string? IssuingOrganization { get; set; }
        public DateTime? DateIssued { get; set; }
        public string? CredentialId { get; set; }
        public string? CertUrl { get; set; }
    }

    public class AddPastJobViewModel
    {
        public int? Id { get; set; }
        [Required] public string JobTitle { get; set; }
        [Required] public string CompanyName { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? Description { get; set; }
    }
}
using finalproject.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace finalproject.Models
{
    public class StudentProfile
    {
        public int Id { get; set; }

        [Required]
        public int StudentId { get; set; }

        [ForeignKey("StudentId")]
        public Student? Student { get; set; }

        // Basic Info
        [StringLength(150)] public string? University { get; set; }
        [StringLength(100)] public string? Major { get; set; }
        [StringLength(50)] public string? AcademicYear { get; set; }
        [StringLength(20)] public string? Phone { get; set; }
        [StringLength(255)] public string? LinkedInUrl { get; set; }
        [StringLength(255)] public string? PortfolioUrl { get; set; }
        [StringLength(255)] public string? PhotoUrl { get; set; }
        public byte[]? PhotoData { get; set; }

        [StringLength(2000)] public string? PersonalSummary { get; set; }

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public ICollection<WorkExperience> WorkExperiences { get; set; } = new List<WorkExperience>();
        public ICollection<Certification> Certifications { get; set; } = new List<Certification>();
        public ICollection<PastJob> PastJobs { get; set; } = new List<PastJob>();
    }

    public class WorkExperience
    {
        public int Id { get; set; }
        public int StudentProfileId { get; set; }
        [ForeignKey("StudentProfileId")] public StudentProfile? Profile { get; set; }

        [StringLength(150)] public string? JobTitle { get; set; }
        [StringLength(150)] public string? CompanyName { get; set; }
        [StringLength(100)] public string? Location { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool IsCurrent { get; set; }
        [StringLength(1000)] public string? Description { get; set; }
        [StringLength(255)] public string? CompanyLogoUrl { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

    public class Certification
    {
        public int Id { get; set; }
        public int StudentProfileId { get; set; }
        [ForeignKey("StudentProfileId")] public StudentProfile? Profile { get; set; }

        [StringLength(200)] public string? CertificationName { get; set; }
        [StringLength(150)] public string? IssuingOrganization { get; set; }
        public DateTime? DateIssued { get; set; }
        [StringLength(100)] public string? CredentialId { get; set; }
        [StringLength(255)] public string? CertUrl { get; set; }
        [StringLength(255)] public string? OrgLogoUrl { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

    public class PastJob
    {
        public int Id { get; set; }
        public int StudentProfileId { get; set; }
        [ForeignKey("StudentProfileId")] public StudentProfile? Profile { get; set; }

        [StringLength(150)] public string? JobTitle { get; set; }
        [StringLength(150)] public string? CompanyName { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        [StringLength(500)] public string? Description { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
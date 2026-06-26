using finalproject.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace finalproject.Models
{
    public class JobApplication
    {
        public int Id { get; set; }

        [Required] public int JobPostingId { get; set; }
        [ForeignKey("JobPostingId")] public JobPosting? JobPosting { get; set; }

        [Required] public int StudentId { get; set; }
        [ForeignKey("StudentId")] public Student? Student { get; set; }

        // ── Step 1: Personal Info ──────────────────────────
        [StringLength(50)] public string? FirstName { get; set; }
        [StringLength(50)] public string? LastName { get; set; }
        [EmailAddress] public string? Email { get; set; }
        [StringLength(20)] public string? Phone { get; set; }
        [StringLength(200)] public string? Address { get; set; }
        [StringLength(255)] public string? LinkedInUrl { get; set; }
        [StringLength(255)] public string? PortfolioUrl { get; set; }

        // ── Step 2: Education ──────────────────────────────
        [StringLength(150)] public string? University { get; set; }
        [StringLength(50)] public string? Degree { get; set; }
        [StringLength(100)] public string? Major { get; set; }
        public DateTime? GraduationDate { get; set; }
        [StringLength(10)] public string? GPA { get; set; }

        // ── Step 3: Experience ─────────────────────────────
        [StringLength(150)] public string? JobTitle { get; set; }
        [StringLength(150)] public string? Company { get; set; }
        [StringLength(100)] public string? ExpLocation { get; set; }
        public DateTime? ExpStartDate { get; set; }
        public DateTime? ExpEndDate { get; set; }
        [StringLength(1000)] public string? ExpDescription { get; set; }

        // ── Step 4: Resume ─────────────────────────────────
        public byte[]? ResumeFile { get; set; }
        [StringLength(255)] public string? ResumeFileName { get; set; }
        public string? ResumeText { get; set; }
        [StringLength(2000)] public string? CoverLetter { get; set; }

        // ── Analysis & Status ──────────────────────────────
        public int? MatchScore { get; set; }
        [StringLength(500)] public string? MatchedKeywords { get; set; }
        [StringLength(500)] public string? MissingKeywords { get; set; }
        [StringLength(1000)] public string? ReviewerNotes { get; set; }
        [StringLength(30)] public string Status { get; set; } = "Pending";

        public DateTime AppliedAt { get; set; } = DateTime.UtcNow;
        public DateTime? ReviewedAt { get; set; }
    }
}
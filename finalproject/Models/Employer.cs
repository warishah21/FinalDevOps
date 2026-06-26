using System.ComponentModel.DataAnnotations;

namespace finalproject.Models
{
    public class Employer
    {
        public int Id { get; set; }

        // Step 1 - Company Profile
        [Required, StringLength(150)]
        public string CompanyName { get; set; }

        [StringLength(100)]
        public string? Industry { get; set; }

        [StringLength(255)]
        public string? Website { get; set; }

        [StringLength(300)]
        public string? CompanyAddress { get; set; }

        // Step 2 - Contact Info
        [Required, EmailAddress]
        public string Email { get; set; }

        [Required]
        public string PasswordHash { get; set; }

        [StringLength(100)]
        public string? ContactPersonName { get; set; }

        [StringLength(20)]
        public string? PhoneNumber { get; set; }

        [StringLength(100)]
        public string? JobTitle { get; set; }

        // Step 3 - Job Details
        [StringLength(150)]
        public string? InternshipRole { get; set; }

        [StringLength(50)]
        public string? InternshipType { get; set; }  // Remote/Onsite/Hybrid

        [StringLength(50)]
        public string? Duration { get; set; }

        public bool IsPaid { get; set; }

        [StringLength(500)]
        public string? JobDescription { get; set; }

        public bool IsProfileComplete { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
using finalproject.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace finalproject.Models
{
    public class JobPosting
    {
        public int Id { get; set; }

        [Required]
        public int EmployerId { get; set; }

        [ForeignKey("EmployerId")]
        public Employer? Employer { get; set; }

        [Required, StringLength(150)]
        public string JobTitle { get; set; }

        [StringLength(150)]
        public string? CompanyName { get; set; }

        [StringLength(100)]
        public string? Location { get; set; }

        public DateTime? Deadline { get; set; }

        [StringLength(100)]
        public string? SalaryDetails { get; set; }

        [StringLength(50)]
        public string? JobType { get; set; }  // Internship / Full-time

        public string? JobDescription { get; set; }

        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<JobApplication> Applications { get; set; } = new List<JobApplication>();
    }
}
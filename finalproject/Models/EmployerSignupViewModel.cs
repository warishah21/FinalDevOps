using System.ComponentModel.DataAnnotations;

namespace finalproject.Models
{
    // Step 1
    public class EmployerStep1ViewModel
    {
        [Required(ErrorMessage = "Company name is required")]
        [StringLength(150)]
        public string CompanyName { get; set; }

        [StringLength(100)]
        public string? Industry { get; set; }

        [StringLength(255)]
        [Url(ErrorMessage = "Enter a valid URL")]
        public string? Website { get; set; }

        [StringLength(300)]
        public string? CompanyAddress { get; set; }
    }

    // Step 2
    public class EmployerStep2ViewModel
    {
        [Required(ErrorMessage = "Contact name is required")]
        [StringLength(100)]
        public string ContactPersonName { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress]
        public string Email { get; set; }

        [StringLength(100)]
        public string? JobTitle { get; set; }

        [Phone]
        [StringLength(20)]
        public string? PhoneNumber { get; set; }

        [Required(ErrorMessage = "Password is required")]
        [DataType(DataType.Password)]
        [MinLength(6, ErrorMessage = "Minimum 6 characters")]
        public string Password { get; set; }

        [Required(ErrorMessage = "Please confirm your password")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Passwords do not match")]
        public string ConfirmPassword { get; set; }
    }

    // Step 3
    public class EmployerStep3ViewModel
    {
        [Required(ErrorMessage = "Internship role is required")]
        [StringLength(150)]
        public string InternshipRole { get; set; }

        [Required(ErrorMessage = "Please select internship type")]
        public string InternshipType { get; set; }  // Remote/Onsite/Hybrid

        [StringLength(50)]
        public string? Duration { get; set; }

        public bool IsPaid { get; set; }

        [StringLength(500)]
        public string? JobDescription { get; set; }
    }
}
using System.ComponentModel.DataAnnotations;

namespace finalproject.Models
{
    public class RegisterViewModel
    {
        [Required, StringLength(150)]
        public string FullName { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required, DataType(DataType.Password), MinLength(6)]
        public string Password { get; set; }

        [Compare("Password"), DataType(DataType.Password)]
        public string ConfirmPassword { get; set; }

        public string UserType { get; set; } // "Student" or "Employer"
    }
}
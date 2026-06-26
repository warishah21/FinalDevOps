using System.ComponentModel.DataAnnotations;

namespace finalproject.Models
{
    public class LoginViewModel
    {
        [Required, EmailAddress]
        public string Email { get; set; }

        [Required, DataType(DataType.Password)]
        public string Password { get; set; }

        public bool RememberMe { get; set; }

        public string UserType { get; set; } // "Student" or "Employer"
    }
}
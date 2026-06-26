using finalproject.Data;
using finalproject.Models;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography;
using System.Text;

namespace finalproject.Controllers
{
    public class StudentSignUpController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StudentSignUpController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /StudentSignUp/Index
        public IActionResult Index()
        {
            return View(new StudentSignUpViewModel());
        }

        // POST: /StudentSignUp/Index
        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Index(StudentSignUpViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // Check duplicate email
            if (_context.Students.Any(s => s.Email == model.Email))
            {
                ModelState.AddModelError("Email", "This email is already registered.");
                return View(model);
            }

            var student = new Student
            {
                FirstName = model.FirstName,
                LastName = model.LastName,
                Email = model.Email,
                PasswordHash = HashPassword(model.Password),
                AcademicYear = model.AcademicYear
            };

            _context.Students.Add(student);
            _context.SaveChanges();

            // Auto-login after signup
            HttpContext.Session.SetString("UserId", student.Id.ToString());
            HttpContext.Session.SetString("UserType", "Student");
            HttpContext.Session.SetString("UserName", student.FullName);

            return RedirectToAction("StudentDashboard", "Home");
        }

        private string HashPassword(string password)
        {
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }
    }
}


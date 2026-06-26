using finalproject.Data;
using finalproject.Models;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography;
using System.Text;

namespace finalproject.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Home/Index
        public IActionResult Index()
        {
            return View();
        }

        // GET: /Home/Login
        public IActionResult Login(string userType = "Student")
        {
            return View(new LoginViewModel { UserType = userType });
        }

        // POST: /Home/Login
        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var hash = HashPassword(model.Password);

            if (model.UserType == "Student")
            {
                var student = _context.Students
                    .FirstOrDefault(s => s.Email == model.Email && s.PasswordHash == hash);

                if (student == null)
                {
                    ModelState.AddModelError("", "Invalid email or password.");
                    return View(model);
                }

                HttpContext.Session.SetString("UserId", student.Id.ToString());
                HttpContext.Session.SetString("UserType", "Student");
                HttpContext.Session.SetString("UserName", student.FullName);
                return RedirectToAction("StudentDashboard");
            }
            else
            {
                var employer = _context.Employers
                    .FirstOrDefault(e => e.Email == model.Email && e.PasswordHash == hash);

                if (employer == null)
                {
                    ModelState.AddModelError("", "Invalid email or password.");
                    return View(model);
                }

                HttpContext.Session.SetString("UserId", employer.Id.ToString());
                HttpContext.Session.SetString("UserType", "Employer");
                HttpContext.Session.SetString("UserName", employer.CompanyName);
                return RedirectToAction("EmployerDashboard");
            }
        }

        // GET: /Home/StudentSignUp
        public IActionResult StudentSignUp()
        {
            return View(new RegisterViewModel { UserType = "Student" });
        }

        // POST: /Home/StudentSignUp
        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult StudentSignUp(StudentSignUpViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            if (_context.Students.Any(s => s.Email == model.Email))
            {
                ModelState.AddModelError("Email", "Email already registered.");
                return View(model);
            }

            var student = new Student
            {
                FirstName = model.FirstName,
                LastName = model.LastName,
                Email = model.Email,
                PasswordHash = HashPassword(model.Password)
            };

            _context.Students.Add(student);
            _context.SaveChanges();
            return RedirectToAction("StudentLogin");
        }



        public IActionResult EmployerSignUp()
        {
            return RedirectToAction("Step1", "EmployerSignUp");
        }

        // GET: /Home/ForgotPassword
        public IActionResult ForgotPassword(string userType)
        {
            ViewBag.UserType = userType;
            return View();
        }

        public IActionResult StudentDashboard()
        {
            return RedirectToAction("Index", "StudentDashboard");
        }
        public IActionResult EmployerDashboard()
        {
            return RedirectToAction("Index", "EmployerDashboard");
        }

        // Helper
        private string HashPassword(string password)
        {
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }
    }
}
using finalproject.Data;
using finalproject.Models;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace finalproject.Controllers
{
    public class EmployerSignUpController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EmployerSignUpController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ─── STEP 1 ────────────────────────────────────────────────
        // GET
        public IActionResult Step1()
        {
            var model = GetSessionData<EmployerStep1ViewModel>("EmployerStep1")
                        ?? new EmployerStep1ViewModel();
            return View(model);
        }

        // POST
        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Step1(EmployerStep1ViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            SaveSessionData("EmployerStep1", model);
            return RedirectToAction("Step2");
        }

        // ─── STEP 2 ────────────────────────────────────────────────
        // GET
        public IActionResult Step2()
        {
            var model = GetSessionData<EmployerStep2ViewModel>("EmployerStep2")
                        ?? new EmployerStep2ViewModel();
            return View(model);
        }

        // POST
        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Step2(EmployerStep2ViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            // Check duplicate email
            if (_context.Employers.Any(e => e.Email == model.Email))
            {
                ModelState.AddModelError("Email", "This email is already registered.");
                return View(model);
            }

            SaveSessionData("EmployerStep2", model);
            return RedirectToAction("Step3");
        }

        // ─── STEP 3 ────────────────────────────────────────────────
        // GET
        public IActionResult Step3()
        {
            var model = GetSessionData<EmployerStep3ViewModel>("EmployerStep3")
                        ?? new EmployerStep3ViewModel();
            return View(model);
        }

        // POST
        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Step3(EmployerStep3ViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            SaveSessionData("EmployerStep3", model);
            return RedirectToAction("Review");
        }

        // ─── STEP 4 - REVIEW & SUBMIT ──────────────────────────────
        // GET
        public IActionResult Review()
        {
            var step1 = GetSessionData<EmployerStep1ViewModel>("EmployerStep1");
            var step2 = GetSessionData<EmployerStep2ViewModel>("EmployerStep2");
            var step3 = GetSessionData<EmployerStep3ViewModel>("EmployerStep3");

            if (step1 == null || step2 == null || step3 == null)
                return RedirectToAction("Step1");

            ViewBag.Step1 = step1;
            ViewBag.Step2 = step2;
            ViewBag.Step3 = step3;
            return View();
        }

        // POST - Final Submit
        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Submit()
        {
            var step1 = GetSessionData<EmployerStep1ViewModel>("EmployerStep1");
            var step2 = GetSessionData<EmployerStep2ViewModel>("EmployerStep2");
            var step3 = GetSessionData<EmployerStep3ViewModel>("EmployerStep3");

            if (step1 == null || step2 == null || step3 == null)
                return RedirectToAction("Step1");

            var employer = new Employer
            {
                CompanyName = step1.CompanyName,
                Industry = step1.Industry,
                Website = step1.Website,
                CompanyAddress = step1.CompanyAddress,

                ContactPersonName = step2.ContactPersonName,
                Email = step2.Email,
                JobTitle = step2.JobTitle,
                PhoneNumber = step2.PhoneNumber,
                PasswordHash = HashPassword(step2.Password),

                InternshipRole = step3.InternshipRole,
                InternshipType = step3.InternshipType,
                Duration = step3.Duration,
                IsPaid = step3.IsPaid,
                JobDescription = step3.JobDescription,

                IsProfileComplete = true
            };

            _context.Employers.Add(employer);
            _context.SaveChanges();

            // Clear session
            HttpContext.Session.Remove("EmployerStep1");
            HttpContext.Session.Remove("EmployerStep2");
            HttpContext.Session.Remove("EmployerStep3");

            // Auto-login
            HttpContext.Session.SetString("UserId", employer.Id.ToString());
            HttpContext.Session.SetString("UserType", "Employer");
            HttpContext.Session.SetString("UserName", employer.CompanyName);

            return RedirectToAction("EmployerDashboard", "Home");
        }

        // ─── HELPERS ──────────────────────────────────────────────
        private void SaveSessionData<T>(string key, T data)
        {
            HttpContext.Session.SetString(key, JsonSerializer.Serialize(data));
        }

        private T? GetSessionData<T>(string key)
        {
            var json = HttpContext.Session.GetString(key);
            return json == null ? default : JsonSerializer.Deserialize<T>(json);
        }

        private string HashPassword(string password)
        {
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }
    }
}
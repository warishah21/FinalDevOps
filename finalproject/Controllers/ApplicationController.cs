using finalproject.Data;
using finalproject.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace finalproject.Controllers
{
    public class ApplicationController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ApplicationController(ApplicationDbContext context)
        {
            _context = context;
        }

        private int? GetStudentId()
        {
            var id = HttpContext.Session.GetString("UserId");
            var type = HttpContext.Session.GetString("UserType");
            if (id == null || type != "Student") return null;
            return int.Parse(id);
        }

      

        // ── GET: Apply - Step 1 ───────────────────────────────
        public IActionResult Step1(int jobId)
        {
            var studentId = GetStudentId();
            if (studentId == null)
                return RedirectToAction("Login", "Home",
                       new { userType = "Student" });

            // Check already applied
            if (_context.JobApplications.Any(a =>
                    a.StudentId == studentId && a.JobPostingId == jobId))
            {
                TempData["Info"] = "You have already applied for this job.";
                return RedirectToAction("Index", "StudentDashboard");
            }

            var job = _context.JobPostings
                .Include(j => j.Employer)
                .FirstOrDefault(j => j.Id == jobId);
            if (job == null) return NotFound();

            var student = _context.Students.Find(studentId);

            ViewBag.Job = job;
            var model = GetSession<AppStep1ViewModel>("AppStep1") ?? new AppStep1ViewModel
            {
                JobId = jobId,
                FirstName = student?.FirstName ?? "",
                LastName = student?.LastName ?? "",
                Email = student?.Email ?? ""
            };
            model.JobId = jobId;
            return View(model);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Step1(AppStep1ViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var j = _context.JobPostings.Include(j => j.Employer)
                                .FirstOrDefault(j => j.Id == model.JobId);
                ViewBag.Job = j;
                return View(model);
            }
            SaveSession("AppStep1", model);
            return RedirectToAction("Step2", new { jobId = model.JobId });
        }

        // ── GET: Apply - Step 2 (Education + Experience) ──────
        public IActionResult Step2(int jobId)
        {
            var studentId = GetStudentId();
            if (studentId == null)
                return RedirectToAction("Login", "Home");

            var job = _context.JobPostings.Include(j => j.Employer)
                              .FirstOrDefault(j => j.Id == jobId);
            if (job == null) return NotFound();

            ViewBag.Job = job;
            var model = GetSession<AppStep2ViewModel>("AppStep2")
                        ?? new AppStep2ViewModel { JobId = jobId };
            model.JobId = jobId;
            return View(model);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Step2(AppStep2ViewModel model)
        {
            SaveSession("AppStep2", model);
            return RedirectToAction("Step3", new { jobId = model.JobId });
        }

        // ── GET: Apply - Step 3 (Experience cont.) ────────────
        public IActionResult Step3(int jobId)
        {
            var studentId = GetStudentId();
            if (studentId == null)
                return RedirectToAction("Login", "Home");

            var job = _context.JobPostings.Include(j => j.Employer)
                              .FirstOrDefault(j => j.Id == jobId);
            if (job == null) return NotFound();

            ViewBag.Job = job;
            var model = GetSession<AppStep3ViewModel>("AppStep3")
                        ?? new AppStep3ViewModel { JobId = jobId };
            model.JobId = jobId;
            return View(model);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Step3(AppStep3ViewModel model)
        {
            SaveSession("AppStep3", model);
            return RedirectToAction("Step4", new { jobId = model.JobId });
        }

        // ── GET: Apply - Step 4 (Resume) ──────────────────────
        public IActionResult Step4(int jobId)
        {
            var studentId = GetStudentId();
            if (studentId == null)
                return RedirectToAction("Login", "Home");

            var job = _context.JobPostings.Include(j => j.Employer)
                              .FirstOrDefault(j => j.Id == jobId);
            if (job == null) return NotFound();

            ViewBag.Job = job;
            return View(new AppStep4ViewModel { JobId = jobId });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Step4(AppStep4ViewModel model)
        {
            var studentId = GetStudentId();
            if (studentId == null) return Unauthorized();

            var s1 = GetSession<AppStep1ViewModel>("AppStep1");
            var s2 = GetSession<AppStep2ViewModel>("AppStep2");
            var s3 = GetSession<AppStep3ViewModel>("AppStep3");

            if (s1 == null)
                return RedirectToAction("Step1", new { jobId = model.JobId });

            byte[]? fileBytes = null;
            string? fileName = null;

            if (model.ResumeFile != null && model.ResumeFile.Length > 0)
            {
                fileName = model.ResumeFile.FileName;
                using var ms = new MemoryStream();
                await model.ResumeFile.CopyToAsync(ms);
                fileBytes = ms.ToArray();
            }

            var application = new JobApplication
            {
                JobPostingId = model.JobId,
                StudentId = studentId.Value,

                // Step 1
                FirstName = s1.FirstName,
                LastName = s1.LastName,
                Email = s1.Email,
                Phone = s1.Phone,
                Address = s1.Address,
                LinkedInUrl = s1.LinkedInUrl,
                PortfolioUrl = s1.PortfolioUrl,

                // Step 2
                University = s2?.University,
                Degree = s2?.Degree,
                Major = s2?.Major,
                GraduationDate = s2?.GraduationDate,
                GPA = s2?.GPA,

                // Step 3
                JobTitle = s3?.JobTitleExp,
                Company = s3?.CompanyExp,
                ExpLocation = s3?.ExpLocation,
                ExpStartDate = s3?.ExpStartDate,
                ExpEndDate = s3?.ExpEndDate,
                ExpDescription = s3?.ExpDescription,

                // Step 4
                ResumeFile = fileBytes,
                ResumeFileName = fileName,
                ResumeText = fileName,
                CoverLetter = model.CoverLetter,

                Status = "Pending"
            };

            _context.JobApplications.Add(application);
            await _context.SaveChangesAsync();

            // Clear session
            HttpContext.Session.Remove("AppStep1");
            HttpContext.Session.Remove("AppStep2");
            HttpContext.Session.Remove("AppStep3");

            TempData["AppSuccess"] = "Application submitted successfully!";
            return RedirectToAction("MyJobs", "StudentDashboard");
        }

        // ── Helpers ───────────────────────────────────────────
        private void SaveSession<T>(string key, T data) =>
            HttpContext.Session.SetString(key, JsonSerializer.Serialize(data));

        private T? GetSession<T>(string key)
        {
            var json = HttpContext.Session.GetString(key);
            return json == null ? default : JsonSerializer.Deserialize<T>(json);
        }

        // ── GET: Job Detail (returns JSON for modal) ─────────
        // GET: /Application/Detail/5
        [HttpGet]
        public IActionResult Detail(int id)
        {
            try
            {
                var job = _context.JobPostings
                    .Include(j => j.Employer)
                    .FirstOrDefault(j => j.Id == id);

                if (job == null)
                {
                    return Json(new { success = false, error = "Job not found." });
                }

                // Strip HTML tags if any
                var rawDesc = job.JobDescription ?? "No description provided.";
                var cleanDesc = Regex.Replace(rawDesc, "<.*?>", "").Trim();

                return Json(new
                {
                    success = true,
                    jobId = job.Id,
                    jobTitle = job.JobTitle ?? "",
                    companyName = job.CompanyName
                                     ?? job.Employer?.CompanyName ?? "",
                    location = job.Location ?? "",
                    jobType = job.JobType ?? "",
                    salary = job.SalaryDetails ?? "",
                    deadline = job.Deadline.HasValue
                                     ? job.Deadline.Value.ToString("MMMM d, yyyy")
                                     : "Open",
                    description = cleanDesc,
                    recruiterName = job.Employer?.ContactPersonName ?? "",
                    recruiterEmail = job.Employer?.Email ?? "",
                    website = job.Employer?.Website ?? "",
                    industry = job.Employer?.Industry ?? ""
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, error = ex.Message });
            }
        }
    }
}
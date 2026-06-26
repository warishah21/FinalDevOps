using finalproject.Data;
using finalproject.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text;
using UglyToad.PdfPig;

namespace InternConnect.Controllers
{
    public class EmployerDashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EmployerDashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ── Auth helper ──────────────────────────────────────────
        private int? GetEmployerId()
        {
            var id = HttpContext.Session.GetString("UserId");
            var type = HttpContext.Session.GetString("UserType");
            if (id == null || type != "Employer") return null;
            return int.Parse(id);
        }

        // ── GET: Dashboard ───────────────────────────────────────
        public IActionResult Index()
        {
            var empId = GetEmployerId();
            if (empId == null)
                return RedirectToAction("Login", "Home",
                       new { userType = "Employer" });

            var employer = _context.Employers.FirstOrDefault(e => e.Id == empId);
            if (employer == null) return RedirectToAction("Login", "Home");

            var postings = _context.JobPostings
                .Where(j => j.EmployerId == empId && j.IsActive)
                .ToList();

            var applications = _context.JobApplications
                .Include(a => a.Student)
                .Include(a => a.JobPosting)
                .Where(a => a.JobPosting!.EmployerId == empId)
                .OrderByDescending(a => a.AppliedAt)
                .ToList();

            var vm = new EmployerDashboardViewModel
            {
                Employer = employer,
                TotalPostings = postings.Count,
                TotalApplicants = applications.Count,
                Applications = applications.Select(a => new ApplicationCardViewModel
                {
                    ApplicationId = a.Id,
                    StudentName = a.Student!.FullName,
                    AppliedPosition = a.JobPosting!.JobTitle,
                    MatchScore = a.MatchScore,
                    MatchedKeywords = string.IsNullOrEmpty(a.MatchedKeywords)
                                      ? new List<string>()
                                      : a.MatchedKeywords.Split(',')
                                        .Where(k => !string.IsNullOrWhiteSpace(k))
                                        .ToList(),
                    MissingKeywords = string.IsNullOrEmpty(a.MissingKeywords)
                                      ? new List<string>()
                                      : a.MissingKeywords.Split(',')
                                        .Where(k => !string.IsNullOrWhiteSpace(k))
                                        .ToList(),
                    Status = a.Status,
                    ReviewerNotes = a.ReviewerNotes,
                    HasResume = a.ResumeFile != null && a.ResumeFile.Length > 0,
                    ResumeFileName = a.ResumeFileName
                }).ToList()
            };

            return View(vm);
        }

        // ── POST: Post a Job ─────────────────────────────────────
        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult PostJob(PostJobViewModel model)
        {
            var empId = GetEmployerId();
            if (empId == null)
                return RedirectToAction("Login", "Home",
                       new { userType = "Employer" });

            if (!ModelState.IsValid)
            {
                var errors = string.Join("; ", ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage));
                TempData["JobError"] = $"Validation failed: {errors}";
                return RedirectToAction("Index");
            }

            // Only JobTitle is truly required
            if (string.IsNullOrWhiteSpace(model.JobTitle))
            {
                TempData["JobError"] = "Job Title is required.";
                return RedirectToAction("Index");
            }

            var employer = _context.Employers.Find(empId.Value);

            var job = new JobPosting
            {
                EmployerId = empId.Value,
                JobTitle = model.JobTitle.Trim(),
                CompanyName = string.IsNullOrWhiteSpace(model.CompanyName)
                                 ? employer?.CompanyName ?? ""
                                 : model.CompanyName.Trim(),
                Location = model.Location,
                Deadline = model.Deadline,
                SalaryDetails = model.SalaryDetails,
                JobType = model.JobType,
                JobDescription = model.JobDescription,   // plain textarea — always works
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            _context.JobPostings.Add(job);
            _context.SaveChanges();

            TempData["JobSuccess"] = $"✅ '{job.JobTitle}' posted successfully!";
            return RedirectToAction("Index");
        }

        // ── POST: Analyze Resume ──────────────────────────────────
        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult AnalyzeResume(int applicationId)
        {
            var empId = GetEmployerId();
            if (empId == null) return Unauthorized();

            var app = _context.JobApplications
                .Include(a => a.JobPosting)
                .Include(a => a.Student)
                .FirstOrDefault(a => a.Id == applicationId
                                  && a.JobPosting!.EmployerId == empId);

            if (app == null)
                return NotFound(new { error = "Application not found." });

            // ── Step 1: Extract text from PDF ───────────────────
            string resumeText = "";

            if (app.ResumeFile != null && app.ResumeFile.Length > 0)
            {
                try
                {
                    resumeText = ExtractTextFromPdf(app.ResumeFile);
                    // Save extracted text back to DB for future use
                    app.ResumeText = resumeText;
                }
                catch (Exception ex)
                {
                    return Ok(new
                    {
                        success = false,
                        error = $"Could not read PDF: {ex.Message}"
                    });
                }
            }
            else if (!string.IsNullOrWhiteSpace(app.ResumeText))
            {
                // Fall back to previously extracted text
                resumeText = app.ResumeText;
            }
            else
            {
                return Ok(new
                {
                    success = false,
                    error = "No resume uploaded by this applicant."
                });
            }

            // ── Step 2: Build keyword list from job description ──
            var jobDescription = app.JobPosting!.JobDescription ?? "";
            var jobTitle = app.JobPosting.JobTitle ?? "";
            var jobKeywords = BuildJobKeywords(jobDescription, jobTitle);

            // ── Step 3: Match keywords against resume text ───────
            var resumeLower = resumeText.ToLower();

            var matched = jobKeywords
                .Where(k => resumeLower.Contains(k.ToLower()))
                .Distinct()
                .ToList();

            var missing = jobKeywords
                .Where(k => !resumeLower.Contains(k.ToLower()))
                .Distinct()
                .ToList();

            // ── Step 4: Calculate score ──────────────────────────
            int score = jobKeywords.Count > 0
                ? (int)Math.Round((double)matched.Count / jobKeywords.Count * 100)
                : 0;

            // Bonus: check name, email, education keywords
            var bonusKeywords = new[]
            {
                "internship","experience","project","bachelor","master",
                "university","college","gpa","degree","certificate"
            };
            int bonusMatches = bonusKeywords.Count(b =>
                resumeLower.Contains(b));
            score = Math.Min(100, score + bonusMatches);

            // ── Step 5: Auto-suggest accept/reject ───────────────
            string suggestion = score >= 75 ? "Accept"
                               : score >= 50 ? "Review"
                               : "Reject";

            // ── Step 6: Save to DB ────────────────────────────────
            app.MatchScore = score;
            app.MatchedKeywords = string.Join(",", matched);
            app.MissingKeywords = string.Join(",", missing.Take(10));
            app.Status = "UnderReview";
            app.ReviewedAt = DateTime.UtcNow;
            _context.SaveChanges();

            return Ok(new
            {
                success = true,
                score,
                matched,
                missing = missing.Take(10).ToList(),
                suggestion,
                resumePreview = resumeText.Length > 300
                                 ? resumeText.Substring(0, 300) + "..."
                                 : resumeText,
                wordCount = resumeText.Split(' ',
                                 StringSplitOptions.RemoveEmptyEntries).Length
            });
        }

        // ── POST: Accept ─────────────────────────────────────────
        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Accept(int applicationId)
        {
            var empId = GetEmployerId();
            if (empId == null) return Unauthorized();

            var app = _context.JobApplications
                .Include(a => a.JobPosting)
                .FirstOrDefault(a => a.Id == applicationId
                                  && a.JobPosting!.EmployerId == empId);
            if (app == null) return NotFound();

            app.Status = "Accepted";
            app.ReviewedAt = DateTime.UtcNow;
            _context.SaveChanges();

            return Ok(new { success = true, status = "Accepted" });
        }

        // ── POST: Reject ─────────────────────────────────────────
        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Reject(int applicationId)
        {
            var empId = GetEmployerId();
            if (empId == null) return Unauthorized();

            var app = _context.JobApplications
                .Include(a => a.JobPosting)
                .FirstOrDefault(a => a.Id == applicationId
                                  && a.JobPosting!.EmployerId == empId);
            if (app == null) return NotFound();

            app.Status = "Rejected";
            app.ReviewedAt = DateTime.UtcNow;
            _context.SaveChanges();

            return Ok(new { success = true, status = "Rejected" });
        }

        // ── POST: Save Reviewer Notes ─────────────────────────────
        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult SaveNotes(int applicationId, string notes)
        {
            var empId = GetEmployerId();
            if (empId == null) return Unauthorized();

            var app = _context.JobApplications
                .Include(a => a.JobPosting)
                .FirstOrDefault(a => a.Id == applicationId
                                  && a.JobPosting!.EmployerId == empId);
            if (app == null) return NotFound();

            app.ReviewerNotes = notes;
            app.ReviewedAt = DateTime.UtcNow;
            _context.SaveChanges();

            return Ok(new { success = true });
        }

        // ── GET: Download Resume ──────────────────────────────────
        public IActionResult DownloadResume(int applicationId)
        {
            var empId = GetEmployerId();
            if (empId == null) return Unauthorized();

            var app = _context.JobApplications
                .Include(a => a.JobPosting)
                .FirstOrDefault(a => a.Id == applicationId
                                  && a.JobPosting!.EmployerId == empId);

            if (app?.ResumeFile == null || app.ResumeFile.Length == 0)
                return NotFound("No resume file found.");

            var fileName = app.ResumeFileName ?? "resume.pdf";
            return File(app.ResumeFile, "application/octet-stream", fileName);
        }

        // ── Logout ────────────────────────────────────────────────
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }

        // ══ PRIVATE HELPERS ══════════════════════════════════════

        // Extract all text from PDF bytes using PdfPig
        private string ExtractTextFromPdf(byte[] pdfBytes)
        {
            var sb = new StringBuilder();
            using var doc = PdfDocument.Open(pdfBytes);
            foreach (var page in doc.GetPages())
            {
                foreach (var word in page.GetWords())
                {
                    sb.Append(word.Text).Append(' ');
                }
                sb.AppendLine();
            }
            return sb.ToString();
        }

        // Build keyword list from job description + known tech keywords
        private List<string> BuildJobKeywords(string jobDescription, string jobTitle)
        {
            // Universal tech & soft skill keywords
            var universalKeywords = new List<string>
            {
                // Languages
                "Python","Java","JavaScript","TypeScript","C#","C++","Go","Ruby",
                "Swift","Kotlin","PHP","R","Scala","MATLAB",
                // Web
                "React","Angular","Vue","Node.js","HTML","CSS","REST","API",
                "GraphQL","Bootstrap","Tailwind","jQuery","Next.js",
                // Data / Cloud
                "SQL","MySQL","PostgreSQL","MongoDB","Firebase","Redis",
                "AWS","Azure","GCP","Docker","Kubernetes","Git","CI/CD",
                "Machine Learning","Data Analysis","PowerBI","Tableau","Excel",
                // .NET
                ".NET","MVC","ASP.NET","Entity Framework","LINQ","Blazor",
                // Soft skills
                "communication","teamwork","leadership","problem solving",
                "project management","agile","scrum","time management",
                // Tools
                "Jira","Figma","Postman","Linux","Bash",
                // General
                "internship","experience","project","degree","certificate",
                "gpa","university","college","bachelor","master"
            };

            // Also extract CAPITALIZED or quoted words from job description
            var descWords = jobDescription.Split(' ',
                StringSplitOptions.RemoveEmptyEntries)
                .Where(w => w.Length > 3
                         && (char.IsUpper(w[0]) || w.Contains('.')))
                .Select(w => w.Trim('.', ',', '(', ')', ':'))
                .Distinct()
                .ToList();

            // Combine and deduplicate
            var allKeywords = universalKeywords
                .Concat(descWords)
                .Where(k => !string.IsNullOrWhiteSpace(k))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            // If job description is short, at least return universal set
            return allKeywords.Count > 5 ? allKeywords : universalKeywords;
        }
    }
}
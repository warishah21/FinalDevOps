using finalproject.Data;
using finalproject.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InternConnect.Controllers
{
    public class StudentDashboardController : Controller
    {
        private readonly ApplicationDbContext _context;
        private const int PageSize = 6;

        public StudentDashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ── Auth helper ──────────────────────────────────────
        private int? GetStudentId()
        {
            var id = HttpContext.Session.GetString("UserId");
            var type = HttpContext.Session.GetString("UserType");
            if (id == null || type != "Student") return null;
            return int.Parse(id);
        }
        public IActionResult Profile()
        {
            return RedirectToAction("Index", "Profile");
        }

        // ── GET: My Jobs ─────────────────────────────────────────────
        public IActionResult MyJobs(int page = 1)
        {
            var studentId = GetStudentId();
            if (studentId == null)
                return RedirectToAction("Login", "Home",
                       new { userType = "Student" });

            var student = _context.Students.Find(studentId);
            if (student == null)
                return RedirectToAction("Login", "Home");

            const int pageSize = 6;

            var query = _context.JobApplications
                .Include(a => a.JobPosting)
                    .ThenInclude(j => j!.Employer)
                .Where(a => a.StudentId == studentId)
                .OrderByDescending(a => a.AppliedAt);

            int total = query.Count();
            int totalPages = (int)Math.Ceiling(total / (double)pageSize);

            var logoColors = new[]
            {
        "#4285F4","#EA4335","#34A853","#FBBC05",
        "#0077b5","#FF6B35","#7B2FBE","#00B4D8"
    };
            var rnd = new Random();

            var apps = query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList()
                .Select(a => new MyJobCardViewModel
                {
                    ApplicationId = a.Id,
                    JobId = a.JobPostingId,
                    JobTitle = a.JobPosting?.JobTitle ?? "Unknown Position",
                    SalaryDetails = a.JobPosting?.SalaryDetails,
                    CompanyName = a.JobPosting?.CompanyName
                                    ?? a.JobPosting?.Employer?.CompanyName
                                    ?? "Company",
                    Location = a.JobPosting?.Location,
                    AppliedAt = a.AppliedAt,
                    Status = a.Status,
                    LogoColor = logoColors[rnd.Next(logoColors.Length)]
                }).ToList();

            var vm = new MyJobsViewModel
            {
                Student = student,
                Applications = apps,
                TotalApplications = total,
                CurrentPage = page,
                TotalPages = totalPages
            };

            return View(vm);
        }
        // ── GET: /StudentDashboard/Index ─────────────────────
        public IActionResult Index(JobFilterModel filter)
        {
            var studentId = GetStudentId();
            if (studentId == null)
                return RedirectToAction("Login", "Home",
                       new { userType = "Student" });

            var student = _context.Students.FirstOrDefault(s => s.Id == studentId);
            if (student == null)
                return RedirectToAction("Login", "Home");

            // Base query — active jobs only
            var query = _context.JobPostings
                .Include(j => j.Employer)
                .Where(j => j.IsActive)
                .AsQueryable();

            // ── Search ───────────────────────────────────────
            if (!string.IsNullOrWhiteSpace(filter.SearchQuery))
            {
                var q = filter.SearchQuery.ToLower();
                query = query.Where(j =>
                    j.JobTitle.ToLower().Contains(q) ||
                    (j.CompanyName != null && j.CompanyName.ToLower().Contains(q)) ||
                    (j.JobDescription != null && j.JobDescription.ToLower().Contains(q)) ||
                    (j.Location != null && j.Location.ToLower().Contains(q)));
            }

            // ── Filters ──────────────────────────────────────
            if (filter.JobTypes.Any())
                query = query.Where(j => j.JobType != null &&
                                         filter.JobTypes.Contains(j.JobType));

            if (filter.Locations.Any())
                query = query.Where(j => j.Location != null &&
                                         filter.Locations.Contains(j.Location));

            if (filter.Industries.Any())
                query = query.Where(j => j.Employer != null &&
                                         j.Employer.Industry != null &&
                                         filter.Industries.Contains(j.Employer.Industry));

            // ── Sort ─────────────────────────────────────────
            query = filter.SortBy switch
            {
                "Newest" => query.OrderByDescending(j => j.CreatedAt),
                "Deadline" => query.OrderBy(j => j.Deadline),
                "Salary" => query.OrderByDescending(j => j.SalaryDetails),
                _ => query.OrderByDescending(j => j.CreatedAt) // Relevancy
            };

            int total = query.Count();
            int totalPages = (int)Math.Ceiling(total / (double)PageSize);

            var jobs = query
                .Skip((filter.Page - 1) * PageSize)
                .Take(PageSize)
                .ToList();

            // Applied job IDs for this student
            var appliedIds = _context.JobApplications
                .Where(a => a.StudentId == studentId)
                .Select(a => a.JobPostingId)
                .ToHashSet();

            // Filter options from DB
            var allLocations = _context.JobPostings
                .Where(j => j.IsActive && j.Location != null)
                .Select(j => j.Location!)
                .Distinct().ToList();

            var allIndustries = _context.Employers
                .Where(e => e.Industry != null)
                .Select(e => e.Industry!)
                .Distinct().ToList();

            var logoColors = new[] {
                "#4285F4","#EA4335","#34A853","#FBBC05",
                "#0077b5","#FF6B35","#7B2FBE","#00B4D8"
            };
            var rnd = new Random();

            var vm = new StudentDashboardViewModel
            {
                Student = student,
                TotalJobs = total,
                TotalPages = totalPages,
                CurrentPage = filter.Page,
                SearchQuery = filter.SearchQuery,
                SelectedJobTypes = filter.JobTypes,
                SelectedLocations = filter.Locations,
                SelectedIndustries = filter.Industries,
                SortBy = filter.SortBy,
                AllLocations = allLocations,
                AllIndustries = allIndustries,
                Jobs = jobs.Select(j => new JobCardViewModel
                {
                    JobId = j.Id,
                    JobTitle = j.JobTitle,
                    CompanyName = j.CompanyName ?? j.Employer?.CompanyName ?? "Company",
                    Location = j.Location,
                    JobType = j.JobType,
                    SalaryDetails = j.SalaryDetails,
                    Industry = j.Employer?.Industry,
                    Deadline = j.Deadline,
                    LogoColor = logoColors[rnd.Next(logoColors.Length)],
                    AlreadyApplied = appliedIds.Contains(j.Id)
                }).ToList()
            };

            return View(vm);
        }

        // ── GET: Job Detail ──────────────────────────────────
        public IActionResult JobDetail(int id)
        {
            var studentId = GetStudentId();
            if (studentId == null)
                return RedirectToAction("Login", "Home",
                       new { userType = "Student" });

            var job = _context.JobPostings
                .Include(j => j.Employer)
                .FirstOrDefault(j => j.Id == id && j.IsActive);

            if (job == null) return NotFound();

            var alreadyApplied = _context.JobApplications
                .Any(a => a.StudentId == studentId && a.JobPostingId == id);

            ViewBag.AlreadyApplied = alreadyApplied;
            return View(job);
        }

        // ── POST: Apply Now ──────────────────────────────────
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Apply(int jobId, IFormFile? resumeFile)
        {
            var studentId = GetStudentId();
            if (studentId == null) return Unauthorized();

            // Prevent duplicate
            if (_context.JobApplications.Any(a =>
                    a.StudentId == studentId && a.JobPostingId == jobId))
                return Ok(new { success = false, message = "Already applied." });

            byte[]? fileBytes = null;
            string? fileName = null;
            string? resumeText = null;

            if (resumeFile != null && resumeFile.Length > 0)
            {
                fileName = resumeFile.FileName;
                using var ms = new MemoryStream();
                await resumeFile.CopyToAsync(ms);
                fileBytes = ms.ToArray();
                resumeText = fileName; // extend with actual text extraction if needed
            }

            var application = new JobApplication
            {
                JobPostingId = jobId,
                StudentId = studentId.Value,
                ResumeFile = fileBytes,
                ResumeFileName = fileName,
                ResumeText = resumeText,
                Status = "Pending"
            };

            _context.JobApplications.Add(application);
            await _context.SaveChangesAsync();

            return Ok(new { success = true, message = "Application submitted!" });
        }
      

        // ── Logout ───────────────────────────────────────────
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }
    }
}
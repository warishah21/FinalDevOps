
using finalproject.Data;
using finalproject.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace finalproject.Controllers
{
    public class ProfileController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProfileController(ApplicationDbContext context)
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

        // ── GET: Profile ─────────────────────────────────────
        public IActionResult Index()
        {
            var studentId = GetStudentId();
            if (studentId == null)
                return RedirectToAction("Login", "Home",
                       new { userType = "Student" });

            var student = _context.Students.Find(studentId);
            if (student == null) return RedirectToAction("Login", "Home");

            var profile = _context.StudentProfiles
                .Include(p => p.WorkExperiences.OrderByDescending(w => w.StartDate))
                .Include(p => p.Certifications.OrderByDescending(c => c.DateIssued))
                .Include(p => p.PastJobs.OrderByDescending(j => j.StartDate))
                .FirstOrDefault(p => p.StudentId == studentId);

            // Auto-create profile if first visit
            if (profile == null)
            {
                profile = new StudentProfile
                {
                    StudentId = studentId.Value,
                    University = null,
                    AcademicYear = null
                };
                _context.StudentProfiles.Add(profile);
                _context.SaveChanges();
            }

            var vm = new StudentProfileViewModel
            {
                ProfileId = profile.Id,
                FullName = student.FullName,
                Email = student.Email,
                University = profile.University,
                Major = profile.Major,
                AcademicYear = profile.AcademicYear,
                Phone = profile.Phone,
                LinkedInUrl = profile.LinkedInUrl,
                PortfolioUrl = profile.PortfolioUrl,
                PersonalSummary = profile.PersonalSummary,
                PhotoUrl = profile.PhotoUrl,
                WorkExperiences = profile.WorkExperiences.ToList(),
                Certifications = profile.Certifications.ToList(),
                PastJobs = profile.PastJobs.ToList()
            };

            return View(vm);
        }

        // ── POST: Save Basic Profile ──────────────────────────
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveProfile(StudentProfileViewModel model)
        {
            var studentId = GetStudentId();
            if (studentId == null) return Unauthorized();

            var profile = _context.StudentProfiles
                          .FirstOrDefault(p => p.StudentId == studentId);
            if (profile == null) return NotFound();

            profile.University = model.University;
            profile.Major = model.Major;
            profile.AcademicYear = model.AcademicYear;
            profile.Phone = model.Phone;
            profile.LinkedInUrl = model.LinkedInUrl;
            profile.PortfolioUrl = model.PortfolioUrl;
            profile.PersonalSummary = model.PersonalSummary;
            profile.UpdatedAt = DateTime.UtcNow;

            // Photo upload
            if (model.PhotoFile != null && model.PhotoFile.Length > 0)
            {
                var uploads = Path.Combine(Directory.GetCurrentDirectory(),
                                           "wwwroot", "uploads", "photos");
                Directory.CreateDirectory(uploads);
                var fileName = $"{studentId}_{Guid.NewGuid()}{Path.GetExtension(model.PhotoFile.FileName)}";
                var path = Path.Combine(uploads, fileName);
                using var stream = new FileStream(path, FileMode.Create);
                await model.PhotoFile.CopyToAsync(stream);
                profile.PhotoUrl = $"/uploads/photos/{fileName}";
            }

            // Also update student name if changed
            var student = _context.Students.Find(studentId);
            if (student != null) student.AcademicYear = model.AcademicYear ?? student.AcademicYear;

            _context.SaveChanges();
            TempData["ProfileSuccess"] = "Profile saved successfully!";
            return RedirectToAction("Index");
        }

        // ── POST: Add/Edit Work Experience ────────────────────
        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult SaveExperience(AddExperienceViewModel model)
        {
            var studentId = GetStudentId();
            if (studentId == null) return Unauthorized();

            var profile = _context.StudentProfiles
                          .FirstOrDefault(p => p.StudentId == studentId);
            if (profile == null) return NotFound();

            if (model.Id.HasValue && model.Id > 0)
            {
                // Edit existing
                var exp = _context.WorkExperiences
                          .FirstOrDefault(e => e.Id == model.Id
                                             && e.StudentProfileId == profile.Id);
                if (exp != null)
                {
                    exp.JobTitle = model.JobTitle;
                    exp.CompanyName = model.CompanyName;
                    exp.Location = model.Location;
                    exp.StartDate = model.StartDate;
                    exp.EndDate = model.IsCurrent ? null : model.EndDate;
                    exp.IsCurrent = model.IsCurrent;
                    exp.Description = model.Description;
                }
            }
            else
            {
                // Add new
                _context.WorkExperiences.Add(new WorkExperience
                {
                    StudentProfileId = profile.Id,
                    JobTitle = model.JobTitle,
                    CompanyName = model.CompanyName,
                    Location = model.Location,
                    StartDate = model.StartDate,
                    EndDate = model.IsCurrent ? null : model.EndDate,
                    IsCurrent = model.IsCurrent,
                    Description = model.Description
                });
            }

            _context.SaveChanges();
            return Ok(new { success = true });
        }

        // ── POST: Delete Work Experience ──────────────────────
        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult DeleteExperience(int id)
        {
            var studentId = GetStudentId();
            if (studentId == null) return Unauthorized();

            var profile = _context.StudentProfiles
                          .FirstOrDefault(p => p.StudentId == studentId);
            var exp = _context.WorkExperiences
                      .FirstOrDefault(e => e.Id == id
                                         && e.StudentProfileId == profile!.Id);
            if (exp != null)
            {
                _context.WorkExperiences.Remove(exp);
                _context.SaveChanges();
            }
            return Ok(new { success = true });
        }

        // ── POST: Add/Edit Certification ──────────────────────
        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult SaveCertification(AddCertificationViewModel model)
        {
            var studentId = GetStudentId();
            if (studentId == null) return Unauthorized();

            var profile = _context.StudentProfiles
                          .FirstOrDefault(p => p.StudentId == studentId);
            if (profile == null) return NotFound();

            if (model.Id.HasValue && model.Id > 0)
            {
                var cert = _context.Certifications
                           .FirstOrDefault(c => c.Id == model.Id
                                              && c.StudentProfileId == profile.Id);
                if (cert != null)
                {
                    cert.CertificationName = model.CertificationName;
                    cert.IssuingOrganization = model.IssuingOrganization;
                    cert.DateIssued = model.DateIssued;
                    cert.CredentialId = model.CredentialId;
                    cert.CertUrl = model.CertUrl;
                }
            }
            else
            {
                _context.Certifications.Add(new Certification
                {
                    StudentProfileId = profile.Id,
                    CertificationName = model.CertificationName,
                    IssuingOrganization = model.IssuingOrganization,
                    DateIssued = model.DateIssued,
                    CredentialId = model.CredentialId,
                    CertUrl = model.CertUrl
                });
            }

            _context.SaveChanges();
            return Ok(new { success = true });
        }

        // ── POST: Delete Certification ────────────────────────
        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult DeleteCertification(int id)
        {
            var studentId = GetStudentId();
            if (studentId == null) return Unauthorized();

            var profile = _context.StudentProfiles
                          .FirstOrDefault(p => p.StudentId == studentId);
            var cert = _context.Certifications
                       .FirstOrDefault(c => c.Id == id
                                          && c.StudentProfileId == profile!.Id);
            if (cert != null)
            {
                _context.Certifications.Remove(cert);
                _context.SaveChanges();
            }
            return Ok(new { success = true });
        }

        // ── POST: Add/Edit Past Job ───────────────────────────
        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult SavePastJob(AddPastJobViewModel model)
        {
            var studentId = GetStudentId();
            if (studentId == null) return Unauthorized();

            var profile = _context.StudentProfiles
                          .FirstOrDefault(p => p.StudentId == studentId);
            if (profile == null) return NotFound();

            if (model.Id.HasValue && model.Id > 0)
            {
                var job = _context.PastJobs
                          .FirstOrDefault(j => j.Id == model.Id
                                             && j.StudentProfileId == profile.Id);
                if (job != null)
                {
                    job.JobTitle = model.JobTitle;
                    job.CompanyName = model.CompanyName;
                    job.StartDate = model.StartDate;
                    job.EndDate = model.EndDate;
                    job.Description = model.Description;
                }
            }
            else
            {
                _context.PastJobs.Add(new PastJob
                {
                    StudentProfileId = profile.Id,
                    JobTitle = model.JobTitle,
                    CompanyName = model.CompanyName,
                    StartDate = model.StartDate,
                    EndDate = model.EndDate,
                    Description = model.Description
                });
            }

            _context.SaveChanges();
            return Ok(new { success = true });
        }

        // ── POST: Delete Past Job ─────────────────────────────
        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult DeletePastJob(int id)
        {
            var studentId = GetStudentId();
            if (studentId == null) return Unauthorized();

            var profile = _context.StudentProfiles
                          .FirstOrDefault(p => p.StudentId == studentId);
            var job = _context.PastJobs
                      .FirstOrDefault(j => j.Id == id
                                         && j.StudentProfileId == profile!.Id);
            if (job != null)
            {
                _context.PastJobs.Remove(job);
                _context.SaveChanges();
            }
            return Ok(new { success = true });
        }
    }
}
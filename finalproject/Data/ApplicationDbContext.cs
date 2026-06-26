using Microsoft.EntityFrameworkCore;
using finalproject.Models;
    
namespace finalproject.Data
{
    public class ApplicationDbContext:DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Student> Students { get; set; }
        public DbSet<Employer> Employers { get; set; }
        public DbSet<JobPosting>    JobPostings { get; set; }
        public DbSet<JobApplication> JobApplications { get; set; }
        public DbSet<StudentProfile> StudentProfiles { get; set; }
        public DbSet<WorkExperience> WorkExperiences { get; set; }
        public DbSet<Certification> Certifications { get; set; }
        public DbSet<PastJob> PastJobs { get; set; }
    }
}

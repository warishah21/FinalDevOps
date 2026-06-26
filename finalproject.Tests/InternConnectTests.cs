using finalproject.Controllers;
using finalproject.Data;
using finalproject.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;
using Xunit;

namespace finalproject.Tests
{
    // ─────────────────────────────────────────────────────────────
    // HELPER — shared in-memory DB factory
    // ─────────────────────────────────────────────────────────────
    public static class TestDbFactory
    {
        public static ApplicationDbContext Create(string dbName)
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: dbName)
                .Options;
            return new ApplicationDbContext(options);
        }

        public static string HashPassword(string password)
        {
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }
    }

    // ─────────────────────────────────────────────────────────────
    // TEST CLASS 1 — Student Model Tests
    // ─────────────────────────────────────────────────────────────
    public class StudentModelTests
    {
        [Fact]
        public void FullName_ShouldCombineFirstAndLastName()
        {
            // Arrange
            var student = new Student
            {
                FirstName    = "Ali",
                LastName     = "Hassan",
                Email        = "ali@test.com",
                PasswordHash = "somehash"
            };

            // Act
            var fullName = student.FullName;

            // Assert
            Assert.Equal("Ali Hassan", fullName);
        }

        [Fact]
        public void Student_CreatedAt_ShouldDefaultToUtcNow()
        {
            // Arrange
            var before  = DateTime.UtcNow.AddSeconds(-1);
            var student = new Student
            {
                FirstName    = "Sara",
                LastName     = "Khan",
                Email        = "sara@test.com",
                PasswordHash = "hash123"
            };
            var after = DateTime.UtcNow.AddSeconds(1);

            // Assert
            Assert.True(student.CreatedAt >= before && student.CreatedAt <= after);
        }

        [Fact]
        public void Student_AcademicYear_IsOptional()
        {
            // Arrange & Act
            var student = new Student
            {
                FirstName    = "Omar",
                LastName     = "Malik",
                Email        = "omar@test.com",
                PasswordHash = "hash"
                // AcademicYear intentionally not set
            };

            // Assert — nullable field should be null by default
            Assert.Null(student.AcademicYear);
        }
    }

    // ─────────────────────────────────────────────────────────────
    // TEST CLASS 2 — Employer Model Tests
    // ─────────────────────────────────────────────────────────────
    public class EmployerModelTests
    {
        [Fact]
        public void Employer_IsProfileComplete_DefaultsToFalse()
        {
            // Arrange & Act
            var employer = new Employer
            {
                CompanyName  = "TechCorp",
                Email        = "hr@techcorp.com",
                PasswordHash = "hash"
            };

            // Assert
            Assert.False(employer.IsProfileComplete);
        }

        [Fact]
        public void Employer_CreatedAt_ShouldDefaultToUtcNow()
        {
            // Arrange
            var before   = DateTime.UtcNow.AddSeconds(-1);
            var employer = new Employer
            {
                CompanyName  = "StartupX",
                Email        = "info@startupx.com",
                PasswordHash = "hash"
            };
            var after = DateTime.UtcNow.AddSeconds(1);

            // Assert
            Assert.True(employer.CreatedAt >= before && employer.CreatedAt <= after);
        }
    }

    // ─────────────────────────────────────────────────────────────
    // TEST CLASS 3 — JobApplication Model Tests
    // ─────────────────────────────────────────────────────────────
    public class JobApplicationModelTests
    {
        [Fact]
        public void JobApplication_Status_DefaultsToPending()
        {
            // Arrange & Act
            var application = new JobApplication
            {
                JobPostingId = 1,
                StudentId    = 1
            };

            // Assert
            Assert.Equal("Pending", application.Status);
        }

        [Fact]
        public void JobApplication_AppliedAt_DefaultsToUtcNow()
        {
            // Arrange
            var before      = DateTime.UtcNow.AddSeconds(-1);
            var application = new JobApplication { JobPostingId = 1, StudentId = 1 };
            var after       = DateTime.UtcNow.AddSeconds(1);

            // Assert
            Assert.True(application.AppliedAt >= before && application.AppliedAt <= after);
        }
    }

    // ─────────────────────────────────────────────────────────────
    // TEST CLASS 4 — JobPosting Model Tests
    // ─────────────────────────────────────────────────────────────
    public class JobPostingModelTests
    {
        [Fact]
        public void JobPosting_IsActive_DefaultsToTrue()
        {
            // Arrange & Act
            var posting = new JobPosting
            {
                EmployerId = 1,
                JobTitle   = "Frontend Intern"
            };

            // Assert
            Assert.True(posting.IsActive);
        }

        [Fact]
        public void JobPosting_Applications_DefaultsToEmptyList()
        {
            // Arrange & Act
            var posting = new JobPosting
            {
                EmployerId = 1,
                JobTitle   = "Backend Intern"
            };

            // Assert
            Assert.NotNull(posting.Applications);
            Assert.Empty(posting.Applications);
        }
    }

    // ─────────────────────────────────────────────────────────────
    // TEST CLASS 5 — HomeController Tests
    // ─────────────────────────────────────────────────────────────
    public class HomeControllerTests
    {
        [Fact]
        public void Index_ReturnsViewResult()
        {
            // Arrange
            using var context    = TestDbFactory.Create("HC_Index");
            var       controller = new HomeController(context);

            // Act
            var result = controller.Index();

            // Assert
            Assert.IsType<ViewResult>(result);
        }

        [Fact]
        public void Login_GET_DefaultUserType_IsStudent()
        {
            // Arrange
            using var context    = TestDbFactory.Create("HC_LoginGet");
            var       controller = new HomeController(context);

            // Act
            var result = controller.Login() as ViewResult;
            var model  = result?.Model as LoginViewModel;

            // Assert
            Assert.NotNull(model);
            Assert.Equal("Student", model.UserType);
        }

        [Fact]
        public void Login_POST_InvalidModelState_ReturnsView()
        {
            // Arrange
            using var context    = TestDbFactory.Create("HC_LoginInvalid");
            var       controller = new HomeController(context);
            controller.ModelState.AddModelError("Email", "Required");

            var model = new LoginViewModel { UserType = "Student" };

            // Act
            var result = controller.Login(model);

            // Assert
            Assert.IsType<ViewResult>(result);
        }

        [Fact]
        public void Login_POST_WrongPassword_ReturnsViewWithError()
        {
            // Arrange
            using var context = TestDbFactory.Create("HC_LoginWrongPw");

            // Seed a student
            context.Students.Add(new Student
            {
                FirstName    = "Test",
                LastName     = "User",
                Email        = "test@student.com",
                PasswordHash = TestDbFactory.HashPassword("correctpassword")
            });
            context.SaveChanges();

            var controller = new HomeController(context);

            // Set up fake HttpContext for Session
            var httpContext = new DefaultHttpContext();
            httpContext.Session = new TestSession();
            controller.ControllerContext = new ControllerContext
            {
                HttpContext = httpContext
            };

            var model = new LoginViewModel
            {
                Email    = "test@student.com",
                Password = "wrongpassword",
                UserType = "Student"
            };

            // Act
            var result = controller.Login(model) as ViewResult;

            // Assert
            Assert.NotNull(result);
            Assert.False(controller.ModelState.IsValid);
        }
    }

    // ─────────────────────────────────────────────────────────────
    // TEST CLASS 6 — StudentSignUpController Tests
    // ─────────────────────────────────────────────────────────────
    public class StudentSignUpControllerTests
    {
        [Fact]
        public void Index_GET_ReturnsViewWithEmptyModel()
        {
            // Arrange
            using var context    = TestDbFactory.Create("SSU_GetIndex");
            var       controller = new StudentSignUpController(context);

            // Act
            var result = controller.Index() as ViewResult;

            // Assert
            Assert.NotNull(result);
            Assert.IsType<StudentSignUpViewModel>(result.Model);
        }

        [Fact]
        public void Index_POST_DuplicateEmail_ReturnsViewWithError()
        {
            // Arrange
            using var context = TestDbFactory.Create("SSU_DuplicateEmail");

            // Seed existing student
            context.Students.Add(new Student
            {
                FirstName    = "Existing",
                LastName     = "User",
                Email        = "existing@test.com",
                PasswordHash = "hash"
            });
            context.SaveChanges();

            var controller = new StudentSignUpController(context);

            // Set up fake HttpContext for Session
            var httpContext = new DefaultHttpContext();
            httpContext.Session = new TestSession();
            controller.ControllerContext = new ControllerContext
            {
                HttpContext = httpContext
            };

            var model = new StudentSignUpViewModel
            {
                FirstName       = "New",
                LastName        = "User",
                Email           = "existing@test.com",  // same email
                Password        = "password123",
                ConfirmPassword = "password123",
                AcademicYear    = "2nd Year"
            };

            // Act
            var result = controller.Index(model) as ViewResult;

            // Assert — should return view with email error
            Assert.NotNull(result);
            Assert.True(controller.ModelState.ContainsKey("Email"));
        }
    }


    public class TestSession : ISession
    {
        private readonly Dictionary<string, byte[]> _store = new();

        public bool IsAvailable => true;
        public string Id => "test-session";
        public IEnumerable<string> Keys => _store.Keys;

        public void Clear() => _store.Clear();
        public Task CommitAsync(CancellationToken ct = default) => Task.CompletedTask;
        public Task LoadAsync(CancellationToken ct = default) => Task.CompletedTask;
        public void Remove(string key) => _store.Remove(key);
        public void Set(string key, byte[] value) => _store[key] = value;
        public bool TryGetValue(string key, out byte[] value) => _store.TryGetValue(key, out value!);
    }
}
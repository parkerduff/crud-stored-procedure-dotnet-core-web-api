using CRUDStoredProcedure.Interface;
using CRUDStoredProcedure.Models;
using CRUDStoredProcedure.Repository;
using CRUDStoredProcedure.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.ComponentModel.DataAnnotations;
using System.Data.SqlClient;
using Xunit;

namespace CRUDStoredProcedure.Tests
{
    public class StudentRepositoryTests : IDisposable
    {
        private readonly IStudent _studentRepository;
        private readonly IConfiguration _configuration;
        private readonly string _connectionString;

        public StudentRepositoryTests()
        {
            _configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json")
                .Build();

            _connectionString = _configuration.GetConnectionString("dbConnection");

            var loggerFactory = LoggerFactory.Create(builder => builder.AddConsole());
            var logger = loggerFactory.CreateLogger<StudentRepository>();
            var validationService = new StudentValidationService(_configuration);

            _studentRepository = new StudentRepository(_configuration, logger, validationService);
        }

        public void Dispose()
        {
        }

        [Fact]
        public void GetStudentDetails_ReturnsAllStudents_WithCalculatedFields()
        {
            var students = _studentRepository.GetStudentDetails();

            Assert.NotNull(students);
            Assert.NotEmpty(students);
        }

        [Fact]
        public void GetStudentData_ReturnsStudentById_WithEnrichedData()
        {
            var existingStudentId = 1;
            
            var student = _studentRepository.GetStudentData(existingStudentId);

            Assert.NotNull(student);
            Assert.Equal(existingStudentId, student.Id);
            Assert.NotNull(student.Name);
            Assert.NotNull(student.Email);
        }

        [Fact]
        public void AddStudent_ValidStudent_SuccessfullyAdded()
        {
            var newStudent = new Student
            {
                Id = 200,
                Name = "Test Student Valid",
                Email = $"test.valid.{Guid.NewGuid()}@test.com",
                Password = "testpass123",
                DateofBirth = DateTime.Now.AddYears(-20).ToString("yyyy-MM-dd"),
                DateofJoining = DateTime.Now.ToString("yyyy-MM-dd")
            };

            var exception = Record.Exception(() => _studentRepository.AddStudent(newStudent));

            Assert.Null(exception);

            CleanupStudent(newStudent.Id);
        }

        [Fact]
        public void AddStudent_Under16YearsOld_ThrowsException()
        {
            var youngStudent = new Student
            {
                Id = 201,
                Name = "Too Young Student",
                Email = $"too.young.{Guid.NewGuid()}@test.com",
                Password = "testpass123",
                DateofBirth = DateTime.Now.AddYears(-15).ToString("yyyy-MM-dd"),
                DateofJoining = DateTime.Now.ToString("yyyy-MM-dd")
            };

            var exception = Assert.Throws<ValidationException>(() => _studentRepository.AddStudent(youngStudent));

            Assert.Contains("Student must be at least 16 years old", exception.Message);
        }

        [Fact]
        public void AddStudent_DuplicateEmail_ThrowsException()
        {
            var student1 = new Student
            {
                Id = 202,
                Name = "First Student",
                Email = $"duplicate.test.{Guid.NewGuid()}@test.com",
                Password = "testpass123",
                DateofBirth = DateTime.Now.AddYears(-20).ToString("yyyy-MM-dd"),
                DateofJoining = DateTime.Now.ToString("yyyy-MM-dd")
            };

            _studentRepository.AddStudent(student1);

            var student2 = new Student
            {
                Id = 203,
                Name = "Second Student",
                Email = student1.Email,
                Password = "testpass456",
                DateofBirth = DateTime.Now.AddYears(-22).ToString("yyyy-MM-dd"),
                DateofJoining = DateTime.Now.ToString("yyyy-MM-dd")
            };

            var exception = Assert.Throws<ValidationException>(() => _studentRepository.AddStudent(student2));

            Assert.Contains("Email already exists", exception.Message);

            CleanupStudent(student1.Id);
        }

        [Fact]
        public void AddStudent_FutureJoiningDate_ThrowsException()
        {
            var futureStudent = new Student
            {
                Id = 204,
                Name = "Future Student",
                Email = $"future.student.{Guid.NewGuid()}@test.com",
                Password = "testpass123",
                DateofBirth = DateTime.Now.AddYears(-20).ToString("yyyy-MM-dd"),
                DateofJoining = DateTime.Now.AddDays(10).ToString("yyyy-MM-dd")
            };

            var exception = Assert.Throws<ValidationException>(() => _studentRepository.AddStudent(futureStudent));

            Assert.Contains("Date of joining cannot be in the future", exception.Message);
        }

        [Fact]
        public void UpdateStudent_ValidUpdate_SuccessfullyUpdated()
        {
            var student = new Student
            {
                Id = 205,
                Name = "Update Test Student",
                Email = $"update.test.{Guid.NewGuid()}@test.com",
                Password = "testpass123",
                DateofBirth = DateTime.Now.AddYears(-20).ToString("yyyy-MM-dd"),
                DateofJoining = DateTime.Now.AddDays(-10).ToString("yyyy-MM-dd")
            };

            _studentRepository.AddStudent(student);

            student.Name = "Updated Name";
            student.Password = "newpass456";

            var exception = Record.Exception(() => _studentRepository.UpdateStudentDetails(student));

            Assert.Null(exception);

            CleanupStudent(student.Id);
        }

        [Fact]
        public void UpdateStudent_Under16YearsOld_ThrowsException()
        {
            var student = new Student
            {
                Id = 206,
                Name = "Update Age Test",
                Email = $"update.age.{Guid.NewGuid()}@test.com",
                Password = "testpass123",
                DateofBirth = DateTime.Now.AddYears(-20).ToString("yyyy-MM-dd"),
                DateofJoining = DateTime.Now.AddDays(-10).ToString("yyyy-MM-dd")
            };

            _studentRepository.AddStudent(student);

            student.DateofBirth = DateTime.Now.AddYears(-15).ToString("yyyy-MM-dd");

            var exception = Assert.Throws<ValidationException>(() => _studentRepository.UpdateStudentDetails(student));

            Assert.Contains("Student must be at least 16 years old", exception.Message);

            CleanupStudent(student.Id);
        }

        [Fact]
        public void UpdateStudent_DuplicateEmail_ThrowsException()
        {
            var student1 = new Student
            {
                Id = 207,
                Name = "Student One",
                Email = $"student1.{Guid.NewGuid()}@test.com",
                Password = "testpass123",
                DateofBirth = DateTime.Now.AddYears(-20).ToString("yyyy-MM-dd"),
                DateofJoining = DateTime.Now.AddDays(-10).ToString("yyyy-MM-dd")
            };

            var student2 = new Student
            {
                Id = 208,
                Name = "Student Two",
                Email = $"student2.{Guid.NewGuid()}@test.com",
                Password = "testpass456",
                DateofBirth = DateTime.Now.AddYears(-22).ToString("yyyy-MM-dd"),
                DateofJoining = DateTime.Now.AddDays(-10).ToString("yyyy-MM-dd")
            };

            _studentRepository.AddStudent(student1);
            _studentRepository.AddStudent(student2);

            student2.Email = student1.Email;

            var exception = Assert.Throws<ValidationException>(() => _studentRepository.UpdateStudentDetails(student2));

            Assert.Contains("Email already exists for another student", exception.Message);

            CleanupStudent(student1.Id);
            CleanupStudent(student2.Id);
        }

        [Fact]
        public void UpdateStudent_ChangeJoiningDateAfter30Days_ThrowsException()
        {
            var student = new Student
            {
                Id = 209,
                Name = "Old Student",
                Email = $"old.student.{Guid.NewGuid()}@test.com",
                Password = "testpass123",
                DateofBirth = DateTime.Now.AddYears(-25).ToString("yyyy-MM-dd"),
                DateofJoining = DateTime.Now.AddDays(-35).ToString("yyyy-MM-dd")
            };

            _studentRepository.AddStudent(student);

            student.DateofJoining = DateTime.Now.AddDays(-40).ToString("yyyy-MM-dd");

            var exception = Assert.Throws<ValidationException>(() => _studentRepository.UpdateStudentDetails(student));

            Assert.Contains("Cannot modify joining date for students enrolled more than 30 days ago", exception.Message);

            CleanupStudent(student.Id);
        }

        [Fact]
        public void UpdateStudent_ChangeJoiningDateWithin30Days_Success()
        {
            var originalJoiningDate = DateTime.Now.AddDays(-15).ToString("yyyy-MM-dd");
            var student = new Student
            {
                Id = 210,
                Name = "Recent Student",
                Email = $"recent.student.{Guid.NewGuid()}@test.com",
                Password = "testpass123",
                DateofBirth = DateTime.Now.AddYears(-20).ToString("yyyy-MM-dd"),
                DateofJoining = originalJoiningDate
            };

            _studentRepository.AddStudent(student);

            student.DateofJoining = DateTime.Now.AddDays(-20).ToString("yyyy-MM-dd");

            var exception = Record.Exception(() => _studentRepository.UpdateStudentDetails(student));

            Assert.Null(exception);

            CleanupStudent(student.Id);
        }

        [Fact]
        public void DeleteStudent_Within7Days_ThrowsException()
        {
            var recentStudent = new Student
            {
                Id = 211,
                Name = "Very Recent Student",
                Email = $"very.recent.{Guid.NewGuid()}@test.com",
                Password = "testpass123",
                DateofBirth = DateTime.Now.AddYears(-20).ToString("yyyy-MM-dd"),
                DateofJoining = DateTime.Now.AddDays(-3).ToString("yyyy-MM-dd")
            };

            _studentRepository.AddStudent(recentStudent);

            var exception = Assert.Throws<ValidationException>(() => _studentRepository.DeleteStudent(recentStudent.Id));

            Assert.Contains("Cannot delete students who joined within the last 7 days", exception.Message);

            CleanupStudent(recentStudent.Id);
        }

        [Fact]
        public void DeleteStudent_After7Days_SuccessfullyDeleted()
        {
            var oldStudent = new Student
            {
                Id = 212,
                Name = "Old Enough Student",
                Email = $"old.enough.{Guid.NewGuid()}@test.com",
                Password = "testpass123",
                DateofBirth = DateTime.Now.AddYears(-20).ToString("yyyy-MM-dd"),
                DateofJoining = DateTime.Now.AddDays(-10).ToString("yyyy-MM-dd")
            };

            _studentRepository.AddStudent(oldStudent);

            var exception = Record.Exception(() => _studentRepository.DeleteStudent(oldStudent.Id));

            Assert.Null(exception);
        }

        private void CleanupStudent(int studentId)
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    using (var command = new SqlCommand($"DELETE FROM StudentDetails WHERE Id = {studentId}", connection))
                    {
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch
            {
            }
        }
    }
}

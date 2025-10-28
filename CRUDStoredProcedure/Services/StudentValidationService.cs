using CRUDStoredProcedure.Models;
using System.ComponentModel.DataAnnotations;
using System.Data.SqlClient;

namespace CRUDStoredProcedure.Services
{
    public class StudentValidationService
    {
        private readonly IConfiguration _configuration;
        private readonly string _connectionString;

        public StudentValidationService(IConfiguration configuration)
        {
            _configuration = configuration;
            _connectionString = configuration.GetSection("ConnectionStrings").GetSection("dbConnection").Value;
        }

        public void ValidateForAdd(Student student)
        {
            ValidateAge(student.DateofBirth);
            ValidateEmailUniqueness(student.Email);
            ValidateFutureJoiningDate(student.DateofJoining);
        }

        public void ValidateForUpdate(Student student, Student existingStudent)
        {
            ValidateAge(student.DateofBirth);
            ValidateEmailUniquenessForUpdate(student.Email, student.Id);
            ValidateJoiningDateLock(existingStudent.DateofJoining, student.DateofJoining);
        }

        public void ValidateForDelete(Student student)
        {
            ValidateDeleteProtection(student.DateofJoining);
        }

        private void ValidateAge(string dateOfBirthStr)
        {
            if (!DateTime.TryParse(dateOfBirthStr, out DateTime dateOfBirth))
            {
                throw new ValidationException("Invalid date of birth format");
            }

            var age = DateTime.Now.Year - dateOfBirth.Year;
            if (DateTime.Now < dateOfBirth.AddYears(age))
            {
                age--;
            }

            if (age < 16)
            {
                throw new ValidationException("Student must be at least 16 years old to enroll");
            }
        }

        private void ValidateEmailUniqueness(string email)
        {
            using var connection = new SqlConnection(_connectionString);
            connection.Open();
            using var command = new SqlCommand("SELECT COUNT(*) FROM StudentDetails WHERE Email = @Email", connection);
            command.Parameters.AddWithValue("@Email", email);
            var count = (int)command.ExecuteScalar();

            if (count > 0)
            {
                throw new ValidationException("Email already exists in the system");
            }
        }

        private void ValidateEmailUniquenessForUpdate(string email, int studentId)
        {
            using var connection = new SqlConnection(_connectionString);
            connection.Open();
            using var command = new SqlCommand("SELECT COUNT(*) FROM StudentDetails WHERE Email = @Email AND Id != @Id", connection);
            command.Parameters.AddWithValue("@Email", email);
            command.Parameters.AddWithValue("@Id", studentId);
            var count = (int)command.ExecuteScalar();

            if (count > 0)
            {
                throw new ValidationException("Email already exists for another student");
            }
        }

        private void ValidateFutureJoiningDate(string dateOfJoiningStr)
        {
            if (!DateTime.TryParse(dateOfJoiningStr, out DateTime dateOfJoining))
            {
                throw new ValidationException("Invalid date of joining format");
            }

            if (dateOfJoining > DateTime.Now)
            {
                throw new ValidationException("Date of joining cannot be in the future");
            }
        }

        private void ValidateJoiningDateLock(string currentDateOfJoiningStr, string newDateOfJoiningStr)
        {
            if (!DateTime.TryParse(currentDateOfJoiningStr, out DateTime currentDateOfJoining))
            {
                throw new ValidationException("Invalid current date of joining format");
            }

            if (!DateTime.TryParse(newDateOfJoiningStr, out DateTime newDateOfJoining))
            {
                throw new ValidationException("Invalid new date of joining format");
            }

            if (currentDateOfJoining.Date != newDateOfJoining.Date)
            {
                var daysSinceJoining = (DateTime.Now - currentDateOfJoining).Days;
                if (daysSinceJoining > 30)
                {
                    throw new ValidationException("Cannot modify joining date for students enrolled more than 30 days ago");
                }
            }
        }

        private void ValidateDeleteProtection(string dateOfJoiningStr)
        {
            if (!DateTime.TryParse(dateOfJoiningStr, out DateTime dateOfJoining))
            {
                throw new ValidationException("Invalid date of joining format");
            }

            var daysSinceJoining = (DateTime.Now - dateOfJoining).Days;
            if (daysSinceJoining < 7)
            {
                throw new ValidationException("Cannot delete students who joined within the last 7 days");
            }
        }
    }
}

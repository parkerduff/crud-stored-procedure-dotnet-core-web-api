using System.Data.SqlClient;
using Dapper;

namespace CRUDStoredProcedure.Services
{
    public class StudentService
    {
        private readonly string _connectionString;

        public StudentService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("dbConnection");
        }

        private int CalculateAge(DateTime dateOfBirth)
        {
            return (int)((DateTime.Now - dateOfBirth).TotalDays / 365.25);
        }

        private DateTime ParseDateString(string dateString)
        {
            return DateTime.Parse(dateString);
        }

        public void ValidateAge(string dateOfBirthStr)
        {
            var dateOfBirth = ParseDateString(dateOfBirthStr);
            if (CalculateAge(dateOfBirth) < 16)
                throw new InvalidOperationException("Student must be at least 16 years old to enroll");
        }

        public async Task ValidateEmailUniqueness(string email, int? excludeId = null)
        {
            using var connection = new SqlConnection(_connectionString);
            var query = "SELECT COUNT(*) FROM StudentDetails WHERE Email = @Email";
            if (excludeId.HasValue)
                query += " AND Id != @ExcludeId";

            var count = await connection.ExecuteScalarAsync<int>(query, 
                new { Email = email, ExcludeId = excludeId });

            if (count > 0)
            {
                if (excludeId.HasValue)
                    throw new InvalidOperationException("Email already exists for another student");
                else
                    throw new InvalidOperationException("Email already exists in the system");
            }
        }

        public void ValidateDateOfJoining(string dateOfJoiningStr)
        {
            var dateOfJoining = ParseDateString(dateOfJoiningStr);
            if (dateOfJoining > DateTime.Now)
                throw new InvalidOperationException("Date of joining cannot be in the future");
        }

        public async Task ValidateJoiningDateLock(int studentId, string newJoiningDateStr)
        {
            using var connection = new SqlConnection(_connectionString);
            var currentDateStr = await connection.ExecuteScalarAsync<string>(
                "SELECT DateofJoining FROM StudentDetails WHERE Id = @Id", 
                new { Id = studentId });

            if (currentDateStr != null && currentDateStr != newJoiningDateStr)
            {
                var currentDate = ParseDateString(currentDateStr);
                var daysSince = (DateTime.Now - currentDate).Days;
                if (daysSince > 30)
                    throw new InvalidOperationException("Cannot modify joining date for students enrolled more than 30 days ago");
            }
        }

        public async Task ValidateDeleteProtection(int studentId)
        {
            using var connection = new SqlConnection(_connectionString);
            var joiningDateStr = await connection.ExecuteScalarAsync<string>(
                "SELECT DateofJoining FROM StudentDetails WHERE Id = @Id", 
                new { Id = studentId });

            if (joiningDateStr != null)
            {
                var joiningDate = ParseDateString(joiningDateStr);
                if ((DateTime.Now - joiningDate).Days < 7)
                    throw new InvalidOperationException("Cannot delete students who joined within the last 7 days");
            }
        }
    }
}

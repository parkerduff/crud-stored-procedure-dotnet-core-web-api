﻿using CRUDStoredProcedure.Interface;
using CRUDStoredProcedure.Models;
using Dapper;
using System.Data;
using System.Data.SqlClient;

namespace CRUDStoredProcedure.Repository
{
    public class StudentRepository : IStudent
    {
        private readonly IConfiguration configuration;
        private readonly ILogger<StudentRepository> _logger;
        private readonly bool useDapper = true;
        private readonly string dbConnection;

        public StudentRepository(IConfiguration iConfig, ILogger<StudentRepository> logger)
        {
            configuration = iConfig;
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            dbConnection = configuration.GetSection("ConnectionStrings").GetSection("dbConnection").Value;
        }

        private void ValidateAge(string dateofBirth, SqlConnection connection)
        {
            if (string.IsNullOrEmpty(dateofBirth)) return;
            
            DateTime birthDate = DateTime.Parse(dateofBirth);
            int age = DateTime.Now.Year - birthDate.Year;
            
            if (age < 16)
            {
                using var cmd = new SqlCommand("RAISERROR('Student must be at least 16 years old to enroll', 16, 1)", connection);
                cmd.ExecuteNonQuery();
            }
        }

        private void ValidateEmailUniqueness(string email, int? excludeId, SqlConnection connection)
        {
            string query = excludeId.HasValue 
                ? "SELECT COUNT(*) FROM StudentDetails WHERE Email = @Email AND Id != @Id"
                : "SELECT COUNT(*) FROM StudentDetails WHERE Email = @Email";
            
            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Email", email);
            if (excludeId.HasValue)
            {
                command.Parameters.AddWithValue("@Id", excludeId.Value);
            }
            
            int count = (int)command.ExecuteScalar();
            if (count > 0)
            {
                string message = excludeId.HasValue 
                    ? "Email already exists for another student" 
                    : "Email already exists in the system";
                using var cmd = new SqlCommand($"RAISERROR('{message}', 16, 1)", connection);
                cmd.ExecuteNonQuery();
            }
        }

        private void ValidateFutureJoiningDate(string dateofJoining, SqlConnection connection)
        {
            if (string.IsNullOrEmpty(dateofJoining)) return;
            
            DateTime joiningDate = DateTime.Parse(dateofJoining);
            if (joiningDate > DateTime.Now)
            {
                using var cmd = new SqlCommand("RAISERROR('Date of joining cannot be in the future', 16, 1)", connection);
                cmd.ExecuteNonQuery();
            }
        }

        private void ValidateJoiningDateModification(int id, string newDateofJoining, SqlConnection connection)
        {
            string query = "SELECT DateofJoining FROM StudentDetails WHERE Id = @Id";
            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Id", id);
            
            var result = command.ExecuteScalar();
            if (result != null && result != DBNull.Value)
            {
                DateTime currentDate = Convert.ToDateTime(result);
                DateTime newDate = DateTime.Parse(newDateofJoining);
                
                if (currentDate != newDate)
                {
                    int daysSinceJoining = (DateTime.Now - currentDate).Days;
                    if (daysSinceJoining > 30)
                    {
                        using var cmd = new SqlCommand("RAISERROR('Cannot modify joining date for students enrolled more than 30 days ago', 16, 1)", connection);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
        }

        private void ValidateDeleteRestriction(int id, SqlConnection connection)
        {
            string query = "SELECT DateofJoining FROM StudentDetails WHERE Id = @Id";
            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Id", id);
            
            var result = command.ExecuteScalar();
            if (result != null && result != DBNull.Value)
            {
                DateTime joiningDate = Convert.ToDateTime(result);
                int daysSinceJoining = (DateTime.Now - joiningDate).Days;
                
                if (daysSinceJoining < 7)
                {
                    using var cmd = new SqlCommand("RAISERROR('Cannot delete students who joined within the last 7 days', 16, 1)", connection);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private int CalculateAge(DateTime dateofBirth)
        {
            return DateTime.Now.Year - dateofBirth.Year;
        }

        private string CalculateAgeCategory(int age)
        {
            return age >= 18 ? "Adult" : "Minor";
        }

        private int CalculateDaysSinceJoining(DateTime dateofJoining)
        {
            return (DateTime.Now - dateofJoining).Days;
        }

        private string CalculateEnrollmentStatus(int daysSinceJoining)
        {
            if (daysSinceJoining < 30) return "New";
            if (daysSinceJoining < 365) return "Active";
            return "Veteran";
        }

        private void PopulateCalculatedFields(Student student, bool includeEnrollmentStatus = false)
        {
            if (!string.IsNullOrEmpty(student.DateofBirth))
            {
                DateTime birthDate = DateTime.Parse(student.DateofBirth);
                student.Age = CalculateAge(birthDate);
                student.AgeCategory = CalculateAgeCategory(student.Age.Value);
            }
            
            if (!string.IsNullOrEmpty(student.DateofJoining))
            {
                DateTime joiningDate = DateTime.Parse(student.DateofJoining);
                student.DaysSinceJoining = CalculateDaysSinceJoining(joiningDate);
                
                if (includeEnrollmentStatus)
                {
                    student.EnrollmentStatus = CalculateEnrollmentStatus(student.DaysSinceJoining.Value);
                }
            }
        }

        //To Get all user details   
        public List<Student> GetStudentDetails()
        {
            if (useDapper)
            {
                // using Dapper
                try
                {
                    using var connection = new SqlConnection(dbConnection);
                    string query = @"
                        SELECT Id, Name, Email, Password, DateofBirth, DateofJoining
                        FROM StudentDetails
                        ORDER BY DateofJoining DESC";
                    
                    var students = connection.Query<Student>(query).ToList();
                    
                    foreach (var student in students)
                    {
                        PopulateCalculatedFields(student, includeEnrollmentStatus: true);
                    }
                    
                    return students;
                }
                catch
                {
                    _logger.Log(LogLevel.Error, "Trying to fetch the list of students");
                    throw;
                }
            }
            else
            {
                // using ADO.Net
                try
                {
                    using SqlConnection sqlConnection = new(dbConnection);
                    sqlConnection.Open();
                    string query = @"
                        SELECT Id, Name, Email, Password, DateofBirth, DateofJoining
                        FROM StudentDetails
                        ORDER BY DateofJoining DESC";
                    using SqlCommand sqlCommand = new(query, sqlConnection);
                    using SqlDataAdapter sqlDataAdapter = new(sqlCommand);
                    DataTable dataTable = new();
                    sqlDataAdapter.Fill(dataTable);
                    sqlConnection.Close();
                    var students = (from DataRow dataRow in dataTable.Rows
                            select new Student()
                            {
                                Id = Convert.ToInt32(dataRow["Id"]),
                                Name = dataRow["Name"].ToString(),
                                Email = dataRow["Email"].ToString(),
                                Password = dataRow["Password"].ToString(),
                                DateofBirth = dataRow["DateofBirth"].ToString(),
                                DateofJoining = dataRow["DateofJoining"].ToString()
                            }).ToList();
                    
                    foreach (var student in students)
                    {
                        PopulateCalculatedFields(student, includeEnrollmentStatus: true);
                    }
                    
                    return students;
                }
                catch
                {
                    throw;
                }
            }
        }

        //To Add new user record     
        public void AddStudent(Student student)
        {
            if (useDapper)
            {
                // using Dapper
                try
                {
                    using var connection = new SqlConnection(dbConnection);
                    connection.Open();
                    
                    ValidateAge(student.DateofBirth, connection);
                    ValidateEmailUniqueness(student.Email, null, connection);
                    ValidateFutureJoiningDate(student.DateofJoining, connection);
                    
                    string query = @"
                        INSERT INTO StudentDetails (Id, Name, Email, Password, DateofBirth, DateofJoining)
                        VALUES (@Id, @Name, @Email, @Password, @DateofBirth, @DateofJoining)";
                    
                    connection.Execute(query, new
                    {
                        student.Id,
                        student.Name,
                        student.Email,
                        student.Password,
                        student.DateofBirth,
                        student.DateofJoining
                    });
                }
                catch
                {
                    _logger.Log(LogLevel.Error, "Trying to add new students");
                    throw;
                }
            }
            else
            {
                // using  ADO.Net
                try
                {
                    using SqlConnection sqlConnection = new(dbConnection);
                    sqlConnection.Open();
                    
                    ValidateAge(student.DateofBirth, sqlConnection);
                    ValidateEmailUniqueness(student.Email, null, sqlConnection);
                    ValidateFutureJoiningDate(student.DateofJoining, sqlConnection);
                    
                    string query = @"
                        INSERT INTO StudentDetails (Id, Name, Email, Password, DateofBirth, DateofJoining)
                        VALUES (@Id, @Name, @Email, @Password, @DateofBirth, @DateofJoining)";
                    
                    using (SqlCommand sqlCommand = new(query, sqlConnection))
                    {
                        sqlCommand.Parameters.AddWithValue("@Id", student.Id);
                        sqlCommand.Parameters.AddWithValue("@Name", student.Name);
                        sqlCommand.Parameters.AddWithValue("@Email", student.Email);
                        sqlCommand.Parameters.AddWithValue("@Password", student.Password);
                        sqlCommand.Parameters.AddWithValue("@DateofBirth", student.DateofBirth);
                        sqlCommand.Parameters.AddWithValue("@DateofJoining", student.DateofJoining);
                        sqlCommand.ExecuteNonQuery();
                        sqlCommand.Dispose();
                    }
                    sqlConnection.Close();
                }
                catch
                {
                    throw;
                }
            } 
        }

        //To Update the records of a particluar user    
        public void UpdateStudentDetails(Student student)
        {
            if (useDapper)
            {
                // using Dapper
                try
                {
                    using var connection = new SqlConnection(dbConnection);
                    connection.Open();
                    
                    ValidateAge(student.DateofBirth, connection);
                    ValidateEmailUniqueness(student.Email, student.Id, connection);
                    ValidateJoiningDateModification(student.Id, student.DateofJoining, connection);
                    
                    string query = @"
                        UPDATE StudentDetails
                        SET Name = @Name,
                            Email = @Email,
                            Password = @Password,
                            DateofBirth = @DateofBirth,
                            DateofJoining = @DateofJoining
                        WHERE Id = @Id";
                    
                    connection.Execute(query, new
                    {
                        student.Id,
                        student.Name,
                        student.Email,
                        student.Password,
                        student.DateofBirth,
                        student.DateofJoining
                    });
                }
                catch
                {
                    _logger.Log(LogLevel.Error, "Trying to update the student details");
                    throw;
                }
            }
            else
            {
                // using  ADO.Net
                try
                {
                    using SqlConnection sqlConnection = new(dbConnection);
                    sqlConnection.Open();
                    
                    ValidateAge(student.DateofBirth, sqlConnection);
                    ValidateEmailUniqueness(student.Email, student.Id, sqlConnection);
                    ValidateJoiningDateModification(student.Id, student.DateofJoining, sqlConnection);
                    
                    string query = @"
                        UPDATE StudentDetails
                        SET Name = @Name,
                            Email = @Email,
                            Password = @Password,
                            DateofBirth = @DateofBirth,
                            DateofJoining = @DateofJoining
                        WHERE Id = @Id";
                    
                    using (SqlCommand sqlCommand = new(query, sqlConnection))
                    {
                        sqlCommand.Parameters.AddWithValue("@Id", student.Id);
                        sqlCommand.Parameters.AddWithValue("@Name", student.Name);
                        sqlCommand.Parameters.AddWithValue("@Email", student.Email);
                        sqlCommand.Parameters.AddWithValue("@Password", student.Password);
                        sqlCommand.Parameters.AddWithValue("@DateofBirth", student.DateofBirth);
                        sqlCommand.Parameters.AddWithValue("@DateofJoining", student.DateofJoining);
                        sqlCommand.ExecuteNonQuery();
                        sqlCommand.Dispose();
                    }
                    sqlConnection.Close();
                }
                catch
                {
                    throw;
                }
            }
        }

        //Get the details of a particular user    
        public Student GetStudentData(int id)
        {
            if (useDapper)
            {
                // using Dapper
                try
                {
                    using var connection = new SqlConnection(dbConnection);
                    string query = @"
                        SELECT Id, Name, Email, Password, DateofBirth, DateofJoining
                        FROM StudentDetails
                        WHERE Id = @Id";
                    
                    var student = connection.Query<Student>(query, new { Id = id }).SingleOrDefault();
                    
                    if (student != null)
                    {
                        PopulateCalculatedFields(student, includeEnrollmentStatus: false);
                    }
                    
                    return student;
                }
                catch
                {
                    throw;
                }
            }
            else
            {
                // using  ADO.Net
                try
                {
                    using SqlConnection sqlConnection = new(dbConnection);
                    sqlConnection.Open();
                    string query = @"
                        SELECT Id, Name, Email, Password, DateofBirth, DateofJoining
                        FROM StudentDetails
                        WHERE Id = @Id";
                    using SqlCommand sqlCommand = new(query, sqlConnection);
                    sqlCommand.Parameters.AddWithValue("@Id", id);
                    using SqlDataAdapter sqlDataAdapter = new(sqlCommand);
                    DataTable dataTable = new();
                    sqlDataAdapter.Fill(dataTable);
                    sqlConnection.Close();
                    var student = (from DataRow dataRow in dataTable.Rows
                            select new Student()
                            {
                                Id = Convert.ToInt32(dataRow["Id"]),
                                Name = dataRow["Name"].ToString(),
                                Email = dataRow["Email"].ToString(),
                                Password = dataRow["Password"].ToString(),
                                DateofBirth = dataRow["DateofBirth"].ToString(),
                                DateofJoining = dataRow["DateofJoining"].ToString()
                            }).FirstOrDefault();
                    
                    if (student != null)
                    {
                        PopulateCalculatedFields(student, includeEnrollmentStatus: false);
                    }
                    
                    return student;
                }
                catch
                {
                    throw;
                }
            }  
        }

        //To Delete the record of a particular user    
        public void DeleteStudent(int id)
        {
            if (useDapper)
            {
                // using Dapper
                try
                {
                    using var connection = new SqlConnection(dbConnection);
                    connection.Open();
                    
                    ValidateDeleteRestriction(id, connection);
                    
                    string query = "DELETE FROM StudentDetails WHERE Id = @Id";
                    connection.Execute(query, new { Id = id });
                }
                catch
                {
                    throw;
                }
            }
            else
            {
                // using  ADO.Net
                try
                {
                    using SqlConnection sqlConnection = new(dbConnection);
                    sqlConnection.Open();
                    
                    ValidateDeleteRestriction(id, sqlConnection);
                    
                    string query = "DELETE FROM StudentDetails WHERE Id = @Id";
                    using (SqlCommand sqlCommand = new(query, sqlConnection))
                    {
                        sqlCommand.Parameters.AddWithValue("@Id", id);
                        sqlCommand.ExecuteNonQuery();
                        sqlCommand.Dispose();
                    }
                    sqlConnection.Close();
                }
                catch
                {
                    throw;
                }
            } 
        }
    }
}

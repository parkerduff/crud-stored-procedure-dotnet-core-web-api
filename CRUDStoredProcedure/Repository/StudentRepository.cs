using CRUDStoredProcedure.Interface;
using CRUDStoredProcedure.Models;
using CRUDStoredProcedure.Services;
using Dapper;
using System.Data;
using System.Data.SqlClient;

namespace CRUDStoredProcedure.Repository
{
    public class StudentRepository : IStudent
    {
        private readonly IConfiguration configuration;
        private readonly ILogger<StudentRepository> _logger;
        private readonly StudentService _studentService;
        private readonly bool useDapper = true;
        private readonly string dbConnection;

        public StudentRepository(IConfiguration iConfig, ILogger<StudentRepository> logger, StudentService studentService)
        {
            configuration = iConfig;
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _studentService = studentService ?? throw new ArgumentNullException(nameof(studentService));
            dbConnection = configuration.GetSection("ConnectionStrings").GetSection("dbConnection").Value;
        }

        //To Get all user details   
        public List<Student> GetStudentDetails()
        {
            if (useDapper)
            {
                try
                {
                    using var connection = new SqlConnection(dbConnection);
                    var sql = @"SELECT Id, Name, Email, Password, DateofBirth, DateofJoining 
                               FROM StudentDetails 
                               ORDER BY DateofJoining DESC";
                    var students = connection.Query<Student>(sql).ToList();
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
                try
                {
                    using SqlConnection sqlConnection = new(dbConnection);
                    sqlConnection.Open();
                    using SqlCommand sqlCommand = new(@"SELECT Id, Name, Email, Password, DateofBirth, DateofJoining 
                                                       FROM StudentDetails 
                                                       ORDER BY DateofJoining DESC", sqlConnection);
                    using SqlDataAdapter sqlDataAdapter = new(sqlCommand);
                    DataTable dataTable = new();
                    sqlDataAdapter.Fill(dataTable);
                    sqlConnection.Close();
                    return (from DataRow dataRow in dataTable.Rows
                            select new Student()
                            {
                                Id = Convert.ToInt32(dataRow["Id"]),
                                Name = dataRow["Name"].ToString(),
                                Email = dataRow["Email"].ToString(),
                                Password = dataRow["Password"].ToString(),
                                DateofBirth = dataRow["DateofBirth"].ToString(),
                                DateofJoining = dataRow["DateofJoining"].ToString()
                            }).ToList();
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
            _studentService.ValidateAge(student.DateofBirth);
            _studentService.ValidateEmailUniqueness(student.Email).GetAwaiter().GetResult();
            _studentService.ValidateDateOfJoining(student.DateofJoining);

            if (useDapper)
            {
                try
                {
                    using var connection = new SqlConnection(dbConnection);
                    var sql = @"INSERT INTO StudentDetails (Id, Name, Email, Password, DateofBirth, DateofJoining)
                               VALUES (@Id, @Name, @Email, @Password, @DateofBirth, @DateofJoining)";
                    connection.Execute(sql, student);
                }
                catch
                {
                    _logger.Log(LogLevel.Error, "Trying to add new students");
                    throw;
                }
            }
            else
            {
                try
                {
                    using SqlConnection sqlConnection = new(dbConnection);
                    sqlConnection.Open();
                    using (SqlCommand sqlCommand = new(@"INSERT INTO StudentDetails (Id, Name, Email, Password, DateofBirth, DateofJoining)
                                                        VALUES (@Id, @Name, @Email, @Password, @DateofBirth, @DateofJoining)", sqlConnection))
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
            _studentService.ValidateAge(student.DateofBirth);
            _studentService.ValidateEmailUniqueness(student.Email, student.Id).GetAwaiter().GetResult();
            _studentService.ValidateJoiningDateLock(student.Id, student.DateofJoining).GetAwaiter().GetResult();

            if (useDapper)
            {
                try
                {
                    using var connection = new SqlConnection(dbConnection);
                    var sql = @"UPDATE StudentDetails 
                               SET Name = @Name, Email = @Email, Password = @Password,
                                   DateofBirth = @DateofBirth, DateofJoining = @DateofJoining
                               WHERE Id = @Id";
                    connection.Execute(sql, student);
                }
                catch
                {
                    _logger.Log(LogLevel.Error, "Trying to update the student details");
                    throw;
                }
            }
            else
            {
                try
                {
                    using SqlConnection sqlConnection = new(dbConnection);
                    sqlConnection.Open();
                    using (SqlCommand sqlCommand = new(@"UPDATE StudentDetails 
                                                        SET Name = @Name, Email = @Email, Password = @Password,
                                                            DateofBirth = @DateofBirth, DateofJoining = @DateofJoining
                                                        WHERE Id = @Id", sqlConnection))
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
                try
                {
                    using var connection = new SqlConnection(dbConnection);
                    var sql = "SELECT Id, Name, Email, Password, DateofBirth, DateofJoining FROM StudentDetails WHERE Id = @Id";
                    var student = connection.Query<Student>(sql, new { Id = id }).SingleOrDefault();
                    return student;
                }
                catch
                {
                    throw;
                }
            }
            else
            {
                try
                {
                    using SqlConnection sqlConnection = new(dbConnection);
                    sqlConnection.Open();
                    using SqlCommand sqlCommand = new("SELECT Id, Name, Email, Password, DateofBirth, DateofJoining FROM StudentDetails WHERE Id = @Id", sqlConnection);
                    sqlCommand.Parameters.AddWithValue("@Id", id);
                    using SqlDataAdapter sqlDataAdapter = new(sqlCommand);
                    DataTable dataTable = new();
                    sqlDataAdapter.Fill(dataTable);
                    sqlConnection.Close();
                    return (from DataRow dataRow in dataTable.Rows
                            select new Student()
                            {
                                Id = Convert.ToInt32(dataRow["Id"]),
                                Name = dataRow["Name"].ToString(),
                                Email = dataRow["Email"].ToString(),
                                Password = dataRow["Password"].ToString(),
                                DateofBirth = dataRow["DateofBirth"].ToString(),
                                DateofJoining = dataRow["DateofJoining"].ToString()
                            }).FirstOrDefault();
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
            _studentService.ValidateDeleteProtection(id).GetAwaiter().GetResult();

            if (useDapper)
            {
                try
                {
                    using var connection = new SqlConnection(dbConnection);
                    var sql = "DELETE FROM StudentDetails WHERE Id = @Id";
                    connection.Execute(sql, new { Id = id });
                }
                catch
                {
                    throw;
                }
            }
            else
            {
                try
                {
                    using SqlConnection sqlConnection = new(dbConnection);
                    sqlConnection.Open();
                    using (SqlCommand sqlCommand = new("DELETE FROM StudentDetails WHERE Id = @Id", sqlConnection))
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

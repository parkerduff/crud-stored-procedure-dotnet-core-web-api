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
        private readonly StudentValidationService _validationService;
        private readonly bool useDapper = true;
        private readonly string dbConnection;

        public StudentRepository(IConfiguration iConfig, ILogger<StudentRepository> logger, StudentValidationService validationService)
        {
            configuration = iConfig;
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _validationService = validationService ?? throw new ArgumentNullException(nameof(validationService));
            dbConnection = configuration.GetSection("ConnectionStrings").GetSection("dbConnection").Value;
        }

        public List<Student> GetStudentDetails()
        {
            if (useDapper)
            {
                try
                {
                    using var connection = new SqlConnection(dbConnection);
                    string query = "SELECT Id, Name, Email, Password, DateofBirth, DateofJoining FROM StudentDetails ORDER BY DateofJoining DESC";
                    var students = connection.Query<Student>(query).ToList();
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
                    string query = "SELECT Id, Name, Email, Password, DateofBirth, DateofJoining FROM StudentDetails ORDER BY DateofJoining DESC";
                    using SqlCommand sqlCommand = new(query, sqlConnection);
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

        public void AddStudent(Student student)
        {
            _validationService.ValidateForAdd(student);

            if (useDapper)
            {
                try
                {
                    using var connection = new SqlConnection(dbConnection);
                    string query = "INSERT INTO StudentDetails (Id, Name, Email, Password, DateofBirth, DateofJoining) VALUES (@Id, @Name, @Email, @Password, @DateofBirth, @DateofJoining)";
                    var parameters = new DynamicParameters();
                    parameters.Add("@Id", student.Id);
                    parameters.Add("@Name", student.Name);
                    parameters.Add("@Email", student.Email);
                    parameters.Add("@Password", student.Password);
                    parameters.Add("@DateofBirth", student.DateofBirth);
                    parameters.Add("@DateofJoining", student.DateofJoining);

                    connection.Execute(query, parameters);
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
                    string query = "INSERT INTO StudentDetails (Id, Name, Email, Password, DateofBirth, DateofJoining) VALUES (@Id, @Name, @Email, @Password, @DateofBirth, @DateofJoining)";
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

        public void UpdateStudentDetails(Student student)
        {
            var existingStudent = GetStudentData(student.Id);
            _validationService.ValidateForUpdate(student, existingStudent);

            if (useDapper)
            {
                try
                {
                    using var connection = new SqlConnection(dbConnection);
                    string query = "UPDATE StudentDetails SET Name = @Name, Email = @Email, Password = @Password, DateofBirth = @DateofBirth, DateofJoining = @DateofJoining WHERE Id = @Id";
                    var parameters = new DynamicParameters();
                    parameters.Add("@Id", student.Id);
                    parameters.Add("@Name", student.Name);
                    parameters.Add("@Email", student.Email);
                    parameters.Add("@Password", student.Password);
                    parameters.Add("@DateofBirth", student.DateofBirth);
                    parameters.Add("@DateofJoining", student.DateofJoining);

                    connection.Execute(query, parameters);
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
                    string query = "UPDATE StudentDetails SET Name = @Name, Email = @Email, Password = @Password, DateofBirth = @DateofBirth, DateofJoining = @DateofJoining WHERE Id = @Id";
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

        public Student GetStudentData(int id)
        {
            if (useDapper)
            {
                try
                {
                    using var connection = new SqlConnection(dbConnection);
                    string query = "SELECT Id, Name, Email, Password, DateofBirth, DateofJoining FROM StudentDetails WHERE Id = @Id";
                    var parameters = new DynamicParameters();
                    parameters.Add("@Id", id);

                    var student = connection.Query<Student>(query, parameters).Single();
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
                    string query = "SELECT Id, Name, Email, Password, DateofBirth, DateofJoining FROM StudentDetails WHERE Id = @Id";
                    using SqlCommand sqlCommand = new(query, sqlConnection);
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

        public void DeleteStudent(int id)
        {
            var student = GetStudentData(id);
            _validationService.ValidateForDelete(student);

            if (useDapper)
            {
                try
                {
                    using var connection = new SqlConnection(dbConnection);
                    string query = "DELETE FROM StudentDetails WHERE Id = @Id";
                    var parameters = new DynamicParameters();
                    parameters.Add("@Id", id);

                    connection.Execute(query, parameters);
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

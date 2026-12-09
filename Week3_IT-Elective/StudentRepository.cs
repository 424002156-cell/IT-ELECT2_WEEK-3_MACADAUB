using System;
using System.Collections.Generic;
using System.Configuration;
using Microsoft.Data.SqlClient;

namespace Week3_IT_Elective
{
    public sealed class StudentRepository
    {
        private readonly string connectionString;

        public StudentRepository() : this(GetConfiguredConnectionString())
        {
        }

        public StudentRepository(string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new ArgumentException("A database connection string is required.", "connectionString");
            }

            this.connectionString = connectionString;
        }

        private static string GetConfiguredConnectionString()
        {
            ConnectionStringSettings settings = ConfigurationManager.ConnectionStrings["StudentsDb"];
            if (settings == null || string.IsNullOrWhiteSpace(settings.ConnectionString))
            {
                throw new InvalidOperationException("The StudentsDb connection string is not configured.");
            }

            return settings.ConnectionString;
        }

        public int Add(Student student)
        {
            const string sql = @"INSERT INTO dbo.Students (FullName, Course, YearLevel)
                                 VALUES (@FullName, @Course, @YearLevel);
                                 SELECT CAST(SCOPE_IDENTITY() AS int);";

            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand(sql, connection))
            {
                AddStudentParameters(command, student);
                connection.Open();
                return (int)command.ExecuteScalar();
            }
        }

        public List<Student> GetAll()
        {
            const string sql = @"SELECT StudentId, FullName, Course, YearLevel
                                 FROM dbo.Students
                                 ORDER BY StudentId;";
            var students = new List<Student>();

            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand(sql, connection))
            {
                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        students.Add(new Student
                        {
                            StudentId = reader.GetInt32(0),
                            FullName = reader.GetString(1),
                            Course = reader.GetString(2),
                            YearLevel = reader.GetInt32(3)
                        });
                    }
                }
            }

            return students;
        }

        public bool Update(Student student)
        {
            const string sql = @"UPDATE dbo.Students
                                 SET FullName = @FullName, Course = @Course, YearLevel = @YearLevel
                                 WHERE StudentId = @StudentId;";

            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand(sql, connection))
            {
                AddStudentParameters(command, student);
                command.Parameters.Add("@StudentId", System.Data.SqlDbType.Int).Value = student.StudentId;
                connection.Open();
                return ExecuteSingleRowChange(command);
            }
        }

        public bool Delete(int studentId)
        {
            const string sql = "DELETE FROM dbo.Students WHERE StudentId = @StudentId;";

            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@StudentId", System.Data.SqlDbType.Int).Value = studentId;
                connection.Open();
                return ExecuteSingleRowChange(command);
            }
        }

        private static void AddStudentParameters(SqlCommand command, Student student)
        {
            command.Parameters.Add("@FullName", System.Data.SqlDbType.NVarChar, 100).Value = student.FullName;
            command.Parameters.Add("@Course", System.Data.SqlDbType.NVarChar, 20).Value = student.Course;
            command.Parameters.Add("@YearLevel", System.Data.SqlDbType.Int).Value = student.YearLevel;
        }

        private static bool ExecuteSingleRowChange(SqlCommand command)
        {
            int affectedRows = command.ExecuteNonQuery();
            if (affectedRows > 1)
            {
                throw new InvalidOperationException("A student operation affected more than one row.");
            }

            return affectedRows == 1;
        }
    }
}

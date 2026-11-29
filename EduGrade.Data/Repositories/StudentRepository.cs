using EduGrade.Data.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace EduGrade.Data.Repositories
{
    public class StudentRepository
    {
        public List<Student> GetAllStudents()
        {
            var students = new List<Student>();
            using (var connection = DBHelper.GetConnection())
            {
                connection.Open();
                var command = new SqlCommand(
                    @"SELECT s.Id, s.FullName, s.GroupId, g.Name
                      FROM Students s
                      JOIN StudentGroups g ON g.Id = s.GroupId
                      ORDER BY g.Name, s.FullName", connection);
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        students.Add(new Student
                        {
                            Id = reader.GetInt32(0),
                            FullName = reader.GetString(1),
                            GroupId = reader.GetInt32(2),
                            GroupName = reader.GetString(3)
                        });
                    }
                }
            }
            return students;
        }

        public void AddStudent(string fullName, int groupId)
        {
            using (var connection = DBHelper.GetConnection())
            {
                connection.Open();
                var command = new SqlCommand("INSERT INTO Students (FullName, GroupId) VALUES (@FullName, @GroupId)", connection);
                command.Parameters.AddWithValue("@FullName", fullName);
                command.Parameters.AddWithValue("@GroupId", groupId);
                command.ExecuteNonQuery();
            }
        }

        public void DeleteStudent(int studentId)
        {
            using (var connection = DBHelper.GetConnection())
            {
                connection.Open();
                var command = new SqlCommand("DELETE FROM Students WHERE Id = @Id", connection);
                command.Parameters.AddWithValue("@Id", studentId);
                command.ExecuteNonQuery();
            }
        }
        public void UpdateStudent(int id, string fullName, int groupId)
        {
            using (var connection = DBHelper.GetConnection())
            {
                connection.Open();
                var command = new SqlCommand(
                    "UPDATE Students SET FullName = @FullName, GroupId = @GroupId WHERE Id = @Id", connection);
                command.Parameters.AddWithValue("@FullName", fullName);
                command.Parameters.AddWithValue("@GroupId", groupId);
                command.Parameters.AddWithValue("@Id", id);
                command.ExecuteNonQuery();
            }
        }
        public (int GroupId, int StudentId) AddGroupWithStudent(string groupName, string? fullName)
        {
            using (var connection = DBHelper.GetConnection())
            {
                connection.Open();
                var command = new SqlCommand("sp_AddGroupWithStudent", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };
                command.Parameters.AddWithValue("@GroupName", groupName);
                command.Parameters.AddWithValue("@FullName", (object?)fullName ?? DBNull.Value);

                var groupId = new SqlParameter("@GroupId", SqlDbType.Int) { Direction = ParameterDirection.Output };
                var studentId = new SqlParameter("@StudentId", SqlDbType.Int) { Direction = ParameterDirection.Output };
                command.Parameters.Add(groupId);
                command.Parameters.Add(studentId);

                command.ExecuteNonQuery();
                return ((int)groupId.Value, (int)studentId.Value);
            }
        }
    }
}
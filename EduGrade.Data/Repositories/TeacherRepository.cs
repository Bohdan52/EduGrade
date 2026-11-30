using EduGrade.Data.Models;
using Microsoft.Data.SqlClient;

namespace EduGrade.Data.Repositories
{
    public class TeacherRepository
    {
        public List<Teacher> GetAll()
        {
            var teachers = new List<Teacher>();
            using (var connection = DBHelper.GetConnection())
            {
                connection.Open();
                var command = new SqlCommand("SELECT Id, FullName, Position FROM Teachers ORDER BY FullName", connection);
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        teachers.Add(new Teacher
                        {
                            Id = reader.GetInt32(0),
                            FullName = reader.GetString(1),
                            Position = reader.IsDBNull(2) ? null : reader.GetString(2)
                        });
                    }
                }
            }
            return teachers;
        }

        public int Add(string fullName, string? position)
        {
            using (var connection = DBHelper.GetConnection())
            {
                connection.Open();
                var command = new SqlCommand(
                    "INSERT INTO Teachers (FullName, Position) OUTPUT INSERTED.Id VALUES (@FullName, @Position)", connection);
                command.Parameters.AddWithValue("@FullName", fullName);
                command.Parameters.AddWithValue("@Position", (object?)position ?? DBNull.Value);
                return (int)command.ExecuteScalar()!;
            }
        }

        public void Update(int id, string fullName, string? position)
        {
            using (var connection = DBHelper.GetConnection())
            {
                connection.Open();
                var command = new SqlCommand(
                    "UPDATE Teachers SET FullName = @FullName, Position = @Position WHERE Id = @Id", connection);
                command.Parameters.AddWithValue("@FullName", fullName);
                command.Parameters.AddWithValue("@Position", (object?)position ?? DBNull.Value);
                command.Parameters.AddWithValue("@Id", id);
                command.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (var connection = DBHelper.GetConnection())
            {
                connection.Open();
                var command = new SqlCommand("DELETE FROM Teachers WHERE Id = @Id", connection);
                command.Parameters.AddWithValue("@Id", id);
                command.ExecuteNonQuery();
            }
        }
    }
}
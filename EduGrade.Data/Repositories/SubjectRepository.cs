using EduGrade.Data.Models;
using Microsoft.Data.SqlClient;

namespace EduGrade.Data.Repositories
{
    public class SubjectRepository
    {
        public List<Subject> GetAll()
        {
            var subjects = new List<Subject>();
            using (var connection = DBHelper.GetConnection())
            {
                connection.Open();
                var command = new SqlCommand("SELECT Id, Name FROM Subjects ORDER BY Name", connection);
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                        subjects.Add(new Subject { Id = reader.GetInt32(0), Name = reader.GetString(1) });
                }
            }
            return subjects;
        }

        public int Add(string name)
        {
            using (var connection = DBHelper.GetConnection())
            {
                connection.Open();
                var command = new SqlCommand("INSERT INTO Subjects (Name) OUTPUT INSERTED.Id VALUES (@Name)", connection);
                command.Parameters.AddWithValue("@Name", name);
                return (int)command.ExecuteScalar()!;
            }
        }

        public void Delete(int id)
        {
            using (var connection = DBHelper.GetConnection())
            {
                connection.Open();
                var command = new SqlCommand("DELETE FROM Subjects WHERE Id = @Id", connection);
                command.Parameters.AddWithValue("@Id", id);
                command.ExecuteNonQuery();
            }
        }
        public void Update(int id, string name)
        {
            using (var connection = DBHelper.GetConnection())
            {
                connection.Open();
                var command = new SqlCommand("UPDATE Subjects SET Name = @Name WHERE Id = @Id", connection);
                command.Parameters.AddWithValue("@Name", name);
                command.Parameters.AddWithValue("@Id", id);
                command.ExecuteNonQuery();
            }
        }
    }
}
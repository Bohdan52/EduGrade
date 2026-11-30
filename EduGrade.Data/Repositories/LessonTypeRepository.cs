using EduGrade.Data.Models;
using Microsoft.Data.SqlClient;

namespace EduGrade.Data.Repositories
{
    public class LessonTypeRepository
    {
        public List<LessonType> GetAll()
        {
            var types = new List<LessonType>();
            using (var connection = DBHelper.GetConnection())
            {
                connection.Open();
                var command = new SqlCommand("SELECT Id, Name FROM LessonTypes ORDER BY Id", connection);
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                        types.Add(new LessonType { Id = reader.GetInt32(0), Name = reader.GetString(1) });
                }
            }
            return types;
        }

        public int Add(string name)
        {
            using (var connection = DBHelper.GetConnection())
            {
                connection.Open();
                var command = new SqlCommand("INSERT INTO LessonTypes (Name) OUTPUT INSERTED.Id VALUES (@Name)", connection);
                command.Parameters.AddWithValue("@Name", name);
                return (int)command.ExecuteScalar()!;
            }
        }

        public void Update(int id, string name)
        {
            using (var connection = DBHelper.GetConnection())
            {
                connection.Open();
                var command = new SqlCommand("UPDATE LessonTypes SET Name = @Name WHERE Id = @Id", connection);
                command.Parameters.AddWithValue("@Name", name);
                command.Parameters.AddWithValue("@Id", id);
                command.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (var connection = DBHelper.GetConnection())
            {
                connection.Open();
                var command = new SqlCommand("DELETE FROM LessonTypes WHERE Id = @Id", connection);
                command.Parameters.AddWithValue("@Id", id);
                command.ExecuteNonQuery();
            }
        }
    }
}
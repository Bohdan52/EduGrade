using EduGrade.Data.Models;
using Microsoft.Data.SqlClient;

namespace EduGrade.Data.Repositories
{
    public class StudentGroupRepository
    {
        public List<StudentGroup> GetAll()
        {
            var groups = new List<StudentGroup>();
            using (var connection = DBHelper.GetConnection())
            {
                connection.Open();
                var command = new SqlCommand("SELECT Id, Name FROM StudentGroups ORDER BY Name", connection);
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        groups.Add(new StudentGroup { Id = reader.GetInt32(0), Name = reader.GetString(1) });
                    }
                }
            }
            return groups;
        }

        /// <summary>Додає групу й повертає її Id.</summary>
        public int Add(string name)
        {
            using (var connection = DBHelper.GetConnection())
            {
                connection.Open();
                var command = new SqlCommand("INSERT INTO StudentGroups (Name) OUTPUT INSERTED.Id VALUES (@Name)", connection);
                command.Parameters.AddWithValue("@Name", name);
                return (int)command.ExecuteScalar()!;
            }
        }

        public void Delete(int id)
        {
            using (var connection = DBHelper.GetConnection())
            {
                connection.Open();
                var command = new SqlCommand("DELETE FROM StudentGroups WHERE Id = @Id", connection);
                command.Parameters.AddWithValue("@Id", id);
                command.ExecuteNonQuery();
            }
        }
        public void Update(int id, string name)
        {
            using (var connection = DBHelper.GetConnection())
            {
                connection.Open();
                var command = new SqlCommand("UPDATE StudentGroups SET Name = @Name WHERE Id = @Id", connection);
                command.Parameters.AddWithValue("@Name", name);
                command.Parameters.AddWithValue("@Id", id);
                command.ExecuteNonQuery();
            }
        }
    }
}
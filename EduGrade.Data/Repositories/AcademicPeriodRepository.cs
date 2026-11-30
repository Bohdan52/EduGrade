using EduGrade.Data.Models;
using Microsoft.Data.SqlClient;

namespace EduGrade.Data.Repositories
{
    public class AcademicPeriodRepository
    {
        public List<AcademicPeriod> GetAll()
        {
            var periods = new List<AcademicPeriod>();
            using (var connection = DBHelper.GetConnection())
            {
                connection.Open();
                var command = new SqlCommand(
                    "SELECT Id, Name, StartDate, EndDate FROM AcademicPeriods ORDER BY StartDate", connection);
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        periods.Add(new AcademicPeriod
                        {
                            Id = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            StartDate = reader.GetDateTime(2),
                            EndDate = reader.GetDateTime(3)
                        });
                    }
                }
            }
            return periods;
        }

        public int Add(string name, DateTime startDate, DateTime endDate)
        {
            using (var connection = DBHelper.GetConnection())
            {
                connection.Open();
                var command = new SqlCommand(
                    @"INSERT INTO AcademicPeriods (Name, StartDate, EndDate)
                      OUTPUT INSERTED.Id VALUES (@Name, @StartDate, @EndDate)", connection);
                command.Parameters.AddWithValue("@Name", name);
                command.Parameters.AddWithValue("@StartDate", startDate.Date);
                command.Parameters.AddWithValue("@EndDate", endDate.Date);
                return (int)command.ExecuteScalar()!;
            }
        }

        public void Update(int id, string name, DateTime startDate, DateTime endDate)
        {
            using (var connection = DBHelper.GetConnection())
            {
                connection.Open();
                var command = new SqlCommand(
                    "UPDATE AcademicPeriods SET Name = @Name, StartDate = @StartDate, EndDate = @EndDate WHERE Id = @Id",
                    connection);
                command.Parameters.AddWithValue("@Name", name);
                command.Parameters.AddWithValue("@StartDate", startDate.Date);
                command.Parameters.AddWithValue("@EndDate", endDate.Date);
                command.Parameters.AddWithValue("@Id", id);
                command.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (var connection = DBHelper.GetConnection())
            {
                connection.Open();
                var command = new SqlCommand("DELETE FROM AcademicPeriods WHERE Id = @Id", connection);
                command.Parameters.AddWithValue("@Id", id);
                command.ExecuteNonQuery();
            }
        }
    }
}
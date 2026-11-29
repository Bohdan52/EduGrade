using System.Data;
using EduGrade.Data.Models;
using Microsoft.Data.SqlClient;

namespace EduGrade.Data.Repositories
{
    public class GradeRepository
    {
        public void AddGrade(int studentId, int subjectId, int gradeValue)
        {
            using (var connection = DBHelper.GetConnection())
            {
                connection.Open();
                var command = new SqlCommand("sp_AddGrade", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };
                command.Parameters.AddWithValue("@StudentId", studentId);
                command.Parameters.AddWithValue("@SubjectId", subjectId);
                command.Parameters.AddWithValue("@GradeValue", gradeValue);
                command.ExecuteNonQuery();
            }
        }

        public List<Grade> GetGradesByStudent(int studentId)
        {
            var grades = new List<Grade>();
            using (var connection = DBHelper.GetConnection())
            {
                connection.Open();
                var command = new SqlCommand(
                    @"SELECT g.Id, g.StudentId, g.SubjectId, s.Name, g.GradeValue
                      FROM Grades g
                      JOIN Subjects s ON s.Id = g.SubjectId
                      WHERE g.StudentId = @StudentId
                      ORDER BY s.Name, g.Id", connection);
                command.Parameters.AddWithValue("@StudentId", studentId);
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        grades.Add(new Grade
                        {
                            Id = reader.GetInt32(0),
                            StudentId = reader.GetInt32(1),
                            SubjectId = reader.GetInt32(2),
                            SubjectName = reader.GetString(3),
                            GradeValue = reader.GetInt32(4)
                        });
                    }
                }
            }
            return grades;
        }
        public void UpdateGrade(int id, int subjectId, int gradeValue)
        {
            using (var connection = DBHelper.GetConnection())
            {
                connection.Open();
                var command = new SqlCommand(
                    "UPDATE Grades SET SubjectId = @SubjectId, GradeValue = @GradeValue WHERE Id = @Id", connection);
                command.Parameters.AddWithValue("@SubjectId", subjectId);
                command.Parameters.AddWithValue("@GradeValue", gradeValue);
                command.Parameters.AddWithValue("@Id", id);
                command.ExecuteNonQuery();
            }
        }

        public void DeleteGrade(int id)
        {
            using (var connection = DBHelper.GetConnection())
            {
                connection.Open();
                var command = new SqlCommand("DELETE FROM Grades WHERE Id = @Id", connection);
                command.Parameters.AddWithValue("@Id", id);
                command.ExecuteNonQuery();
            }
        }
    }
}
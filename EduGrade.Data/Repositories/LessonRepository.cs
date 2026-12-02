using System.Data;
using EduGrade.Data.Models;
using Microsoft.Data.SqlClient;

namespace EduGrade.Data.Repositories
{
    public class LessonRepository
    {
        public List<Lesson> GetByAssignment(int assignmentId)
        {
            var lessons = new List<Lesson>();
            using (var connection = DBHelper.GetConnection())
            {
                connection.Open();
                var command = new SqlCommand(
                    @"SELECT l.Id, l.AssignmentId, l.LessonTypeId, lt.Name, l.LessonDate, l.Topic
                      FROM Lessons l
                      JOIN LessonTypes lt ON lt.Id = l.LessonTypeId
                      WHERE l.AssignmentId = @AssignmentId
                      ORDER BY l.LessonDate, l.Id", connection);
                command.Parameters.AddWithValue("@AssignmentId", assignmentId);
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lessons.Add(new Lesson
                        {
                            Id = reader.GetInt32(0),
                            AssignmentId = reader.GetInt32(1),
                            LessonTypeId = reader.GetInt32(2),
                            TypeName = reader.GetString(3),
                            LessonDate = reader.GetDateTime(4),
                            Topic = reader.IsDBNull(5) ? null : reader.GetString(5)
                        });
                    }
                }
            }
            return lessons;
        }

        /// <summary>Створює заняття та порожні рядки журналу для всіх студентів групи (процедура sp_CreateLessonWithJournal).</summary>
        public int CreateWithJournal(int assignmentId, int lessonTypeId, DateTime lessonDate, string? topic)
        {
            using (var connection = DBHelper.GetConnection())
            {
                connection.Open();
                var command = new SqlCommand("sp_CreateLessonWithJournal", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };
                command.Parameters.AddWithValue("@AssignmentId", assignmentId);
                command.Parameters.AddWithValue("@LessonTypeId", lessonTypeId);
                command.Parameters.Add(new SqlParameter("@LessonDate", SqlDbType.Date) { Value = lessonDate.Date });
                command.Parameters.AddWithValue("@Topic", (object?)topic ?? DBNull.Value);

                var lessonId = new SqlParameter("@LessonId", SqlDbType.Int) { Direction = ParameterDirection.Output };
                command.Parameters.Add(lessonId);

                command.ExecuteNonQuery();
                return (int)lessonId.Value;
            }
        }

        public void Update(int id, int lessonTypeId, DateTime lessonDate, string? topic)
        {
            using (var connection = DBHelper.GetConnection())
            {
                connection.Open();
                var command = new SqlCommand(
                    "UPDATE Lessons SET LessonTypeId = @LessonTypeId, LessonDate = @LessonDate, Topic = @Topic WHERE Id = @Id",
                    connection);
                command.Parameters.AddWithValue("@LessonTypeId", lessonTypeId);
                command.Parameters.Add(new SqlParameter("@LessonDate", SqlDbType.Date) { Value = lessonDate.Date });
                command.Parameters.AddWithValue("@Topic", (object?)topic ?? DBNull.Value);
                command.Parameters.AddWithValue("@Id", id);
                command.ExecuteNonQuery();
            }
        }

        /// <summary>Видаляє заняття разом з його рядками журналу (каскадно).</summary>
        public void Delete(int id)
        {
            using (var connection = DBHelper.GetConnection())
            {
                connection.Open();
                var command = new SqlCommand("DELETE FROM Lessons WHERE Id = @Id", connection);
                command.Parameters.AddWithValue("@Id", id);
                command.ExecuteNonQuery();
            }
        }
    }
}
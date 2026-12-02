using EduGrade.Data.Models;
using Microsoft.Data.SqlClient;

namespace EduGrade.Data.Repositories
{
    public class JournalEntryRepository
    {
        public List<JournalEntry> GetByLesson(int lessonId)
        {
            var entries = new List<JournalEntry>();
            using (var connection = DBHelper.GetConnection())
            {
                connection.Open();
                var command = new SqlCommand(
                    @"SELECT j.Id, j.LessonId, j.StudentId, j.IsPresent, j.GradeValue, j.Comment, s.FullName
                      FROM JournalEntries j
                      JOIN Students s ON s.Id = j.StudentId
                      WHERE j.LessonId = @LessonId
                      ORDER BY s.FullName", connection);
                command.Parameters.AddWithValue("@LessonId", lessonId);
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        entries.Add(new JournalEntry
                        {
                            Id = reader.GetInt32(0),
                            LessonId = reader.GetInt32(1),
                            StudentId = reader.GetInt32(2),
                            IsPresent = reader.GetBoolean(3),
                            GradeValue = reader.IsDBNull(4) ? null : reader.GetInt32(4),
                            Comment = reader.IsDBNull(5) ? null : reader.GetString(5),
                            StudentName = reader.GetString(6)
                        });
                    }
                }
            }
            return entries;
        }

        /// <summary>Усі заняття студента з присутністю та оцінками (для перегляду успішності).</summary>
        public List<StudentRecord> GetByStudent(int studentId)
        {
            var records = new List<StudentRecord>();
            using (var connection = DBHelper.GetConnection())
            {
                connection.Open();
                var command = new SqlCommand(
                    @"SELECT l.LessonDate, sub.Name, lt.Name, j.IsPresent, j.GradeValue
                      FROM JournalEntries j
                      JOIN Lessons l            ON l.Id = j.LessonId
                      JOIN CourseAssignments ca ON ca.Id = l.AssignmentId
                      JOIN Subjects sub         ON sub.Id = ca.SubjectId
                      JOIN LessonTypes lt       ON lt.Id = l.LessonTypeId
                      WHERE j.StudentId = @StudentId
                      ORDER BY l.LessonDate, sub.Name", connection);
                command.Parameters.AddWithValue("@StudentId", studentId);
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        records.Add(new StudentRecord
                        {
                            LessonDate = reader.GetDateTime(0),
                            SubjectName = reader.GetString(1),
                            LessonTypeName = reader.GetString(2),
                            IsPresent = reader.GetBoolean(3),
                            GradeValue = reader.IsDBNull(4) ? null : reader.GetInt32(4)
                        });
                    }
                }
            }
            return records;
        }

        public int Add(int lessonId, int studentId, bool isPresent, int? gradeValue, string? comment)
        {
            using (var connection = DBHelper.GetConnection())
            {
                connection.Open();
                var command = new SqlCommand(
                    @"INSERT INTO JournalEntries (LessonId, StudentId, IsPresent, GradeValue, Comment)
                      OUTPUT INSERTED.Id
                      VALUES (@LessonId, @StudentId, @IsPresent, @GradeValue, @Comment)", connection);
                command.Parameters.AddWithValue("@LessonId", lessonId);
                command.Parameters.AddWithValue("@StudentId", studentId);
                AddValueParameters(command, isPresent, gradeValue, comment);
                return (int)command.ExecuteScalar()!;
            }
        }

        public void Update(int id, bool isPresent, int? gradeValue, string? comment)
        {
            UpdateMany(new[]
            {
                new JournalEntry { Id = id, IsPresent = isPresent, GradeValue = gradeValue, Comment = comment }
            });
        }

        /// <summary>Зберігає кілька рядків журналу однією транзакцією: або всі, або жоден.</summary>
        public void UpdateMany(IEnumerable<JournalEntry> entries)
        {
            using (var connection = DBHelper.GetConnection())
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    foreach (var entry in entries)
                    {
                        var command = new SqlCommand(
                            @"UPDATE JournalEntries
                              SET IsPresent = @IsPresent, GradeValue = @GradeValue, Comment = @Comment
                              WHERE Id = @Id", connection, transaction);
                        AddValueParameters(command, entry.IsPresent, entry.GradeValue, entry.Comment);
                        command.Parameters.AddWithValue("@Id", entry.Id);
                        command.ExecuteNonQuery();
                    }
                    transaction.Commit();   // при винятку Dispose відкотить усе
                }
            }
        }

        public void Delete(int id)
        {
            using (var connection = DBHelper.GetConnection())
            {
                connection.Open();
                var command = new SqlCommand("DELETE FROM JournalEntries WHERE Id = @Id", connection);
                command.Parameters.AddWithValue("@Id", id);
                command.ExecuteNonQuery();
            }
        }

        private static void AddValueParameters(SqlCommand command, bool isPresent, int? gradeValue, string? comment)
        {
            command.Parameters.AddWithValue("@IsPresent", isPresent);
            command.Parameters.AddWithValue("@GradeValue", (object?)gradeValue ?? DBNull.Value);
            command.Parameters.AddWithValue("@Comment", (object?)comment ?? DBNull.Value);
        }
    }
}
using EduGrade.Data.Models;
using Microsoft.Data.SqlClient;

namespace EduGrade.Data.Repositories
{
    public class CourseAssignmentRepository
    {
        public List<CourseAssignment> GetAll()
        {
            var list = new List<CourseAssignment>();
            using (var connection = DBHelper.GetConnection())
            {
                connection.Open();
                var command = new SqlCommand(
                    @"SELECT ca.Id, ca.GroupId, ca.SubjectId, ca.TeacherId, ca.PeriodId, ca.ControlType,
                             g.Name, s.Name, t.FullName, p.Name
                      FROM CourseAssignments ca
                      JOIN StudentGroups g   ON g.Id = ca.GroupId
                      JOIN Subjects s        ON s.Id = ca.SubjectId
                      JOIN Teachers t        ON t.Id = ca.TeacherId
                      JOIN AcademicPeriods p ON p.Id = ca.PeriodId
                      ORDER BY p.StartDate, g.Name, s.Name", connection);
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new CourseAssignment
                        {
                            Id = reader.GetInt32(0),
                            GroupId = reader.GetInt32(1),
                            SubjectId = reader.GetInt32(2),
                            TeacherId = reader.GetInt32(3),
                            PeriodId = reader.GetInt32(4),
                            ControlType = reader.GetString(5),
                            GroupName = reader.GetString(6),
                            SubjectName = reader.GetString(7),
                            TeacherName = reader.GetString(8),
                            PeriodName = reader.GetString(9)
                        });
                    }
                }
            }
            return list;
        }

        public int Add(int groupId, int subjectId, int teacherId, int periodId, string controlType)
        {
            using (var connection = DBHelper.GetConnection())
            {
                connection.Open();
                var command = new SqlCommand(
                    @"INSERT INTO CourseAssignments (GroupId, SubjectId, TeacherId, PeriodId, ControlType)
                      OUTPUT INSERTED.Id
                      VALUES (@GroupId, @SubjectId, @TeacherId, @PeriodId, @ControlType)", connection);
                AddParameters(command, groupId, subjectId, teacherId, periodId, controlType);
                return (int)command.ExecuteScalar()!;
            }
        }

        public void Update(int id, int groupId, int subjectId, int teacherId, int periodId, string controlType)
        {
            using (var connection = DBHelper.GetConnection())
            {
                connection.Open();
                var command = new SqlCommand(
                    @"UPDATE CourseAssignments
                      SET GroupId = @GroupId, SubjectId = @SubjectId, TeacherId = @TeacherId,
                          PeriodId = @PeriodId, ControlType = @ControlType
                      WHERE Id = @Id", connection);
                AddParameters(command, groupId, subjectId, teacherId, periodId, controlType);
                command.Parameters.AddWithValue("@Id", id);
                command.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (var connection = DBHelper.GetConnection())
            {
                connection.Open();
                var command = new SqlCommand("DELETE FROM CourseAssignments WHERE Id = @Id", connection);
                command.Parameters.AddWithValue("@Id", id);
                command.ExecuteNonQuery();
            }
        }

        private static void AddParameters(SqlCommand command, int groupId, int subjectId,
                                          int teacherId, int periodId, string controlType)
        {
            command.Parameters.AddWithValue("@GroupId", groupId);
            command.Parameters.AddWithValue("@SubjectId", subjectId);
            command.Parameters.AddWithValue("@TeacherId", teacherId);
            command.Parameters.AddWithValue("@PeriodId", periodId);
            command.Parameters.AddWithValue("@ControlType", controlType);
        }
    }
}
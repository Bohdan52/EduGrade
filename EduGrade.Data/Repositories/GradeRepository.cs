using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using EduGrade.Data.Models;
using Microsoft.Data.SqlClient;

namespace EduGrade.Data.Repositories
{
    public class GradeRepository
    {
        public void AddGrade(int studentId,string subject,int gradeValue)
        {
            using (var connection = DBHelper.GetConnection())
            {
                connection.Open();

                using (var command = new SqlCommand("sp_AddGrade", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@StudentId", studentId);
                    command.Parameters.AddWithValue("@SubjectName", subject);
                    command.Parameters.AddWithValue("@GradeValue", gradeValue);

                    command.ExecuteNonQuery();
                }
            }
        }
        public List<Grade> GetGradesByStudent(int studentId)
        {
            var grades = new List<Grade>();
            using (var connection = DBHelper.GetConnection())
            {
                connection.Open();
                string sql = "SELECT Id, StudentId, SubjectName, GradeValue FROM Grades WHERE StudentId = @StudentId";

                using (var command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@StudentId", studentId);
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var grade = new Grade
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                StudentId = Convert.ToInt32(reader["StudentId"]),
                                SubjectName = reader["SubjectName"].ToString(),
                                GradeValue = Convert.ToInt32(reader["GradeValue"])
                            };
                            grades.Add(grade);
                        }
                    }
                }
            }
            return grades;
        }
    }
}

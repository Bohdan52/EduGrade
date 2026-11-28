using System;
using System.Collections.Generic;
using EduGrade.Data.Models;
using Microsoft.Data.SqlClient;

namespace EduGrade.Data.Repositories
{
    public class StudentRepository
    {
        public List<Student> GetAllStudents()
        {
            var students = new List<Student>();
            using (var connection = DBHelper.GetConnection())
            {
                connection.Open();
                var command = new SqlCommand("SELECT Id, FullName, GroupName FROM Students", connection);
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var student = new Student
                        {
                            Id = reader.GetInt32(0),
                            FullName = reader.GetString(1),
                            GroupName = reader.GetString(2)
                        };
                        students.Add(student);
                    }
                }
            }
            return students;
        }
        
        public void AddStudent(string fullName, string groupName)
        {
            using (var connection = DBHelper.GetConnection())
            {
                connection.Open();
                var command = new SqlCommand("INSERT INTO Students (FullName, GroupName) VALUES (@FullName, @GroupName)", connection);
                command.Parameters.AddWithValue("@FullName", fullName);
                command.Parameters.AddWithValue("@GroupName", groupName);
                command.ExecuteNonQuery();
            }
        }
        public void DeleteStudent(int studentId)
        {
            using (var connection = DBHelper.GetConnection())
            {
                connection.Open();
                var command = new SqlCommand("DELETE FROM Students WHERE Id = @Id", connection);
                command.Parameters.AddWithValue("@Id", studentId);
                command.ExecuteNonQuery();
            }
        }
    }
}

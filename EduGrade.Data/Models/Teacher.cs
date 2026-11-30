using System;
using System.Collections.Generic;
using System.Text;

namespace EduGrade.Data.Models
{
    public class Teacher
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string? Position { get; set; }
    }
}

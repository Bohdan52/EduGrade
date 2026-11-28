using System;
using System.Collections.Generic;
using System.Text;

namespace EduGrade.Data.Models
{
    public class Grade
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public string SubjectName { get; set; }
        public int GradeValue { get; set; }
    }
}

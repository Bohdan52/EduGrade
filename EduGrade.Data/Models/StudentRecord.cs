namespace EduGrade.Data.Models
{
    public class StudentRecord
    {
        public DateTime LessonDate { get; set; }
        public string SubjectName { get; set; } = string.Empty;
        public string LessonTypeName { get; set; } = string.Empty;
        public bool IsPresent { get; set; }
        public int? GradeValue { get; set; }
    }
}
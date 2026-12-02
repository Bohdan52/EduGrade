namespace EduGrade.Data.Models
{
    public class Lesson
    {
        public int Id { get; set; }
        public int AssignmentId { get; set; }
        public int LessonTypeId { get; set; }
        public DateTime LessonDate { get; set; }
        public string? Topic { get; set; }
        public string TypeName { get; set; } = string.Empty;
    }
}
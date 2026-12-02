namespace EduGrade.Data.Models
{
    public class JournalEntry
    {
        public int Id { get; set; }
        public int LessonId { get; set; }
        public int StudentId { get; set; }
        public bool IsPresent { get; set; } = true;
        public int? GradeValue { get; set; }
        public string? Comment { get; set; }
        public string StudentName { get; set; } = string.Empty;
    }
}
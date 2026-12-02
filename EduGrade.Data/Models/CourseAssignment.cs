namespace EduGrade.Data.Models
{
    public class CourseAssignment
    {
        public int Id { get; set; }
        public int GroupId { get; set; }
        public int SubjectId { get; set; }
        public int TeacherId { get; set; }
        public int PeriodId { get; set; }
        public string ControlType { get; set; } = string.Empty;

        // лише для відображення (з JOIN)
        public string GroupName { get; set; } = string.Empty;
        public string SubjectName { get; set; } = string.Empty;
        public string TeacherName { get; set; } = string.Empty;
        public string PeriodName { get; set; } = string.Empty;
        public string DisplayText => $"{PeriodName} | {GroupName} | {SubjectName} | {TeacherName}";
    }
}
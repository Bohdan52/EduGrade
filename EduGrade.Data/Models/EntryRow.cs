namespace EduGrade.App
{
    public sealed class EntryRow
    {
        public int Id { get; init; }
        public string StudentName { get; init; } = string.Empty;
        public bool IsPresent { get; set; }
        public string GradeText { get; set; } = string.Empty;
        public string Comment { get; set; } = string.Empty;
    }
}
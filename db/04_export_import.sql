SET XACT_ABORT ON;
GO
BEGIN TRANSACTION;

DELETE FROM EduGrade_DB2.dbo.Report_StudentPerformance;
DELETE FROM EduGrade_DB2.dbo.Report_SubjectStats;

INSERT INTO EduGrade_DB2.dbo.Report_StudentPerformance (StudentId, FullName, GroupName, AverageGrade)
SELECT s.Id, s.FullName, gr.Name,
       CAST(AVG(CAST(j.GradeValue AS DECIMAL(5,2))) AS DECIMAL(5,2))
FROM EduGrade_DB1.dbo.Students s
JOIN EduGrade_DB1.dbo.StudentGroups gr ON gr.Id = s.GroupId
LEFT JOIN EduGrade_DB1.dbo.JournalEntries j ON j.StudentId = s.Id AND j.GradeValue IS NOT NULL
GROUP BY s.Id, s.FullName, gr.Name;

INSERT INTO EduGrade_DB2.dbo.Report_SubjectStats (SubjectName, TotalGrades, AverageGrade)
SELECT sub.Name, COUNT(j.GradeValue),
       CAST(AVG(CAST(j.GradeValue AS DECIMAL(5,2))) AS DECIMAL(5,2))
FROM EduGrade_DB1.dbo.JournalEntries j
JOIN EduGrade_DB1.dbo.Lessons l            ON l.Id = j.LessonId
JOIN EduGrade_DB1.dbo.CourseAssignments ca ON ca.Id = l.AssignmentId
JOIN EduGrade_DB1.dbo.Subjects sub         ON sub.Id = ca.SubjectId
WHERE j.GradeValue IS NOT NULL
GROUP BY sub.Name;
COMMIT TRANSACTION;
GO
SELECT * FROM EduGrade_DB2.dbo.Report_StudentPerformance;
SELECT * FROM EduGrade_DB2.dbo.Report_SubjectStats;
GO
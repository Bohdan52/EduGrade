SET XACT_ABORT ON;
GO
BEGIN TRANSACTION;

DELETE FROM EduGrade_DB2.dbo.Report_StudentPerformance;
DELETE FROM EduGrade_DB2.dbo.Report_Gradebook;
DELETE FROM EduGrade_DB2.dbo.Report_Attendance;

-- Звіт 3: загальний середній бал студента
INSERT INTO EduGrade_DB2.dbo.Report_StudentPerformance (StudentId, FullName, GroupName, AverageGrade)
SELECT s.Id, s.FullName, gr.Name,
       CAST(AVG(CAST(j.GradeValue AS DECIMAL(5,2))) AS DECIMAL(5,2))
FROM EduGrade_DB1.dbo.Students s
JOIN EduGrade_DB1.dbo.StudentGroups gr ON gr.Id = s.GroupId
LEFT JOIN EduGrade_DB1.dbo.JournalEntries j ON j.StudentId = s.Id AND j.GradeValue IS NOT NULL
GROUP BY s.Id, s.FullName, gr.Name;

-- Звіт 1: середній бал кожного студента групи за кожним призначенням
INSERT INTO EduGrade_DB2.dbo.Report_Gradebook
       (PeriodName, GroupName, SubjectName, TeacherName, StudentName, GradesCount, AverageGrade)
SELECT p.Name, g.Name, sub.Name, t.FullName, st.FullName,
       COUNT(j.GradeValue),
       CAST(AVG(CAST(j.GradeValue AS DECIMAL(5,2))) AS DECIMAL(5,2))
FROM EduGrade_DB1.dbo.CourseAssignments ca
JOIN EduGrade_DB1.dbo.AcademicPeriods p ON p.Id = ca.PeriodId
JOIN EduGrade_DB1.dbo.StudentGroups g   ON g.Id = ca.GroupId
JOIN EduGrade_DB1.dbo.Subjects sub      ON sub.Id = ca.SubjectId
JOIN EduGrade_DB1.dbo.Teachers t        ON t.Id = ca.TeacherId
JOIN EduGrade_DB1.dbo.Students st       ON st.GroupId = ca.GroupId
LEFT JOIN EduGrade_DB1.dbo.Lessons l        ON l.AssignmentId = ca.Id
LEFT JOIN EduGrade_DB1.dbo.JournalEntries j ON j.LessonId = l.Id AND j.StudentId = st.Id
GROUP BY p.Name, g.Name, sub.Name, t.FullName, st.Id, st.FullName;

-- Звіт 2: кількість занять і присутностей студента за семестр
INSERT INTO EduGrade_DB2.dbo.Report_Attendance
       (PeriodName, GroupName, StudentName, TotalLessons, PresentLessons)
SELECT p.Name, g.Name, st.FullName,
       COUNT(j.Id),
       SUM(CASE WHEN j.IsPresent = 1 THEN 1 ELSE 0 END)
FROM EduGrade_DB1.dbo.CourseAssignments ca
JOIN EduGrade_DB1.dbo.AcademicPeriods p ON p.Id = ca.PeriodId
JOIN EduGrade_DB1.dbo.StudentGroups g   ON g.Id = ca.GroupId
JOIN EduGrade_DB1.dbo.Students st       ON st.GroupId = ca.GroupId
LEFT JOIN EduGrade_DB1.dbo.Lessons l        ON l.AssignmentId = ca.Id
LEFT JOIN EduGrade_DB1.dbo.JournalEntries j ON j.LessonId = l.Id AND j.StudentId = st.Id
GROUP BY p.Name, g.Name, st.Id, st.FullName;

COMMIT TRANSACTION;
GO

SELECT * FROM EduGrade_DB2.dbo.Report_StudentPerformance;
SELECT * FROM EduGrade_DB2.dbo.Report_Gradebook;
SELECT * FROM EduGrade_DB2.dbo.Report_Attendance;
GO
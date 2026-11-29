SET XACT_ABORT ON;
GO
BEGIN TRANSACTION;

DELETE FROM EduGrade_DB2.dbo.Report_StudentPerformance;
DELETE FROM EduGrade_DB2.dbo.Report_SubjectStats;

INSERT INTO EduGrade_DB2.dbo.Report_StudentPerformance (StudentId, FullName, GroupName, AverageGrade)
SELECT s.Id, s.FullName, gr.Name,
       CAST(AVG(CAST(g.GradeValue AS DECIMAL(5,2))) AS DECIMAL(5,2))
FROM EduGrade_DB1.dbo.Students s
JOIN EduGrade_DB1.dbo.StudentGroups gr ON gr.Id = s.GroupId
LEFT JOIN EduGrade_DB1.dbo.Grades g ON g.StudentId = s.Id
GROUP BY s.Id, s.FullName, gr.Name;

INSERT INTO EduGrade_DB2.dbo.Report_SubjectStats (SubjectName, TotalGrades, AverageGrade)
SELECT sub.Name, COUNT(*),
       CAST(AVG(CAST(g.GradeValue AS DECIMAL(5,2))) AS DECIMAL(5,2))
FROM EduGrade_DB1.dbo.Grades g
JOIN EduGrade_DB1.dbo.Subjects sub ON sub.Id = g.SubjectId
GROUP BY sub.Name;

COMMIT TRANSACTION;
GO
SELECT * FROM EduGrade_DB2.dbo.Report_StudentPerformance;
SELECT * FROM EduGrade_DB2.dbo.Report_SubjectStats;
GO
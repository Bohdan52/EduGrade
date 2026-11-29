USE EduGrade_DB1;
GO
INSERT INTO dbo.Students (FullName, GroupName) VALUES
(N'Іваненко Іван',    N'ІПЗ-31'),
(N'Петренко Петро',   N'ІПЗ-31'),
(N'Сидоренко Оксана', N'ІПЗ-32');

INSERT INTO dbo.Grades (StudentId, SubjectName, GradeValue) VALUES
(1, N'КПЗ', 85),
(1, N'Бази даних', 92),
(3, N'КПЗ', 100);
GO
USE EduGrade_DB1;
GO
INSERT INTO dbo.StudentGroups (Name) VALUES (N'ІПЗ-31'), (N'ІПЗ-32');

INSERT INTO dbo.Students (FullName, GroupId) VALUES
(N'Іваненко Іван',    1),
(N'Петренко Петро',   1),
(N'Сидоренко Оксана', 2);

INSERT INTO dbo.Subjects (Name) VALUES (N'КПЗ'), (N'Бази даних'), (N'Програмування');

INSERT INTO dbo.Grades (StudentId, SubjectId, GradeValue) VALUES
(1, 1, 85),
(1, 2, 92),
(3, 1, 100);
GO

INSERT INTO dbo.Teachers (FullName, Position) VALUES
(N'Коваленко Ольга Петрівна', N'доцент'),
(N'Мельник Андрій Васильович', N'старший викладач');

INSERT INTO dbo.AcademicPeriods (Name, StartDate, EndDate) VALUES
(N'2026/2027, 1 семестр', '2026-09-01', '2027-01-31'),
(N'2026/2027, 2 семестр', '2027-02-01', '2027-06-30');
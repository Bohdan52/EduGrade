USE EduGrade_DB1;
GO
INSERT INTO dbo.StudentGroups (Name) VALUES (N'ІПЗ-31'), (N'ІПЗ-32');

INSERT INTO dbo.Students (FullName, GroupId) VALUES
(N'Іваненко Іван',    1),
(N'Петренко Петро',   1),
(N'Сидоренко Оксана', 2);

INSERT INTO dbo.Subjects (Name) VALUES (N'КПЗ'), (N'Бази даних'), (N'Програмування');

INSERT INTO dbo.Teachers (FullName, Position) VALUES
(N'Коваленко Ольга Петрівна', N'доцент'),
(N'Мельник Андрій Васильович', N'старший викладач');

INSERT INTO dbo.AcademicPeriods (Name, StartDate, EndDate) VALUES
(N'2026/2027, 1 семестр', '2026-09-01', '2027-01-31'),
(N'2026/2027, 2 семестр', '2027-02-01', '2027-06-30');

INSERT INTO dbo.LessonTypes (Name) VALUES
(N'Лекція'), (N'Практичне заняття'), (N'Лабораторна робота');

INSERT INTO dbo.CourseAssignments (GroupId, SubjectId, TeacherId, PeriodId, ControlType) VALUES
(1, 1, 1, 1, N'залік'),
(1, 2, 2, 1, N'іспит'),
(2, 1, 1, 1, N'залік');
GO

-- Заняття та журнал: процедура створює рядки журналу для всіх студентів групи
DECLARE @l1 INT, @l2 INT, @l3 INT, @l4 INT;

EXEC dbo.sp_CreateLessonWithJournal 1, 2, '2026-09-08', N'Основи UML',        @l1 OUTPUT;
EXEC dbo.sp_CreateLessonWithJournal 1, 2, '2026-09-15', N'Діаграми класів',   @l2 OUTPUT;
EXEC dbo.sp_CreateLessonWithJournal 2, 3, '2026-09-10', N'Створення таблиць', @l3 OUTPUT;
EXEC dbo.sp_CreateLessonWithJournal 3, 2, '2026-09-09', N'Основи UML',        @l4 OUTPUT;

UPDATE dbo.JournalEntries SET GradeValue = 85 WHERE LessonId = @l1 AND StudentId = 1;
UPDATE dbo.JournalEntries SET IsPresent = 0   WHERE LessonId = @l1 AND StudentId = 2;
UPDATE dbo.JournalEntries SET GradeValue = 90 WHERE LessonId = @l2 AND StudentId = 1;
UPDATE dbo.JournalEntries SET GradeValue = 70 WHERE LessonId = @l2 AND StudentId = 2;
UPDATE dbo.JournalEntries SET GradeValue = 92 WHERE LessonId = @l3 AND StudentId = 1;
UPDATE dbo.JournalEntries SET GradeValue = 80 WHERE LessonId = @l3 AND StudentId = 2;
UPDATE dbo.JournalEntries SET GradeValue = 100 WHERE LessonId = @l4 AND StudentId = 3;
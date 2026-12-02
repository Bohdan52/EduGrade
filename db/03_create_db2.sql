USE master;
GO
IF DB_ID(N'EduGrade_DB2') IS NOT NULL
BEGIN
    ALTER DATABASE EduGrade_DB2 SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE EduGrade_DB2;
END
GO
CREATE DATABASE EduGrade_DB2;
GO
USE EduGrade_DB2;
GO

-- Звіт 3: рейтинг студентів
CREATE TABLE dbo.Report_StudentPerformance (
    StudentId    INT           NOT NULL CONSTRAINT PK_Report_StudentPerformance PRIMARY KEY,
    FullName     NVARCHAR(100) NOT NULL,
    GroupName    NVARCHAR(50)  NOT NULL,
    AverageGrade DECIMAL(5,2)  NULL      -- NULL, якщо в студента ще немає оцінок
);
GO

-- Звіт 1: відомість успішності (студент × дисципліна × семестр)
CREATE TABLE dbo.Report_Gradebook (
    Id           INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Report_Gradebook PRIMARY KEY,
    PeriodName   NVARCHAR(50)  NOT NULL,
    GroupName    NVARCHAR(50)  NOT NULL,
    SubjectName  NVARCHAR(100) NOT NULL,
    TeacherName  NVARCHAR(100) NOT NULL,
    StudentName  NVARCHAR(100) NOT NULL,
    GradesCount  INT           NOT NULL,
    AverageGrade DECIMAL(5,2)  NULL
);
GO

-- Звіт 2: відвідуваність (студент × семестр)
CREATE TABLE dbo.Report_Attendance (
    Id             INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Report_Attendance PRIMARY KEY,
    PeriodName     NVARCHAR(50)  NOT NULL,
    GroupName      NVARCHAR(50)  NOT NULL,
    StudentName    NVARCHAR(100) NOT NULL,
    TotalLessons   INT           NOT NULL,
    PresentLessons INT           NOT NULL
);
GO
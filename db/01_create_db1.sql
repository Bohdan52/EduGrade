USE master;
GO
IF DB_ID(N'EduGrade_DB1') IS NOT NULL
BEGIN
    ALTER DATABASE EduGrade_DB1 SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE EduGrade_DB1;
END
GO
CREATE DATABASE EduGrade_DB1;
GO
USE EduGrade_DB1;
GO

CREATE TABLE dbo.StudentGroups (
    Id   INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_StudentGroups PRIMARY KEY,
    Name NVARCHAR(50) NOT NULL CONSTRAINT UQ_StudentGroups_Name UNIQUE
);
GO

CREATE TABLE dbo.Students (
    Id       INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Students PRIMARY KEY,
    FullName NVARCHAR(100) NOT NULL,
    GroupId  INT NOT NULL,
    CONSTRAINT FK_Students_StudentGroups FOREIGN KEY (GroupId)
    REFERENCES dbo.StudentGroups(Id)          
);
GO

CREATE TABLE dbo.Grades (
    Id          INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Grades PRIMARY KEY,
    StudentId   INT          NOT NULL,
    SubjectName NVARCHAR(50) NOT NULL,
    GradeValue  INT          NOT NULL,
    CONSTRAINT FK_Grades_Students FOREIGN KEY (StudentId)
        REFERENCES dbo.Students(Id) ON DELETE CASCADE,
    CONSTRAINT CK_Grades_Value CHECK (GradeValue BETWEEN 0 AND 100)
);
GO

CREATE OR ALTER PROCEDURE dbo.sp_AddGrade
    @StudentId   INT,
    @SubjectName NVARCHAR(50),
    @GradeValue  INT
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM dbo.Students WHERE Id = @StudentId)
        INSERT INTO dbo.Grades (StudentId, SubjectName, GradeValue)
        VALUES (@StudentId, @SubjectName, @GradeValue);
    ELSE
        RAISERROR(N'Студента з таким ID не існує!', 16, 1);
END
GO
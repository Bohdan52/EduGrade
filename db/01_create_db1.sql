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

CREATE TABLE dbo.Subjects (
    Id   INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Subjects PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL CONSTRAINT UQ_Subjects_Name UNIQUE
);
GO

CREATE TABLE dbo.Teachers (
    Id       INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Teachers PRIMARY KEY,
    FullName NVARCHAR(100) NOT NULL,
    Position NVARCHAR(100) NULL
);
GO

CREATE TABLE dbo.AcademicPeriods (
    Id        INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_AcademicPeriods PRIMARY KEY,
    Name      NVARCHAR(50) NOT NULL CONSTRAINT UQ_AcademicPeriods_Name UNIQUE,
    StartDate DATE NOT NULL,
    EndDate   DATE NOT NULL,
    CONSTRAINT CK_AcademicPeriods_Dates CHECK (EndDate > StartDate)
);
GO

CREATE TABLE dbo.LessonTypes (
    Id   INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_LessonTypes PRIMARY KEY,
    Name NVARCHAR(50) NOT NULL CONSTRAINT UQ_LessonTypes_Name UNIQUE
);
GO

CREATE TABLE dbo.CourseAssignments (
    Id          INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_CourseAssignments PRIMARY KEY,
    GroupId     INT NOT NULL,
    SubjectId   INT NOT NULL,
    TeacherId   INT NOT NULL,
    PeriodId    INT NOT NULL,
    ControlType NVARCHAR(10) NOT NULL,
    CONSTRAINT FK_CourseAssignments_Groups   FOREIGN KEY (GroupId)   REFERENCES dbo.StudentGroups(Id),
    CONSTRAINT FK_CourseAssignments_Subjects FOREIGN KEY (SubjectId) REFERENCES dbo.Subjects(Id),
    CONSTRAINT FK_CourseAssignments_Teachers FOREIGN KEY (TeacherId) REFERENCES dbo.Teachers(Id),
    CONSTRAINT FK_CourseAssignments_Periods  FOREIGN KEY (PeriodId)  REFERENCES dbo.AcademicPeriods(Id),
    CONSTRAINT UQ_CourseAssignments UNIQUE (GroupId, SubjectId, PeriodId),
    CONSTRAINT CK_CourseAssignments_Control CHECK (ControlType IN (N'залік', N'іспит'))
);
GO

CREATE TABLE dbo.Lessons (
    Id           INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Lessons PRIMARY KEY,
    AssignmentId INT NOT NULL,
    LessonTypeId INT NOT NULL,
    LessonDate   DATE NOT NULL,
    Topic        NVARCHAR(200) NULL,
    CONSTRAINT FK_Lessons_Assignments FOREIGN KEY (AssignmentId) REFERENCES dbo.CourseAssignments(Id),
    CONSTRAINT FK_Lessons_LessonTypes FOREIGN KEY (LessonTypeId) REFERENCES dbo.LessonTypes(Id)
);
GO

CREATE TABLE dbo.JournalEntries (
    Id         INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_JournalEntries PRIMARY KEY,
    LessonId   INT NOT NULL,
    StudentId  INT NOT NULL,
    IsPresent  BIT NOT NULL CONSTRAINT DF_JournalEntries_IsPresent DEFAULT 1,
    GradeValue INT NULL,
    Comment    NVARCHAR(200) NULL,
    CONSTRAINT FK_JournalEntries_Lessons  FOREIGN KEY (LessonId)  REFERENCES dbo.Lessons(Id)  ON DELETE CASCADE,
    CONSTRAINT FK_JournalEntries_Students FOREIGN KEY (StudentId) REFERENCES dbo.Students(Id) ON DELETE CASCADE,
    CONSTRAINT UQ_JournalEntries UNIQUE (LessonId, StudentId),
    CONSTRAINT CK_JournalEntries_Grade CHECK (GradeValue BETWEEN 0 AND 100),
    CONSTRAINT CK_JournalEntries_PresentGrade CHECK (IsPresent = 1 OR GradeValue IS NULL)
);
GO

CREATE OR ALTER PROCEDURE dbo.sp_CreateLessonWithJournal
    @AssignmentId INT,
    @LessonTypeId INT,
    @LessonDate   DATE,
    @Topic        NVARCHAR(200) = NULL,
    @LessonId     INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        IF NOT EXISTS (SELECT 1
                       FROM dbo.CourseAssignments ca
                       JOIN dbo.AcademicPeriods p ON p.Id = ca.PeriodId
                       WHERE ca.Id = @AssignmentId
                         AND @LessonDate BETWEEN p.StartDate AND p.EndDate)
            THROW 50001, N'Призначення не існує або дата заняття виходить за межі семестру!', 1;

        BEGIN TRANSACTION;

        INSERT INTO dbo.Lessons (AssignmentId, LessonTypeId, LessonDate, Topic)
        VALUES (@AssignmentId, @LessonTypeId, @LessonDate, @Topic);
        SET @LessonId = SCOPE_IDENTITY();

        -- порожні рядки журналу для всіх студентів групи призначення
        INSERT INTO dbo.JournalEntries (LessonId, StudentId)
        SELECT @LessonId, s.Id
        FROM dbo.CourseAssignments ca
        JOIN dbo.Students s ON s.GroupId = ca.GroupId
        WHERE ca.Id = @AssignmentId;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_AddGroupWithStudent
    @GroupName NVARCHAR(50),
    @FullName  NVARCHAR(100),
    @GroupId   INT OUTPUT,
    @StudentId INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        INSERT INTO dbo.StudentGroups (Name) VALUES (@GroupName);
        SET @GroupId = SCOPE_IDENTITY();

        INSERT INTO dbo.Students (FullName, GroupId) VALUES (@FullName, @GroupId);
        SET @StudentId = SCOPE_IDENTITY();

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO
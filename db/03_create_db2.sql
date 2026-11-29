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

CREATE TABLE dbo.Report_StudentPerformance (
    StudentId    INT PRIMARY KEY,
    FullName     NVARCHAR(100) NOT NULL,
    GroupName    NVARCHAR(50)  NOT NULL,
    AverageGrade DECIMAL(5,2)  NULL   
);

CREATE TABLE dbo.Report_SubjectStats (
    SubjectName  NVARCHAR(50) PRIMARY KEY,
    TotalGrades  INT          NOT NULL,
    AverageGrade DECIMAL(5,2) NOT NULL
);
GO
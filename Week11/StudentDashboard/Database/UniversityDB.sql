-- UniversityDB -- the SSMS script from the Week 11 slides (12-13).
-- Optional: the application runs the same script automatically on first start.

CREATE DATABASE UniversityDB;
GO
USE UniversityDB;
GO
CREATE TABLE Students
(
    StudentID  INT IDENTITY(1,1) PRIMARY KEY,
    FullName   NVARCHAR(100) NOT NULL,
    Department NVARCHAR(100),
    GPA        DECIMAL(3,2)
);
GO
INSERT INTO Students (FullName, Department, GPA) VALUES
    (N'Ahmed Ali',     N'Computer Science', 3.50),
    (N'Sara Mohammed', N'Computer Eng.',    3.80),
    (N'Omar Hassan',   N'Cybersecurity',    3.20),
    (N'Elif Demir',    N'Computer Eng.',    1.85),
    (N'Can Yilmaz',    N'Computer Science', 2.65);
GO
SELECT * FROM Students;

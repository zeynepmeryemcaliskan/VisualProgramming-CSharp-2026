-- Step 2: INSERT 10 students (invented names, real departments, Ids 20250001-20250010)
-- Every INSERT names its columns; the receipt must say 1 row affected.
INSERT INTO Students (Id, Name, Department, Level, GPA) VALUES (20250001, 'Elif Demir',    'Computer Engineering',                 3, 3.40);
INSERT INTO Students (Id, Name, Department, Level, GPA) VALUES (20250002, 'Ahmet Yilmaz',  'Computer Engineering',                 2, 2.85);
INSERT INTO Students (Id, Name, Department, Level, GPA) VALUES (20250003, 'Zeynep Kaya',   'Electrical and Electronics Engineering', 4, 3.72);
INSERT INTO Students (Id, Name, Department, Level, GPA) VALUES (20250004, 'Mehmet Celik',  'Mechanical Engineering',               1, 2.10);
INSERT INTO Students (Id, Name, Department, Level, GPA) VALUES (20250005, 'Ayse Sahin',    'Civil Engineering',                    3, 3.05);
INSERT INTO Students (Id, Name, Department, Level, GPA) VALUES (20250006, 'Can Ozturk',    'Computer Engineering',                 4, 3.90);
INSERT INTO Students (Id, Name, Department, Level, GPA) VALUES (20250007, 'Selin Arslan',  'Industrial Engineering',               2, 2.60);
INSERT INTO Students (Id, Name, Department, Level, GPA) VALUES (20250008, 'Burak Dogan',   'Mechatronics Engineering',             3, 1.95);
INSERT INTO Students (Id, Name, Department, Level, GPA) VALUES (20250009, 'Aylin Koc',     'Electrical and Electronics Engineering', 1, 3.15);
INSERT INTO Students (Id, Name, Department, Level, GPA) VALUES (20250010, 'Emre Aydin',    'Mechanical Engineering',               2, 2.45);
-- Verify: ten rows
SELECT COUNT(*) AS Total FROM Students;

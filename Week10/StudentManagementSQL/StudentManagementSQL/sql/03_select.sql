-- Step 3: Five SELECTs (named columns only, never SELECT *)
-- 3a. Columns: choose what to see
SELECT Id, Name, GPA FROM Students;
-- 3b. WHERE: only Computer Engineering students
SELECT Id, Name, Level FROM Students WHERE Department = 'Computer Engineering';
-- 3c. LIKE: names that start with A
SELECT Id, Name, Department FROM Students WHERE Name LIKE 'A%';
-- 3d. ORDER BY: highest GPA first
SELECT Name, GPA FROM Students ORDER BY GPA DESC;
-- 3e. Named (aliased) columns: honour students, alphabetical
SELECT Name AS Student, Department AS Dept, GPA AS Average FROM Students WHERE GPA >= 3.0 ORDER BY Name;

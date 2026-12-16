-- Step 6: Safety procedure (Before SELECT -> operation -> After SELECT, always in pairs)
-- 6a. The schema is the second wall: GPA 4.50 breaks CHECK (expected: error, 0 rows)
INSERT INTO Students (Id, Name, Department, Level, GPA) VALUES (20250011, 'Test Student', 'Computer Engineering', 2, 4.50);
-- 6b. A duplicate PRIMARY KEY is refused (expected: error)
INSERT INTO Students (Id, Name, Department, Level, GPA) VALUES (20250001, 'Copy of Elif', 'Computer Engineering', 3, 3.00);
-- 6c. A risky change inside a transaction: see it, then ROLLBACK
SELECT Id, Name, GPA FROM Students WHERE Department = 'Civil Engineering';
BEGIN TRANSACTION;
UPDATE Students SET GPA = 0 WHERE Department = 'Civil Engineering';
SELECT Id, Name, GPA FROM Students WHERE Department = 'Civil Engineering';
ROLLBACK;
SELECT Id, Name, GPA FROM Students WHERE Department = 'Civil Engineering';
-- 6d. Integrity check and a backup copy, then prove the backup can be read
PRAGMA integrity_check;
VACUUM INTO 'backup.db';
ATTACH DATABASE 'backup.db' AS bak;
SELECT COUNT(*) AS RowsInBackup FROM bak.Students;
DETACH DATABASE bak;

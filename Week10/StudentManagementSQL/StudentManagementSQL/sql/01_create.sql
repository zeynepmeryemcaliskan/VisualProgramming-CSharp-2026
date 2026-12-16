-- Step 1: CREATE StudentManagement.db and the Students table
-- The database file is created the first time it is opened.
DROP TABLE IF EXISTS Students;
CREATE TABLE Students (
    Id         INTEGER PRIMARY KEY,
    Name       TEXT    NOT NULL,
    Department TEXT    NOT NULL,
    Level      INTEGER CHECK (Level BETWEEN 1 AND 4),
    GPA        REAL    DEFAULT 0.0 CHECK (GPA BETWEEN 0 AND 4)
);
-- Trust, but verify: read the schema back before the first insert
PRAGMA table_info(Students);

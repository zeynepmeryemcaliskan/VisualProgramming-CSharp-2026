-- Step 4: UPDATE one student by key, verified on both sides
-- Safety Trio: WHERE written first; SELECT before; prediction = 1 row (Id is the PRIMARY KEY)
SELECT Id, Name, GPA FROM Students WHERE Id = 20250004;
UPDATE Students SET GPA = 2.55 WHERE Id = 20250004;
-- After: the same SELECT must show the new GPA
SELECT Id, Name, GPA FROM Students WHERE Id = 20250004;

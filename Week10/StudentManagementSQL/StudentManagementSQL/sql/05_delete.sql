-- Step 5: DELETE one student, confirmed, absence verified
-- Safety Trio: WHERE written first; SELECT before; prediction = 1 row
SELECT Id, Name, Department FROM Students WHERE Id = 20250008;
DELETE FROM Students WHERE Id = 20250008;
-- After: the same SELECT must return no rows, and the total drops from 10 to 9
SELECT Id, Name, Department FROM Students WHERE Id = 20250008;
SELECT COUNT(*) AS Total FROM Students;

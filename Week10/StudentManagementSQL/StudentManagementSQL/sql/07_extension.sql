-- Step 7 (optional extension): the best student
SELECT MAX(GPA) AS BestGPA FROM Students;
-- Who has it? Compare with a subquery so ties are not lost
SELECT Id, Name, Department, GPA FROM Students WHERE GPA = (SELECT MAX(GPA) FROM Students);

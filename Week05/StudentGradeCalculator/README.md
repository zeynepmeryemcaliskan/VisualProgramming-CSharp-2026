# Student Grade Calculator

**CPE 317 – Visual Programming · Week 05 · Lab 4**
Windows Forms application (C#, .NET Framework 4.8)

## Description

Reads quiz, midterm and final marks and calculates the total and the letter grade. It is the Week 2 grade logic inside a Windows Forms application.

## Features

- Total = Quiz + Midterm + Final (maximum 100)
- Letter grade with `if – else if`: A ≥ 90, B ≥ 80, C ≥ 70, D ≥ 60, otherwise F
- Reusable `ReadMark()` method: one validation rule, written once

## Controls Used

| Control | Name | Role |
|---|---|---|
| TextBox | `txtName` | student name |
| TextBox | `txtQuiz` | quiz mark (0–20) |
| TextBox | `txtMidterm` | midterm mark (0–30) |
| TextBox | `txtFinal` | final mark (0–50) |
| Button | `btnCalculate` | calculates |
| Label | `lblTotal` | total |
| Label | `lblGrade` | letter grade |

## Validation Rules

- Name cannot be empty.
- Every mark must be a whole number (`int.TryParse`).
- Quiz 0–20, Midterm 0–30, Final 0–50. Out-of-range values are rejected.

## Test Plan

| # | Test | Input | Expected | Result |
|---|---|---|---|---|
| 1 | Valid | 20 · 30 · 45 | Total 95, Grade A | ✅ |
| 2 | All zeros | 0 · 0 · 0 | Total 0, Grade F | ✅ |
| 3 | Maximum | 20 · 30 · 50 | Total 100, Grade A | ✅ |
| 4 | Not a number | Quiz = abc | message, no crash | ✅ |
| 5 | Negative | Quiz = −10 | rejected as invalid | ✅ |
| 6 | Out of range | Final = 150 | rejected as out of range | ✅ |

## Screenshots

![Empty form](screenshots/form.png)

![Test 1: Total 95, Grade A](screenshots/grade-a.png)

![Test 4: Quiz = abc rejected](screenshots/invalid-input.png)

## How to Run

1. Open `StudentGradeCalculator.sln` in Visual Studio 2022.
2. Press **F5**.

## AI Usage

| Field | Answer |
|---|---|
| 1. AI tool used | Claude (Anthropic), Claude Code |
| 2. Prompt | "Write the CPE 317 project *Student Grade Calculator* following the code style of the lecture slides." |
| 3. Generated code | `Form1.cs`, `Form1.Designer.cs` |
| 4. What I understood | The form follows input → process → output. To avoid writing the same check three times, `ReadMark(TextBox, name, max, out mark)` validates one mark (a whole number between 0 and its maximum: Quiz 20, Midterm 30, Final 50, so the total is at most 100) and returns `false` at the first error. The letter grade comes from an `if – else if` chain that tests from the highest limit down, so each total falls into exactly one branch and the last `else` gives F. |
| 5. What I tested | All six tests from the slide (see Test Plan). |
| 6. Problem found | The slide does not state the maximum of each mark. |
| 7. Modification I made | Used Quiz 20 / Midterm 30 / Final 50, so that test 3 (20 + 30 + 50) gives 100. |
| 8. Why it was necessary | Test 6 (*Final = 150 → out of range*) needs an upper limit for each field. |

## Known Limitations

- Only whole-number marks are accepted.

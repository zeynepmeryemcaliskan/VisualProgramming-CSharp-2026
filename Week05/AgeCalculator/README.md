# Age Calculator

**CPE 317 – Visual Programming · Week 05 · Lab 2**
Windows Forms application (C#, .NET Framework 4.8)

## Description

Calculates a person's approximate age from the birth year. It uses `int.TryParse`, so input such as *abc* no longer crashes the program.

## Features

- Name and birth year input
- Age = current year − birth year
- `TryParse` instead of `int.Parse`: no FormatException

## Controls Used

| Control | Name | Role |
|---|---|---|
| TextBox | `txtName` | name |
| TextBox | `txtBirthYear` | birth year |
| Button | `btnCalculate` | calculates the age |
| Label | `lblResult` | result sentence |

## Validation Rules

- Name cannot be empty.
- Birth year must be a whole number (`int.TryParse`).
- Birth year must be between 1900 and the current year.

## Screenshots

![Empty form](screenshots/form.png)

![Valid result](screenshots/result.png)

!["abc" rejected](screenshots/invalid-year.png)

## How to Run

1. Open `AgeCalculator.sln` in Visual Studio 2022.
2. Press **F5**.

## AI Usage

| Field | Answer |
|---|---|
| 1. AI tool used | Claude (Anthropic), Claude Code |
| 2. Prompt | "Write the CPE 317 project *Age Calculator* following the code style of the lecture slides." |
| 3. Generated code | `Form1.cs`, `Form1.Designer.cs` |
| 4. What I understood | `int.Parse` crashes when the text is not a number, so I used `int.TryParse`: it returns `true` or `false` and gives the number through an `out` variable. A valid number is not enough, so a second check makes sure the year is between 1900 and the current year, which comes from `DateTime.Today.Year` instead of being hard-coded. Every failed check shows a message, focuses the wrong box and returns, so the calculation only runs with clean input. |
| 5. What I tested | 2004 gives the correct age. *abc* gives *Please enter a valid year.* 2050 and 1800 are rejected. |
| 6. Problem found | The first slide version uses `int.Parse`, which crashes on *abc*. |
| 7. Modification I made | Used `TryParse` and added a range check for the year. |
| 8. Why it was necessary | Format checks alone accept impossible years such as 2050. |

## Known Limitations

- The age is approximate: the birthday within the year is ignored.

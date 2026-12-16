# Course Registration System

**CPE 317 – Visual Programming · Week 06 · Assignment 5**
Windows Forms application (C#, .NET Framework 4.8)

## Description

A student registers for one or more courses. The form collects identity, academic level, study type, skills and courses. It validates them in reading order and builds a registration summary. It includes the bonus: a live course counter and total fee (courses × 100 TL).

## Features

- Register button as a *conductor*: `ValidateInput()` → `GetStudyType()` → `GetSelectedSkills()` → `GetSelectedCourses()` → `BuildSummary()`
- `ClearForm()` resets every control
- **Bonus:** multi-select course list, *Selected Courses: n*, *Total Fee = n × 100 TL*, updated live

## Controls Used

| Control | Name | Role |
|---|---|---|
| TextBox | `txtStudentName`, `txtStudentID` | name and ID |
| ComboBox (DropDownList) | `cmbLevel` | academic level, one of four |
| RadioButton in GroupBox | `rdoFullTime`, `rdoPartTime` | study type, exactly one |
| CheckBox | `chkCSharp`, `chkPython`, `chkSQL` | skills, any combination |
| ListBox (MultiSimple) | `lstCourses` | courses, visible multi-select list |
| Label | `lblSelectedCount`, `lblTotalFee` | bonus counter and fee |
| Button | `btnRegister`, `btnClear` | submit, reset |
| Label | `lblResult` | registration summary |
| GroupBox | `grpStudent`, `grpStudyType`, `grpSkills`, `grpCourses` | grouping |

## Validation Rules

- Name is required.
- Student ID is required and must be exactly 8 digits.
- A level must be selected (`SelectedIndex == -1` means empty).
- A study type must be chosen.
- At least one course must be selected.
- Skills are optional (*None* if none is checked).
- The first failed check shows a specific message and moves the cursor to that field (`Focus()`).

## Screenshots

![Empty form](screenshots/form.png)

![Registration summary with total fee](screenshots/summary.png)

![Validation message](screenshots/validation.png)

## How to Run

1. Open `CourseRegistrationSystem.sln` in Visual Studio 2022.
2. Press **F5**.

## AI Usage

| Field | Answer |
|---|---|
| 1. AI tool used | Claude (Anthropic), Claude Code |
| 2. Prompt | "Write the CPE 317 project *Course Registration System* following the code style of the lecture slides." |
| 3. Generated code | `Form1.cs`, `Form1.Designer.cs` |
| 4. What I understood | The Register handler is a conductor: it calls `ValidateInput`, `GetStudyType`, `GetSelectedSkills`, `GetSelectedCourses` and `BuildSummary` instead of doing everything itself. I chose each control by meaning: RadioButtons for the study type (exactly one choice), CheckBoxes for skills (zero or more), a ComboBox for the level and a multi-select ListBox for courses. `SelectedIndex == -1` means nothing is selected and `SelectedItems.Count == 0` means no course; `ValidateInput` stops at the first failed field with its own message. For the bonus, `lstCourses_SelectedIndexChanged` updates the course count and the fee (courses × 100 TL) live, and `ClearForm` puts every control back to its starting state. |
| 5. What I tested | Registration with 3 courses gives *Total Fee: 300 TL*; each empty required field shows its own message; Clear resets everything. |
| 6. Problem found | With no skill checked, the Skills line of the summary would be empty. |
| 7. Modification I made | `GetSelectedSkills()` returns *None* when the list is empty. |
| 8. Why it was necessary | Silence is not a state: the summary must always say something. |

## Known Limitations

- Registrations are not saved. Data is lost when the form closes.

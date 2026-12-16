# Internship Application

**CPE 317 – Visual Programming · Week 06 · Assignment 6**
Windows Forms application (C#, .NET Framework 4.8)

## Description

An internship application form with professional naming throughout. Every field is validated for **format** (is it shaped right?) and for **meaning** (does it make sense?). `ValidateApplication()` and `ClearForm()` are separate methods.

## Features

- Controlled input: MaskedTextBox for ID and phone, DropDownList ComboBoxes, bounded DateTimePicker
- `ValidateApplication()`: two-layer validation, first failure stops everything
- `ShowError()`: one failure rule (message + status line + `Focus()`)
- Status label: *Ready* → error text → *Application submitted successfully.*
- Three GroupBoxes in reading order: Identity → Contact → Internship

## Controls Used

| Control | Name | Role |
|---|---|---|
| MaskedTextBox | `mtxtStudentId` | student ID, mask `00000000` |
| TextBox | `txtName` | full name |
| ComboBox (DropDownList) | `cmbDepartment` | 8 departments |
| MaskedTextBox | `mtxtPhone` | phone, mask `0000-000-0000` |
| ComboBox (DropDownList) | `cmbSector` | sector |
| DateTimePicker | `dtpStartDate` | start date, bounded |
| Button | `btnSubmit`, `btnClear` | submit, reset |
| Label | `lblStatus` | status line |
| GroupBox | `grpIdentity`, `grpContact`, `grpInternship` | grouping |

## Validation Rules

- **Student ID**: format, all 8 digits (`MaskCompleted`). Meaning: starts with *20* (enrollment year).
- **Name**: format, not empty. Meaning: letters and spaces only, first and last name.
- **Department / Sector**: one must be selected.
- **Phone**: format, mask completed. Meaning: mobile number starting with *05*.
- **Start date**: `MinDate = Today`, `MaxDate = Today + 1 year`, checked again in code. A past date is not rejected, it is impossible to pick.

## Screenshots

![Empty form](screenshots/form.png)

![Successful submission](screenshots/submitted.png)

![Format / meaning validation message](screenshots/validation.png)

## How to Run

1. Open `InternshipApplication.sln` in Visual Studio 2022.
2. Press **F5**.

## AI Usage

| Field | Answer |
|---|---|
| 1. AI tool used | Claude (Anthropic), Claude Code |
| 2. Prompt | "Write the CPE 317 project *Internship Application* following the code style of the lecture slides." |
| 3. Generated code | `Form1.cs`, `Form1.Designer.cs` |
| 4. What I understood | Validation has two layers: format (is it shaped right?) and meaning (does it make sense?). The MaskedTextBox handles the format of the student ID and phone, and `MaskCompleted` tells me whether every digit was typed; then I check the meaning: the ID must start with 20, the phone with 05, and the name may contain only letters and spaces and must include a first and a last name. In `Form1_Load` the DateTimePicker gets `MinDate` = today and `MaxDate` = one year later, so a wrong date cannot even be picked, and `ValidateApplication` checks it again on purpose. `ShowError` keeps the failure rule in one place: status label, MessageBox and focus on the field. |
| 5. What I tested | Incomplete ID, ID not starting with 20, name with digits, single-word name, incomplete phone, phone not starting with 05, empty combos, a valid application; dates outside the window cannot be picked. |
| 6. Problem found | Format checks alone accepted meaningless values such as the ID *00000000* or the name *A1*. |
| 7. Modification I made | Added a meaning check after every format check (ID prefix, letters-only name, 05 phone prefix). |
| 8. Why it was necessary | The assignment requires every field validated for format **and** meaning. |

## Known Limitations

- Applications are not stored; the summary is shown in a MessageBox only.
- The ID prefix rule (20xx) is a simplified enrollment-year check.

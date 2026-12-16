# Mini Roster

**CPE 317 – Visual Programming · Week 7 · Practica: Build a Mini Roster**
Windows Forms application (C#, .NET Framework 4.8)

## Description

A small student roster on one form. Students are added from a TextBox, a NumericUpDown and a ComboBox
into a DataGridView, and the roster is saved to and loaded from `roster.csv`.
Built in the order given on the slide (steps 01–05), plus the bonus MonthCalendar.

## Features

| Step | Feature |
|---|---|
| 01 | ComboBox of departments, **DropDownList** style (pick only, no typing), filled in `Form1_Load` |
| 02 | DataGridView with columns **Name · Age · Department**; rows are added from the TextBox + NumericUpDown |
| 03 | **ToolTip** on the Add button (and on Delete, Save, Load); **ErrorProvider** rejects an empty name |
| 04 | **Save** writes the grid to `roster.csv` with `File.WriteAllLines` |
| 05 | **Load** reads it back with `File.ReadAllLines` + `Split(',')` |
| Bonus | **MonthCalendar** bolds today and the newest student's due date |
| Extra | **Delete** removes the selected row after a Yes/No confirmation; a student counter and a status label |

The due date uses the rule from the *"When is the book due back?"* slide:
added on Friday, Saturday or Sunday → +3 days; Monday–Thursday → +2 days.

## Controls Used

| Control | Name | Role |
|---|---|---|
| GroupBox | `grpNew` | groups the input fields |
| TextBox | `txtName` | student name |
| NumericUpDown | `nudAge` | age, 16–70 |
| ComboBox | `cmbDepartment` | department (DropDownList) |
| Button | `btnAdd`, `btnDelete`, `btnSave`, `btnLoad` | commands (`btnAdd` is also the form's AcceptButton: Enter adds) |
| DataGridView | `dgvRoster` | the roster (ReadOnly, FullRowSelect) |
| MonthCalendar | `monthCalendar1` | bonus: bolded dates |
| Label | `lblDue`, `lblCount`, `lblStatus` | due date, number of students, last action |
| ToolTip | `toolTip1` | hints before the click |
| ErrorProvider | `errorProvider1` | red "!" after a wrong click |

## Validation Rules

- The name is required: an empty (or only spaces) name shows the red **!** with *"Name is required"*.
- The name cannot contain a comma, because a comma is the separator in `roster.csv`.
- Typing a name clears the error.
- Age can only be 16–70: the NumericUpDown limits it (typing 99 becomes 70).
- The department cannot be typed: DropDownList allows only the listed choices.
- Load skips broken lines (wrong number of fields, age not a number) instead of crashing, and reports how many were skipped.
- Load without a `roster.csv` shows a message instead of an error.

## Test Plan

| # | Test | Expected | Result |
|---|---|---|---|
| 1 | Open the form | 5 departments, DropDownList, first one selected | ✅ |
| 2 | Type a new department into the ComboBox | not accepted; the list stays the same | ✅ |
| 3 | Hover over Add | tooltip *"Adds the student to the grid"* | ✅ |
| 4 | Add with an empty name | red !, *Name is required*, no row added | ✅ |
| 5 | Add *"Ali, Veli"* | red !, comma rejected, no row added | ✅ |
| 6 | Start typing a name | the red ! disappears | ✅ |
| 7 | Add 4 students | 4 rows, counter *Students: 4*, name box cleared | ✅ |
| 8 | Calendar after adding (Wednesday 16 Dec) | today and Friday 18 Dec are bold | ✅ |
| 9 | Type age 99 | clamped to 70 | ✅ |
| 10 | Delete → No | row stays | ✅ |
| 11 | Delete → Yes | row removed, counter 3 | ✅ |
| 12 | Save | `roster.csv` has 3 lines, opens in Notepad | ✅ |
| 13 | Clear the grid, then Load | 3 rows restored | ✅ |
| 14 | Load a file with 2 broken lines | 3 rows, *"2 bad lines skipped"* | ✅ |
| 15 | Load when `roster.csv` does not exist | message, no crash | ✅ |

Example `roster.csv` after test 12:

```
Abeer,20,Computer Engineering
Maha,19,Civil Engineering
Elif Demir,21,Computer Engineering
```

## Screenshots

![Empty form](screenshots/form.png)

![Empty name: ErrorProvider](screenshots/empty-name.png)

![Roster with bolded due date](screenshots/roster.png)

![Delete confirmation](screenshots/delete-confirm.png)

![Roster loaded back from roster.csv](screenshots/loaded.png)

## How to Run

1. Open `MiniRoster.sln` in Visual Studio 2022.
2. Press **F5**.
3. `roster.csv` is written next to `MiniRoster.exe` (`bin\Debug\net48\`).

## AI Usage

| Field | Answer |
|---|---|
| 1. AI tool used | Claude (Anthropic), Claude Code |
| 2. Prompt | "Build the Week 7 Practica *Mini Roster* (steps 01–05 and the MonthCalendar bonus) following the code style of the lecture slides." |
| 3. Generated code | `Form1.cs`, `Form1.Designer.cs` |
| 4. What I understood | The ComboBox is filled once in `Form1_Load`, and `DropDownList` means the user can only pick an item, not type a new one. `Rows.Add(name, age, department)` adds one row, with the values in the same order as the columns. The ToolTip gives a hint before the click; the ErrorProvider shows a red "!" next to the TextBox after a wrong click, and `SetError(txtName, "")` removes it. To save, I turn every grid row into one line `name,age,department` and write all lines with `File.WriteAllLines`; to load, `File.ReadAllLines` gives the lines back and `Split(',')` cuts each line into its three parts. That is why a comma inside a name is not allowed. `int.TryParse` checks the age so a broken line is skipped instead of crashing the program. For the bonus, `BoldedDates` gets an array of dates (today and the due date) and `UpdateBoldedDates()` redraws the calendar; the due date uses `DayOfWeek` and `AddDays` like the book example. |
| 5. What I tested | the 15 test cases above. |
| 6. Problem found | (1) A name with a comma (*"Ali, Veli"*) would be saved as 4 fields and could not be loaded back correctly. (2) With `int.Parse` as in the slide example, one broken line in `roster.csv` would throw an exception and stop the load. |
| 7. Modification I made | (1) The ErrorProvider rejects a comma in the name. (2) Load uses `int.TryParse` and skips lines that do not have exactly 3 fields, then reports how many were skipped. |
| 8. Why it was necessary | The CSV format uses the comma as separator, so the data must not contain it; and a program must not crash because of a damaged file. |

## Known Limitations

- `roster.csv` is always next to the `.exe`; there is no Save As / Open dialog.
- The due date is calculated from the day the student is added; it is not stored in the file.
- The MonthCalendar uses the Windows language, so on Turkish Windows the month and day names are Turkish.

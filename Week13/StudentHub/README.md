# Student Hub

**CPE 317 – Visual Programming · Week 13 · Lab 13 (User Controls + LINQ)**
Windows Forms application (C#, .NET Framework 4.8)

> **Note on the specification:** the Week 13 agenda lists *Lab 13 & Wrap-Up*, but its specification
> slides are not in the published PDF. This project was built from the two main Week 13 topics:
> **Part 01 – Custom Controls** (the `StudentInfoControl` example: properties, events, methods) and
> **Part 02 – LINQ** (filtering, projection, sorting, searching, aggregation, grouping), using the
> student data from the LINQ slides (Ahmed CS 85 · Sara CE 92 · Omar CS 74 · Layla EE 88 · Yusuf CE 79).

## Description

One form, two halves. On the left, a reusable **UserControl** (`StudentInfoControl`) edits one student;
the form only sees its properties, methods and events. On the right, a DataGridView shows the students
or the answer to a **LINQ question**. The query that produced the answer is printed under the buttons.

## Features

**StudentInfoControl** (`Controls/StudentInfoControl.cs`), built as in the slide *"Creating a User Control"*:

| Part | Members |
|---|---|
| Inner controls (private) | `picPhoto`, `txtId`, `txtName`, `txtEmail`, `cmbDept`, `nudGrade`, `btnSave`, `btnUpdate`, `errorProvider1` |
| Custom properties `[Category("Student Data")]` | `StudentId`, `StudentName`, `Email`, `Dept`, `Grade`, `EditMode` |
| Custom events | `StudentSaved`, `StudentUpdated` — raised with `?.Invoke` only when `IsValid()` passes |
| Custom methods | `IsValid()`, `Clear()`, `LoadStudent(Student)`, `ToStudent()` |
| Photo | no photo file: a round avatar with the initials is drawn with GDI+ and updates while the name is typed |

**LINQ questions** (`Forms/Form1.cs`):

| Button | LINQ | Answer on the slide data |
|---|---|---|
| Honor roll | `Where(s => s.Grade >= 80).Select(...)` | Ahmed, Sara, Layla |
| Ranking | `OrderByDescending(Grade).ThenBy(FullName)` | Sara 92, Layla 88, Ahmed 85, Yusuf 79, Omar 74 |
| Class statistics | `Count`, `Sum`, `Average`, `Max`, `Min`, `Count(Dept == "CS")` | 5 · 418 · 83.6 · 92 · 74 · 2 |
| First / Any / All | `FirstOrDefault(>= 90)`, `Any(< 60)`, `All(>= 60)` | Sara · False · True |
| Per department | `GroupBy(Dept).Select(new { Key, Count, Average })` | CE 2 85.5 · CS 2 79.5 · EE 1 88 |
| Search | `Where(name contains text).OrderBy(FullName)` | e.g. *"a"* → 5 students |

The form also uses LINQ for its own work: `Any` to refuse a duplicate ID on Save, `FirstOrDefault` to find the
student to update or delete.

## Project Structure

```
StudentHub/
├── Controls/   StudentInfoControl.cs (+ .Designer.cs)  -- the reusable component
├── Forms/      Form1.cs (+ .Designer.cs)               -- uses the control, asks LINQ questions
├── Models/     Student.cs
└── Program.cs
```

After a build, `StudentInfoControl` appears at the top of the Visual Studio Toolbox and can be dragged onto any form.

## Validation Rules (inside the control)

- Student ID and full name are required.
- E-mail must have exactly one `@`, something before it, and a dot after it (`nour@kbu` is rejected).
- Grade 0–100 (NumericUpDown); department from a DropDownList (CS, CE, EE).
- In edit mode the Student ID is read-only and **Save** is disabled; only **Update** is possible.
- The form refuses a duplicate Student ID (`students.Any(...)`) and asks before Delete.

## Test Plan

| # | Test | Expected | Result |
|---|---|---|---|
| 1 | Start | 5 students; Save enabled, Update disabled | ✅ |
| 2 | Control members | 6 properties in category *Student Data*; events `StudentSaved`, `StudentUpdated` | ✅ |
| 3 | The 6 LINQ buttons on the slide data | same answers as the slides (table above) | ✅ |
| 4 | Save with empty fields | 3 red ! from the control; the event is not raised | ✅ |
| 5 | E-mail `nour@kbu` | rejected | ✅ |
| 6 | Save *Nour Salem*, CS, 95 | `StudentSaved` → added, 6 students, control cleared | ✅ |
| 7 | Save an existing ID (2026-CE-002) | *already exists* | ✅ |
| 8 | Click Omar's row | loaded into the control; ID read-only, Save disabled | ✅ |
| 9 | Update Omar's grade to 55 | `StudentUpdated` → updated; now `Any(< 60)` = True, `All(>= 60)` = False | ✅ |
| 10 | Delete Omar → Yes | removed | ✅ |
| 11 | Delete with nothing selected | *Select a student first* | ✅ |
| 12 | LINQ after the changes | honor roll adds Nour; average 87.8; CS average 90 | ✅ |
| 13 | Search *zz* / empty search | *No student name contains "zz"* / *Type part of a name first* | ✅ |

## Screenshots

![Start: the user control and the student list](screenshots/main.png)

![Honor roll: Where + Select](screenshots/linq-honor.png)

![Class statistics: aggregation](screenshots/linq-stats.png)

![Per department: GroupBy](screenshots/linq-group.png)

![Validation inside the control](screenshots/control-validation.png)

![Edit mode, and Any / All after a change](screenshots/linq-anyall.png)

## How to Run

1. Open `StudentHub.sln` in Visual Studio 2022.
2. Press **F5**.

## AI Usage

| Field | Answer |
|---|---|
| 1. AI tool used | Claude (Anthropic), Claude Code |
| 2. Prompt | "Build Lab 13 from the Week 13 topics: the StudentInfoControl user control (properties, events, methods) and LINQ questions on the slide data, following the code style of the lecture slides." |
| 3. Generated code | `Controls/StudentInfoControl.cs`, `Forms/Form1.cs`, `Models/Student.cs` and the `.Designer.cs` files |
| 4. What I understood | A user control is a class like a form: I design it on its own surface, and after a build it appears in the Toolbox. The form must not touch `txtName` directly; it uses public properties like `StudentName`, so I could rename the inner controls without breaking the form. The control validates its own data in `IsValid()`, and only then raises `StudentSaved` with `?.Invoke`, which does nothing if no one subscribed. The form subscribes to the event and decides what to do with the data; so validation lives in the control and the list lives in the form. LINQ asks questions of the `List<Student>`: `Where` keeps rows, `Select` changes their shape (here into anonymous types that the DataGridView can show), `OrderByDescending` + `ThenBy` sorts with a tie-breaker, `Count`/`Sum`/`Average`/`Max` turn many rows into one number, `FirstOrDefault` may return `null` so I check it, and `GroupBy` splits the rows by department before `Select` summarizes each group. |
| 5. What I tested | the 13 test cases above. |
| 6. Problem found | (1) On Turkish Windows the averages were shown as `83,6` instead of `83.6`. (2) After a LINQ answer with a different shape, the grid kept the old *Dept* column in its old position. (3) The query text shown for GroupBy was not valid C# (an anonymous type needs names for `g.Count()`). |
| 7. Modification I made | (1) The form uses `InvariantCulture`. (2) Before binding a new answer the grid gets `DataSource = null` and `Columns.Clear()`. (3) The displayed query now matches the real code: `new { Dept = g.Key, Count = g.Count(), Average = ... }`. |
| 8. Why it was necessary | The numbers must match the slides, every answer must show only its own columns, and the code on the screen must be code that compiles. |

## Known Limitations

- The data lives in memory only (no database or file); it resets when the program restarts.
- The control is in the same project; the slide's next step, moving it into a class library (`UniversityControls.dll`), is not done.
- No real photo can be loaded; the avatar shows the initials.

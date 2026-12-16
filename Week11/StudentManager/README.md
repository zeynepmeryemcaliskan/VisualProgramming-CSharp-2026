# Student Manager

**CPE 317 – Visual Programming · Week 11 · Lab: Student Manager (CRUD in Practice)**
Windows Forms application (C#, .NET Framework 4.8)

## Description

A SQLite student editor. Every flow uses the same pipeline: **open → command → parameters → execute → consume**. One `Db` class and one form.

## Features

- **Load**: the grid shows all students and a count label (`ExecuteScalar`)
- **Add**: parameterised `INSERT`; the fields clear and the grid refreshes
- **Row click**: the editors are filled from the selected row
- **Edit**: `UPDATE ... WHERE id = $id` by `SelectedId()`; checks `rows == 1`
- **Delete**: Yes/No confirmation, then `DELETE ... WHERE id = $id`
- **Refresh**: runs `LoadStudents()` again
- Department ComboBox filled once from `SELECT DISTINCT dept`

## Controls Used

| Control | Name | Role |
|---|---|---|
| DataGridView | `dataGridView1` | student list (ReadOnly, FullRowSelect) |
| TextBox | `txtName`, `txtGpa` | editors |
| ComboBox | `cmbDept` | department |
| Button | `btnAdd`, `btnEdit`, `btnDelete`, `btnRefresh` | CRUD commands |
| Label | `lblCount` | number of students |

## Validation Rules

- Name and department are required.
- GPA must be a number between 0 and 4; both 3.42 and 3,42 are accepted. The schema enforces the same rule with `CHECK`.
- Every value travels as a `$parameter`. There is no string concatenation of user input anywhere.
- `ExecuteNonQuery()` result is checked: 0 rows means the record no longer exists.

## Test Plan

| # | Test | Input | Expected | Result |
|---|---|---|---|---|
| 1 | Open the form | — | all students and count shown | ✅ |
| 2 | Add a valid student | Ali / CE / 3.10 | added; grid refreshed | ✅ |
| 3 | Add with an empty name | — / CE / 3.10 | rejected with a message | ✅ |
| 4 | GPA = abc | abc | rejected | ✅ |
| 5 | GPA = −1 | −1 | rejected | ✅ |
| 6 | GPA = 5 | 5 | rejected | ✅ |
| 7 | Click a grid row | — | editors filled | ✅ |
| 8 | Edit an existing student | change GPA | updated; rows == 1 | ✅ |
| 9 | Edit a record deleted elsewhere | — | 0 rows; message and refresh | ✅ |
| 10 | Delete and confirm | Yes | deleted | ✅ |
| 11 | Delete and cancel | No | student remains | ✅ |
| 12 | Restart the application | — | data still present | ✅ |

## Database

`kbu_students.db` (SQLite) is created automatically next to the `.exe` on first run:

```sql
CREATE TABLE students (
  id   INTEGER PRIMARY KEY AUTOINCREMENT,
  name TEXT NOT NULL,
  dept TEXT NOT NULL,
  gpa  REAL NOT NULL CHECK (gpa >= 0 AND gpa <= 4)
);
```

All SQL lives in **one class**, `Data/Db.cs`: `EnsureCreated`, `CreateStudent`, `LoadStudents`,
`LoadDepartments`, `CountStudents`, `UpdateStudent`, `DeleteStudent`.

## Screenshots

![Grid, editors and count](screenshots/main.png)

![Student added](screenshots/add.png)

![Delete confirmation](screenshots/delete-confirm.png)

## How to Run

1. Open `StudentManager.sln` in Visual Studio 2022.
2. Visual Studio restores the NuGet package `Microsoft.Data.Sqlite` automatically.
3. Press **F5**.

## AI Usage

| Field | Answer |
|---|---|
| 1. AI tool used | Claude (Anthropic), Claude Code |
| 2. Prompt | "Write the CPE 317 project *Student Manager* following the code style of the lecture slides." |
| 3. Generated code | `Data/Db.cs`, `Form1.cs`, `Form1.Designer.cs` |
| 4. What I understood | All SQL is in the static `Db` class and the form never writes SQL itself; every method follows the same steps: open the connection, create the command, add parameters, execute, use the result. `using var` closes the connection automatically, even after an error. User values always go in as parameters (`$n`, `$d`, `$g`, `$id`), never by joining strings, which prevents SQL injection. `ExecuteNonQuery` returns the number of affected rows, so I check 1 or 0 to know whether an update or delete really happened; `ExecuteScalar` returns the single value of `COUNT(*)`, and a DataTable filled from `ExecuteReader` is shown in the DataGridView. Input is validated before any SQL runs, and the GPA accepts both 3.42 and 3,42 because Turkish Windows uses a comma as the decimal separator. |
| 5. What I tested | the 12 test cases below. |
| 6. Problem found | (1) The native `e_sqlite3.dll` was copied as 32-bit while the app ran as 64-bit (*TypeInitializationException*). (2) On Turkish Windows `double.TryParse` rejected *3.10*, because the decimal separator there is a comma. |
| 7. Modification I made | (1) `<PlatformTarget>x64</PlatformTarget>`. (2) The GPA text is read with `InvariantCulture` after replacing `,` with `.`, so both *3.10* and *3,10* are accepted. |
| 8. Why it was necessary | The process and the native library must match; and the program must work on any Windows language. |

## Known Limitations

- Edits are made through the editors; the grid itself is read-only by design.

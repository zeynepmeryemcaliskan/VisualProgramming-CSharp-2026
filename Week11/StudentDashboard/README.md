# Student Dashboard

**CPE 317 – Visual Programming · Week 11 · Mini Project**
Windows Forms application (C#, .NET Framework 4.8)

## Description

One form, two worlds, one event loop: **SQL Server below, GDI+ above**. The lower half is a complete student editor (ADO.NET CRUD). The upper half is a dashboard drawn in the `Paint` event. Selecting a student in the grid drives the progress bar, and every write refreshes the count and the statistics.

## Features

- Full CRUD + search on SQL Server with parameterised queries
- Dashboard drawn with GDI+: gradient background, statistic cards, department chart
- GPA progress bar that fills smoothly with a Timer (red under 2.00)
- Loading spinner and a moving element, both animated by one `Timer` (Interval 30)
- Flicker-free drawing: `DashboardPanel` sets `DoubleBuffered = true`
- Code split by module: `Form1.cs` (database) · `Form1.Dashboard.cs` (graphics)

## Controls Used

| Control | Name | Role |
|---|---|---|
| DashboardPanel (Panel) | `panelDashboard` | GDI+ drawing surface |
| Label | `lblCount` | header count, refreshed after every write |
| TextBox | `txtID` (read-only), `txtName`, `txtDepartment`, `txtGPA` | editors |
| TextBox | `txtSearch` | search by name |
| Button | `btnAdd`, `btnUpdate`, `btnDelete`, `btnClear` | commands |
| DataGridView | `dataGridView1` | student list |
| Timer | `timer1` | animation heartbeat |

## Validation Rules

- Name and department are required (`IsNullOrWhiteSpace`).
- GPA must be 0.00–4.00 (both 3.50 and 3,50 are accepted). Nothing reaches the database before validation passes.
- Every SQL value is a parameter: zero string concatenation of user input.
- Every database call is inside `try / catch (SqlException)`.
- Update and Delete require a selected student. Delete asks Yes/No first.

## Mini Project Spec Coverage

| Module | Requirement | Implementation | ✔ |
|---|---|---|---|
| Database | 1 Connect to SQL Server | `SqlConnection` + `using`; LocalDB connection string | ✔ |
| Database | 2 Add Student | parameterised `INSERT` (`@Name`, `@Department`, `@GPA`) | ✔ |
| Database | 3 Update Student | `UPDATE ... WHERE StudentID = @ID`, checks rows affected | ✔ |
| Database | 4 Delete Student | `DELETE ... WHERE StudentID = @ID` after Yes/No | ✔ |
| Database | 5 Search Students | `WHERE FullName LIKE @Name`; `%` lives in the value | ✔ |
| Database | 6 Display in a DataGridView | `SqlDataAdapter.Fill(dt)` → `DataSource` | ✔ |
| Graphics | 1 Dashboard background | `LinearGradientBrush` + title | ✔ |
| Graphics | 2 Student statistics | cards (count, average, top GPA) + bars of average GPA per department | ✔ |
| Graphics | 3 Graphical progress indicator | selected student's GPA → bar width (`ratio × 300`), red under 2.00, Timer fill | ✔ |
| Graphics | 4 Animated loading indicator | rotating `DrawArc` spinner after every load | ✔ |
| Graphics | 5 Moving graphical element | a ball travelling along the bottom strip, bouncing at the edges | ✔ |
| Bridge | row drives drawing | `SelectionChanged` → `selectedGpa` → `panelDashboard.Invalidate()`; `RefreshCount()` after every write | ✔ |

## Database

- Server: **SQL Server LocalDB** `(localdb)\MSSQLLocalDB` (installed with Visual Studio)
- Database `UniversityDB`, table `Students (StudentID, FullName, Department, GPA)`
- On first start the application creates the database, the table and 5 sample rows by itself.
  The same script is in `Database/UniversityDB.sql` for SSMS.
- To use SQL Server Express, change `ServerPart` in `Form1.cs` to `Server=localhost\SQLEXPRESS;...`

## Screenshots

![Dashboard and grid](screenshots/dashboard.png)

![GPA under 2.00 drawn in red](screenshots/progress-red.png)

![Search by name](screenshots/search.png)

## How to Run

1. Open `StudentDashboard.sln` in Visual Studio 2022.
2. Visual Studio restores the NuGet package `Microsoft.Data.SqlClient` automatically.
3. Press **F5**.

## AI Usage

| Field | Answer |
|---|---|
| 1. AI tool used | Claude (Anthropic), Claude Code |
| 2. Prompt | "Write the CPE 317 project *Student Dashboard* following the code style of the lecture slides." |
| 3. Generated code | `Form1.cs`, `Form1.Dashboard.cs`, `DashboardPanel.cs`, `Form1.Designer.cs`, `Database/UniversityDB.sql` |
| 4. What I understood | The form has two modules in one partial class: `Form1.cs` talks to SQL Server and `Form1.Dashboard.cs` draws with GDI+. `SqlDataAdapter.Fill` loads the Students table into a DataTable for the grid, and Add, Update and Delete use `SqlCommand` with `@` parameters; even the search puts its `%` wildcards into the parameter value, not into the SQL text. `dataGridView1_SelectionChanged` is the bridge: it copies the selected row into the TextBoxes, stores `selectedGpa` and calls `panelDashboard.Invalidate()`. `Invalidate` does not draw; it asks Windows to raise the `Paint` event, and Paint draws the gradient background, the statistic cards, the department chart and the GPA progress bar (GPA / 4 × 300 px, red under 2.00) from the stored values. `timer1` ticks every 30 ms to move the ball, turn the loading spinner and slide the bar toward the new GPA, and `DoubleBuffered` on `DashboardPanel` stops the flicker. |
| 5. What I tested | Connection to LocalDB, add/update/delete/search, the bar follows the selected row, the spinner after each load, and the moving ball bounces at the edges. |
| 6. Problem found | (1) In `SelectionChanged`, `CurrentRow` still pointed to the previous row, so the editors (and Update/Delete) could act on the wrong student. (2) On Turkish Windows *3.50* was rejected as a GPA (comma decimal separator). |
| 7. Modification I made | (1) The bridge reads `SelectedRows[0]`. (2) GPA is parsed with `InvariantCulture` after replacing `,` with `.`, so both forms are accepted. |
| 8. Why it was necessary | Update and Delete must target exactly the selected row; the program must work on any Windows language. |

## Known Limitations

- Requires SQL Server LocalDB (or Express with a changed connection string).

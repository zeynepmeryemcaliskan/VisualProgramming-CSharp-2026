# KBU Student Affairs Workstation

**CPE 317 – Visual Programming · Week 09 · Lab 9 · Integrated Application**
Windows Forms application (C#, .NET Framework 4.8)

## Description

One workstation that uses all seven functional groups of the Windows Forms Toolbox. The grid is the **master** view, and the panel on the right is the **detail** of the current student. The heavy CSV import runs on a `BackgroundWorker`, so the window never freezes.

## Features

- Master / detail through **one** `BindingSource`: grid, navigator and editors follow the same current row
- Live filtering: name search + department filter (`BindingSource.Filter`)
- Import CSV on a background thread with progress in the status strip; export to CSV
- Paged student report with print preview
- Status strip: state, record count, import progress, live clock
- Minimize to tray with balloon tips; double-click the tray icon to restore

## Controls Used

| Control | Name | Role |
|---|---|---|
| MenuStrip / ToolStrip / StatusStrip | `menuStrip1`, `toolStrip1`, `statusStrip1` | commands and state |
| ContextMenuStrip | `ctxGrid`, `ctxTray` | right-click on the grid / tray menu |
| TabControl | `tabMain` (`tabData`, `tabPreferences`) | Data / Preferences |
| SplitContainer | `splitMain` | master (Panel1) / detail (Panel2) |
| DataGridView | `dgvStudents` | student list |
| BindingSource / BindingNavigator | `bindingSource1`, `bindingNavigator1` | currency and record toolbar |
| TextBox / ComboBox | `txtSearch`, `cmbDeptFilter` | filters |
| TextBox / ComboBox / NumericUpDown / DateTimePicker | `txtName`, `cmbDept`, `txtGpa`, `numLevel`, `dtpEnrolled`, `txtNotes` | detail editors |
| Open / Save / Font / Color dialogs | `openFileDialog1`, `saveFileDialog1`, `fontDialog1`, `colorDialog1` | file and appearance |
| Timer / BackgroundWorker | `timerClock`, `bgwImport` | clock, background import |
| ErrorProvider / ToolTip / NotifyIcon | `errorProvider1`, `toolTip1`, `notifyIcon1` | validation, hints, tray |
| PrintDocument / PrintPreviewDialog | `printDocument1`, `printPreviewDialog1` | student report |

## Validation Rules

- **Name**: required (ErrorProvider, non-blocking).
- **GPA**: a number between 0.00 and 4.00; both 3.42 and 3,42 are accepted (ErrorProvider, non-blocking).
- **Department**: DropDownList, so only valid departments can be chosen. **Level**: NumericUpDown 1–4.
- **Delete** asks for Yes/No confirmation. The context-menu Delete is disabled when no row is selected.
- **Filter**: quotes and wildcard characters typed by the user are escaped, so they stay plain text.
- **Import**: the `DoWork` handler never touches a control. Errors are reported in `RunWorkerCompleted`.

## Coverage Contract (7 groups)

| Group | Required | Where in the app | ✔ |
|---|---|---|---|
| 1 · Standard | TextBox search · ComboBox filter · DateTimePicker · NumericUpDown | `txtSearch`, `cmbDeptFilter` (filter bar) · `dtpEnrolled`, `numLevel` (detail) | ✔ |
| 2 · Containers | TabControl (Data / Preferences) · SplitContainer · GroupBox | `tabMain` · `splitMain` (master / detail) · `grpDetail`, `grpAppearance`, `grpBehavior` | ✔ |
| 3 · Menus & Toolbars | MenuStrip · ToolStrip · StatusStrip · adaptive ContextMenuStrip | File / Edit / Tools / Help · Import / Export / Add / Delete / Print Preview · Ready, records, progress, clock · right-click on the grid, *Delete* disabled in `Opening` when no row is selected | ✔ |
| 4 · Data | DataGridView + BindingSource + BindingNavigator (the triangle) | `dgvStudents` ← `bindingSource1` → `bindingNavigator1`; detail editors bound with `DataBindings.Add` | ✔ |
| 5 · Dialogs | OpenFileDialog (import CSV) · SaveFileDialog (export) · FontDialog · ColorDialog | File ▸ Import / Export · Tools ▸ Notes Font / Grid Color | ✔ |
| 6 · Components | Timer clock · BackgroundWorker import · ErrorProvider (2 fields) · ToolTip · NotifyIcon | `timerClock` · `bgwImport` · Name + GPA · hints on filters and buttons · tray icon, minimize to tray | ✔ |
| 7 · Printing | PrintDocument + PrintPreviewDialog: the student report | File ▸ Print Preview: paged report, `HasMorePages` | ✔ |

## Screenshots

![Master / detail with the grid and the navigator](screenshots/main.png)

![Background import with progress](screenshots/import.png)

![Adaptive right-click menu](screenshots/context-menu.png)

![Student report in print preview](screenshots/print-preview.png)

![Preferences tab](screenshots/preferences.png)

## How to Run

1. Open `StudentAffairsWorkstation.sln` in Visual Studio 2022.
2. Use **File ▸ Import CSV** with `bin/Debug/net48/Data/students.csv` to test the background import.
3. Press **F5**.

## AI Usage

| Field | Answer |
|---|---|
| 1. AI tool used | Claude (Anthropic), Claude Code |
| 2. Prompt | "Write the CPE 317 project *KBU Student Affairs Workstation* following the code style of the lecture slides." |
| 3. Generated code | `Form1.cs`, `Form1.Designer.cs`, `Data/students.csv` |
| 4. What I understood | All data lives in one DataTable and every control sees it through one BindingSource: the DataGridView, the BindingNavigator and the detail editors (`DataBindings.Add`) all follow the same current row, which is the master–detail idea. Searching and the department filter only set `bindingSource1.Filter`, and `EscapeFilter` turns quotes and wildcards into plain text. ErrorProvider validates Name and GPA without blocking the user, unlike a MessageBox. The CSV import runs on a BackgroundWorker: `DoWork` runs on another thread and must not touch controls, so progress goes through `ReportProgress`/`ProgressChanged` and the rows are added in `RunWorkerCompleted` on the UI thread. Printing works through the `PrintPage` event: I draw one page with `Graphics` and set `e.HasMorePages` to `true` while students are left, so the event itself is the page loop. A Timer updates the clock every second, and NotifyIcon keeps the program in the tray when it is minimized. |
| 5. What I tested | Navigation, filters, add/delete, ErrorProvider on Name and GPA, import of `Data/students.csv` with progress, export, font/color dialogs, print preview, minimize to tray. |
| 6. Problem found | (1) A quote (`'`) typed in the search box would break the filter expression. (2) A search with no match opened a DataGridView error box: with no current row, the detail bindings threw in the middle of the update and the grid kept stale rows. |
| 7. Modification I made | (1) Added `EscapeFilter()`. (2) Created every detail binding with `formattingEnabled: true`; the CSV import adds its rows with `RaiseListChangedEvents = false` and one `ResetBindings`. |
| 8. Why it was necessary | User input must never change the shape of an expression, and an empty result is a normal state, not an error. |

## Known Limitations

- Data lives in memory (`DataTable`). Use Export to keep it; Week 10 moves it to a database.
- The template repository *cpe317-week09* from the lecture was not available; the project was built from the specification slides 49–51.

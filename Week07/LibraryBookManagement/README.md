# Library Book Management

**CPE 317 – Visual Programming · Week 7 · Lab 7 + Assignment 7**
Windows Forms application (C#, .NET Framework 4.8)

> **Note on the specification:** the Week 7 agenda lists *Lab 7* and *Assignment 7 – Library Book
> Management*, but their specification slides are not in the published PDF. This project was built from
> what the Week 7 slides do show: a multi-form application (*"a Form IS a class"*), `Show` vs `ShowDialog`,
> passing data between forms, a model layer, a shared `AppData` list, CSV files, the Week 7 controls
> toolkit, and the *"When Is the Book Due Back?"* rule, which the slide says *"powers Assignment 7"*.

## Description

A small library desk application. Books are listed in a DataGridView; they can be added, edited,
deleted, searched, filtered, lent to a borrower and returned. Every loan gets a due date from the
slide rule, and overdue books are shown in red and in a separate report window. The data is saved in
`books.csv` and loaded again on the next start.

## Features

- **4 forms** with different roles:

| Form | Opened with | Data passing |
|---|---|---|
| `Form1` – main window | `Application.Run` | owns the grid and all commands |
| `BookForm` – add / edit | `ShowDialog` (**modal**) | edit: the book goes **in** through the constructor; add: the new book comes **back** through the `NewBook` property |
| `BorrowForm` – lend a book | `ShowDialog` (**modal**) | the book title goes in through the constructor; `Borrower` and `BorrowedOn` come back as properties |
| `ReportForm` – overdue report | `Show` (**modeless**) | reads the shared `AppData.Books`; refreshes itself after every change |

- **Due date rule** (Week 7 slide): borrowed on Friday, Saturday or Sunday → **+3 days**; Monday–Thursday → **+2 days**.
  The Borrow form shows the due date live while the date is changed.
- **Status**: *Available* (black), *Borrowed* (blue), *Overdue* (red), with the number of days late.
- **Search** in title and author while typing; **filter** All / Available / Borrowed / Overdue.
- **Save / Load** `books.csv`; first run starts with 8 sample books.
- **Unsaved changes**: the status bar shows *(not saved)*, and closing asks *Save the changes?* (Yes / No / Cancel).
- Menu with shortcuts (Ctrl+N add, Ctrl+S save, Ctrl+R report), ToolTips, double-click a row to edit.

## Project Structure

```
LibraryBookManagement/
├── Forms/      Form1, BookForm, BorrowForm, ReportForm  (+ .Designer.cs)
├── Models/     Book.cs     -- the book, the due-date rule, CSV line in/out
├── Data/       AppData.cs  -- the shared list, Save / Load, sample data
└── Program.cs
```

## Controls Used

| Control | Where | Role |
|---|---|---|
| MenuStrip | Form1 | File · Books · Loans · View |
| Button | all forms | commands; `AcceptButton` / `CancelButton` on the dialogs |
| TextBox | Form1, BookForm, BorrowForm | search, title, author, borrower |
| ComboBox (DropDownList) | Form1, BookForm | filter, category |
| DataGridView | Form1 | `DataSource = List<Book>` (one-line binding), ReadOnly, FullRowSelect |
| NumericUpDown | BookForm | year (1450 – this year) |
| DateTimePicker | BorrowForm | borrow date (last 30 days – today) |
| ListBox | ReportForm | overdue books |
| StatusStrip | Form1 | counts and last action |
| ToolTip, ErrorProvider | Form1, dialogs | hints before, errors after |

## Validation Rules

- Title, author and borrower are required, and cannot contain a comma (the CSV separator) → ErrorProvider; the dialog stays open.
- The year cannot be in the future; the borrow date cannot be in the future or more than 30 days ago.
- A borrowed book cannot be borrowed again or deleted; an available book cannot be returned.
- Delete and Return ask for confirmation (Yes / No).
- Broken lines in `books.csv` are skipped and counted instead of crashing the program.

## Test Plan

| # | Test | Expected | Result |
|---|---|---|---|
| 1 | First start (no `books.csv`) | 8 sample books; 2 borrowed, 1 overdue in red | ✅ |
| 2 | Add | BookForm opens modal; the main window is disabled | ✅ |
| 3 | OK with empty fields | *Title is required*, *Author is required*; dialog stays open | ✅ |
| 4 | Add a valid book | 9 books; the new book is selected | ✅ |
| 5 | Title with a comma, then Cancel | error; Cancel adds nothing | ✅ |
| 6 | Edit book 3 | fields prefilled; the change appears in the grid | ✅ |
| 7 | Search *feynman* | 1 book | ✅ |
| 8 | Filter Borrowed / Overdue / Available / All | 2 / 1 / 7 / 9 | ✅ |
| 9 | Borrow on Wednesday 16.12 / Friday 11.12 | due Friday 18.12 (+2) / Monday 14.12 (+3, shown red) | ✅ |
| 10 | Borrow with empty name | *Borrower name is required*; dialog stays open | ✅ |
| 11 | Borrow an already borrowed book | message, nothing changes | ✅ |
| 12 | Delete a borrowed book | refused: must be returned first | ✅ |
| 13 | Delete an available book: No, then Yes | No keeps it, Yes removes it | ✅ |
| 14 | Overdue Report | opens modeless; the main window stays enabled | ✅ |
| 15 | Borrow a book dated 10 days ago | row turns red; the open report adds it by itself | ✅ |
| 16 | Return the overdue book | confirmation says *7 day(s) late*; becomes Available | ✅ |
| 17 | Return an available book | message *is not borrowed* | ✅ |
| 18 | Save | `books.csv` written, *(not saved)* disappears | ✅ |
| 19 | Load a file with 2 broken lines | 8 books loaded, *2 broken lines skipped* | ✅ |
| 20 | Close with unsaved changes: Cancel, then Yes | Cancel keeps the window open; Yes saves; after restart the change is there | ✅ |

Example `books.csv` lines:

```
1,Clean Code,Robert C. Martin,2008,Programming,1,Mehmet Celik,2026-12-16,2026-12-18
3,Calculus (4th edition),Michael Spivak,2008,Mathematics,0,,,
```

## Screenshots

![Main window: borrowed (blue) and overdue (red) books](screenshots/main.png)

![Add Book: validation with ErrorProvider](screenshots/add-validation.png)

![Borrow Book: due date from the slide rule](screenshots/borrow.png)

![Modeless Overdue Report](screenshots/report-modeless.png)

![Return an overdue book](screenshots/return-confirm.png)

## How to Run

1. Open `LibraryBookManagement.sln` in Visual Studio 2022.
2. Press **F5**. The first start shows 8 sample books; **Save** creates `books.csv` next to the `.exe`.

## AI Usage

| Field | Answer |
|---|---|
| 1. AI tool used | Claude (Anthropic), Claude Code |
| 2. Prompt | "Build Lab 7 / Assignment 7 *Library Book Management* from the Week 7 topics (multi-form, ShowDialog vs Show, passing data between forms, model layer, CSV, the due-date rule), following the code style of the lecture slides." |
| 3. Generated code | `Forms/*.cs`, `Models/Book.cs`, `Data/AppData.cs` |
| 4. What I understood | Every form is a class, so I create it with `new` and pass data to it like to any object. For Edit, the selected `Book` goes into `BookForm` through the constructor; for Add, the dialog creates a new `Book` and `Form1` reads it from the `NewBook` property after `ShowDialog` returns `DialogResult.OK`. Setting `DialogResult = DialogResult.OK` inside the dialog closes it, and if validation fails I simply `return`, so the dialog stays open. `ShowDialog` is modal and blocks `Form1`; the report uses `Show`, so it stays open next to the main window and `Form1` calls `RefreshReport()` after each change. All forms work on the same `static List<Book>` in `AppData`, and `Book` holds the rules (due date, overdue, CSV line) so the forms do not repeat them. The due date uses `DayOfWeek` and `AddDays`: Friday–Sunday +3, otherwise +2. `dgvBooks.DataSource = list` shows the public properties as columns, and `[Browsable(false)]` hides the ones I do not want to show. |
| 5. What I tested | the 20 test cases above. |
| 6. Problem found | (1) In the generated Designer code the StatusStrip was added after the grid, so the grid (Dock = Fill) would take its space and the StatusStrip would cover the last row. (2) The generated code connected the `DataBindingComplete` event with the wrong delegate type and did not compile. |
| 7. Modification I made | (1) I changed the order of `Controls.Add` so the grid (Dock = Fill) is added first and is laid out last. (2) I used `DataGridViewBindingCompleteEventHandler`. |
| 8. Why it was necessary | With docking, the order of the controls decides who gets the space first; and an event must be connected with its own delegate type. |

## Known Limitations

- `books.csv` is always next to the `.exe`; there is no Open / Save As dialog.
- Commas are not allowed in titles and names because of the simple CSV format.
- Dates follow the Windows language (on Turkish Windows the long dates are Turkish).
- The loan period is the 2–3 day rule from the slide, not a real library's loan period.

# Student Management SQL

**CPE 317 – Visual Programming · Week 10 · Lab 10 – Part A: Seven Steps (SQL)**
SQLite scripts + a small C# console runner (.NET Framework 4.8)

## Description

The seven SQL steps of Lab 10 Part A on a single SQLite database, `StudentManagement.db`.
Each step is a separate script in `StudentManagementSQL/sql/`. The scripts are plain SQL, so they also run
in **DB Browser for SQLite** (Execute SQL tab) or in the **sqlite3 CLI** (`.read 01_create.sql`).

The console program runs the seven scripts in order and prints every statement with its result,
in the same style as the sqlite3 CLI (`.headers on`, `.mode column`).
It starts from an empty database on every run, so the output is always the same.

## The Seven Steps

| Step | Script | What it does |
|---|---|---|
| 1 | `01_create.sql` | `CREATE TABLE Students` with `PRIMARY KEY`, `NOT NULL`, `CHECK` and `DEFAULT`, then reads the schema back (`PRAGMA table_info`) |
| 2 | `02_insert.sql` | 10 `INSERT`s with named columns: invented names, real departments, Ids 20250001–20250010; `COUNT(*)` = 10 |
| 3 | `03_select.sql` | five `SELECT`s: columns · `WHERE` · `LIKE` · `ORDER BY` · aliased columns (`AS`) |
| 4 | `04_update.sql` | `UPDATE` one student by key; `SELECT` before and after |
| 5 | `05_delete.sql` | `DELETE` one student by key; `SELECT` before, absence verified after, count 10 → 9 |
| 6 | `06_safety.sql` | safety procedure: `CHECK` and `PRIMARY KEY` refuse bad rows; a risky `UPDATE` inside a transaction is undone with `ROLLBACK`; `integrity_check`; backup with `VACUUM INTO` and a restore test |
| 7 | `07_extension.sql` | optional extension: the best student with `MAX(GPA)` |

## Database

```sql
CREATE TABLE Students (
    Id         INTEGER PRIMARY KEY,
    Name       TEXT    NOT NULL,
    Department TEXT    NOT NULL,
    Level      INTEGER CHECK (Level BETWEEN 1 AND 4),
    GPA        REAL    DEFAULT 0.0 CHECK (GPA BETWEEN 0 AND 4)
);
```

`Database/StudentManagement.db` is the database after all seven steps (9 students).
It can be opened in DB Browser for SQLite.

## Safety Rules Followed

- **Safety Trio** before every `UPDATE` and `DELETE`: the `WHERE` is written first, a `SELECT` with the same
  `WHERE` runs before the change, and the number of rows is predicted (1 row, because `Id` is the primary key).
- **Before SELECT → operation → After SELECT**, always in pairs.
- The receipt (`rows affected`) is checked after every `INSERT`, `UPDATE` and `DELETE`.
- **Named columns only**: no `SELECT *` anywhere.
- **Two layers of validation**: the schema itself refuses a GPA outside 0–4 and a duplicate Id.

## Test Plan

| # | Test | Expected | Result |
|---|---|---|---|
| 1 | Create the table, read the schema | 5 columns, `Id` is pk, `GPA` default 0.0 | ✅ |
| 2 | Insert 10 students | each insert: 1 row affected; total 10 | ✅ |
| 3 | `WHERE Department = 'Computer Engineering'` | 3 rows | ✅ |
| 4 | `WHERE Name LIKE 'A%'` | Ahmet, Ayse, Aylin | ✅ |
| 5 | `ORDER BY GPA DESC` | Can Ozturk (3.90) first, Burak Dogan (1.95) last | ✅ |
| 6 | Update 20250004 GPA 2.10 → 2.55 | 1 row affected; after-SELECT shows 2.55 | ✅ |
| 7 | Delete 20250008 | 1 row affected; after-SELECT: no rows; total 9 | ✅ |
| 8 | Insert GPA 4.50 | refused: CHECK constraint failed | ✅ |
| 9 | Insert duplicate Id 20250001 | refused: UNIQUE constraint failed | ✅ |
| 10 | `UPDATE` in a transaction, then `ROLLBACK` | GPA back to 3.05 | ✅ |
| 11 | Backup with `VACUUM INTO`, read it back | 9 rows in backup | ✅ |
| 12 | Best student | `MAX(GPA)` = 3.90, Can Ozturk | ✅ |

The full output of every step is in `results/` (one text file per script).

## Screenshots

![Steps 1–2: create and insert](screenshots/01-create-insert.png)

![Step 3: five SELECTs](screenshots/02-five-selects.png)

![Steps 4–5: update and delete](screenshots/03-update-delete.png)

![Steps 6–7: safety procedure and extension](screenshots/04-safety-extension.png)

## How to Run

1. Open `StudentManagementSQL.sln` in Visual Studio 2022.
2. Visual Studio restores the NuGet package `Microsoft.Data.Sqlite` automatically.
3. Press **Ctrl+F5**. All seven steps run and are printed.
   To show only some steps, give their numbers as arguments, e.g. `StudentManagementSQL.exe 4 5`.

Without Visual Studio: open any script from `StudentManagementSQL/sql/` in DB Browser for SQLite
(Execute SQL) and run the scripts in order 01 → 07.

## AI Usage

| Field | Answer |
|---|---|
| 1. AI tool used | Claude (Anthropic), Claude Code |
| 2. Prompt | "Do Lab 10 Part A (seven SQL steps on StudentManagement.db) from the Week 10 slides." |
| 3. Generated code | the seven `.sql` scripts and `Program.cs` (the runner) |
| 4. What I understood | `CREATE TABLE` sets the rules of the table: `PRIMARY KEY` makes `Id` unique, `NOT NULL` makes a value required, and `CHECK` keeps `Level` between 1–4 and `GPA` between 0–4, so the database refuses bad data even if the program forgets to check it. `INSERT` names its columns so the values cannot go into the wrong column. `SELECT` chooses columns, `WHERE` chooses rows, `LIKE 'A%'` matches a pattern, and `ORDER BY ... DESC` sorts. `UPDATE` and `DELETE` without `WHERE` change every row, so I always write the `WHERE` with the key first, run the same `SELECT` before and after, and check that exactly 1 row was affected. Inside a transaction a change is not final: `ROLLBACK` undoes it. `VACUUM INTO` makes a backup copy, and I opened the backup to prove it works. In the runner, `ExecuteReader` returns rows for a `SELECT`, and `RecordsAffected` gives the receipt for `INSERT`/`UPDATE`/`DELETE`. |
| 5. What I tested | the 12 test cases above, including the two inserts that must fail. |
| 6. Problem found | (1) SQLite error messages came back wrapped as `SQLite Error 19: '...'.`, which made the output hard to read. (2) Turkish Windows uses a comma as the decimal separator, so a plain `ToString()` would print `3,4` instead of `3.40`. (3) `VACUUM INTO 'backup.db'` writes relative to the current folder, which is not always the program folder. |
| 7. Modification I made | (1) The runner strips the prefix and quotes and prints `Error: CHECK constraint failed: ...`. (2) Numbers are printed with `InvariantCulture` and the format `0.00`. (3) The runner sets the current folder to the `.exe` folder before opening the database. |
| 8. Why it was necessary | The output must look the same on every Windows language, and the database and its backup must be created in a known place. |

## Known Limitations

- The runner deletes `StudentManagement.db` and recreates it on every run, so manual changes made in DB Browser
  are lost the next time it runs. The copy in `Database/` keeps the final state.
- The scripts are split into statements at a `;` at the end of a line, so a `;` inside a string value is not supported.

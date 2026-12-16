# Student Register

**CPE 317 – Visual Programming · Week 04 · Lab: Build a Student Register**
Console application (C#, .NET Framework 4.8)

## Description

A console application that registers students, validates their marks and notifies
subscribers each time a valid mark is added. It applies the OOP tools of Lecture 3:
abstract classes, inheritance, properties with validation, delegates, events, structs
and XML documentation comments.

## Features

| # | Requirement | Where |
|---|-------------|-------|
| 1 | `abstract class Person`: `name` field, `protected` field `id`, abstract method `Describe()` | `Person.cs` |
| 2 | `class Student : Person`: property `Mark` (int) whose setter validates 0–100 | `Student.cs` |
| 3 | `Student` constructor calls the base constructor `: base(name, id)` | `Student.cs` |
| 4 | `override Describe()` prints the name and the mark | `Student.cs` |
| 5 | `delegate void MarkHandler(string msg)` and `event OnMarkAdded` | `Student.cs` |
| 6 | `Main()`: creates 2 students, subscribes, adds marks, prints | `Program.cs` |
| 7 | XML `///` comments on every public member | all files |
| 8 | Stretch: `struct CourseCode` (code, credits) used inside `Student` | `CourseCode.cs` |

## Classes Used

| Type | Kind | Role |
|------|------|------|
| `Person` | abstract class | base class; cannot be instantiated |
| `Student` | class (inherits `Person`) | mark validation, raises the event |
| `CourseCode` | struct | value type: course code and credits |
| `MarkHandler` | delegate | signature of the event subscribers |
| `Program` | class | `Main()` and the subscriber method `ShowMessage` |

## Validation Rules

- `Mark` accepts only **0–100**. Any other value throws an `ArgumentException`,
  so the field keeps its old value.
- `OnMarkAdded` fires **exactly once per valid mark** and **never** for a rejected one,
  because it is raised after the value is stored.

## Expected Output

```
===== STUDENT REGISTER =====

Adding valid marks:
  >> Event: Elif Demir received the mark 85.
  >> Event: Ali Yilmaz received the mark 72.

Adding invalid marks:
  Error: Mark must be between 0 and 100. Rejected value: 150
  Error: Mark must be between 0 and 100. Rejected value: -10

Register:
[20250001] Elif Demir | CPE317 (5 credits) | Mark: 85
[20250002] Ali Yilmaz | CPE317 (5 credits) | Mark: 72
```

## Screenshots

![Console output](screenshots/output.png)

## How to Run

1. Open `StudentRegister.sln` in Visual Studio 2022.
2. Press **F5**.

## AI Usage

| Field | Answer |
|-------|--------|
| 1. AI tool used | Claude (Anthropic), Claude Code |
| 2. Prompt | "Write the Week 04 lab *Build a Student Register* following the code style of the lecture slides (Person property, MyPublisher event, struct Point patterns)." |
| 3. Generated code | `Person.cs`, `Student.cs`, `CourseCode.cs`, `Program.cs` |
| 4. What I understood | `Person` is abstract, so it only describes what every person has and cannot be created with `new`; `Student` inherits from it with `: Person` and passes the name and id to the base constructor with `: base(name, id)`. The `Mark` property protects its field: the setter throws `ArgumentException` for values outside 0–100, so an invalid mark never reaches the field. `OnMarkAdded` is an event of the `MarkHandler` delegate type; `Program` subscribes to it with `+=`, and it fires only after a valid mark is stored. Because `Describe()` is abstract in `Person` and overridden in `Student`, looping over a `Person[]` array runs the `Student` version (polymorphism). `CourseCode` is a struct, a value type, so assigning it makes a copy. |
| 5. What I tested | Valid marks (85, 72) fire the event once each; invalid marks (150, −10) are rejected and the event does not fire; `Describe()` runs through a `Person[]` array (polymorphism). |
| 6. Problem found | The first version threw `ArgumentOutOfRangeException`, whose message adds an extra "Parameter name" line to the output. |
| 7. Modification I made | Replaced it with `ArgumentException`, the pattern used in Lecture 2 (`throw new ArgumentException(...)`). |
| 8. Why it was necessary | Clean output and consistency with the lecture's validation pattern. |

## Known Limitations

- Student data lives in memory only. It is lost when the program closes.
- The students are hard-coded in `Main()`. There is no keyboard input.

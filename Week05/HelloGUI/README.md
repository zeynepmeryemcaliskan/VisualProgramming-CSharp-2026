# HelloGUI

**CPE 317 – Visual Programming · Week 05 · Lab 1**
Windows Forms application (C#, .NET Framework 4.8)

## Description

The user types a name and clicks **Say Hello**. The label greets the user by name. Two controls and one event: the first GUI program of the course.

## Features

- Reads the name from a TextBox
- Click event writes the greeting into a Label
- Empty-name check with a MessageBox

## Controls Used

| Control | Name | Role |
|---|---|---|
| Label | `lblName` | caption |
| TextBox | `txtName` | name input |
| Button | `btnSayHello` | runs the greeting |
| Label | `lblResult` | shows the greeting |

## Validation Rules

- The name cannot be empty or only spaces (`Trim()`).

## Screenshots

![Empty form](screenshots/form.png)

![Greeting shown](screenshots/result.png)

![Empty-name message](screenshots/empty-name.png)

## How to Run

1. Open `HelloGUI.sln` in Visual Studio 2022.
2. Press **F5**.

## AI Usage

| Field | Answer |
|---|---|
| 1. AI tool used | Claude (Anthropic), Claude Code |
| 2. Prompt | "Write the CPE 317 project *HelloGUI* following the code style of the lecture slides." |
| 3. Generated code | `Form1.cs`, `Form1.Designer.cs` |
| 4. What I understood | A Windows Forms program is event-driven: nothing runs until the user acts, and clicking the button calls `btnSayHello_Click`. In the handler I read `txtName.Text`, use `Trim()` so a name made only of spaces counts as empty, and write the greeting into `lblResult.Text` with string interpolation. If the name is empty I show a `MessageBox`, put the cursor back with `Focus()` and `return` early, so the label never shows *Hello, !*. |
| 5. What I tested | Ali gives *Hello, Ali!*. An empty name shows the message and the label does not change. |
| 6. Problem found | The slide version prints *Hello, !* when the TextBox is empty. |
| 7. Modification I made | Added an empty-name check before writing the greeting. |
| 8. Why it was necessary | A program that works only for perfect input is not finished (Week 05). |

## Known Limitations

- Greeting only, nothing is stored.

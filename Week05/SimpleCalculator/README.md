# Simple Calculator

**CPE 317 – Visual Programming · Week 05 · Homework**
Windows Forms application (C#, .NET Framework 4.8)

## Description

Two numbers and four operator buttons (+ − × ÷). All four buttons call one method, `Calculate(char op)`: four operator buttons, one brain.

## Features

- Addition, subtraction, multiplication, division
- One `Calculate()` method reused by all four buttons (Week 3: methods)
- `double.TryParse` input and division-by-zero protection

## Controls Used

| Control | Name | Role |
|---|---|---|
| TextBox | `txtFirst` | first number |
| TextBox | `txtSecond` | second number |
| Button | `btnAdd` `btnSubtract` `btnMultiply` `btnDivide` | operators |
| Label | `lblResult` | result |

## Validation Rules

- Both inputs must be numbers (`double.TryParse`).
- Division by zero is rejected with a message.

## Screenshots

![Empty form](screenshots/form.png)

![A calculation](screenshots/result.png)

![Division by zero](screenshots/divide-by-zero.png)

## How to Run

1. Open `SimpleCalculator.sln` in Visual Studio 2022.
2. Press **F5**.

## AI Usage

| Field | Answer |
|---|---|
| 1. AI tool used | Claude (Anthropic), Claude Code |
| 2. Prompt | "Write the CPE 317 project *Simple Calculator* following the code style of the lecture slides." |
| 3. Generated code | `Form1.cs`, `Form1.Designer.cs` |
| 4. What I understood | Four buttons share one method: each Click handler only calls `Calculate()` with its operator character, and a `switch` picks the operation, so the reading and validation code is written once. Both numbers are read with `double.TryParse`. With `double`, dividing by zero does not throw an exception but gives *Infinity*, so I check `second == 0` myself before dividing and show a message instead. |
| 5. What I tested | 8 + 2 = 10, 8 − 2 = 6, 8 × 2 = 16, 8 ÷ 2 = 4, 7 ÷ 0 shows a message, *abc* shows a message. |
| 6. Problem found | With `double`, 7 ÷ 0 gives *∞* instead of an error. |
| 7. Modification I made | Added an explicit `second == 0` check before division. |
| 8. Why it was necessary | The user should get a clear message, not *∞*. |

## Known Limitations

- One operation at a time, no chained calculations.

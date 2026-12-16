# Engineering Calculator

**CPE 317 – Visual Programming · Week 1 · Assignment 1 / Lab 1**
Console application (C#, .NET Framework 4.8)

> **Note on the specification:** the Week 1 agenda lists *Assignment 1* and *Lab 1*, but their
> specification slides are not in the published PDF. The Week 1 slides show `EngineeringCalculator`
> as the example project of the course repository (with the commits *"Add engineering calculator"* and
> *"Fix area calculation"*), so this project was built from that example and the Week 1 topics:
> variables, data types, input/output, operators and debugging.

## Description

A menu-driven console calculator for common engineering formulas. The menu repeats until the user
chooses **0) Exit**. Every number is read safely: wrong input never crashes the program, it asks again.

## Features

| Menu | Calculation | Formula |
|---|---|---|
| 1 | Circle | area = π·r², circumference = 2·π·r |
| 2 | Rectangle | area = w·h, perimeter = 2·(w + h) |
| 3 | Triangle | area = ½·b·h |
| 4 | Ohm's law | V = I·R |
| 5 | Electrical power | P = V·I |
| 6 | Temperature | °F = °C·9/5 + 32 |
| 7 | Kinetic energy | E = ½·m·v² |
| 0 | Exit | |

## Week 1 Concepts Used

| Concept | Where |
|---|---|
| Variables and `double` | every calculation (`double area = 0.5 * b * h;`) |
| Input / output | `Console.ReadLine`, `Console.Write`, string interpolation `$"{area:F2}"` |
| Operators | `*`, `/`, `+`, operator precedence in `c * 9 / 5 + 32` |
| Conditions and loops | `while (running)` menu loop, `switch (choice)` |
| Constants | `Math.PI` |
| Safe input | `double.TryParse` in `ReadNumber` instead of `double.Parse` |
| Debugging | the integer-division trap: `1 / 2 * b * h` is always **0** (see the comment in `Triangle()`) |

## Validation Rules

- A value that is not a number (*abc*) → *"Not a number, try again."*
- Sizes, resistance and mass must be greater than 0 → *"The value must be greater than 0, try again."*
- Current, voltage, velocity and temperature may be 0 or negative.
- A temperature below −273.15 °C is rejected (below absolute zero).
- An unknown menu choice → *"Unknown choice."* and the menu is shown again.
- Both `4.5` and `4,5` are accepted, because Turkish Windows uses a comma as the decimal separator.
  Results are always printed with a dot.

## Test Plan

| # | Input | Expected | Result |
|---|---|---|---|
| 1 | Circle, r = 2 | area 12.57 m², circumference 12.57 m | ✅ |
| 2 | Rectangle 3 × 4,5 (comma) | area 13.50 m², perimeter 15.00 m | ✅ |
| 3 | Triangle b = 10, h = 4 | area 20.00 m² (not 0) | ✅ |
| 4 | Ohm's law I = 0.5, R = 220 | V = 110.00 V | ✅ |
| 5 | Power V = 230, I = 2 | P = 460.00 W | ✅ |
| 6 | Temperature 100 °C | 212.00 °F | ✅ |
| 7 | Temperature −300 °C | rejected, below absolute zero | ✅ |
| 8 | Kinetic energy m = 1000, v = 20 | E = 200000.00 J | ✅ |
| 9 | Menu choice 8 | *Unknown choice* | ✅ |
| 10 | Base = abc | *Not a number*, asked again | ✅ |
| 11 | Base = −5, then 0 | *must be greater than 0*, asked again | ✅ |
| 12 | Choice 0 | *Goodbye!* and the program ends | ✅ |

The tests run from a file: `EngineeringCalculator.exe < tests\input.txt`.
The full transcript is in `tests/output.txt`. When the input comes from a file, the program
prints each answer it reads, so the transcript shows both the questions and the answers.

## Screenshots

![Calculations](screenshots/calculations.png)

![Invalid input is asked again](screenshots/invalid-input.png)

## How to Run

1. Open `EngineeringCalculator.sln` in Visual Studio 2022.
2. Press **Ctrl+F5** (the console stays open at the end).

## AI Usage

| Field | Answer |
|---|---|
| 1. AI tool used | Claude (Anthropic), Claude Code |
| 2. Prompt | "Build the Week 1 Engineering Calculator (Assignment 1 / Lab 1) as a console menu with safe input, following the code style of the lecture slides." |
| 3. Generated code | `Program.cs` |
| 4. What I understood | The program is one `while` loop: it shows the menu, reads a choice and a `switch` calls the method for that formula; choice 0 sets `running = false` and the loop ends. Every number goes through `ReadNumber`, which uses `double.TryParse` instead of `double.Parse`: TryParse returns `false` for wrong text instead of throwing an exception, so I can print a message and ask again with `continue`. I replace the comma with a dot and parse with `InvariantCulture`, so 4,5 and 4.5 both work. In `1 / 2 * b * h` both 1 and 2 are integers, so `1 / 2` is integer division and gives 0; writing `0.5 * b * h` makes it a `double` calculation. `{area:F2}` prints the result with two decimals. |
| 5. What I tested | the 12 test cases above, from `tests/input.txt`. |
| 6. Problem found | (1) On Turkish Windows the results were printed as `100,00` while the input also accepted `100.00`, so the output was inconsistent. (2) When the test input comes from a file, the console does not show what was read, so the transcript would contain only the questions. |
| 7. Modification I made | (1) `CultureInfo.CurrentCulture = CultureInfo.InvariantCulture` at the start of `Main`, so results always use a dot. (2) If `Console.IsInputRedirected` is true, `ReadLine` prints the line it read. |
| 8. Why it was necessary | An engineering result must look the same on every computer, and a test transcript must show what was typed. |

## Known Limitations

- Units are fixed (metres, amperes, ohms, …); there is no unit conversion.
- Results are rounded to 2 decimals for display only.

# House Scene & Moving Car

**CPE 317 – Visual Programming · Week 11 · Lab 3 · Graphics Drawing**
Windows Forms application (C#, .NET Framework 4.8)

## Description

A scene built only from simple GDI+ shapes: a house, a tree, a sun, a cloud and a road. A car drives along the road, moved by a `Timer`.

## Features

- House: body (`FillRectangle` + `DrawRectangle`), roof (`FillPolygon` + two `DrawLine` strokes), door, windows (`DrawRectangle`)
- Sun: `FillEllipse` + 12 rays drawn with `DrawLine` in a loop
- Tree: trunk rectangle + two ellipses. Road: dashed lane line (`DashStyle.Dash`)
- Moving car: `timer1_Tick` changes `carX` → `Invalidate()` → `Form1_Paint` draws the new frame
- `DoubleBuffered = true`: no flicker

## Controls Used

| Control | Name | Role |
|---|---|---|
| Form | `Form1` | drawing surface (`Paint` event) |
| Timer | `timer1` | Interval 30 ms (~33 fps) |

## Validation Rules

- Not applicable: there is no user input. The car re-enters from the left after it leaves on the right.

## Screenshots

![The scene with the moving car](screenshots/scene.png)

## How to Run

1. Open `HouseScene.sln` in Visual Studio 2022.
2. Press **F5**.

## AI Usage

| Field | Answer |
|---|---|
| 1. AI tool used | Claude (Anthropic), Claude Code |
| 2. Prompt | "Write the CPE 317 project *House Scene & Moving Car* following the code style of the lecture slides." |
| 3. Generated code | `Form1.cs`, `Form1.Designer.cs` |
| 4. What I understood | Everything is drawn in the `Paint` event with the `Graphics` object `e.Graphics`: `FillRectangle` for the house, ground and road, `FillPolygon` for the roof, `FillEllipse` for the sun, tree and wheels, and `DrawLine` for the sun rays, window frames and the dashed lane. Brushes fill shapes and Pens draw lines; the Pens I create myself are in `using` blocks so they are disposed. The animation is a loop of Timer Tick → change `carX` → `Invalidate()` → Paint draws the new frame, and when the car leaves on the right it starts again from the left. `DoubleBuffered = true` draws each frame in memory first, so the scene does not flicker. |
| 5. What I tested | The scene draws correctly; the car moves smoothly and wraps around; no flicker. |
| 6. Problem found | — |
| 7. Modification I made | — |
| 8. Why it was necessary | — |

## Known Limitations

- The window has a fixed size; the scene is drawn for 800 × 480.

# Bouncing Ball

**CPE 317 – Visual Programming · Week 11 · Lab 4 · Animation**
Windows Forms application (C#, .NET Framework 4.8)

## Description

A ball that never escapes the window. A `Timer` updates its position every tick and the walls flip its speed. Start and Stop buttons control the animation and a TrackBar changes the speed.

## Features

- Timer animation cycle: Tick → update position → `Invalidate()` → Paint
- Boundary handling on all four walls (negating the speed = bounce)
- Position is clamped at the wall, so a fast ball cannot tunnel through it
- Speed change with a TrackBar (1–25), keeping the current direction
- Start / Stop buttons; the timer also stops when the form closes

## Controls Used

| Control | Name | Role |
|---|---|---|
| Button | `btnStart`, `btnStop` | start / stop the Timer |
| TrackBar | `trackSpeed` | speed |
| Label | `lblSpeed` | current speed |
| Panel | `pnlControls` | control bar (docked bottom) |
| Timer | `timer1` | Interval 30 ms |

## Validation Rules

- Start is disabled while running and Stop is disabled while stopped.
- The ball is kept inside the drawing area even when the window is resized.

## Screenshots

![The ball bouncing](screenshots/ball.png)

![Higher speed](screenshots/speed.png)

## How to Run

1. Open `BouncingBall.sln` in Visual Studio 2022.
2. Press **F5**.

## AI Usage

| Field | Answer |
|---|---|
| 1. AI tool used | Claude (Anthropic), Claude Code |
| 2. Prompt | "Write the CPE 317 project *Bouncing Ball* following the code style of the lecture slides." |
| 3. Generated code | `Form1.cs`, `Form1.Designer.cs` |
| 4. What I understood | The ball's state is four fields: `x`, `y`, `speedX` and `speedY`. On every Timer tick I add the speed to the position, and when the ball reaches a wall I flip the sign of that speed. Before flipping, I put the ball back exactly on the wall (clamping), because otherwise a fast ball could go past the wall and get stuck outside. Start and Stop only call `timer1.Start()` and `timer1.Stop()`, and the buttons are enabled according to `timer1.Enabled`. The TrackBar changes only the size of the speed and keeps its direction with `Math.Sign`. |
| 5. What I tested | Bounces on all four walls, Start/Stop, maximum speed 25 without tunnelling, window resize. |
| 6. Problem found | The slide version (slide 71) only flips the speed; slide 73 shows that a fast ball can tunnel through the wall. |
| 7. Modification I made | The position is clamped to the wall before the speed is flipped. |
| 8. Why it was necessary | The boundary check must hold at every speed. |

## Known Limitations

- One ball only.

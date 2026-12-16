# MDI Notes

**CPE 317 – Visual Programming · Week 5 · Challenge: MDI Notes App with an About dialog**
Windows Forms application (C#, .NET Framework 4.8)

## Description

A notes application with one parent window and many note windows inside it (MDI).
Built in the order given on the slide (steps 1–5), plus the bonus **modeless Find** window.
It shows the difference between the three ways to open a form:

| Call | Window type | In this app |
|---|---|---|
| `child.MdiParent = this; child.Show();` | MDI child | every note |
| `MessageBox.Show(...)` | **modal**, blocks the parent | Help → About |
| `findForm.Show()` | **modeless**, parent stays usable | File → Find |

## Features

| Step | Feature |
|---|---|
| 1 | `Form1.IsMdiContainer = true`: Form1 becomes the parent and opens maximised (fills the screen) |
| 2 | MenuStrip: **File** (New Child, Find, Exit) · **Window** (Cascade, Tile Horizontal, Tile Vertical) · **Help** (About) |
| 3 | File → New Child (**Ctrl+N**) opens a new note *Note 1, Note 2, …*, each with a TextBox that fills it |
| 4 | `menuStrip1.MdiWindowListItem = mnuWindow`: the open notes list themselves under Window, with a check on the active one |
| 5 | Help → About opens a **modal** MessageBox |
| Bonus | File → Find (**Ctrl+F**) opens a **modeless** Find window that searches the active note: Find Next, Match case, wrap-around |

## Controls Used

| Form | Control | Name | Role |
|---|---|---|---|
| Form1 | MenuStrip | `menuStrip1` | the menu; `MdiWindowListItem = mnuWindow` |
| Form1 | ToolStripMenuItem | `mnuNewChild`, `mnuFind`, `mnuExit`, `mnuCascade`, `mnuTileHorizontal`, `mnuTileVertical`, `mnuAbout` | commands |
| ChildForm | TextBox | `txtNote` | the note (Multiline, Dock = Fill, HideSelection = false) |
| FindForm | TextBox | `txtFind` | word to search |
| FindForm | CheckBox | `chkMatchCase` | case-sensitive search |
| FindForm | Button | `btnFindNext`, `btnClose` | search / hide the window |
| FindForm | Label | `lblResult` | where the word was found, or why not |

## Validation Rules

- Find with an empty word: *"Type a word to find."*
- Find when no note is open: *"No note is open."* (no crash on `ActiveMdiChild == null`).
- A word that does not exist: *"… was not found in Note N."*
- Only one Find window exists: closing it only hides it, and opening it again keeps the last search text.

## Test Plan

| # | Test | Expected | Result |
|---|---|---|---|
| 1 | Start the app | parent is MDI container, maximised, one empty *Note 1* | ✅ |
| 2 | File → New Child twice | 3 notes, all inside the parent | ✅ |
| 3 | Window → Cascade | notes at (0,0), (26,26), (52,52): really cascaded | ✅ |
| 4 | Window → Tile Vertical / Horizontal | notes side by side / one under another, same size | ✅ |
| 5 | Open the Window menu | lists *1 Note 1, 2 Note 2, 3 Note 3*, active one checked | ✅ |
| 6 | Help → About | MessageBox opens; the parent is **disabled** until OK, enabled again after | ✅ |
| 7 | File → Find | Find opens, not modal; the parent stays **enabled** | ✅ |
| 8 | Find Next *cat* four times | finds *cat*, *CAT*, *cat*, then wraps back to the first | ✅ |
| 9 | Match case, *CAT* | finds only the upper-case *CAT* | ✅ |
| 10 | Find *dog* | not found message | ✅ |
| 11 | Find with an empty box | *Type a word to find.* | ✅ |
| 12 | Close Find, then open it again | hidden, not destroyed; same window, text kept | ✅ |
| 13 | Close all notes, Find Next | *No note is open.* | ✅ |

## Screenshots

![Window → Cascade](screenshots/cascade.png)

![Window → Tile Vertical](screenshots/tile-vertical.png)

![Window menu lists the open notes](screenshots/window-menu.png)

![Modal About dialog](screenshots/about-modal.png)

![Modeless Find window](screenshots/find-modeless.png)

## How to Run

1. Open `MdiNotes.sln` in Visual Studio 2022.
2. Press **F5**.
3. Ctrl+N opens a new note, Ctrl+F opens Find.

## AI Usage

| Field | Answer |
|---|---|
| 1. AI tool used | Claude (Anthropic), Claude Code |
| 2. Prompt | "Build the Week 5 Challenge *MDI Notes App with an About dialog* (steps 1–5 and the modeless Find bonus) following the code style of the lecture slides." |
| 3. Generated code | `Form1.cs`, `ChildForm.cs`, `FindForm.cs` and their `.Designer.cs` files |
| 4. What I understood | `IsMdiContainer = true` turns Form1 into a parent that can hold other forms. A new note is a normal form: I set `child.MdiParent = this` to make it Form1's child, then `child.Show()` opens it inside Form1. `LayoutMdi(MdiLayout.Cascade)` and the two Tile options arrange all children at once. `MdiWindowListItem` tells the MenuStrip which menu should list the open children, so Windows does that automatically. The same Form class behaves differently depending on the call: `ShowDialog()` and `MessageBox.Show()` are modal, so the parent is blocked until the user answers; `Show()` is modeless, so the Find window floats and Form1 can still be used. The Find window gets Form1 in its constructor and asks it for `ActiveMdiChild`, which is the note to search; `IndexOf` with a start position finds the next match, and `Select(pos, length)` highlights it. |
| 5. What I tested | the 13 test cases above. |
| 6. Problem found | (1) The Find window opened in the top-left corner of the screen, far from the notes, although `StartPosition` was `CenterParent`. (2) By default, closing the Find window with X destroys it, so the search text would be lost. (3) By default a TextBox hides its selection when it loses focus, so the found word would not be highlighted while the Find window has the focus. |
| 7. Modification I made | (1) `CenterParent` only works with `ShowDialog()`, so I set `StartPosition = Manual` and place it at the top-right of Form1 by hand. (2) `FormClosing` cancels the close and calls `Hide()`. (3) `HideSelection = false` on the note TextBox. |
| 8. Why it was necessary | A modeless tool window must appear next to the document it works on, keep its state while the user goes back and forth, and show the result of the search. |

## Known Limitations

- Notes are not saved to a file; closing a note loses its text (Save/Open was not part of the challenge).
- Find searches only the active note, not all notes.

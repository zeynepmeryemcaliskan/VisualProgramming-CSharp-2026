# VisualProgramming-CSharp-2026

Labs and assignments for **CPE 317 – Visual Programming**
Karabük University · Faculty of Engineering · Department of Computer Engineering · Fall 2026
Instructor: Dr. Ammar Mohammed Ali Al-Qadasi

**Student:** Zeynep Meryem Çalışkan

> Course rule: labs and assignments are submitted through GitHub.
> This repository is used **only** for CPE 317 labs and assignments.

---

## Repository Structure

Every week has its own folder. Every project lives in its own subfolder with its
source code, a `README.md` and a `screenshots/` folder.

```
VisualProgramming-CSharp-2026/
├── Week04/
│   └── StudentRegister/
├── Week05/
│   ├── HelloGUI/
│   ├── AgeCalculator/
│   ├── StudentGradeCalculator/
│   └── SimpleCalculator/
├── Week06/
│   ├── CourseRegistrationSystem/
│   └── InternshipApplication/
├── ...
└── README.md
```

Each project folder:

```
ProjectName/
├── ProjectName.sln
├── ProjectName/          ← C# source (Forms, Models, Data)
├── README.md             ← read this first
└── screenshots/
```

## Project README Sections

Every project README contains:

1. **Description** – what the application does
2. **Features**
3. **Controls Used**
4. **Validation Rules**
5. **How to Run**
6. **AI Usage** – tool, prompt, generated code, what I understood, what I tested,
   problem found, modification made, why it was necessary
7. **Known Limitations**

## Labs & Assignments

| Week | Project | Type | Folder | Status |
|------|---------|------|--------|--------|
| 01 | Engineering Calculator | Assignment 1 / Lab 1 | `Week01/EngineeringCalculator` | ✅ |
| 04 | Student Register | Lab | `Week04/StudentRegister` | ✅ |
| 05 | HelloGUI | Lab 1 | `Week05/HelloGUI` | ✅ |
| 05 | Age Calculator | Lab 2 | `Week05/AgeCalculator` | ✅ |
| 05 | Student Grade Calculator | Lab 4 | `Week05/StudentGradeCalculator` | ✅ |
| 05 | Simple Calculator | Homework | `Week05/SimpleCalculator` | ✅ |
| 05 | MDI Notes App (with modeless Find) | Challenge | `Week05/MdiNotes` | ✅ |
| 06 | Course Registration System | Assignment 5 | `Week06/CourseRegistrationSystem` | ✅ |
| 06 | Internship Application | Assignment 6 | `Week06/InternshipApplication` | ✅ |
| 07 | Mini Roster | Practica | `Week07/MiniRoster` | ✅ |
| 07 | Library Book Management | Lab 7 + Assignment 7 | `Week07/LibraryBookManagement` | ✅ |
| 09 | KBU Student Affairs Workstation | Lab 9 | `Week09/StudentAffairsWorkstation` | ✅ |
| 10 | Student Management SQL (seven SQL steps) | Lab 10 Part A | `Week10/StudentManagementSQL` | ✅ |
| 11 | Student Manager (SQLite CRUD) | Lab | `Week11/StudentManager` | ✅ |
| 11 | Student Dashboard (SQL Server + GDI+) | Mini Project | `Week11/StudentDashboard` | ✅ |
| 11 | House Scene & Moving Car | Lab 3 | `Week11/HouseScene` | ✅ |
| 11 | Bouncing Ball | Lab 4 | `Week11/BouncingBall` | ✅ |
| 13 | Student Hub (User Controls + LINQ) | Lab 13 | `Week13/StudentHub` | ✅ |

✅ done · ⏳ in progress

## Tools

- Visual Studio 2022 Community (.NET desktop development workload)
- C# · Windows Forms
- SQLite · SQL Server Express / LocalDB
- Git & GitHub

## How to Run Any Project

1. Clone the repository:
   ```
   git clone https://github.com/zeynepmeryemcaliskan/VisualProgramming-CSharp-2026.git
   ```
2. Open the project's `.sln` file in Visual Studio 2022.
3. Press **F5** (Start).

Project-specific requirements, such as a database, are listed in each project's README.

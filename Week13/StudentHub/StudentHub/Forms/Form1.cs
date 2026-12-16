using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace StudentHub
{
    /// <summary>
    /// Uses StudentInfoControl (drag, configure, subscribe) and asks LINQ questions about the list.
    /// The control owns validation; the form owns the data.
    /// </summary>
    public partial class Form1 : Form
    {
        // the data from the LINQ slides
        private readonly List<Student> students = new List<Student>
        {
            new Student("2026-CS-001", "Ahmed Ali",     "ahmed@kbu.edu.tr", "CS", 85),
            new Student("2026-CE-002", "Sara Mohammed", "sara@kbu.edu.tr",  "CE", 92),
            new Student("2026-CS-003", "Omar Hassan",   "omar@kbu.edu.tr",  "CS", 74),
            new Student("2026-EE-004", "Layla Nasser",  "layla@kbu.edu.tr", "EE", 88),
            new Student("2026-CE-005", "Yusuf Kaya",    "yusuf@kbu.edu.tr", "CE", 79),
        };

        public Form1()
        {
            InitializeComponent();
            // show 83.6 like the slides, not 83,6 (Turkish Windows uses a decimal comma)
            System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            btnAll_Click(sender, e);
        }

        // ================================================================ the user control

        private void studentInfoControl1_StudentSaved(object sender, EventArgs e)
        {
            Student s = studentInfoControl1.ToStudent();

            // Any: is this ID already used?
            if (students.Any(x => x.StudentId.Equals(s.StudentId, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show($"Student ID {s.StudentId} already exists.", "Save",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            students.Add(s);
            studentInfoControl1.Clear();
            btnAll_Click(sender, e);
            lblAnswer.Text = $"Saved: {s.FullName}. The class now has {students.Count} students.";
        }

        private void studentInfoControl1_StudentUpdated(object sender, EventArgs e)
        {
            // FirstOrDefault: find by key -- the result may be null
            Student s = students.FirstOrDefault(x => x.StudentId == studentInfoControl1.StudentId);
            if (s == null)
            {
                MessageBox.Show("This student no longer exists.", "Update",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            s.FullName = studentInfoControl1.StudentName;
            s.Email = studentInfoControl1.Email;
            s.Dept = studentInfoControl1.Dept;
            s.Grade = studentInfoControl1.Grade;
            btnAll_Click(sender, e);
            lblAnswer.Text = $"Updated: {s.FullName}.";
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            studentInfoControl1.Clear();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            Student s = students.FirstOrDefault(x => x.StudentId == studentInfoControl1.StudentId);
            if (s == null || !studentInfoControl1.EditMode)
            {
                MessageBox.Show("Select a student in the grid first.", "Delete",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (MessageBox.Show($"Delete {s.FullName}?", "Confirm Delete",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            students.Remove(s);
            studentInfoControl1.Clear();
            btnAll_Click(sender, e);
            lblAnswer.Text = $"Deleted: {s.FullName}.";
        }

        // a click on a student row loads it into the control (the grid may also show a LINQ result)
        private void dgvStudents_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || !dgvStudents.Columns.Contains("StudentId")) return;
            string id = dgvStudents.Rows[e.RowIndex].Cells["StudentId"].Value?.ToString();
            Student s = students.FirstOrDefault(x => x.StudentId == id);
            if (s != null) studentInfoControl1.LoadStudent(s);
        }

        // ================================================================ LINQ questions

        private void Show(string query, object rows, string answer)
        {
            lblQuery.Text = query;
            // every question has its own shape: drop the old columns before binding the new rows
            dgvStudents.DataSource = null;
            dgvStudents.Columns.Clear();
            dgvStudents.DataSource = rows;
            lblAnswer.Text = answer;
        }

        private void btnAll_Click(object sender, EventArgs e)
        {
            Show("students.ToList()", students.ToList(), $"{students.Count} students.");
        }

        // Where filters rows; Select reshapes them
        private void btnHonor_Click(object sender, EventArgs e)
        {
            var honor = students
                .Where(s => s.Grade >= 80)
                .Select(s => new { s.FullName, s.Dept, s.Grade })
                .ToList();
            Show("students.Where(s => s.Grade >= 80)\n        .Select(s => new { s.FullName, s.Dept, s.Grade })",
                 honor, $"Honor roll: {honor.Count} students -- {string.Join(", ", honor.Select(h => h.FullName))}.");
        }

        // Sort by one key, break ties with another
        private void btnRank_Click(object sender, EventArgs e)
        {
            var ranked = students
                .OrderByDescending(s => s.Grade)
                .ThenBy(s => s.FullName)
                .Select((s, i) => new { Rank = i + 1, s.FullName, s.Dept, s.Grade })
                .ToList();
            Show("students.OrderByDescending(s => s.Grade)\n        .ThenBy(s => s.FullName)",
                 ranked, ranked.Count == 0 ? "No students." : $"First: {ranked[0].FullName} ({ranked[0].Grade}).");
        }

        // Many rows in, one number out
        private void btnStats_Click(object sender, EventArgs e)
        {
            if (!students.Any())
            {
                Show("students.Any()", null, "No students -- Average and Max need at least one.");
                return;
            }
            int n = students.Count();
            int sum = students.Sum(s => s.Grade);
            double avg = students.Average(s => s.Grade);
            int max = students.Max(s => s.Grade);
            int min = students.Min(s => s.Grade);
            int cs = students.Count(s => s.Dept == "CS");

            var table = new[]
            {
                new { Operator = "Count()", Result = n.ToString() },
                new { Operator = "Sum(Grade)", Result = sum.ToString() },
                new { Operator = "Average(Grade)", Result = avg.ToString("0.0") },
                new { Operator = "Max(Grade)", Result = max.ToString() },
                new { Operator = "Min(Grade)", Result = min.ToString() },
                new { Operator = "Count(Dept == \"CS\")", Result = cs.ToString() },
            }.ToList();
            Show("students.Count() / Sum / Average / Max / Min\nstudents.Count(s => s.Dept == \"CS\")",
                 table, $"Class average {avg:0.0}, best grade {max}, lowest grade {min}.");
        }

        // Searching: FirstOrDefault may return null; Any / All answer yes or no
        private void btnAnyAll_Click(object sender, EventArgs e)
        {
            Student top = students.FirstOrDefault(s => s.Grade >= 90);
            bool anyFail = students.Any(s => s.Grade < 60);
            bool allPass = students.All(s => s.Grade >= 60);

            var table = new[]
            {
                new { Question = "FirstOrDefault(Grade >= 90)", Answer = top == null ? "null (nobody)" : top.FullName },
                new { Question = "Any(Grade < 60) -- anyone failing?", Answer = anyFail.ToString() },
                new { Question = "All(Grade >= 60) -- everybody passes?", Answer = allPass.ToString() },
            }.ToList();
            Show("students.FirstOrDefault(s => s.Grade >= 90)\nstudents.Any(s => s.Grade < 60) / All(s => s.Grade >= 60)",
                 table, top == null ? "Nobody has 90 or more." : $"First student with 90+: {top.FullName}.");
        }

        // GroupBy splits the rows; Select summarizes each group
        private void btnGroup_Click(object sender, EventArgs e)
        {
            var perDept = students
                .GroupBy(s => s.Dept)
                .Select(g => new { Dept = g.Key, Count = g.Count(), Average = Math.Round(g.Average(s => s.Grade), 1) })
                .OrderBy(x => x.Dept)
                .ToList();
            Show("students.GroupBy(s => s.Dept).Select(g => new { Dept = g.Key,\n  Count = g.Count(), Average = g.Average(s => s.Grade) })",
                 perDept, $"{perDept.Count} departments.");
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string text = txtSearch.Text.Trim();
            if (text == "")
            {
                lblAnswer.Text = "Type part of a name first.";
                txtSearch.Focus();
                return;
            }
            var found = students
                .Where(s => s.FullName.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0)
                .OrderBy(s => s.FullName)
                .ToList();
            Show($"students.Where(s => s.FullName contains \"{text}\")\n        .OrderBy(s => s.FullName)",
                 found, found.Count == 0 ? $"No student name contains \"{text}\"." : $"{found.Count} found.");
        }
    }
}

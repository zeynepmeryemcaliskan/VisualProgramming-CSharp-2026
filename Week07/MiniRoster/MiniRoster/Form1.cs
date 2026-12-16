using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Windows.Forms;

namespace MiniRoster
{
    public partial class Form1 : Form
    {
        // roster.csv lives next to the .exe, so Save and Load always use the same file
        private readonly string csvPath = Path.Combine(Application.StartupPath, "roster.csv");
        private static readonly CultureInfo En = CultureInfo.GetCultureInfo("en-US");

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // 01 -- departments, DropDownList: the user can only pick, never type
            cmbDepartment.Items.AddRange(new object[]
            {
                "Computer Engineering",
                "Electrical-Electronics Engineering",
                "Mechanical Engineering",
                "Civil Engineering",
                "Industrial Engineering"
            });
            cmbDepartment.SelectedIndex = 0;

            // 03 -- ToolTip: the hint before the click
            toolTip1.SetToolTip(btnAdd, "Adds the student to the grid");
            toolTip1.SetToolTip(btnDelete, "Deletes the selected student");
            toolTip1.SetToolTip(btnSave, "Writes the grid to roster.csv");
            toolTip1.SetToolTip(btnLoad, "Reads roster.csv back into the grid");

            // Bonus -- today is always bold
            BoldDates(null);
            UpdateCount();
        }

        // 02 -- add a row from the TextBox + NumericUpDown (+ ComboBox)
        private void btnAdd_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();

            // 03 -- ErrorProvider: the warning after the click
            if (name == "")
            {
                errorProvider1.SetError(txtName, "Name is required");
                txtName.Focus();
                return;
            }
            if (name.Contains(","))
            {
                errorProvider1.SetError(txtName, "A name cannot contain a comma (it would break the CSV file)");
                txtName.Focus();
                return;
            }
            errorProvider1.SetError(txtName, "");

            int age = (int)nudAge.Value;
            dgvRoster.Rows.Add(name, age, cmbDepartment.Text);

            lblStatus.Text = "Added: " + name;
            txtName.Clear();
            txtName.Focus();
            BoldDates(name);
            UpdateCount();
        }

        // Typing a name removes the red "!"
        private void txtName_TextChanged(object sender, EventArgs e)
        {
            if (txtName.Text.Trim() != "")
                errorProvider1.SetError(txtName, "");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvRoster.CurrentRow == null)
            {
                MessageBox.Show("Select a student first.", "Delete",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string name = dgvRoster.CurrentRow.Cells["colName"].Value.ToString();
            DialogResult answer = MessageBox.Show("Delete " + name + "?", "Confirm Delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return;

            dgvRoster.Rows.Remove(dgvRoster.CurrentRow);
            lblStatus.Text = "Deleted: " + name;
            UpdateCount();
        }

        // 04 -- Save: one line per row, File.WriteAllLines
        private void btnSave_Click(object sender, EventArgs e)
        {
            var lines = new List<string>();
            foreach (DataGridViewRow row in dgvRoster.Rows)
            {
                lines.Add($"{row.Cells["colName"].Value},{row.Cells["colAge"].Value},{row.Cells["colDepartment"].Value}");
            }

            try
            {
                File.WriteAllLines(csvPath, lines);
                lblStatus.Text = $"Saved {lines.Count} students to roster.csv";
            }
            catch (IOException ex)
            {
                MessageBox.Show("Could not save the file:\n" + ex.Message, "Save",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 05 -- Load: File.ReadAllLines + Split(',') back into the grid
        private void btnLoad_Click(object sender, EventArgs e)
        {
            if (!File.Exists(csvPath))
            {
                MessageBox.Show("roster.csv was not found. Save the roster first.", "Load",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            dgvRoster.Rows.Clear();
            int skipped = 0;
            foreach (string line in File.ReadAllLines(csvPath))
            {
                string[] p = line.Split(',');
                // a broken line is skipped instead of crashing the program
                if (p.Length != 3 || p[0].Trim() == "" || !int.TryParse(p[1], out int age))
                {
                    skipped++;
                    continue;
                }
                dgvRoster.Rows.Add(p[0], age, p[2]);
            }

            lblStatus.Text = $"Loaded {dgvRoster.Rows.Count} students" + (skipped > 0 ? $" ({skipped} bad lines skipped)" : "");
            UpdateCount();
        }

        // Bonus -- bold today and the newest student's due date
        private void BoldDates(string newestName)
        {
            DateTime today = DateTime.Today;
            var bold = new List<DateTime> { today };

            if (newestName != null)
            {
                DateTime due = DueDate(today);
                bold.Add(due);
                lblDue.Text = $"Newest: {newestName}\nDue: {due.ToString("dddd, d MMMM yyyy", En)}";
            }

            monthCalendar1.BoldedDates = bold.ToArray();
            monthCalendar1.UpdateBoldedDates();
        }

        // Same rule as the "When is the book due back?" slide: Fri/Sat/Sun +3 days, Mon-Thu +2 days
        private static DateTime DueDate(DateTime added)
        {
            if (added.DayOfWeek == DayOfWeek.Friday ||
                added.DayOfWeek == DayOfWeek.Saturday ||
                added.DayOfWeek == DayOfWeek.Sunday)
                return added.AddDays(3);
            return added.AddDays(2);
        }

        private void UpdateCount()
        {
            lblCount.Text = "Students: " + dgvRoster.Rows.Count;
        }
    }
}

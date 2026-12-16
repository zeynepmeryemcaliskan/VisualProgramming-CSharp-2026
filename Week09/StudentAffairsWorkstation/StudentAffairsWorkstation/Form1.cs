using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Windows.Forms;

namespace StudentAffairsWorkstation
{
    public partial class Form1 : Form
    {
        // the data source: one DataTable, shown through ONE BindingSource
        private DataTable students = new DataTable("Students");

        // printing: which row the next page starts from
        private int printRow = 0;

        public Form1()
        {
            InitializeComponent();
        }

        // =====================================================================
        //  STARTUP
        // =====================================================================
        private void Form1_Load(object sender, EventArgs e)
        {
            CreateTable();
            SeedStudents();

            // Group 4 -- the binding triangle: source -> BindingSource -> controls
            bindingSource1.DataSource = students;
            dgvStudents.DataSource = bindingSource1;
            bindingNavigator1.BindingSource = bindingSource1;
            bindingNavigator1.AddStandardItems();
            bindingNavigator1.AddNewItem.Visible = false;   // Add / Delete go through
            bindingNavigator1.DeleteItem.Visible = false;   // our own validated commands
            bindingSource1.ListChanged += (s, ev) => UpdateRecordCount();

            // master (grid) -> detail (panel): every editor follows the current row.
            // formattingEnabled = true: when a filter leaves no row, the editors are
            // simply left as they are instead of throwing in the middle of the update.
            txtName.DataBindings.Add("Text", bindingSource1, "Name", true);
            cmbDept.DataBindings.Add("SelectedItem", bindingSource1, "Dept", true);
            txtGpa.DataBindings.Add("Text", bindingSource1, "GPA", true, DataSourceUpdateMode.OnValidation, null, "0.00");
            numLevel.DataBindings.Add("Value", bindingSource1, "Level", true);
            dtpEnrolled.DataBindings.Add("Value", bindingSource1, "Enrolled", true);
            txtNotes.DataBindings.Add("Text", bindingSource1, "Notes", true);

            dgvStudents.Columns["Id"].FillWeight = 40;
            dgvStudents.Columns["Notes"].Visible = false;
            dgvStudents.Columns["GPA"].DefaultCellStyle.Format = "0.00";

            cmbDeptFilter.SelectedIndex = 0;

            // Group 6 -- components
            toolTip1.AutoPopDelay = 5000;
            toolTip1.InitialDelay = 600;
            toolTip1.SetToolTip(txtSearch, "Type part of a name to filter the list");
            toolTip1.SetToolTip(cmbDeptFilter, "Show only one department");
            toolTip1.SetToolTip(txtGpa, "GPA between 0.00 and 4.00");
            toolTip1.SetToolTip(btnFont, "Change the font of the Notes box");
            toolTip1.SetToolTip(btnColor, "Change the alternating row color of the grid");

            notifyIcon1.Icon = SystemIcons.Application;
            notifyIcon1.Visible = true;

            timerClock.Interval = 1000;
            timerClock.Enabled = true;
            lblClock.Text = DateTime.Now.ToLongTimeString();

            UpdateRecordCount();
            lblStatus.Text = "Ready";
        }

        private void CreateTable()
        {
            DataColumn id = students.Columns.Add("Id", typeof(int));
            id.AutoIncrement = true;
            id.AutoIncrementSeed = 1;
            students.PrimaryKey = new DataColumn[] { id };

            students.Columns.Add("Name", typeof(string)).DefaultValue = "New Student";
            students.Columns.Add("Dept", typeof(string)).DefaultValue = "CENG";
            students.Columns.Add("GPA", typeof(double)).DefaultValue = 0.0;
            students.Columns.Add("Level", typeof(int)).DefaultValue = 1;
            students.Columns.Add("Enrolled", typeof(DateTime)).DefaultValue = DateTime.Today;
            students.Columns.Add("Notes", typeof(string)).DefaultValue = "";
        }

        private void SeedStudents()
        {
            AddStudent("Ayse Yilmaz", "CENG", 3.42, 2, new DateTime(2025, 9, 12), "Class representative");
            AddStudent("Can Demir", "EENG", 2.87, 3, new DateTime(2024, 9, 10), "");
            AddStudent("Zeynep Kaya", "CENG", 3.05, 1, new DateTime(2026, 9, 14), "Erasmus applicant");
            AddStudent("Mert Aslan", "MENG", 2.45, 4, new DateTime(2023, 9, 11), "");
            AddStudent("Elif Sahin", "IENG", 3.78, 2, new DateTime(2025, 9, 12), "Honor list");
        }

        private void AddStudent(string name, string dept, double gpa, int level, DateTime enrolled, string notes)
        {
            DataRow row = students.NewRow();
            row["Name"] = name;
            row["Dept"] = dept;
            row["GPA"] = gpa;
            row["Level"] = level;
            row["Enrolled"] = enrolled;
            row["Notes"] = notes;
            students.Rows.Add(row);
        }

        private void UpdateRecordCount()
        {
            lblRecords.Text = $"records: {bindingSource1.Count}";
        }

        // =====================================================================
        //  GROUP 1 -- search TextBox + department ComboBox filter
        // =====================================================================
        private void Filter_Changed(object sender, EventArgs e)
        {
            List<string> parts = new List<string>();

            string text = txtSearch.Text.Trim();
            if (text != "")
                parts.Add($"Name LIKE '%{EscapeFilter(text)}%'");

            if (cmbDeptFilter.SelectedIndex > 0)
                parts.Add($"Dept = '{EscapeFilter(cmbDeptFilter.SelectedItem.ToString())}'");

            bindingSource1.Filter = string.Join(" AND ", parts);
            UpdateRecordCount();
        }

        /// <summary>
        /// The filter is a DataView expression: quotes and wildcard characters
        /// typed by the user must be escaped so they stay plain text.
        /// </summary>
        private static string EscapeFilter(string value)
        {
            string result = "";
            foreach (char c in value)
            {
                if (c == '\'')
                    result += "''";
                else if (c == '*' || c == '%' || c == '[' || c == ']')
                    result += "[" + c + "]";
                else
                    result += c;
            }
            return result;
        }

        // =====================================================================
        //  GROUP 3 / 4 -- add, delete, adaptive context menu
        // =====================================================================
        private void Add_Click(object sender, EventArgs e)
        {
            bindingSource1.AddNew();
            bindingSource1.EndEdit();
            tabMain.SelectedTab = tabData;
            txtName.Focus();
            txtName.SelectAll();
            lblStatus.Text = "New student added -- edit the details on the right.";
        }

        private void Delete_Click(object sender, EventArgs e)
        {
            if (bindingSource1.Current == null) return;

            DataRowView current = (DataRowView)bindingSource1.Current;
            if (MessageBox.Show($"Delete {current["Name"]}?", "Confirm",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            bindingSource1.RemoveCurrent();
            lblStatus.Text = "Student deleted.";
        }

        // the menu shows only what is meaningful: Delete needs a selected row
        private void ctxGrid_Opening(object sender, CancelEventArgs e)
        {
            ctxDelete.Enabled = dgvStudents.SelectedRows.Count > 0;
            ctxPrintPreview.Enabled = bindingSource1.Count > 0;
        }

        // =====================================================================
        //  GROUP 6 -- ErrorProvider: non-blocking validation on two fields
        // =====================================================================
        private void txtName_Validating(object sender, CancelEventArgs e)
        {
            if (txtName.Text.Trim() == "")
                errorProvider1.SetError(txtName, "Name is required");
            else
                errorProvider1.SetError(txtName, "");
        }

        private void txtGpa_Validating(object sender, CancelEventArgs e)
        {
            // accept both 3.42 and 3,42 -- the decimal separator depends on the Windows language
            string text = txtGpa.Text.Trim().Replace(',', '.');
            bool ok = double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out double gpa)
                      && gpa >= 0 && gpa <= 4;
            if (ok)
                txtGpa.Text = gpa.ToString("0.00");   // back in this computer's format, so the binding reads it right
            errorProvider1.SetError(txtGpa, ok ? "" : "GPA must be a number between 0.00 and 4.00");
        }

        // =====================================================================
        //  GROUP 5 + 6 -- import CSV on a BackgroundWorker, export CSV
        // =====================================================================
        private void Import_Click(object sender, EventArgs e)
        {
            if (bgwImport.IsBusy) return;
            if (openFileDialog1.ShowDialog() != DialogResult.OK) return;

            lblStatus.Text = "Importing...";
            progressImport.Value = 0;
            progressImport.Visible = true;
            bgwImport.RunWorkerAsync(openFileDialog1.FileName);
        }

        private void bgwImport_DoWork(object sender, DoWorkEventArgs e)
        {
            // worker thread -- no control may be touched here!
            string[] lines = File.ReadAllLines((string)e.Argument);
            List<object[]> rows = new List<object[]>();

            for (int i = 1; i < lines.Length; i++)          // line 0 is the header
            {
                string[] p = lines[i].Split(',');
                if (p.Length < 6) continue;

                rows.Add(new object[]
                {
                    p[0].Trim(),
                    p[1].Trim(),
                    double.Parse(p[2], CultureInfo.InvariantCulture),
                    int.Parse(p[3]),
                    DateTime.ParseExact(p[4].Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture),
                    p[5].Trim()
                });

                Thread.Sleep(60);                             // simulate heavy work
                bgwImport.ReportProgress(i * 100 / (lines.Length - 1));
            }

            e.Result = rows;
        }

        private void bgwImport_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            // back on the UI thread -- writing to controls is safe
            progressImport.Value = e.ProgressPercentage;
            lblStatus.Text = $"Importing... {e.ProgressPercentage}%";
        }

        private void bgwImport_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            progressImport.Visible = false;

            if (e.Error != null)
            {
                lblStatus.Text = "Import failed.";
                MessageBox.Show("The file could not be imported:\n" + e.Error.Message, "Import",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            List<object[]> rows = (List<object[]>)e.Result;

            // bulk add: pause the change notifications, then refresh the grid once
            bindingSource1.RaiseListChangedEvents = false;
            foreach (object[] r in rows)
            {
                AddStudent((string)r[0], (string)r[1], (double)r[2], (int)r[3], (DateTime)r[4], (string)r[5]);
            }
            bindingSource1.RaiseListChangedEvents = true;
            bindingSource1.ResetBindings(false);

            UpdateRecordCount();
            lblStatus.Text = $"Imported {rows.Count} students.";
            notifyIcon1.ShowBalloonTip(2000, "Import completed", $"{rows.Count} students imported.", ToolTipIcon.Info);
        }

        private void Export_Click(object sender, EventArgs e)
        {
            if (saveFileDialog1.ShowDialog() != DialogResult.OK) return;

            List<string> lines = new List<string>();
            lines.Add("Name,Dept,GPA,Level,Enrolled,Notes");
            foreach (DataRow r in students.Rows)
            {
                lines.Add(string.Join(",",
                    r["Name"].ToString().Replace(",", " "),
                    r["Dept"],
                    ((double)r["GPA"]).ToString("0.00", CultureInfo.InvariantCulture),
                    r["Level"],
                    ((DateTime)r["Enrolled"]).ToString("yyyy-MM-dd"),
                    r["Notes"].ToString().Replace(",", " ")));
            }

            File.WriteAllLines(saveFileDialog1.FileName, lines);
            lblStatus.Text = $"Exported {students.Rows.Count} students to {Path.GetFileName(saveFileDialog1.FileName)}.";
        }

        // =====================================================================
        //  GROUP 5 -- FontDialog, ColorDialog
        // =====================================================================
        private void Font_Click(object sender, EventArgs e)
        {
            fontDialog1.Font = txtNotes.Font;
            if (fontDialog1.ShowDialog() == DialogResult.OK)
            {
                txtNotes.Font = fontDialog1.Font;
                lblFontSample.Text = $"{fontDialog1.Font.Name}, {fontDialog1.Font.Size}pt";
            }
        }

        private void Color_Click(object sender, EventArgs e)
        {
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                dgvStudents.AlternatingRowsDefaultCellStyle.BackColor = colorDialog1.Color;
                pnlColorSample.BackColor = colorDialog1.Color;
            }
        }

        // =====================================================================
        //  GROUP 7 -- PrintDocument + PrintPreviewDialog: the student report
        // =====================================================================
        private void PrintPreview_Click(object sender, EventArgs e)
        {
            printPreviewDialog1.Document = printDocument1;
            printPreviewDialog1.WindowState = FormWindowState.Maximized;
            printPreviewDialog1.ShowDialog(this);
        }

        private void printDocument1_BeginPrint(object sender, PrintEventArgs e)
        {
            printRow = 0;   // every preview / print starts from the first student
        }

        private void printDocument1_PrintPage(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            float left = e.MarginBounds.Left;
            float y = e.MarginBounds.Top;

            using (Font titleFont = new Font("Segoe UI", 14, FontStyle.Bold))
            using (Font headFont = new Font("Segoe UI", 10, FontStyle.Bold))
            using (Font bodyFont = new Font("Segoe UI", 10))
            {
                g.DrawString("KBU Student Affairs -- Student Report", titleFont, Brushes.Black, left, y);
                y += 34;
                g.DrawString($"Printed: {DateTime.Now:g}", bodyFont, Brushes.Gray, left, y);
                y += 30;

                g.DrawString("Id", headFont, Brushes.Black, left, y);
                g.DrawString("Name", headFont, Brushes.Black, left + 50, y);
                g.DrawString("Dept", headFont, Brushes.Black, left + 260, y);
                g.DrawString("GPA", headFont, Brushes.Black, left + 340, y);
                g.DrawString("Level", headFont, Brushes.Black, left + 410, y);
                g.DrawString("Enrolled", headFont, Brushes.Black, left + 480, y);
                y += 24;
                g.DrawLine(Pens.Black, left, y, e.MarginBounds.Right, y);
                y += 6;

                // one student per line; the page is full when y reaches the bottom margin
                while (printRow < bindingSource1.Count && y + 22 < e.MarginBounds.Bottom)
                {
                    DataRowView r = (DataRowView)bindingSource1[printRow];
                    g.DrawString(r["Id"].ToString(), bodyFont, Brushes.Black, left, y);
                    g.DrawString(r["Name"].ToString(), bodyFont, Brushes.Black, left + 50, y);
                    g.DrawString(r["Dept"].ToString(), bodyFont, Brushes.Black, left + 260, y);
                    g.DrawString(((double)r["GPA"]).ToString("0.00"), bodyFont, Brushes.Black, left + 340, y);
                    g.DrawString(r["Level"].ToString(), bodyFont, Brushes.Black, left + 410, y);
                    g.DrawString(((DateTime)r["Enrolled"]).ToShortDateString(), bodyFont, Brushes.Black, left + 480, y);
                    y += 22;
                    printRow++;
                }
            }

            // the pagination protocol: the event is the loop
            e.HasMorePages = printRow < bindingSource1.Count;
        }

        // =====================================================================
        //  GROUP 6 -- Timer clock, NotifyIcon tray
        // =====================================================================
        private void timerClock_Tick(object sender, EventArgs e)
        {
            // Tick runs on the UI thread -- keep it short
            lblClock.Text = DateTime.Now.ToLongTimeString();
        }

        private void Form1_Resize(object sender, EventArgs e)
        {
            if (WindowState == FormWindowState.Minimized && chkMinimizeToTray.Checked)
            {
                Hide();
                notifyIcon1.ShowBalloonTip(1500, "Student Affairs Workstation",
                    "Still running -- double-click the tray icon to open.", ToolTipIcon.Info);
            }
        }

        private void trayOpen_Click(object sender, EventArgs e)
        {
            Show();
            WindowState = FormWindowState.Normal;
            Activate();
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            notifyIcon1.Visible = false;   // remove the tray icon with the window
        }

        // =====================================================================
        //  MENU -- Exit, About
        // =====================================================================
        private void Exit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void About_Click(object sender, EventArgs e)
        {
            MessageBox.Show("KBU Student Affairs Workstation\nCPE 317 -- Week 09 -- Lab 9",
                "About", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}

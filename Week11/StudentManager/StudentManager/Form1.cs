using System;
using System.Data;
using System.Globalization;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace StudentManager
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // ---------------------------------------------------------- LOAD
        private void Form1_Load(object s, EventArgs e)
        {
            try
            {
                Db.EnsureCreated();

                // dept combo: fill once in Load from SELECT DISTINCT
                cmbDept.DataSource = Db.LoadDepartments();
                cmbDept.DisplayMember = "dept";
                cmbDept.ValueMember = "dept";
                cmbDept.SelectedIndex = -1;

                LoadGrid();
            }
            catch (SqliteException ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }

        /// <summary>
        /// R -- read every student into the grid and refresh the count label.
        /// </summary>
        private void LoadGrid()
        {
            dataGridView1.DataSource = Db.LoadStudents();
            lblCount.Text = $"Students: {Db.CountStudents()}";
        }

        private int SelectedId() =>
            Convert.ToInt32(dataGridView1.CurrentRow.Cells["id"].Value);

        // ---------------------------------------------------------- ADD (C)
        private void btnAdd_Click(object s, EventArgs e)
        {
            if (!ValidateInput(out string name, out string dept, out double gpa)) return;

            try
            {
                int rows = Db.CreateStudent(name, dept, gpa);
                if (rows == 1)
                    MessageBox.Show("Student added.");
                else
                    MessageBox.Show("The student could not be added.");

                LoadGrid();
                ClearForm();
            }
            catch (SqliteException ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }

        // ---------------------------------------------------------- ROW CLICK
        private void dataGridView1_CellClick(object s, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
            txtName.Text = row.Cells["name"].Value.ToString();
            cmbDept.Text = row.Cells["dept"].Value.ToString();
            txtGpa.Text = Convert.ToDouble(row.Cells["gpa"].Value).ToString("0.00");
        }

        // ---------------------------------------------------------- EDIT (U)
        private void btnEdit_Click(object s, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Select a student first.");
                return;
            }
            if (!ValidateInput(out string name, out string dept, out double gpa)) return;

            try
            {
                int rows = Db.UpdateStudent(SelectedId(), name, dept, gpa);
                if (rows == 1)
                    MessageBox.Show("Student updated.");
                else
                    MessageBox.Show("No student was updated -- the record no longer exists.");

                LoadGrid();
            }
            catch (SqliteException ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }

        // ---------------------------------------------------------- DELETE (D)
        private void btnDelete_Click(object s, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Select a student first.");
                return;
            }

            if (MessageBox.Show("Delete this student?", "Confirm",
                    MessageBoxButtons.YesNo) != DialogResult.Yes) return;

            try
            {
                int rows = Db.DeleteStudent(SelectedId());
                if (rows == 0)
                    MessageBox.Show("No student was deleted -- the record no longer exists.");

                LoadGrid();
                ClearForm();
            }
            catch (SqliteException ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }

        // ---------------------------------------------------------- REFRESH
        private void btnRefresh_Click(object s, EventArgs e)
        {
            LoadGrid();
        }

        /// <summary>
        /// Validate at the UI layer -- before any SQL runs.
        /// </summary>
        private bool ValidateInput(out string name, out string dept, out double gpa)
        {
            name = txtName.Text.Trim();
            dept = cmbDept.Text.Trim();
            gpa = 0;

            if (name == "")
            {
                MessageBox.Show("Name is required.");
                txtName.Focus();
                return false;
            }
            if (dept == "")
            {
                MessageBox.Show("Department is required.");
                cmbDept.Focus();
                return false;
            }
            // accept both 3.42 and 3,42 -- the decimal separator depends on the Windows language
            string gpaText = txtGpa.Text.Trim().Replace(',', '.');
            if (!double.TryParse(gpaText, NumberStyles.Float, CultureInfo.InvariantCulture, out gpa)
                || gpa < 0 || gpa > 4)
            {
                MessageBox.Show("GPA must be a number between 0.00 and 4.00.");
                txtGpa.Focus();
                return false;
            }
            return true;
        }

        private void ClearForm()
        {
            txtName.Clear();
            cmbDept.SelectedIndex = -1;
            cmbDept.Text = "";
            txtGpa.Clear();
            txtName.Focus();
        }
    }
}

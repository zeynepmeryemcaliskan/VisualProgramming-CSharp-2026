using System;
using System.Data;
using System.Globalization;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace StudentDashboard
{
    /// <summary>
    /// DATABASE MODULE -- SQL Server CRUD through ADO.NET.
    /// The graphics module lives in Form1.Dashboard.cs (same partial class).
    /// </summary>
    public partial class Form1 : Form
    {
        // LocalDB ships with Visual Studio. For SQL Server Express use:
        // Server=localhost\SQLEXPRESS;Database=UniversityDB;Integrated Security=True;TrustServerCertificate=True;
        private const string ServerPart = @"Server=(localdb)\MSSQLLocalDB;Integrated Security=True;TrustServerCertificate=True;";
        private const string connectionString = ServerPart + "Database=UniversityDB;";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                CreateDatabase();
                LoadStudents();
                RefreshCount();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Cannot connect to SQL Server:\n" + ex.Message, "Connection",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            StartAnimation();   // graphics module
        }

        // =====================================================================
        //  SETUP -- the SSMS script of slides 12-13, run from C# on first start
        // =====================================================================
        private void CreateDatabase()
        {
            using (SqlConnection con = new SqlConnection(ServerPart + "Database=master;"))
            using (SqlCommand cmd = new SqlCommand(
                "IF DB_ID('UniversityDB') IS NULL CREATE DATABASE UniversityDB;", con))
            {
                con.Open();
                cmd.ExecuteNonQuery();
            }

            string script = @"
                IF OBJECT_ID('Students') IS NULL
                BEGIN
                    CREATE TABLE Students
                    (
                        StudentID  INT IDENTITY(1,1) PRIMARY KEY,
                        FullName   NVARCHAR(100) NOT NULL,
                        Department NVARCHAR(100),
                        GPA        DECIMAL(3,2)
                    );
                    INSERT INTO Students (FullName, Department, GPA) VALUES
                        (N'Ahmed Ali',     N'Computer Science', 3.50),
                        (N'Sara Mohammed', N'Computer Eng.',    3.80),
                        (N'Omar Hassan',   N'Cybersecurity',    3.20),
                        (N'Elif Demir',    N'Computer Eng.',    1.85),
                        (N'Can Yilmaz',    N'Computer Science', 2.65);
                END";

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(script, con))
            {
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // =====================================================================
        //  READ -- SqlDataAdapter -> DataTable -> DataGridView (+ search)
        // =====================================================================
        private void LoadStudents()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Students WHERE FullName LIKE @Name ORDER BY StudentID";
                SqlDataAdapter adapter = new SqlDataAdapter(query, con);

                // % wildcards live in the VALUE, never in the SQL text
                adapter.SelectCommand.Parameters.AddWithValue("@Name", "%" + txtSearch.Text.Trim() + "%");

                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dataGridView1.DataSource = dt;

                UpdateStatistics(dt);   // graphics module: statistics follow the data
            }
        }

        private int CountStudents()
        {
            string query = "SELECT COUNT(*) FROM Students";
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                con.Open();
                return (int)cmd.ExecuteScalar();
            }
        }

        private void RefreshCount()
        {
            lblCount.Text = $"Students: {CountStudents()}";
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            try
            {
                LoadStudents();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // =====================================================================
        //  CREATE
        // =====================================================================
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput(out decimal gpa)) return;

            string query = @"
                INSERT INTO Students
                    (FullName, Department, GPA)
                VALUES
                    (@Name, @Department, @GPA)";
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Name", txtName.Text.Trim());
                    cmd.Parameters.AddWithValue("@Department", txtDepartment.Text.Trim());
                    cmd.Parameters.AddWithValue("@GPA", gpa);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Student Added!");
                LoadStudents();
                RefreshCount();
                ClearForm();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // =====================================================================
        //  UPDATE -- WHERE is not optional
        // =====================================================================
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (txtID.Text == "")
            {
                MessageBox.Show("Select a student in the list first.");
                return;
            }
            if (!ValidateInput(out decimal gpa)) return;

            string query = @"
                UPDATE Students
                SET FullName   = @Name,
                    Department = @Department,
                    GPA        = @GPA
                WHERE StudentID = @ID";
            try
            {
                int rows;
                using (SqlConnection con = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Name", txtName.Text.Trim());
                    cmd.Parameters.AddWithValue("@Department", txtDepartment.Text.Trim());
                    cmd.Parameters.AddWithValue("@GPA", gpa);
                    cmd.Parameters.AddWithValue("@ID", int.Parse(txtID.Text));
                    con.Open();
                    rows = cmd.ExecuteNonQuery();
                }

                // expect 1 affected row; 0 means the ID no longer exists
                if (rows == 1)
                    MessageBox.Show("Student Updated!");
                else
                    MessageBox.Show("No student was updated -- the record no longer exists.");

                LoadStudents();
                RefreshCount();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // =====================================================================
        //  DELETE -- by primary key, after asking
        // =====================================================================
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (txtID.Text == "")
            {
                MessageBox.Show("Select a student in the list first.");
                return;
            }

            if (MessageBox.Show($"Delete {txtName.Text}?", "Confirm",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            string query = "DELETE FROM Students WHERE StudentID = @ID";
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@ID", int.Parse(txtID.Text));
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                LoadStudents();
                RefreshCount();
                ClearForm();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        // =====================================================================
        //  THE BRIDGE -- row selection drives the drawing
        // =====================================================================
        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            // SelectedRows is already up to date here; CurrentRow can still point
            // to the previous row while SelectionChanged is running
            if (dataGridView1.SelectedRows.Count == 0) return;

            DataGridViewRow row = dataGridView1.SelectedRows[0];
            txtID.Text = row.Cells["StudentID"].Value.ToString();
            txtName.Text = row.Cells["FullName"].Value.ToString();
            txtDepartment.Text = row.Cells["Department"].Value.ToString();
            object value = row.Cells["GPA"].Value;
            selectedGpa = value == DBNull.Value ? 0 : Convert.ToDecimal(value);
            txtGPA.Text = selectedGpa.ToString("0.00");
            selectedName = txtName.Text;
            panelDashboard.Invalidate();
        }

        // =====================================================================
        //  VALIDATE BEFORE YOU WRITE
        // =====================================================================
        private bool ValidateInput(out decimal gpa)
        {
            gpa = 0;
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Name is required.");
                txtName.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtDepartment.Text))
            {
                MessageBox.Show("Department is required.");
                txtDepartment.Focus();
                return false;
            }
            // accept both 3.50 and 3,50 -- the decimal separator depends on the Windows language
            string gpaText = txtGPA.Text.Trim().Replace(',', '.');
            if (!decimal.TryParse(gpaText, NumberStyles.Number, CultureInfo.InvariantCulture, out gpa)
                || gpa < 0 || gpa > 4)
            {
                MessageBox.Show("GPA must be 0.00 - 4.00.");
                txtGPA.Focus();
                return false;
            }
            return true;
        }

        private void ClearForm()
        {
            txtID.Clear();
            txtName.Clear();
            txtDepartment.Clear();
            txtGPA.Clear();
            selectedGpa = 0;
            selectedName = "";
            panelDashboard.Invalidate();
            txtName.Focus();
        }
    }
}

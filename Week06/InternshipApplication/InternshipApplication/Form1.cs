using System;
using System.Windows.Forms;

namespace InternshipApplication
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // bounded by design: the start date is today or later, within one year
            dtpStartDate.MinDate = DateTime.Today;
            dtpStartDate.MaxDate = DateTime.Today.AddYears(1);
            dtpStartDate.Value = DateTime.Today;
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            if (!ValidateApplication()) return;   // the gate

            // collect
            string summary =
                "Application received\n" +
                $"Student ID : {mtxtStudentId.Text}\n" +
                $"Name       : {txtName.Text.Trim()}\n" +
                $"Department : {cmbDepartment.SelectedItem}\n" +
                $"Phone      : {mtxtPhone.Text}\n" +
                $"Sector     : {cmbSector.SelectedItem}\n" +
                $"Start Date : {dtpStartDate.Value.ToShortDateString()}";

            // confirm, then reset
            MessageBox.Show(summary, "Internship Application",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearForm();
            lblStatus.Text = "Status: Application submitted successfully.";
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        /// <summary>
        /// Two layers of validity: FORMAT (is it shaped right?) and
        /// MEANING (does it make sense?). The first failure stops everything.
        /// </summary>
        private bool ValidateApplication()
        {
            // ---- Student ID ----
            if (!mtxtStudentId.MaskCompleted)                       // format
            {
                ShowError("Student ID must have 8 digits.", mtxtStudentId);
                return false;
            }
            if (!mtxtStudentId.Text.StartsWith("20"))               // meaning
            {
                ShowError("Student ID must start with the enrollment year (20xx).", mtxtStudentId);
                return false;
            }

            // ---- Name ----
            string name = txtName.Text.Trim();
            if (name == "")                                         // format
            {
                ShowError("Enter your full name.", txtName);
                return false;
            }
            foreach (char c in name)                                // meaning
            {
                if (!char.IsLetter(c) && c != ' ')
                {
                    ShowError("Name can contain letters and spaces only.", txtName);
                    return false;
                }
            }
            if (!name.Contains(" "))
            {
                ShowError("Enter both your first name and last name.", txtName);
                return false;
            }

            // ---- Department ----
            if (cmbDepartment.SelectedIndex == -1)
            {
                ShowError("Select your department.", cmbDepartment);
                return false;
            }

            // ---- Phone ----
            if (!mtxtPhone.MaskCompleted)                           // format
            {
                ShowError("Phone number is incomplete.", mtxtPhone);
                return false;
            }
            if (!mtxtPhone.Text.StartsWith("05"))                   // meaning
            {
                ShowError("Enter a mobile number starting with 05.", mtxtPhone);
                return false;
            }

            // ---- Sector ----
            if (cmbSector.SelectedIndex == -1)
            {
                ShowError("Select a sector.", cmbSector);
                return false;
            }

            // ---- Start date ---- (the picker already blocks it; checked again on purpose)
            DateTime start = dtpStartDate.Value.Date;
            if (start < DateTime.Today || start > DateTime.Today.AddYears(1))
            {
                ShowError("Start date must be today or later, within one year.", dtpStartDate);
                return false;
            }

            return true;
        }

        /// <summary>
        /// One place for the failure rule: message, status line, cursor on the field.
        /// </summary>
        private void ShowError(string message, Control field)
        {
            lblStatus.Text = "Status: " + message;   // update the label first, so it matches the message box
            MessageBox.Show(message, "Check the form",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            field.Focus();
        }

        /// <summary>
        /// Puts every control back to its starting state.
        /// </summary>
        private void ClearForm()
        {
            mtxtStudentId.Clear();
            txtName.Clear();
            cmbDepartment.SelectedIndex = -1;
            mtxtPhone.Clear();
            cmbSector.SelectedIndex = -1;
            dtpStartDate.Value = DateTime.Today;
            lblStatus.Text = "Status: Ready";
            mtxtStudentId.Focus();
        }
    }
}

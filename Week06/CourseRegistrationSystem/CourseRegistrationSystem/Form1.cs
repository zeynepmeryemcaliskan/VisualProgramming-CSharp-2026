using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace CourseRegistrationSystem
{
    public partial class Form1 : Form
    {
        private const int FeePerCourse = 100;   // TL

        public Form1()
        {
            InitializeComponent();
        }

        // the handler is a conductor: it calls, it does not do
        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            string studyType = GetStudyType();
            string skills = GetSelectedSkills();
            string courses = GetSelectedCourses();

            lblResult.Text = BuildSummary(studyType, skills, courses);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        // bonus: the counter and the fee follow the selection live
        private void lstCourses_SelectedIndexChanged(object sender, EventArgs e)
        {
            int count = lstCourses.SelectedItems.Count;
            lblSelectedCount.Text = $"Selected Courses: {count}";
            lblTotalFee.Text = $"Total Fee: {count * FeePerCourse} TL";
        }

        /// <summary>
        /// Checks every field in reading order. The first failed check shows a
        /// specific message, puts the cursor on the guilty field and returns false.
        /// </summary>
        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtStudentName.Text))
            {
                MessageBox.Show("Enter the student name.");
                txtStudentName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtStudentID.Text))
            {
                MessageBox.Show("Enter the student ID.");
                txtStudentID.Focus();
                return false;
            }

            if (!long.TryParse(txtStudentID.Text, out _) || txtStudentID.Text.Length != 8)
            {
                MessageBox.Show("Student ID must be exactly 8 digits.");
                txtStudentID.Focus();
                return false;
            }

            // -1 is the empty signal: nothing is selected
            if (cmbLevel.SelectedIndex == -1)
            {
                MessageBox.Show("Select your academic level.");
                cmbLevel.Focus();
                return false;
            }

            if (!rdoFullTime.Checked && !rdoPartTime.Checked)
            {
                MessageBox.Show("Choose a study type.");
                rdoFullTime.Focus();
                return false;
            }

            if (lstCourses.SelectedItems.Count == 0)
            {
                MessageBox.Show("Select at least one course.");
                lstCourses.Focus();
                return false;
            }

            return true;
        }

        private string GetStudyType()
        {
            if (rdoFullTime.Checked)
                return "Full Time";
            else
                return "Part Time";
        }

        /// <summary>
        /// Skills are optional and can be combined -- CheckBoxes, not RadioButtons.
        /// </summary>
        private string GetSelectedSkills()
        {
            List<string> skills = new List<string>();

            if (chkCSharp.Checked) skills.Add("C#");
            if (chkPython.Checked) skills.Add("Python");
            if (chkSQL.Checked) skills.Add("SQL");

            if (skills.Count == 0)
                return "None";

            return string.Join(", ", skills);
        }

        private string GetSelectedCourses()
        {
            List<string> courses = new List<string>();

            foreach (object item in lstCourses.SelectedItems)
            {
                courses.Add(item.ToString());
            }

            return string.Join(", ", courses);
        }

        /// <summary>
        /// The summary is assembled from the controls -- not typed.
        /// </summary>
        private string BuildSummary(string studyType, string skills, string courses)
        {
            int count = lstCourses.SelectedItems.Count;

            return "Student Registration\n" +
                   $"Name       : {txtStudentName.Text.Trim()}\n" +
                   $"ID         : {txtStudentID.Text}\n" +
                   $"Level      : {cmbLevel.SelectedItem}\n" +
                   $"Study Type : {studyType}\n" +
                   $"Skills     : {skills}\n" +
                   $"Courses    : {courses}\n" +
                   $"Total Fee  : {count} x {FeePerCourse} TL = {count * FeePerCourse} TL\n" +
                   "Registration completed successfully.";
        }

        /// <summary>
        /// Puts every control back to its starting state.
        /// </summary>
        private void ClearForm()
        {
            txtStudentName.Clear();
            txtStudentID.Clear();
            cmbLevel.SelectedIndex = -1;
            rdoFullTime.Checked = false;
            rdoPartTime.Checked = false;
            chkCSharp.Checked = false;
            chkPython.Checked = false;
            chkSQL.Checked = false;
            lstCourses.ClearSelected();
            lblResult.Text = "Status: Ready";
            txtStudentName.Focus();
        }
    }
}

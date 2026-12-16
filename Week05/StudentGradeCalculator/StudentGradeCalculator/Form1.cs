using System;
using System.Windows.Forms;

namespace StudentGradeCalculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            if (txtName.Text.Trim() == "")
            {
                MessageBox.Show("Please enter the student name.");
                txtName.Focus();
                return;
            }

            // read and validate the three marks -- stop at the first invalid one
            int quiz, midterm, final;
            if (!ReadMark(txtQuiz, "Quiz", 20, out quiz)) return;
            if (!ReadMark(txtMidterm, "Midterm", 30, out midterm)) return;
            if (!ReadMark(txtFinal, "Final", 50, out final)) return;

            // process
            int total = quiz + midterm + final;

            // Week 2 logic: range check with if - else if, the last branch is else
            string grade;
            if (total >= 90)
                grade = "A";
            else if (total >= 80)
                grade = "B";
            else if (total >= 70)
                grade = "C";
            else if (total >= 60)
                grade = "D";
            else
                grade = "F";

            // output
            lblTotal.Text = total.ToString();
            lblGrade.Text = grade;
        }

        /// <summary>
        /// Reads a mark from a TextBox. Shows a message and returns false
        /// when the text is not a number or is outside 0..max.
        /// </summary>
        private bool ReadMark(TextBox box, string fieldName, int max, out int mark)
        {
            if (!int.TryParse(box.Text, out mark))
            {
                MessageBox.Show($"{fieldName} must be a whole number.");
                box.Focus();
                return false;
            }

            if (mark < 0 || mark > max)
            {
                MessageBox.Show($"{fieldName} must be between 0 and {max}.");
                box.Focus();
                return false;
            }

            return true;
        }
    }
}

using System;
using System.Windows.Forms;

namespace AgeCalculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            int currentYear = DateTime.Today.Year;

            if (name == "")
            {
                MessageBox.Show("Please enter a name.");
                txtName.Focus();
                return;
            }

            // TryParse -- trust but verify: "abc" no longer crashes the program
            if (int.TryParse(txtBirthYear.Text, out int birthYear))
            {
                // the number is valid, but is it a sensible year?
                if (birthYear < 1900 || birthYear > currentYear)
                {
                    MessageBox.Show($"Birth year must be between 1900 and {currentYear}.");
                    txtBirthYear.Focus();
                    return;
                }

                int age = currentYear - birthYear;
                lblResult.Text = $"{name} is approximately {age} years old.";
            }
            else
            {
                MessageBox.Show("Please enter a valid year.");
                txtBirthYear.Focus();
            }
        }
    }
}

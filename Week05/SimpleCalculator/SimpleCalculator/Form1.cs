using System;
using System.Windows.Forms;

namespace SimpleCalculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // four operator buttons, one brain: every button calls Calculate()
        private void btnAdd_Click(object sender, EventArgs e)
        {
            Calculate('+');
        }

        private void btnSubtract_Click(object sender, EventArgs e)
        {
            Calculate('-');
        }

        private void btnMultiply_Click(object sender, EventArgs e)
        {
            Calculate('*');
        }

        private void btnDivide_Click(object sender, EventArgs e)
        {
            Calculate('/');
        }

        /// <summary>
        /// Reads both numbers, applies the operator and shows the result.
        /// </summary>
        private void Calculate(char op)
        {
            // input -- TryParse instead of Parse: no crash on "abc"
            if (!double.TryParse(txtFirst.Text, out double first))
            {
                MessageBox.Show("Please enter a valid first number.");
                txtFirst.Focus();
                return;
            }

            if (!double.TryParse(txtSecond.Text, out double second))
            {
                MessageBox.Show("Please enter a valid second number.");
                txtSecond.Focus();
                return;
            }

            // process
            double result;
            switch (op)
            {
                case '+':
                    result = first + second;
                    break;
                case '-':
                    result = first - second;
                    break;
                case '*':
                    result = first * second;
                    break;
                case '/':
                    if (second == 0)
                    {
                        MessageBox.Show("Cannot divide by zero.");
                        txtSecond.Focus();
                        return;
                    }
                    result = first / second;
                    break;
                default:
                    return;
            }

            // output
            lblResult.Text = result.ToString();
        }
    }
}

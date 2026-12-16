using System;
using System.Windows.Forms;

namespace HelloGUI
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnSayHello_Click(object sender, EventArgs e)
        {
            // 1. read the TextBox text into a variable
            string name = txtName.Text.Trim();

            // validation: an empty name gets a polite message, not "Hello, !"
            if (name == "")
            {
                MessageBox.Show("Please enter your name.");
                txtName.Focus();
                return;
            }

            // 2. write the greeting into the Label
            lblResult.Text = $"Hello, {name}!";
        }
    }
}

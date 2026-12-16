using System;
using System.Windows.Forms;

namespace LibraryBookManagement
{
    /// <summary>Lend a book: who takes it, when, and when it is due back.</summary>
    public partial class BorrowForm : Form
    {
        // Results -- Form1 reads them after ShowDialog returns OK
        public string Borrower { get; private set; }
        public DateTime BorrowedOn { get; private set; }

        public BorrowForm(string bookTitle)
        {
            InitializeComponent();
            lblBook.Text = bookTitle;
        }

        private void BorrowForm_Load(object sender, EventArgs e)
        {
            // a loan can be recorded for today or the last 30 days, never for the future
            dtpBorrowed.MaxDate = DateTime.Today;
            dtpBorrowed.MinDate = DateTime.Today.AddDays(-30);
            dtpBorrowed.Value = DateTime.Today;
            ShowDueDate();
        }

        private void dtpBorrowed_ValueChanged(object sender, EventArgs e)
        {
            ShowDueDate();
        }

        private void ShowDueDate()
        {
            DateTime due = Book.DueDateFor(dtpBorrowed.Value);
            lblDue.Text = due.ToLongDateString();
            lblDue.ForeColor = due < DateTime.Today ? System.Drawing.Color.Firebrick : System.Drawing.Color.Black;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            string name = txtBorrower.Text.Trim();
            if (name == "")
            {
                errorProvider1.SetError(txtBorrower, "Borrower name is required");
                txtBorrower.Focus();
                return;
            }
            if (name.Contains(","))
            {
                errorProvider1.SetError(txtBorrower, "The name cannot contain a comma");
                txtBorrower.Focus();
                return;
            }
            errorProvider1.SetError(txtBorrower, "");

            Borrower = name;
            BorrowedOn = dtpBorrowed.Value.Date;
            DialogResult = DialogResult.OK;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }
}

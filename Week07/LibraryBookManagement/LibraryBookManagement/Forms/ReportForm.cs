using System;
using System.Windows.Forms;

namespace LibraryBookManagement
{
    /// <summary>Modeless overdue report. It reads the shared AppData.Books list.</summary>
    public partial class ReportForm : Form
    {
        public ReportForm()
        {
            InitializeComponent();
        }

        private void ReportForm_Load(object sender, EventArgs e)
        {
            RefreshReport();
        }

        public void RefreshReport()
        {
            int borrowed = 0, overdue = 0;
            lstOverdue.Items.Clear();

            foreach (Book b in AppData.Books)
            {
                if (!b.IsBorrowed) continue;
                borrowed++;
                if (b.IsOverdue)
                {
                    overdue++;
                    lstOverdue.Items.Add($"{b.Title} -- {b.Borrower}, due {b.Due}, {b.DaysLate} day(s) late");
                }
            }
            if (overdue == 0) lstOverdue.Items.Add("(no overdue books)");

            lblSummary.Text = $"Date: {DateTime.Today.ToLongDateString()}\n" +
                              $"Books: {AppData.Books.Count}    Borrowed: {borrowed}    " +
                              $"Available: {AppData.Books.Count - borrowed}\nOverdue: {overdue}";
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            RefreshReport();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}

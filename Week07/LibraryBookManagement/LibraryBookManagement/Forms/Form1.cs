using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace LibraryBookManagement
{
    /// <summary>The main window: the book list and every command.</summary>
    public partial class Form1 : Form
    {
        private ReportForm report;      // modeless, only one at a time

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbFilter.Items.AddRange(new object[] { "All", "Available", "Borrowed", "Overdue" });
            cmbFilter.SelectedIndex = 0;

            toolTip1.SetToolTip(btnAdd, "Add a new book (Ctrl+N)");
            toolTip1.SetToolTip(btnBorrow, "Lend the selected book");
            toolTip1.SetToolTip(btnReturn, "The selected book comes back");
            toolTip1.SetToolTip(btnReport, "Open the overdue report (Ctrl+R)");
            toolTip1.SetToolTip(txtSearch, "Type part of a title or an author");

            if (File.Exists(AppData.FilePath))
                LoadFromFile();
            else
            {
                AppData.Seed();
                SetStatus("First run: 8 sample books. Save to create books.csv.");
            }
            RefreshGrid();
        }

        // ---------------- the grid ----------------

        /// <summary>Shows AppData.Books through the search box and the filter.</summary>
        private void RefreshGrid()
        {
            int? keepId = SelectedBook()?.Id;
            string text = txtSearch.Text.Trim().ToLower();
            string filter = cmbFilter.Text;

            var shown = new List<Book>();
            foreach (Book b in AppData.Books)
            {
                bool textOk = text == "" || b.Title.ToLower().Contains(text) || b.Author.ToLower().Contains(text);
                bool filterOk = filter == "All" || filter == "" || b.Status == filter ||
                                (filter == "Borrowed" && b.IsBorrowed);
                if (textOk && filterOk) shown.Add(b);
            }

            dgvBooks.DataSource = null;
            dgvBooks.DataSource = shown;          // one-line binding: List<Book> -> rows

            // select the same book again after a refresh
            if (keepId.HasValue)
                foreach (DataGridViewRow row in dgvBooks.Rows)
                    if (((Book)row.DataBoundItem).Id == keepId.Value)
                        dgvBooks.CurrentCell = row.Cells[1];

            int borrowed = 0, overdue = 0;
            foreach (Book b in AppData.Books)
            {
                if (b.IsBorrowed) borrowed++;
                if (b.IsOverdue) overdue++;
            }
            lblCounts.Text = $"Books: {AppData.Books.Count} · Borrowed: {borrowed} · Overdue: {overdue} · Shown: {shown.Count}" +
                             (AppData.Dirty ? " · (not saved)" : "");

            if (report != null && !report.IsDisposed && report.Visible)
                report.RefreshReport();           // the modeless window follows the changes
        }

        private void dgvBooks_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (dgvBooks.Columns.Count == 0) return;
            dgvBooks.Columns["Id"].FillWeight = 30;
            dgvBooks.Columns["Title"].FillWeight = 170;
            dgvBooks.Columns["Author"].FillWeight = 110;
            dgvBooks.Columns["Year"].FillWeight = 45;
            dgvBooks.Columns["Status"].FillWeight = 65;
            dgvBooks.Columns["Due"].FillWeight = 70;

            // overdue books in red, borrowed ones in blue
            foreach (DataGridViewRow row in dgvBooks.Rows)
            {
                Book b = (Book)row.DataBoundItem;
                if (b.IsOverdue) row.DefaultCellStyle.ForeColor = Color.Firebrick;
                else if (b.IsBorrowed) row.DefaultCellStyle.ForeColor = Color.RoyalBlue;
            }
        }

        private Book SelectedBook()
        {
            return dgvBooks.CurrentRow?.DataBoundItem as Book;
        }

        private Book RequireSelection()
        {
            Book b = SelectedBook();
            if (b == null)
                MessageBox.Show("Select a book first.", "Library", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return b;
        }

        private void Filter_Changed(object sender, EventArgs e)
        {
            RefreshGrid();
        }

        private void SetStatus(string text)
        {
            lblStatus.Text = text;
        }

        // ---------------- Books ----------------

        // MODAL: ShowDialog waits; the new book comes back through the NewBook property
        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (var form = new BookForm())
            {
                if (form.ShowDialog(this) != DialogResult.OK) return;

                Book b = form.NewBook;
                b.Id = AppData.NextId();
                AppData.Books.Add(b);
                AppData.Dirty = true;
                txtSearch.Clear();
                cmbFilter.SelectedIndex = 0;
                RefreshGrid();
                SelectById(b.Id);
                SetStatus("Added: " + b.Title);
            }
        }

        // The same form, opened with a book: data goes IN through the constructor
        private void btnEdit_Click(object sender, EventArgs e)
        {
            Book b = RequireSelection();
            if (b == null) return;

            using (var form = new BookForm(b))
            {
                if (form.ShowDialog(this) != DialogResult.OK) return;
                AppData.Dirty = true;
                RefreshGrid();
                SetStatus("Updated: " + b.Title);
            }
        }

        private void dgvBooks_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) btnEdit_Click(sender, e);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            Book b = RequireSelection();
            if (b == null) return;

            if (b.IsBorrowed)
            {
                MessageBox.Show($"\"{b.Title}\" is borrowed by {b.Borrower}.\nIt must be returned before it can be deleted.",
                    "Delete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show($"Delete \"{b.Title}\"?", "Confirm Delete",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            AppData.Books.Remove(b);
            AppData.Dirty = true;
            RefreshGrid();
            SetStatus("Deleted: " + b.Title);
        }

        // ---------------- Loans ----------------

        private void btnBorrow_Click(object sender, EventArgs e)
        {
            Book b = RequireSelection();
            if (b == null) return;

            if (b.IsBorrowed)
            {
                MessageBox.Show($"\"{b.Title}\" is already borrowed by {b.Borrower} (due {b.Due}).",
                    "Borrow", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var form = new BorrowForm(b.Title))
            {
                if (form.ShowDialog(this) != DialogResult.OK) return;
                b.Lend(form.Borrower, form.BorrowedOn);   // data comes BACK through properties
                AppData.Dirty = true;
                RefreshGrid();
                SetStatus($"Borrowed: {b.Title} -> {b.Borrower}, due {b.DueDate.Value.ToLongDateString()}");
            }
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            Book b = RequireSelection();
            if (b == null) return;

            if (!b.IsBorrowed)
            {
                MessageBox.Show($"\"{b.Title}\" is not borrowed.", "Return",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string late = b.IsOverdue ? $"\n\nIt is {b.DaysLate} day(s) late." : "\n\nIt is on time.";
            if (MessageBox.Show($"Return \"{b.Title}\" from {b.Borrower}?{late}", "Confirm Return",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            b.GiveBack();
            AppData.Dirty = true;
            RefreshGrid();
            SetStatus("Returned: " + b.Title);
        }

        // MODELESS: Show() -- the report floats and the main window stays usable
        private void btnReport_Click(object sender, EventArgs e)
        {
            if (report == null || report.IsDisposed)
            {
                report = new ReportForm();
                report.Location = new Point(Right - report.Width - 20, Top + 110);
            }
            report.Owner = this;
            report.Show();
            report.RefreshReport();
            report.Activate();
        }

        // ---------------- File ----------------

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                AppData.Save();
                RefreshGrid();
                SetStatus($"Saved {AppData.Books.Count} books to books.csv");
            }
            catch (IOException ex)
            {
                MessageBox.Show("Could not save:\n" + ex.Message, "Save", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void mnuLoad_Click(object sender, EventArgs e)
        {
            if (!File.Exists(AppData.FilePath))
            {
                MessageBox.Show("books.csv was not found. Save first.", "Load",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (AppData.Dirty && MessageBox.Show("Unsaved changes will be lost. Load anyway?", "Load",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

            LoadFromFile();
            RefreshGrid();
        }

        private void LoadFromFile()
        {
            int skipped = AppData.Load();
            SetStatus($"Loaded {AppData.Books.Count} books" + (skipped > 0 ? $" ({skipped} broken lines skipped)" : ""));
        }

        private void mnuExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        // Ask before losing unsaved work
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!AppData.Dirty) return;

            DialogResult answer = MessageBox.Show("Save the changes before closing?", "Library",
                MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            if (answer == DialogResult.Cancel) e.Cancel = true;
            else if (answer == DialogResult.Yes) AppData.Save();
        }

        private void SelectById(int id)
        {
            foreach (DataGridViewRow row in dgvBooks.Rows)
                if (((Book)row.DataBoundItem).Id == id)
                {
                    dgvBooks.CurrentCell = row.Cells[1];
                    return;
                }
        }
    }
}

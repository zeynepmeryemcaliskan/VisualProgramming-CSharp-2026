using System;
using System.Windows.Forms;

namespace LibraryBookManagement
{
    /// <summary>Add or edit a book. One form, two constructors.</summary>
    public partial class BookForm : Form
    {
        private readonly Book editing;  // null = add mode

        /// <summary>The book created in add mode -- read it after ShowDialog returns OK.</summary>
        public Book NewBook { get; private set; }

        // Add mode
        public BookForm()
        {
            InitializeComponent();
            Text = "Add Book";
        }

        // Edit mode: the book comes IN through the constructor
        public BookForm(Book book) : this()
        {
            editing = book;
            Text = "Edit Book";
        }

        private void BookForm_Load(object sender, EventArgs e)
        {
            cmbCategory.Items.AddRange(new object[]
                { "Programming", "Mathematics", "Physics", "Electronics", "Literature" });
            nudYear.Maximum = DateTime.Today.Year;      // no books from the future
            cmbCategory.SelectedIndex = 0;

            if (editing != null)
            {
                txtTitle.Text = editing.Title;
                txtAuthor.Text = editing.Author;
                nudYear.Value = Math.Max(nudYear.Minimum, Math.Min(nudYear.Maximum, editing.Year));
                int i = cmbCategory.Items.IndexOf(editing.Category);
                cmbCategory.SelectedIndex = i >= 0 ? i : 0;
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (!ValidateBook()) return;      // the dialog stays open

            if (editing == null)
            {
                NewBook = new Book
                {
                    Title = txtTitle.Text.Trim(),
                    Author = txtAuthor.Text.Trim(),
                    Year = (int)nudYear.Value,
                    Category = cmbCategory.Text,
                    Borrower = ""
                };
            }
            else
            {
                editing.Title = txtTitle.Text.Trim();
                editing.Author = txtAuthor.Text.Trim();
                editing.Year = (int)nudYear.Value;
                editing.Category = cmbCategory.Text;
            }

            DialogResult = DialogResult.OK;   // closes the dialog and answers ShowDialog
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }

        private bool ValidateBook()
        {
            bool ok = true;
            ok &= Check(txtTitle, "Title");
            ok &= Check(txtAuthor, "Author");
            return ok;
        }

        // required, and no comma (books.csv uses the comma as separator)
        private bool Check(TextBox box, string field)
        {
            string text = box.Text.Trim();
            string error = "";
            if (text == "") error = field + " is required";
            else if (text.Contains(",")) error = field + " cannot contain a comma";

            errorProvider1.SetError(box, error);
            if (error != "" ) box.Focus();
            return error == "";
        }
    }
}

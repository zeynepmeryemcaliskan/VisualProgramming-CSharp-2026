using System;
using System.Windows.Forms;

namespace MdiNotes
{
    /// <summary>Bonus: a modeless Find window that searches the active child's TextBox.</summary>
    public partial class FindForm : Form
    {
        private readonly Form main;     // the MDI parent; it knows which note is active

        public FindForm(Form main)
        {
            InitializeComponent();
            this.main = main;
        }

        private void btnFindNext_Click(object sender, EventArgs e)
        {
            ChildForm child = main.ActiveMdiChild as ChildForm;
            if (child == null)
            {
                lblResult.Text = "No note is open.";
                return;
            }

            string word = txtFind.Text;
            if (word == "")
            {
                lblResult.Text = "Type a word to find.";
                return;
            }

            TextBox box = child.Note;
            StringComparison cmp = chkMatchCase.Checked ? StringComparison.Ordinal
                                                        : StringComparison.OrdinalIgnoreCase;

            // continue after the current match; if nothing is left, start again from the top
            int from = box.SelectionStart + box.SelectionLength;
            int pos = box.Text.IndexOf(word, from, cmp);
            if (pos < 0 && from > 0)
                pos = box.Text.IndexOf(word, 0, cmp);

            if (pos < 0)
            {
                lblResult.Text = $"\"{word}\" was not found in {child.Text}.";
                return;
            }

            box.Select(pos, word.Length);   // HideSelection = false, so it stays visible
            box.ScrollToCaret();
            lblResult.Text = $"Found at position {pos + 1} in {child.Text}.";
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        // Hide instead of destroying the window, so the search text is kept for next time
        private void FindForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                Hide();
            }
        }
    }
}

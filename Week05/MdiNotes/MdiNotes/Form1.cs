using System;
using System.Windows.Forms;

namespace MdiNotes
{
    /// <summary>The MDI parent: every note opens inside this window.</summary>
    public partial class Form1 : Form
    {
        private int childCount = 0;     // numbers the notes: Note 1, Note 2, ...
        private FindForm findForm;      // only one Find window, reused

        public Form1()
        {
            InitializeComponent();
            // IsMdiContainer = true is set in the Designer: Form1 becomes the parent
            // menuStrip1.MdiWindowListItem = mnuWindow: open children list themselves
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            NewChild();                 // start with one empty note, like Notepad
        }

        // ---------------- File ----------------
        private void mnuNewChild_Click(object sender, EventArgs e)
        {
            NewChild();
        }

        private void NewChild()
        {
            childCount++;
            ChildForm child = new ChildForm();
            child.MdiParent = this;     // make it MY child
            child.Text = "Note " + childCount;
            child.Show();               // show it inside me
        }

        // Bonus -- MODELESS: Show() keeps Form1 usable while Find floats over it
        private void mnuFind_Click(object sender, EventArgs e)
        {
            if (findForm == null || findForm.IsDisposed)
            {
                findForm = new FindForm(this);
                // CenterParent only works with ShowDialog(), so place it by hand: top-right of Form1
                findForm.StartPosition = FormStartPosition.Manual;
                findForm.Location = new System.Drawing.Point(Right - findForm.Width - 30, Top + 90);
            }
            findForm.Owner = this;      // stays on top of Form1, minimises with it
            findForm.Show();
            findForm.Activate();
        }

        private void mnuExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        // ---------------- Window ----------------
        private void mnuCascade_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.Cascade);
        }

        private void mnuTileHorizontal_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void mnuTileVertical_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.TileVertical);
        }

        // ---------------- Help ----------------
        // MODAL: MessageBox blocks Form1 until the user clicks OK
        private void mnuAbout_Click(object sender, EventArgs e)
        {
            MessageBox.Show(this,
                "MDI Notes\n" +
                "CPE 317 Visual Programming -- Week 5 Challenge\n\n" +
                "Open notes: " + MdiChildren.Length,
                "About MDI Notes", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}

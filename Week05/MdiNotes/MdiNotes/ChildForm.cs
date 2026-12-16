using System.Windows.Forms;

namespace MdiNotes
{
    /// <summary>One note: a child window with a TextBox that fills it.</summary>
    public partial class ChildForm : Form
    {
        public ChildForm()
        {
            InitializeComponent();
        }

        // The Find window needs the TextBox of the active note
        public TextBox Note => txtNote;
    }
}

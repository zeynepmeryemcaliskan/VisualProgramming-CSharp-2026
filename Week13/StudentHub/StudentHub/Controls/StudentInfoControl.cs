using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace StudentHub
{
    /// <summary>
    /// A reusable user control: one student's identity on one surface.
    /// The form sees properties, methods and events -- never txtName or btnSave.
    /// </summary>
    public partial class StudentInfoControl : UserControl
    {
        public StudentInfoControl()
        {
            InitializeComponent();
        }

        // ---------------- custom events: the control says WHAT happened, the form decides WHAT TO DO
        [Category("Student Data")]
        [Description("Raised when Save is clicked and the data is valid")]
        public event EventHandler StudentSaved;

        [Category("Student Data")]
        [Description("Raised when Update is clicked and the data is valid")]
        public event EventHandler StudentUpdated;

        // ---------------- custom properties: the public face of the control
        [Category("Student Data")]
        [Description("The student number, e.g. 2026-CS-014")]
        public string StudentId
        {
            get { return txtId.Text.Trim(); }
            set { txtId.Text = value; }
        }

        [Category("Student Data")]
        [Description("The student's full name")]
        public string StudentName
        {
            get { return txtName.Text.Trim(); }
            set { txtName.Text = value; }
        }

        [Category("Student Data")]
        [Description("The student's e-mail address")]
        public string Email
        {
            get { return txtEmail.Text.Trim(); }
            set { txtEmail.Text = value; }
        }

        [Category("Student Data")]
        [Description("Department code: CS, CE or EE")]
        public string Dept
        {
            get { return cmbDept.Text; }
            set { cmbDept.SelectedItem = value; }
        }

        [Category("Student Data")]
        [Description("Grade from 0 to 100")]
        public int Grade
        {
            get { return (int)nudGrade.Value; }
            set { nudGrade.Value = Math.Max(0, Math.Min(100, value)); }
        }

        /// <summary>Edit mode: the ID is the key, so it cannot be changed.</summary>
        [Category("Student Data")]
        [Description("When true the Student ID is read-only and Save is disabled")]
        public bool EditMode
        {
            get { return txtId.ReadOnly; }
            set { txtId.ReadOnly = value; btnSave.Enabled = !value; btnUpdate.Enabled = value; }
        }

        private void StudentInfoControl_Load(object sender, EventArgs e)
        {
            if (cmbDept.Items.Count == 0)
                cmbDept.Items.AddRange(new object[] { "CS", "CE", "EE" });
            if (cmbDept.SelectedIndex < 0) cmbDept.SelectedIndex = 0;
            EditMode = false;
            DrawPhoto();
        }

        // ---------------- custom methods
        /// <summary>The control validates its own data -- the form trusts it.</summary>
        public bool IsValid()
        {
            bool ok = true;
            ok &= Check(txtId, StudentId == "" ? "Student ID is required" : "");
            ok &= Check(txtName, StudentName == "" ? "Full name is required" : "");
            string mail = Email;
            int at = mail.IndexOf('@');
            bool mailOk = at > 0 && at == mail.LastIndexOf('@') && mail.IndexOf('.', at) > at + 1 && !mail.EndsWith(".");
            ok &= Check(txtEmail, mailOk ? "" : "Enter a valid e-mail, e.g. name@kbu.edu.tr");
            return ok;
        }

        private bool Check(Control box, string error)
        {
            errorProvider1.SetError(box, error);
            return error == "";
        }

        /// <summary>Resets the whole component with one call.</summary>
        public void Clear()
        {
            txtId.Clear();
            txtName.Clear();
            txtEmail.Clear();
            cmbDept.SelectedIndex = cmbDept.Items.Count > 0 ? 0 : -1;
            nudGrade.Value = 0;
            errorProvider1.Clear();
            EditMode = false;
            DrawPhoto();
        }

        public void LoadStudent(Student s)
        {
            StudentId = s.StudentId;
            StudentName = s.FullName;
            Email = s.Email;
            Dept = s.Dept;
            Grade = s.Grade;
            errorProvider1.Clear();
            EditMode = true;
            DrawPhoto();
        }

        public Student ToStudent()
        {
            return new Student(StudentId, StudentName, Email, Dept, Grade);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!IsValid()) return;                        // guard first
            StudentSaved?.Invoke(this, EventArgs.Empty);   // ?.Invoke: no subscriber, no exception
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!IsValid()) return;
            StudentUpdated?.Invoke(this, EventArgs.Empty);
        }

        private void txtName_TextChanged(object sender, EventArgs e)
        {
            DrawPhoto();
        }

        /// <summary>No photo file: draw an avatar with the initials (GDI+, Week 11).</summary>
        private void DrawPhoto()
        {
            var bmp = new Bitmap(80, 80);
            using (Graphics g = Graphics.FromImage(bmp))
            using (var bg = new SolidBrush(Color.FromArgb(52, 101, 164)))
            using (var font = new Font("Segoe UI", 22, FontStyle.Bold))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.White);
                g.FillEllipse(bg, 4, 4, 72, 72);
                var format = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                g.DrawString(Initials(StudentName), font, Brushes.White, new RectangleF(0, 2, 80, 80), format);
            }
            Image old = picPhoto.Image;
            picPhoto.Image = bmp;
            old?.Dispose();
        }

        private static string Initials(string name)
        {
            string result = "";
            foreach (string part in name.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries))
            {
                result += char.ToUpper(part[0]);
                if (result.Length == 2) break;
            }
            return result == "" ? "?" : result;
        }
    }
}

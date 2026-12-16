namespace CourseRegistrationSystem
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.grpStudent = new System.Windows.Forms.GroupBox();
            this.lblStudentName = new System.Windows.Forms.Label();
            this.txtStudentName = new System.Windows.Forms.TextBox();
            this.lblStudentID = new System.Windows.Forms.Label();
            this.txtStudentID = new System.Windows.Forms.TextBox();
            this.lblLevel = new System.Windows.Forms.Label();
            this.cmbLevel = new System.Windows.Forms.ComboBox();
            this.grpStudyType = new System.Windows.Forms.GroupBox();
            this.rdoFullTime = new System.Windows.Forms.RadioButton();
            this.rdoPartTime = new System.Windows.Forms.RadioButton();
            this.grpSkills = new System.Windows.Forms.GroupBox();
            this.chkCSharp = new System.Windows.Forms.CheckBox();
            this.chkPython = new System.Windows.Forms.CheckBox();
            this.chkSQL = new System.Windows.Forms.CheckBox();
            this.grpCourses = new System.Windows.Forms.GroupBox();
            this.lstCourses = new System.Windows.Forms.ListBox();
            this.lblSelectedCount = new System.Windows.Forms.Label();
            this.lblTotalFee = new System.Windows.Forms.Label();
            this.btnRegister = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.lblResult = new System.Windows.Forms.Label();
            this.grpStudent.SuspendLayout();
            this.grpStudyType.SuspendLayout();
            this.grpSkills.SuspendLayout();
            this.grpCourses.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpStudent
            // 
            this.grpStudent.Controls.Add(this.lblStudentName);
            this.grpStudent.Controls.Add(this.txtStudentName);
            this.grpStudent.Controls.Add(this.lblStudentID);
            this.grpStudent.Controls.Add(this.txtStudentID);
            this.grpStudent.Controls.Add(this.lblLevel);
            this.grpStudent.Controls.Add(this.cmbLevel);
            this.grpStudent.Location = new System.Drawing.Point(12, 12);
            this.grpStudent.Name = "grpStudent";
            this.grpStudent.Size = new System.Drawing.Size(300, 120);
            this.grpStudent.TabIndex = 0;
            this.grpStudent.Text = "Student";
            // 
            // lblStudentName
            // 
            this.lblStudentName.AutoSize = true;
            this.lblStudentName.Location = new System.Drawing.Point(15, 28);
            this.lblStudentName.Name = "lblStudentName";
            this.lblStudentName.TabIndex = 0;
            this.lblStudentName.Text = "Student Name:";
            // 
            // txtStudentName
            // 
            this.txtStudentName.Location = new System.Drawing.Point(110, 25);
            this.txtStudentName.Name = "txtStudentName";
            this.txtStudentName.Size = new System.Drawing.Size(170, 20);
            this.txtStudentName.TabIndex = 1;
            // 
            // lblStudentID
            // 
            this.lblStudentID.AutoSize = true;
            this.lblStudentID.Location = new System.Drawing.Point(15, 58);
            this.lblStudentID.Name = "lblStudentID";
            this.lblStudentID.TabIndex = 2;
            this.lblStudentID.Text = "Student ID:";
            // 
            // txtStudentID
            // 
            this.txtStudentID.Location = new System.Drawing.Point(110, 55);
            this.txtStudentID.MaxLength = 8;
            this.txtStudentID.Name = "txtStudentID";
            this.txtStudentID.Size = new System.Drawing.Size(170, 20);
            this.txtStudentID.TabIndex = 3;
            // 
            // lblLevel
            // 
            this.lblLevel.AutoSize = true;
            this.lblLevel.Location = new System.Drawing.Point(15, 88);
            this.lblLevel.Name = "lblLevel";
            this.lblLevel.TabIndex = 4;
            this.lblLevel.Text = "Level:";
            // 
            // cmbLevel
            // 
            this.cmbLevel.Items.AddRange(new object[] {
            "First Year",
            "Second Year",
            "Third Year",
            "Fourth Year"});
            this.cmbLevel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLevel.FormattingEnabled = true;
            this.cmbLevel.Location = new System.Drawing.Point(110, 85);
            this.cmbLevel.Name = "cmbLevel";
            this.cmbLevel.Size = new System.Drawing.Size(170, 21);
            this.cmbLevel.TabIndex = 5;
            // 
            // grpStudyType
            // 
            this.grpStudyType.Controls.Add(this.rdoFullTime);
            this.grpStudyType.Controls.Add(this.rdoPartTime);
            this.grpStudyType.Location = new System.Drawing.Point(12, 140);
            this.grpStudyType.Name = "grpStudyType";
            this.grpStudyType.Size = new System.Drawing.Size(300, 55);
            this.grpStudyType.TabIndex = 1;
            this.grpStudyType.Text = "Study Type";
            // 
            // rdoFullTime
            // 
            this.rdoFullTime.AutoSize = true;
            this.rdoFullTime.Location = new System.Drawing.Point(15, 22);
            this.rdoFullTime.Name = "rdoFullTime";
            this.rdoFullTime.TabIndex = 0;
            this.rdoFullTime.Text = "Full Time";
            this.rdoFullTime.UseVisualStyleBackColor = true;
            // 
            // rdoPartTime
            // 
            this.rdoPartTime.AutoSize = true;
            this.rdoPartTime.Location = new System.Drawing.Point(130, 22);
            this.rdoPartTime.Name = "rdoPartTime";
            this.rdoPartTime.TabIndex = 1;
            this.rdoPartTime.Text = "Part Time";
            this.rdoPartTime.UseVisualStyleBackColor = true;
            // 
            // grpSkills
            // 
            this.grpSkills.Controls.Add(this.chkCSharp);
            this.grpSkills.Controls.Add(this.chkPython);
            this.grpSkills.Controls.Add(this.chkSQL);
            this.grpSkills.Location = new System.Drawing.Point(12, 203);
            this.grpSkills.Name = "grpSkills";
            this.grpSkills.Size = new System.Drawing.Size(300, 55);
            this.grpSkills.TabIndex = 2;
            this.grpSkills.Text = "Skills";
            // 
            // chkCSharp
            // 
            this.chkCSharp.AutoSize = true;
            this.chkCSharp.Location = new System.Drawing.Point(15, 22);
            this.chkCSharp.Name = "chkCSharp";
            this.chkCSharp.TabIndex = 0;
            this.chkCSharp.Text = "C#";
            this.chkCSharp.UseVisualStyleBackColor = true;
            // 
            // chkPython
            // 
            this.chkPython.AutoSize = true;
            this.chkPython.Location = new System.Drawing.Point(100, 22);
            this.chkPython.Name = "chkPython";
            this.chkPython.TabIndex = 1;
            this.chkPython.Text = "Python";
            this.chkPython.UseVisualStyleBackColor = true;
            // 
            // chkSQL
            // 
            this.chkSQL.AutoSize = true;
            this.chkSQL.Location = new System.Drawing.Point(185, 22);
            this.chkSQL.Name = "chkSQL";
            this.chkSQL.TabIndex = 2;
            this.chkSQL.Text = "SQL";
            this.chkSQL.UseVisualStyleBackColor = true;
            // 
            // grpCourses
            // 
            this.grpCourses.Controls.Add(this.lstCourses);
            this.grpCourses.Controls.Add(this.lblSelectedCount);
            this.grpCourses.Controls.Add(this.lblTotalFee);
            this.grpCourses.Location = new System.Drawing.Point(325, 12);
            this.grpCourses.Name = "grpCourses";
            this.grpCourses.Size = new System.Drawing.Size(300, 246);
            this.grpCourses.TabIndex = 3;
            this.grpCourses.Text = "Courses (select one or more)";
            // 
            // lstCourses
            // 
            this.lstCourses.Items.AddRange(new object[] {
            "Visual Programming",
            "Data Structures",
            "Database Systems",
            "Computer Networks",
            "Operating Systems",
            "Software Engineering"});
            this.lstCourses.FormattingEnabled = true;
            this.lstCourses.Location = new System.Drawing.Point(15, 22);
            this.lstCourses.Name = "lstCourses";
            this.lstCourses.SelectionMode = System.Windows.Forms.SelectionMode.MultiSimple;
            this.lstCourses.Size = new System.Drawing.Size(270, 160);
            this.lstCourses.TabIndex = 0;
            this.lstCourses.SelectedIndexChanged += new System.EventHandler(this.lstCourses_SelectedIndexChanged);
            // 
            // lblSelectedCount
            // 
            this.lblSelectedCount.AutoSize = true;
            this.lblSelectedCount.Location = new System.Drawing.Point(15, 192);
            this.lblSelectedCount.Name = "lblSelectedCount";
            this.lblSelectedCount.TabIndex = 1;
            this.lblSelectedCount.Text = "Selected Courses: 0";
            // 
            // lblTotalFee
            // 
            this.lblTotalFee.AutoSize = true;
            this.lblTotalFee.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblTotalFee.Location = new System.Drawing.Point(15, 215);
            this.lblTotalFee.Name = "lblTotalFee";
            this.lblTotalFee.TabIndex = 2;
            this.lblTotalFee.Text = "Total Fee: 0 TL";
            // 
            // btnRegister
            // 
            this.btnRegister.Location = new System.Drawing.Point(12, 270);
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.Size = new System.Drawing.Size(145, 35);
            this.btnRegister.TabIndex = 4;
            this.btnRegister.Text = "Register";
            this.btnRegister.UseVisualStyleBackColor = true;
            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(167, 270);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(145, 35);
            this.btnClear.TabIndex = 5;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // lblResult
            // 
            this.lblResult.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblResult.Font = new System.Drawing.Font("Consolas", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblResult.Location = new System.Drawing.Point(12, 318);
            this.lblResult.Name = "lblResult";
            this.lblResult.Padding = new System.Windows.Forms.Padding(6);
            this.lblResult.Size = new System.Drawing.Size(613, 150);
            this.lblResult.TabIndex = 6;
            this.lblResult.Text = "Status: Ready";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(640, 480);
            this.Controls.Add(this.lblResult);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnRegister);
            this.Controls.Add(this.grpCourses);
            this.Controls.Add(this.grpSkills);
            this.Controls.Add(this.grpStudyType);
            this.Controls.Add(this.grpStudent);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Course Registration System";
            this.grpStudent.ResumeLayout(false);
            this.grpStudent.PerformLayout();
            this.grpStudyType.ResumeLayout(false);
            this.grpStudyType.PerformLayout();
            this.grpSkills.ResumeLayout(false);
            this.grpSkills.PerformLayout();
            this.grpCourses.ResumeLayout(false);
            this.grpCourses.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grpStudent;
        private System.Windows.Forms.Label lblStudentName;
        private System.Windows.Forms.TextBox txtStudentName;
        private System.Windows.Forms.Label lblStudentID;
        private System.Windows.Forms.TextBox txtStudentID;
        private System.Windows.Forms.Label lblLevel;
        private System.Windows.Forms.ComboBox cmbLevel;
        private System.Windows.Forms.GroupBox grpStudyType;
        private System.Windows.Forms.RadioButton rdoFullTime;
        private System.Windows.Forms.RadioButton rdoPartTime;
        private System.Windows.Forms.GroupBox grpSkills;
        private System.Windows.Forms.CheckBox chkCSharp;
        private System.Windows.Forms.CheckBox chkPython;
        private System.Windows.Forms.CheckBox chkSQL;
        private System.Windows.Forms.GroupBox grpCourses;
        private System.Windows.Forms.ListBox lstCourses;
        private System.Windows.Forms.Label lblSelectedCount;
        private System.Windows.Forms.Label lblTotalFee;
        private System.Windows.Forms.Button btnRegister;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Label lblResult;
    }
}

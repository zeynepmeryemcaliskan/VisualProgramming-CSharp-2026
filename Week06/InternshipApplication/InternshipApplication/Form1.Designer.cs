namespace InternshipApplication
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
            this.grpIdentity = new System.Windows.Forms.GroupBox();
            this.lblStudentId = new System.Windows.Forms.Label();
            this.mtxtStudentId = new System.Windows.Forms.MaskedTextBox();
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblDepartment = new System.Windows.Forms.Label();
            this.cmbDepartment = new System.Windows.Forms.ComboBox();
            this.grpContact = new System.Windows.Forms.GroupBox();
            this.lblPhone = new System.Windows.Forms.Label();
            this.mtxtPhone = new System.Windows.Forms.MaskedTextBox();
            this.grpInternship = new System.Windows.Forms.GroupBox();
            this.lblSector = new System.Windows.Forms.Label();
            this.cmbSector = new System.Windows.Forms.ComboBox();
            this.lblStartDate = new System.Windows.Forms.Label();
            this.dtpStartDate = new System.Windows.Forms.DateTimePicker();
            this.btnSubmit = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.lblStatus = new System.Windows.Forms.Label();
            this.grpIdentity.SuspendLayout();
            this.grpContact.SuspendLayout();
            this.grpInternship.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpIdentity
            // 
            this.grpIdentity.Controls.Add(this.lblStudentId);
            this.grpIdentity.Controls.Add(this.mtxtStudentId);
            this.grpIdentity.Controls.Add(this.lblName);
            this.grpIdentity.Controls.Add(this.txtName);
            this.grpIdentity.Controls.Add(this.lblDepartment);
            this.grpIdentity.Controls.Add(this.cmbDepartment);
            this.grpIdentity.Location = new System.Drawing.Point(12, 12);
            this.grpIdentity.Name = "grpIdentity";
            this.grpIdentity.Size = new System.Drawing.Size(400, 120);
            this.grpIdentity.TabIndex = 0;
            this.grpIdentity.Text = "Identity";
            // 
            // lblStudentId
            // 
            this.lblStudentId.AutoSize = true;
            this.lblStudentId.Location = new System.Drawing.Point(15, 28);
            this.lblStudentId.Name = "lblStudentId";
            this.lblStudentId.TabIndex = 0;
            this.lblStudentId.Text = "Student ID:";
            // 
            // mtxtStudentId
            // 
            this.mtxtStudentId.Location = new System.Drawing.Point(120, 25);
            this.mtxtStudentId.Mask = "00000000";
            this.mtxtStudentId.Name = "mtxtStudentId";
            this.mtxtStudentId.PromptChar = '_';
            this.mtxtStudentId.Size = new System.Drawing.Size(100, 20);
            this.mtxtStudentId.TabIndex = 1;
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(15, 58);
            this.lblName.Name = "lblName";
            this.lblName.TabIndex = 2;
            this.lblName.Text = "Full Name:";
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(120, 55);
            this.txtName.MaxLength = 60;
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(260, 20);
            this.txtName.TabIndex = 3;
            // 
            // lblDepartment
            // 
            this.lblDepartment.AutoSize = true;
            this.lblDepartment.Location = new System.Drawing.Point(15, 88);
            this.lblDepartment.Name = "lblDepartment";
            this.lblDepartment.TabIndex = 4;
            this.lblDepartment.Text = "Department:";
            // 
            // cmbDepartment
            // 
            this.cmbDepartment.Items.AddRange(new object[] {
            "Computer Engineering",
            "Electrical-Electronics Engineering",
            "Mechanical Engineering",
            "Civil Engineering",
            "Industrial Engineering",
            "Mechatronics Engineering",
            "Biomedical Engineering",
            "Software Engineering"});
            this.cmbDepartment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDepartment.FormattingEnabled = true;
            this.cmbDepartment.Location = new System.Drawing.Point(120, 85);
            this.cmbDepartment.Name = "cmbDepartment";
            this.cmbDepartment.Size = new System.Drawing.Size(260, 21);
            this.cmbDepartment.TabIndex = 5;
            // 
            // grpContact
            // 
            this.grpContact.Controls.Add(this.lblPhone);
            this.grpContact.Controls.Add(this.mtxtPhone);
            this.grpContact.Location = new System.Drawing.Point(12, 140);
            this.grpContact.Name = "grpContact";
            this.grpContact.Size = new System.Drawing.Size(400, 60);
            this.grpContact.TabIndex = 1;
            this.grpContact.Text = "Contact";
            // 
            // lblPhone
            // 
            this.lblPhone.AutoSize = true;
            this.lblPhone.Location = new System.Drawing.Point(15, 28);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.TabIndex = 0;
            this.lblPhone.Text = "Phone:";
            // 
            // mtxtPhone
            // 
            this.mtxtPhone.Location = new System.Drawing.Point(120, 25);
            this.mtxtPhone.Mask = "0000-000-0000";
            this.mtxtPhone.Name = "mtxtPhone";
            this.mtxtPhone.PromptChar = '_';
            this.mtxtPhone.Size = new System.Drawing.Size(120, 20);
            this.mtxtPhone.TabIndex = 1;
            // 
            // grpInternship
            // 
            this.grpInternship.Controls.Add(this.lblSector);
            this.grpInternship.Controls.Add(this.cmbSector);
            this.grpInternship.Controls.Add(this.lblStartDate);
            this.grpInternship.Controls.Add(this.dtpStartDate);
            this.grpInternship.Location = new System.Drawing.Point(12, 208);
            this.grpInternship.Name = "grpInternship";
            this.grpInternship.Size = new System.Drawing.Size(400, 90);
            this.grpInternship.TabIndex = 2;
            this.grpInternship.Text = "Internship";
            // 
            // lblSector
            // 
            this.lblSector.AutoSize = true;
            this.lblSector.Location = new System.Drawing.Point(15, 28);
            this.lblSector.Name = "lblSector";
            this.lblSector.TabIndex = 0;
            this.lblSector.Text = "Sector:";
            // 
            // cmbSector
            // 
            this.cmbSector.Items.AddRange(new object[] {
            "Software Development",
            "Defense Industry",
            "Automotive",
            "Energy",
            "Telecommunications",
            "Banking & Finance",
            "Healthcare",
            "Public Sector"});
            this.cmbSector.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSector.FormattingEnabled = true;
            this.cmbSector.Location = new System.Drawing.Point(120, 25);
            this.cmbSector.Name = "cmbSector";
            this.cmbSector.Size = new System.Drawing.Size(260, 21);
            this.cmbSector.TabIndex = 1;
            // 
            // lblStartDate
            // 
            this.lblStartDate.AutoSize = true;
            this.lblStartDate.Location = new System.Drawing.Point(15, 58);
            this.lblStartDate.Name = "lblStartDate";
            this.lblStartDate.TabIndex = 2;
            this.lblStartDate.Text = "Start Date:";
            // 
            // dtpStartDate
            // 
            this.dtpStartDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpStartDate.Location = new System.Drawing.Point(120, 55);
            this.dtpStartDate.Name = "dtpStartDate";
            this.dtpStartDate.Size = new System.Drawing.Size(130, 20);
            this.dtpStartDate.TabIndex = 3;
            // 
            // btnSubmit
            // 
            this.btnSubmit.Location = new System.Drawing.Point(12, 310);
            this.btnSubmit.Name = "btnSubmit";
            this.btnSubmit.Size = new System.Drawing.Size(195, 35);
            this.btnSubmit.TabIndex = 3;
            this.btnSubmit.Text = "Submit";
            this.btnSubmit.UseVisualStyleBackColor = true;
            this.btnSubmit.Click += new System.EventHandler(this.btnSubmit_Click);
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(217, 310);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(195, 35);
            this.btnClear.TabIndex = 4;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // lblStatus
            // 
            this.lblStatus.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblStatus.Font = new System.Drawing.Font("Consolas", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblStatus.Location = new System.Drawing.Point(12, 358);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Padding = new System.Windows.Forms.Padding(6);
            this.lblStatus.Size = new System.Drawing.Size(400, 110);
            this.lblStatus.TabIndex = 5;
            this.lblStatus.Text = "Status: Ready";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(424, 480);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnSubmit);
            this.Controls.Add(this.grpInternship);
            this.Controls.Add(this.grpContact);
            this.Controls.Add(this.grpIdentity);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Internship Application";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.grpIdentity.ResumeLayout(false);
            this.grpIdentity.PerformLayout();
            this.grpContact.ResumeLayout(false);
            this.grpContact.PerformLayout();
            this.grpInternship.ResumeLayout(false);
            this.grpInternship.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grpIdentity;
        private System.Windows.Forms.Label lblStudentId;
        private System.Windows.Forms.MaskedTextBox mtxtStudentId;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblDepartment;
        private System.Windows.Forms.ComboBox cmbDepartment;
        private System.Windows.Forms.GroupBox grpContact;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.MaskedTextBox mtxtPhone;
        private System.Windows.Forms.GroupBox grpInternship;
        private System.Windows.Forms.Label lblSector;
        private System.Windows.Forms.ComboBox cmbSector;
        private System.Windows.Forms.Label lblStartDate;
        private System.Windows.Forms.DateTimePicker dtpStartDate;
        private System.Windows.Forms.Button btnSubmit;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Label lblStatus;
    }
}

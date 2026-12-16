namespace StudentHub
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
            this.studentInfoControl1 = new StudentHub.StudentInfoControl();
            this.btnNew = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.dgvStudents = new System.Windows.Forms.DataGridView();
            this.grpLinq = new System.Windows.Forms.GroupBox();
            this.btnAll = new System.Windows.Forms.Button();
            this.btnHonor = new System.Windows.Forms.Button();
            this.btnRank = new System.Windows.Forms.Button();
            this.btnStats = new System.Windows.Forms.Button();
            this.btnAnyAll = new System.Windows.Forms.Button();
            this.btnGroup = new System.Windows.Forms.Button();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.lblQuery = new System.Windows.Forms.Label();
            this.lblAnswer = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStudents)).BeginInit();
            this.grpLinq.SuspendLayout();
            this.SuspendLayout();
            // 
            // studentInfoControl1
            // 
            this.studentInfoControl1.Location = new System.Drawing.Point(12, 12);
            this.studentInfoControl1.Name = "studentInfoControl1";
            this.studentInfoControl1.Size = new System.Drawing.Size(340, 250);
            this.studentInfoControl1.TabIndex = 0;
            this.studentInfoControl1.StudentSaved += new System.EventHandler(this.studentInfoControl1_StudentSaved);
            this.studentInfoControl1.StudentUpdated += new System.EventHandler(this.studentInfoControl1_StudentUpdated);
            // 
            // btnNew
            // 
            this.btnNew.Location = new System.Drawing.Point(12, 270);
            this.btnNew.Name = "btnNew";
            this.btnNew.Size = new System.Drawing.Size(110, 28);
            this.btnNew.TabIndex = 1;
            this.btnNew.Text = "New Student";
            this.btnNew.UseVisualStyleBackColor = true;
            this.btnNew.Click += new System.EventHandler(this.btnNew_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(128, 270);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(90, 28);
            this.btnDelete.TabIndex = 2;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // dgvStudents
            // 
            this.dgvStudents.AllowUserToAddRows = false;
            this.dgvStudents.AllowUserToDeleteRows = false;
            this.dgvStudents.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvStudents.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvStudents.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvStudents.Location = new System.Drawing.Point(365, 12);
            this.dgvStudents.MultiSelect = false;
            this.dgvStudents.Name = "dgvStudents";
            this.dgvStudents.ReadOnly = true;
            this.dgvStudents.RowHeadersVisible = false;
            this.dgvStudents.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvStudents.Size = new System.Drawing.Size(520, 286);
            this.dgvStudents.TabIndex = 3;
            this.dgvStudents.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvStudents_CellClick);
            // 
            // grpLinq
            // 
            this.grpLinq.Controls.Add(this.btnAll);
            this.grpLinq.Controls.Add(this.btnHonor);
            this.grpLinq.Controls.Add(this.btnRank);
            this.grpLinq.Controls.Add(this.btnStats);
            this.grpLinq.Controls.Add(this.btnAnyAll);
            this.grpLinq.Controls.Add(this.btnGroup);
            this.grpLinq.Controls.Add(this.lblSearch);
            this.grpLinq.Controls.Add(this.txtSearch);
            this.grpLinq.Controls.Add(this.btnSearch);
            this.grpLinq.Controls.Add(this.lblQuery);
            this.grpLinq.Controls.Add(this.lblAnswer);
            this.grpLinq.Location = new System.Drawing.Point(12, 310);
            this.grpLinq.Name = "grpLinq";
            this.grpLinq.Size = new System.Drawing.Size(873, 150);
            this.grpLinq.TabIndex = 4;
            this.grpLinq.Text = "LINQ Questions";
            // 
            // btnAll
            // 
            this.btnAll.Location = new System.Drawing.Point(14, 24);
            this.btnAll.Name = "btnAll";
            this.btnAll.Size = new System.Drawing.Size(120, 28);
            this.btnAll.TabIndex = 0;
            this.btnAll.Text = "All students";
            this.btnAll.UseVisualStyleBackColor = true;
            this.btnAll.Click += new System.EventHandler(this.btnAll_Click);
            // 
            // btnHonor
            // 
            this.btnHonor.Location = new System.Drawing.Point(140, 24);
            this.btnHonor.Name = "btnHonor";
            this.btnHonor.Size = new System.Drawing.Size(135, 28);
            this.btnHonor.TabIndex = 1;
            this.btnHonor.Text = "Honor roll (>= 80)";
            this.btnHonor.UseVisualStyleBackColor = true;
            this.btnHonor.Click += new System.EventHandler(this.btnHonor_Click);
            // 
            // btnRank
            // 
            this.btnRank.Location = new System.Drawing.Point(281, 24);
            this.btnRank.Name = "btnRank";
            this.btnRank.Size = new System.Drawing.Size(100, 28);
            this.btnRank.TabIndex = 2;
            this.btnRank.Text = "Ranking";
            this.btnRank.UseVisualStyleBackColor = true;
            this.btnRank.Click += new System.EventHandler(this.btnRank_Click);
            // 
            // btnStats
            // 
            this.btnStats.Location = new System.Drawing.Point(387, 24);
            this.btnStats.Name = "btnStats";
            this.btnStats.Size = new System.Drawing.Size(120, 28);
            this.btnStats.TabIndex = 3;
            this.btnStats.Text = "Class statistics";
            this.btnStats.UseVisualStyleBackColor = true;
            this.btnStats.Click += new System.EventHandler(this.btnStats_Click);
            // 
            // btnAnyAll
            // 
            this.btnAnyAll.Location = new System.Drawing.Point(513, 24);
            this.btnAnyAll.Name = "btnAnyAll";
            this.btnAnyAll.Size = new System.Drawing.Size(120, 28);
            this.btnAnyAll.TabIndex = 4;
            this.btnAnyAll.Text = "First / Any / All";
            this.btnAnyAll.UseVisualStyleBackColor = true;
            this.btnAnyAll.Click += new System.EventHandler(this.btnAnyAll_Click);
            // 
            // btnGroup
            // 
            this.btnGroup.Location = new System.Drawing.Point(639, 24);
            this.btnGroup.Name = "btnGroup";
            this.btnGroup.Size = new System.Drawing.Size(120, 28);
            this.btnGroup.TabIndex = 5;
            this.btnGroup.Text = "Per department";
            this.btnGroup.UseVisualStyleBackColor = true;
            this.btnGroup.Click += new System.EventHandler(this.btnGroup_Click);
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.Location = new System.Drawing.Point(14, 66);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.TabIndex = 6;
            this.lblSearch.Text = "Name contains:";
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(105, 63);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(150, 20);
            this.txtSearch.TabIndex = 7;
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(263, 60);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(80, 26);
            this.btnSearch.TabIndex = 8;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // lblQuery
            // 
            this.lblQuery.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblQuery.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblQuery.Location = new System.Drawing.Point(360, 60);
            this.lblQuery.Name = "lblQuery";
            this.lblQuery.Size = new System.Drawing.Size(500, 34);
            this.lblQuery.TabIndex = 9;
            this.lblQuery.Text = "";
            // 
            // lblAnswer
            // 
            this.lblAnswer.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblAnswer.Location = new System.Drawing.Point(14, 98);
            this.lblAnswer.Name = "lblAnswer";
            this.lblAnswer.Size = new System.Drawing.Size(845, 44);
            this.lblAnswer.TabIndex = 10;
            this.lblAnswer.Text = "Click a question.";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(897, 472);
            this.Controls.Add(this.grpLinq);
            this.Controls.Add(this.dgvStudents);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnNew);
            this.Controls.Add(this.studentInfoControl1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Student Hub -- Lab 13 (User Controls + LINQ)";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvStudents)).EndInit();
            this.grpLinq.ResumeLayout(false);
            this.grpLinq.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private StudentHub.StudentInfoControl studentInfoControl1;
        private System.Windows.Forms.Button btnNew;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.DataGridView dgvStudents;
        private System.Windows.Forms.GroupBox grpLinq;
        private System.Windows.Forms.Button btnAll;
        private System.Windows.Forms.Button btnHonor;
        private System.Windows.Forms.Button btnRank;
        private System.Windows.Forms.Button btnStats;
        private System.Windows.Forms.Button btnAnyAll;
        private System.Windows.Forms.Button btnGroup;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Label lblQuery;
        private System.Windows.Forms.Label lblAnswer;
    }
}

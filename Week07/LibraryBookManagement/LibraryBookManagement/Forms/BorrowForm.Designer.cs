namespace LibraryBookManagement
{
    partial class BorrowForm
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
            this.components = new System.ComponentModel.Container();
            this.lblBook = new System.Windows.Forms.Label();
            this.lblBorrower = new System.Windows.Forms.Label();
            this.txtBorrower = new System.Windows.Forms.TextBox();
            this.lblDate = new System.Windows.Forms.Label();
            this.dtpBorrowed = new System.Windows.Forms.DateTimePicker();
            this.lblDueCaption = new System.Windows.Forms.Label();
            this.lblDue = new System.Windows.Forms.Label();
            this.lblRule = new System.Windows.Forms.Label();
            this.btnOK = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // lblBook
            // 
            this.lblBook.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblBook.Location = new System.Drawing.Point(15, 15);
            this.lblBook.Name = "lblBook";
            this.lblBook.Size = new System.Drawing.Size(345, 34);
            this.lblBook.TabIndex = 0;
            this.lblBook.Text = "Book";
            // 
            // lblBorrower
            // 
            this.lblBorrower.AutoSize = true;
            this.lblBorrower.Location = new System.Drawing.Point(15, 63);
            this.lblBorrower.Name = "lblBorrower";
            this.lblBorrower.TabIndex = 1;
            this.lblBorrower.Text = "Borrower:";
            // 
            // txtBorrower
            // 
            this.txtBorrower.Location = new System.Drawing.Point(115, 60);
            this.txtBorrower.Name = "txtBorrower";
            this.txtBorrower.Size = new System.Drawing.Size(240, 20);
            this.txtBorrower.TabIndex = 2;
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Location = new System.Drawing.Point(15, 98);
            this.lblDate.Name = "lblDate";
            this.lblDate.TabIndex = 3;
            this.lblDate.Text = "Borrowed on:";
            // 
            // dtpBorrowed
            // 
            this.dtpBorrowed.Location = new System.Drawing.Point(115, 95);
            this.dtpBorrowed.Name = "dtpBorrowed";
            this.dtpBorrowed.Size = new System.Drawing.Size(240, 20);
            this.dtpBorrowed.TabIndex = 4;
            this.dtpBorrowed.ValueChanged += new System.EventHandler(this.dtpBorrowed_ValueChanged);
            // 
            // lblDueCaption
            // 
            this.lblDueCaption.AutoSize = true;
            this.lblDueCaption.Location = new System.Drawing.Point(15, 133);
            this.lblDueCaption.Name = "lblDueCaption";
            this.lblDueCaption.TabIndex = 5;
            this.lblDueCaption.Text = "Due back:";
            // 
            // lblDue
            // 
            this.lblDue.AutoSize = true;
            this.lblDue.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblDue.Location = new System.Drawing.Point(112, 133);
            this.lblDue.Name = "lblDue";
            this.lblDue.TabIndex = 6;
            this.lblDue.Text = "-";
            // 
            // lblRule
            // 
            this.lblRule.AutoSize = true;
            this.lblRule.ForeColor = System.Drawing.Color.DimGray;
            this.lblRule.Location = new System.Drawing.Point(112, 153);
            this.lblRule.Name = "lblRule";
            this.lblRule.TabIndex = 7;
            this.lblRule.Text = "Fri / Sat / Sun: +3 days · Mon-Thu: +2 days";
            // 
            // btnOK
            // 
            this.btnOK.Location = new System.Drawing.Point(179, 185);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(85, 28);
            this.btnOK.TabIndex = 8;
            this.btnOK.Text = "Borrow";
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(270, 185);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(85, 28);
            this.btnCancel.TabIndex = 9;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // BorrowForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(375, 228);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.lblRule);
            this.Controls.Add(this.lblDue);
            this.Controls.Add(this.lblDueCaption);
            this.Controls.Add(this.dtpBorrowed);
            this.Controls.Add(this.lblDate);
            this.Controls.Add(this.txtBorrower);
            this.Controls.Add(this.lblBorrower);
            this.Controls.Add(this.lblBook);
            this.AcceptButton = this.btnOK;
            this.CancelButton = this.btnCancel;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "BorrowForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Borrow Book";
            this.Load += new System.EventHandler(this.BorrowForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblBook;
        private System.Windows.Forms.Label lblBorrower;
        private System.Windows.Forms.TextBox txtBorrower;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.DateTimePicker dtpBorrowed;
        private System.Windows.Forms.Label lblDueCaption;
        private System.Windows.Forms.Label lblDue;
        private System.Windows.Forms.Label lblRule;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.ErrorProvider errorProvider1;
    }
}

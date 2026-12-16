namespace StudentGradeCalculator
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
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblQuiz = new System.Windows.Forms.Label();
            this.txtQuiz = new System.Windows.Forms.TextBox();
            this.lblMidterm = new System.Windows.Forms.Label();
            this.txtMidterm = new System.Windows.Forms.TextBox();
            this.lblFinal = new System.Windows.Forms.Label();
            this.txtFinal = new System.Windows.Forms.TextBox();
            this.btnCalculate = new System.Windows.Forms.Button();
            this.lblTotalCaption = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.lblGradeCaption = new System.Windows.Forms.Label();
            this.lblGrade = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(30, 33);
            this.lblName.Name = "lblName";
            this.lblName.TabIndex = 0;
            this.lblName.Text = "Student Name:";
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(140, 30);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(180, 20);
            this.txtName.TabIndex = 1;
            // 
            // lblQuiz
            // 
            this.lblQuiz.AutoSize = true;
            this.lblQuiz.Location = new System.Drawing.Point(30, 68);
            this.lblQuiz.Name = "lblQuiz";
            this.lblQuiz.TabIndex = 2;
            this.lblQuiz.Text = "Quiz (0-20):";
            // 
            // txtQuiz
            // 
            this.txtQuiz.Location = new System.Drawing.Point(140, 65);
            this.txtQuiz.Name = "txtQuiz";
            this.txtQuiz.Size = new System.Drawing.Size(80, 20);
            this.txtQuiz.TabIndex = 3;
            // 
            // lblMidterm
            // 
            this.lblMidterm.AutoSize = true;
            this.lblMidterm.Location = new System.Drawing.Point(30, 103);
            this.lblMidterm.Name = "lblMidterm";
            this.lblMidterm.TabIndex = 4;
            this.lblMidterm.Text = "Midterm (0-30):";
            // 
            // txtMidterm
            // 
            this.txtMidterm.Location = new System.Drawing.Point(140, 100);
            this.txtMidterm.Name = "txtMidterm";
            this.txtMidterm.Size = new System.Drawing.Size(80, 20);
            this.txtMidterm.TabIndex = 5;
            // 
            // lblFinal
            // 
            this.lblFinal.AutoSize = true;
            this.lblFinal.Location = new System.Drawing.Point(30, 138);
            this.lblFinal.Name = "lblFinal";
            this.lblFinal.TabIndex = 6;
            this.lblFinal.Text = "Final (0-50):";
            // 
            // txtFinal
            // 
            this.txtFinal.Location = new System.Drawing.Point(140, 135);
            this.txtFinal.Name = "txtFinal";
            this.txtFinal.Size = new System.Drawing.Size(80, 20);
            this.txtFinal.TabIndex = 7;
            // 
            // btnCalculate
            // 
            this.btnCalculate.Location = new System.Drawing.Point(140, 172);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(180, 30);
            this.btnCalculate.TabIndex = 8;
            this.btnCalculate.Text = "Calculate Grade";
            this.btnCalculate.UseVisualStyleBackColor = true;
            this.btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);
            // 
            // lblTotalCaption
            // 
            this.lblTotalCaption.AutoSize = true;
            this.lblTotalCaption.Location = new System.Drawing.Point(30, 225);
            this.lblTotalCaption.Name = "lblTotalCaption";
            this.lblTotalCaption.TabIndex = 9;
            this.lblTotalCaption.Text = "Total:";
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblTotal.Location = new System.Drawing.Point(90, 222);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.TabIndex = 10;
            this.lblTotal.Text = "______";
            // 
            // lblGradeCaption
            // 
            this.lblGradeCaption.AutoSize = true;
            this.lblGradeCaption.Location = new System.Drawing.Point(190, 225);
            this.lblGradeCaption.Name = "lblGradeCaption";
            this.lblGradeCaption.TabIndex = 11;
            this.lblGradeCaption.Text = "Grade:";
            // 
            // lblGrade
            // 
            this.lblGrade.AutoSize = true;
            this.lblGrade.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblGrade.Location = new System.Drawing.Point(250, 222);
            this.lblGrade.Name = "lblGrade";
            this.lblGrade.TabIndex = 12;
            this.lblGrade.Text = "______";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(360, 270);
            this.Controls.Add(this.lblGrade);
            this.Controls.Add(this.lblGradeCaption);
            this.Controls.Add(this.lblTotal);
            this.Controls.Add(this.lblTotalCaption);
            this.Controls.Add(this.btnCalculate);
            this.Controls.Add(this.txtFinal);
            this.Controls.Add(this.lblFinal);
            this.Controls.Add(this.txtMidterm);
            this.Controls.Add(this.lblMidterm);
            this.Controls.Add(this.txtQuiz);
            this.Controls.Add(this.lblQuiz);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.lblName);
            this.Name = "Form1";
            this.Text = "Student Grade Calculator";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblQuiz;
        private System.Windows.Forms.TextBox txtQuiz;
        private System.Windows.Forms.Label lblMidterm;
        private System.Windows.Forms.TextBox txtMidterm;
        private System.Windows.Forms.Label lblFinal;
        private System.Windows.Forms.TextBox txtFinal;
        private System.Windows.Forms.Button btnCalculate;
        private System.Windows.Forms.Label lblTotalCaption;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label lblGradeCaption;
        private System.Windows.Forms.Label lblGrade;
    }
}

namespace StudentAffairsWorkstation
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
            this.components = new System.ComponentModel.Container();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.mnuFile = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuImport = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuExport = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSep1 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuPrintPreview = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSep2 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuExit = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuEdit = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuAdd = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDelete = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTools = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFont = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuColor = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuHelp = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuAbout = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.tsbImport = new System.Windows.Forms.ToolStripButton();
            this.tsbExport = new System.Windows.Forms.ToolStripButton();
            this.tsSep1 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbAdd = new System.Windows.Forms.ToolStripButton();
            this.tsbDelete = new System.Windows.Forms.ToolStripButton();
            this.tsSep2 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbPrintPreview = new System.Windows.Forms.ToolStripButton();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.lblStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblRecords = new System.Windows.Forms.ToolStripStatusLabel();
            this.progressImport = new System.Windows.Forms.ToolStripProgressBar();
            this.lblClock = new System.Windows.Forms.ToolStripStatusLabel();
            this.tabMain = new System.Windows.Forms.TabControl();
            this.tabData = new System.Windows.Forms.TabPage();
            this.tabPreferences = new System.Windows.Forms.TabPage();
            this.splitMain = new System.Windows.Forms.SplitContainer();
            this.pnlFilter = new System.Windows.Forms.Panel();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblDeptFilter = new System.Windows.Forms.Label();
            this.cmbDeptFilter = new System.Windows.Forms.ComboBox();
            this.dgvStudents = new System.Windows.Forms.DataGridView();
            this.bindingNavigator1 = new System.Windows.Forms.BindingNavigator(this.components);
            this.grpDetail = new System.Windows.Forms.GroupBox();
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblDept = new System.Windows.Forms.Label();
            this.cmbDept = new System.Windows.Forms.ComboBox();
            this.lblGpa = new System.Windows.Forms.Label();
            this.txtGpa = new System.Windows.Forms.TextBox();
            this.lblLevel = new System.Windows.Forms.Label();
            this.numLevel = new System.Windows.Forms.NumericUpDown();
            this.lblEnrolled = new System.Windows.Forms.Label();
            this.dtpEnrolled = new System.Windows.Forms.DateTimePicker();
            this.lblNotes = new System.Windows.Forms.Label();
            this.txtNotes = new System.Windows.Forms.TextBox();
            this.grpAppearance = new System.Windows.Forms.GroupBox();
            this.btnFont = new System.Windows.Forms.Button();
            this.lblFontSample = new System.Windows.Forms.Label();
            this.btnColor = new System.Windows.Forms.Button();
            this.pnlColorSample = new System.Windows.Forms.Panel();
            this.grpBehavior = new System.Windows.Forms.GroupBox();
            this.chkMinimizeToTray = new System.Windows.Forms.CheckBox();
            this.ctxGrid = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.ctxAdd = new System.Windows.Forms.ToolStripMenuItem();
            this.ctxDelete = new System.Windows.Forms.ToolStripMenuItem();
            this.ctxPrintPreview = new System.Windows.Forms.ToolStripMenuItem();
            this.ctxTray = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.trayOpen = new System.Windows.Forms.ToolStripMenuItem();
            this.trayExit = new System.Windows.Forms.ToolStripMenuItem();
            this.bindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.timerClock = new System.Windows.Forms.Timer(this.components);
            this.bgwImport = new System.ComponentModel.BackgroundWorker();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.fontDialog1 = new System.Windows.Forms.FontDialog();
            this.colorDialog1 = new System.Windows.Forms.ColorDialog();
            this.printDocument1 = new System.Drawing.Printing.PrintDocument();
            this.printPreviewDialog1 = new System.Windows.Forms.PrintPreviewDialog();
            this.notifyIcon1 = new System.Windows.Forms.NotifyIcon(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStudents)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingNavigator1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numLevel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.menuStrip1.SuspendLayout();
            this.toolStrip1.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.tabMain.SuspendLayout();
            this.tabData.SuspendLayout();
            this.tabPreferences.SuspendLayout();
            this.splitMain.Panel1.SuspendLayout();
            this.splitMain.Panel2.SuspendLayout();
            this.splitMain.SuspendLayout();
            this.pnlFilter.SuspendLayout();
            this.grpDetail.SuspendLayout();
            this.grpAppearance.SuspendLayout();
            this.grpBehavior.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuFile,
            this.mnuEdit,
            this.mnuTools,
            this.mnuHelp});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(940, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // mnuFile
            // 
            this.mnuFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuImport,
            this.mnuExport,
            this.mnuSep1,
            this.mnuPrintPreview,
            this.mnuSep2,
            this.mnuExit});
            this.mnuFile.Name = "mnuFile";
            this.mnuFile.Text = "&File";
            // 
            // mnuImport
            // 
            this.mnuImport.Name = "mnuImport";
            this.mnuImport.Text = "&Import CSV...";
            this.mnuImport.Click += new System.EventHandler(this.Import_Click);
            // 
            // mnuExport
            // 
            this.mnuExport.Name = "mnuExport";
            this.mnuExport.Text = "&Export CSV...";
            this.mnuExport.Click += new System.EventHandler(this.Export_Click);
            // 
            // mnuSep1
            // 
            this.mnuSep1.Name = "mnuSep1";
            // 
            // mnuPrintPreview
            // 
            this.mnuPrintPreview.Name = "mnuPrintPreview";
            this.mnuPrintPreview.Text = "Print Pre&view...";
            this.mnuPrintPreview.Click += new System.EventHandler(this.PrintPreview_Click);
            // 
            // mnuSep2
            // 
            this.mnuSep2.Name = "mnuSep2";
            // 
            // mnuExit
            // 
            this.mnuExit.Name = "mnuExit";
            this.mnuExit.Text = "E&xit";
            this.mnuExit.Click += new System.EventHandler(this.Exit_Click);
            // 
            // mnuEdit
            // 
            this.mnuEdit.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuAdd,
            this.mnuDelete});
            this.mnuEdit.Name = "mnuEdit";
            this.mnuEdit.Text = "&Edit";
            // 
            // mnuAdd
            // 
            this.mnuAdd.Name = "mnuAdd";
            this.mnuAdd.Text = "&Add Student";
            this.mnuAdd.Click += new System.EventHandler(this.Add_Click);
            // 
            // mnuDelete
            // 
            this.mnuDelete.Name = "mnuDelete";
            this.mnuDelete.Text = "&Delete Student";
            this.mnuDelete.Click += new System.EventHandler(this.Delete_Click);
            // 
            // mnuTools
            // 
            this.mnuTools.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuFont,
            this.mnuColor});
            this.mnuTools.Name = "mnuTools";
            this.mnuTools.Text = "&Tools";
            // 
            // mnuFont
            // 
            this.mnuFont.Name = "mnuFont";
            this.mnuFont.Text = "Notes &Font...";
            this.mnuFont.Click += new System.EventHandler(this.Font_Click);
            // 
            // mnuColor
            // 
            this.mnuColor.Name = "mnuColor";
            this.mnuColor.Text = "Grid &Color...";
            this.mnuColor.Click += new System.EventHandler(this.Color_Click);
            // 
            // mnuHelp
            // 
            this.mnuHelp.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuAbout});
            this.mnuHelp.Name = "mnuHelp";
            this.mnuHelp.Text = "&Help";
            // 
            // mnuAbout
            // 
            this.mnuAbout.Name = "mnuAbout";
            this.mnuAbout.Text = "&About";
            this.mnuAbout.Click += new System.EventHandler(this.About_Click);
            // 
            // toolStrip1
            // 
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbImport,
            this.tsbExport,
            this.tsSep1,
            this.tsbAdd,
            this.tsbDelete,
            this.tsSep2,
            this.tsbPrintPreview});
            this.toolStrip1.Location = new System.Drawing.Point(0, 24);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(940, 25);
            this.toolStrip1.Text = "toolStrip1";
            // 
            // tsbImport
            // 
            this.tsbImport.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbImport.Name = "tsbImport";
            this.tsbImport.Text = "Import";
            this.tsbImport.ToolTipText = "Import students from a CSV file";
            this.tsbImport.Click += new System.EventHandler(this.Import_Click);
            // 
            // tsbExport
            // 
            this.tsbExport.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbExport.Name = "tsbExport";
            this.tsbExport.Text = "Export";
            this.tsbExport.ToolTipText = "Export the list to a CSV file";
            this.tsbExport.Click += new System.EventHandler(this.Export_Click);
            // 
            // tsSep1
            // 
            this.tsSep1.Name = "tsSep1";
            // 
            // tsbAdd
            // 
            this.tsbAdd.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbAdd.Name = "tsbAdd";
            this.tsbAdd.Text = "Add";
            this.tsbAdd.ToolTipText = "Add a new student";
            this.tsbAdd.Click += new System.EventHandler(this.Add_Click);
            // 
            // tsbDelete
            // 
            this.tsbDelete.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbDelete.Name = "tsbDelete";
            this.tsbDelete.Text = "Delete";
            this.tsbDelete.ToolTipText = "Delete the selected student";
            this.tsbDelete.Click += new System.EventHandler(this.Delete_Click);
            // 
            // tsSep2
            // 
            this.tsSep2.Name = "tsSep2";
            // 
            // tsbPrintPreview
            // 
            this.tsbPrintPreview.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbPrintPreview.Name = "tsbPrintPreview";
            this.tsbPrintPreview.Text = "Print Preview";
            this.tsbPrintPreview.ToolTipText = "Preview the student report";
            this.tsbPrintPreview.Click += new System.EventHandler(this.PrintPreview_Click);
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblStatus,
            this.lblRecords,
            this.progressImport,
            this.lblClock});
            this.statusStrip1.Location = new System.Drawing.Point(0, 578);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(940, 22);
            this.statusStrip1.TabIndex = 1;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // lblStatus
            // 
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Spring = true;
            this.lblStatus.Text = "Ready";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblRecords
            // 
            this.lblRecords.Name = "lblRecords";
            this.lblRecords.Text = "records: 0";
            // 
            // progressImport
            // 
            this.progressImport.Name = "progressImport";
            this.progressImport.Size = new System.Drawing.Size(120, 16);
            this.progressImport.Visible = false;
            // 
            // lblClock
            // 
            this.lblClock.Name = "lblClock";
            this.lblClock.Text = "00:00:00";
            // 
            // tabMain
            // 
            this.tabMain.Controls.Add(this.tabData);
            this.tabMain.Controls.Add(this.tabPreferences);
            this.tabMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabMain.Location = new System.Drawing.Point(0, 49);
            this.tabMain.Name = "tabMain";
            this.tabMain.Size = new System.Drawing.Size(940, 529);
            this.tabMain.TabIndex = 2;
            // 
            // tabData
            // 
            this.tabData.Controls.Add(this.splitMain);
            this.tabData.Controls.Add(this.pnlFilter);
            this.tabData.Location = new System.Drawing.Point(4, 22);
            this.tabData.Name = "tabData";
            this.tabData.Padding = new System.Windows.Forms.Padding(3);
            this.tabData.Size = new System.Drawing.Size(932, 503);
            this.tabData.TabIndex = 0;
            this.tabData.Text = "Data";
            this.tabData.UseVisualStyleBackColor = true;
            // 
            // tabPreferences
            // 
            this.tabPreferences.Controls.Add(this.grpAppearance);
            this.tabPreferences.Controls.Add(this.grpBehavior);
            this.tabPreferences.Location = new System.Drawing.Point(4, 22);
            this.tabPreferences.Name = "tabPreferences";
            this.tabPreferences.Padding = new System.Windows.Forms.Padding(3);
            this.tabPreferences.Size = new System.Drawing.Size(932, 503);
            this.tabPreferences.TabIndex = 1;
            this.tabPreferences.Text = "Preferences";
            this.tabPreferences.UseVisualStyleBackColor = true;
            // 
            // splitMain
            // 
            this.splitMain.Panel1.Controls.Add(this.dgvStudents);
            this.splitMain.Panel1.Controls.Add(this.bindingNavigator1);
            this.splitMain.Panel2.Controls.Add(this.grpDetail);
            this.splitMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitMain.Location = new System.Drawing.Point(3, 43);
            this.splitMain.Name = "splitMain";
            this.splitMain.Size = new System.Drawing.Size(926, 457);
            this.splitMain.SplitterDistance = 560;
            // 
            // pnlFilter
            // 
            this.pnlFilter.Controls.Add(this.lblSearch);
            this.pnlFilter.Controls.Add(this.txtSearch);
            this.pnlFilter.Controls.Add(this.lblDeptFilter);
            this.pnlFilter.Controls.Add(this.cmbDeptFilter);
            this.pnlFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFilter.Location = new System.Drawing.Point(3, 3);
            this.pnlFilter.Name = "pnlFilter";
            this.pnlFilter.Size = new System.Drawing.Size(926, 40);
            this.pnlFilter.TabIndex = 0;
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.Location = new System.Drawing.Point(8, 12);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.TabIndex = 0;
            this.lblSearch.Text = "Search name:";
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(85, 9);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(200, 20);
            this.txtSearch.TabIndex = 1;
            this.txtSearch.TextChanged += new System.EventHandler(this.Filter_Changed);
            // 
            // lblDeptFilter
            // 
            this.lblDeptFilter.AutoSize = true;
            this.lblDeptFilter.Location = new System.Drawing.Point(310, 12);
            this.lblDeptFilter.Name = "lblDeptFilter";
            this.lblDeptFilter.TabIndex = 2;
            this.lblDeptFilter.Text = "Department:";
            // 
            // cmbDeptFilter
            // 
            this.cmbDeptFilter.Items.AddRange(new object[] {
            "All",
            "CENG",
            "EENG",
            "MENG",
            "IENG"});
            this.cmbDeptFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDeptFilter.FormattingEnabled = true;
            this.cmbDeptFilter.Location = new System.Drawing.Point(385, 9);
            this.cmbDeptFilter.Name = "cmbDeptFilter";
            this.cmbDeptFilter.Size = new System.Drawing.Size(160, 21);
            this.cmbDeptFilter.TabIndex = 3;
            this.cmbDeptFilter.SelectedIndexChanged += new System.EventHandler(this.Filter_Changed);
            // 
            // dgvStudents
            // 
            this.dgvStudents.AllowUserToAddRows = false;
            this.dgvStudents.AllowUserToDeleteRows = false;
            this.dgvStudents.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvStudents.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvStudents.ContextMenuStrip = this.ctxGrid;
            this.dgvStudents.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvStudents.Location = new System.Drawing.Point(0, 25);
            this.dgvStudents.MultiSelect = false;
            this.dgvStudents.Name = "dgvStudents";
            this.dgvStudents.ReadOnly = true;
            this.dgvStudents.RowHeadersVisible = false;
            this.dgvStudents.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvStudents.Size = new System.Drawing.Size(560, 432);
            this.dgvStudents.TabIndex = 0;
            // 
            // bindingNavigator1
            // 
            this.bindingNavigator1.Location = new System.Drawing.Point(0, 0);
            this.bindingNavigator1.Name = "bindingNavigator1";
            this.bindingNavigator1.Size = new System.Drawing.Size(560, 25);
            this.bindingNavigator1.TabIndex = 1;
            this.bindingNavigator1.Text = "bindingNavigator1";
            // 
            // grpDetail
            // 
            this.grpDetail.Controls.Add(this.lblName);
            this.grpDetail.Controls.Add(this.txtName);
            this.grpDetail.Controls.Add(this.lblDept);
            this.grpDetail.Controls.Add(this.cmbDept);
            this.grpDetail.Controls.Add(this.lblGpa);
            this.grpDetail.Controls.Add(this.txtGpa);
            this.grpDetail.Controls.Add(this.lblLevel);
            this.grpDetail.Controls.Add(this.numLevel);
            this.grpDetail.Controls.Add(this.lblEnrolled);
            this.grpDetail.Controls.Add(this.dtpEnrolled);
            this.grpDetail.Controls.Add(this.lblNotes);
            this.grpDetail.Controls.Add(this.txtNotes);
            this.grpDetail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpDetail.Location = new System.Drawing.Point(0, 0);
            this.grpDetail.Name = "grpDetail";
            this.grpDetail.Size = new System.Drawing.Size(362, 457);
            this.grpDetail.TabIndex = 0;
            this.grpDetail.Text = "Student Detail";
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(15, 33);
            this.lblName.Name = "lblName";
            this.lblName.TabIndex = 0;
            this.lblName.Text = "Name:";
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(100, 30);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(230, 20);
            this.txtName.TabIndex = 1;
            this.txtName.Validating += new System.ComponentModel.CancelEventHandler(this.txtName_Validating);
            // 
            // lblDept
            // 
            this.lblDept.AutoSize = true;
            this.lblDept.Location = new System.Drawing.Point(15, 68);
            this.lblDept.Name = "lblDept";
            this.lblDept.TabIndex = 2;
            this.lblDept.Text = "Department:";
            // 
            // cmbDept
            // 
            this.cmbDept.Items.AddRange(new object[] {
            "CENG",
            "EENG",
            "MENG",
            "IENG"});
            this.cmbDept.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDept.FormattingEnabled = true;
            this.cmbDept.Location = new System.Drawing.Point(100, 65);
            this.cmbDept.Name = "cmbDept";
            this.cmbDept.Size = new System.Drawing.Size(120, 21);
            this.cmbDept.TabIndex = 3;
            // 
            // lblGpa
            // 
            this.lblGpa.AutoSize = true;
            this.lblGpa.Location = new System.Drawing.Point(15, 103);
            this.lblGpa.Name = "lblGpa";
            this.lblGpa.TabIndex = 4;
            this.lblGpa.Text = "GPA:";
            // 
            // txtGpa
            // 
            this.txtGpa.Location = new System.Drawing.Point(100, 100);
            this.txtGpa.Name = "txtGpa";
            this.txtGpa.Size = new System.Drawing.Size(80, 20);
            this.txtGpa.TabIndex = 5;
            this.txtGpa.Validating += new System.ComponentModel.CancelEventHandler(this.txtGpa_Validating);
            // 
            // lblLevel
            // 
            this.lblLevel.AutoSize = true;
            this.lblLevel.Location = new System.Drawing.Point(15, 138);
            this.lblLevel.Name = "lblLevel";
            this.lblLevel.TabIndex = 6;
            this.lblLevel.Text = "Level:";
            // 
            // numLevel
            // 
            this.numLevel.Location = new System.Drawing.Point(100, 136);
            this.numLevel.Maximum = new decimal(new int[] { 4, 0, 0, 0});
            this.numLevel.Minimum = new decimal(new int[] { 1, 0, 0, 0});
            this.numLevel.Name = "numLevel";
            this.numLevel.Size = new System.Drawing.Size(60, 20);
            this.numLevel.TabIndex = 7;
            this.numLevel.Value = new decimal(new int[] { 1, 0, 0, 0});
            // 
            // lblEnrolled
            // 
            this.lblEnrolled.AutoSize = true;
            this.lblEnrolled.Location = new System.Drawing.Point(15, 173);
            this.lblEnrolled.Name = "lblEnrolled";
            this.lblEnrolled.TabIndex = 8;
            this.lblEnrolled.Text = "Enrolled:";
            // 
            // dtpEnrolled
            // 
            this.dtpEnrolled.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpEnrolled.Location = new System.Drawing.Point(100, 170);
            this.dtpEnrolled.Name = "dtpEnrolled";
            this.dtpEnrolled.Size = new System.Drawing.Size(120, 20);
            this.dtpEnrolled.TabIndex = 9;
            // 
            // lblNotes
            // 
            this.lblNotes.AutoSize = true;
            this.lblNotes.Location = new System.Drawing.Point(15, 208);
            this.lblNotes.Name = "lblNotes";
            this.lblNotes.TabIndex = 10;
            this.lblNotes.Text = "Notes:";
            // 
            // txtNotes
            // 
            this.txtNotes.Location = new System.Drawing.Point(100, 205);
            this.txtNotes.Multiline = true;
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtNotes.Size = new System.Drawing.Size(230, 120);
            this.txtNotes.TabIndex = 11;
            // 
            // grpAppearance
            // 
            this.grpAppearance.Controls.Add(this.btnFont);
            this.grpAppearance.Controls.Add(this.lblFontSample);
            this.grpAppearance.Controls.Add(this.btnColor);
            this.grpAppearance.Controls.Add(this.pnlColorSample);
            this.grpAppearance.Location = new System.Drawing.Point(15, 15);
            this.grpAppearance.Name = "grpAppearance";
            this.grpAppearance.Size = new System.Drawing.Size(400, 130);
            this.grpAppearance.TabIndex = 0;
            this.grpAppearance.Text = "Appearance";
            // 
            // btnFont
            // 
            this.btnFont.Location = new System.Drawing.Point(15, 28);
            this.btnFont.Name = "btnFont";
            this.btnFont.Size = new System.Drawing.Size(150, 30);
            this.btnFont.TabIndex = 0;
            this.btnFont.Text = "Notes Font...";
            this.btnFont.UseVisualStyleBackColor = true;
            this.btnFont.Click += new System.EventHandler(this.Font_Click);
            // 
            // lblFontSample
            // 
            this.lblFontSample.AutoSize = true;
            this.lblFontSample.Location = new System.Drawing.Point(180, 36);
            this.lblFontSample.Name = "lblFontSample";
            this.lblFontSample.TabIndex = 1;
            this.lblFontSample.Text = "Microsoft Sans Serif, 8.25pt";
            // 
            // btnColor
            // 
            this.btnColor.Location = new System.Drawing.Point(15, 75);
            this.btnColor.Name = "btnColor";
            this.btnColor.Size = new System.Drawing.Size(150, 30);
            this.btnColor.TabIndex = 2;
            this.btnColor.Text = "Grid Color...";
            this.btnColor.UseVisualStyleBackColor = true;
            this.btnColor.Click += new System.EventHandler(this.Color_Click);
            // 
            // pnlColorSample
            // 
            this.pnlColorSample.BackColor = System.Drawing.Color.White;
            this.pnlColorSample.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlColorSample.Location = new System.Drawing.Point(180, 78);
            this.pnlColorSample.Name = "pnlColorSample";
            this.pnlColorSample.Size = new System.Drawing.Size(60, 24);
            this.pnlColorSample.TabIndex = 3;
            // 
            // grpBehavior
            // 
            this.grpBehavior.Controls.Add(this.chkMinimizeToTray);
            this.grpBehavior.Location = new System.Drawing.Point(15, 160);
            this.grpBehavior.Name = "grpBehavior";
            this.grpBehavior.Size = new System.Drawing.Size(400, 70);
            this.grpBehavior.TabIndex = 1;
            this.grpBehavior.Text = "Behavior";
            // 
            // chkMinimizeToTray
            // 
            this.chkMinimizeToTray.AutoSize = true;
            this.chkMinimizeToTray.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkMinimizeToTray.Checked = true;
            this.chkMinimizeToTray.Location = new System.Drawing.Point(15, 30);
            this.chkMinimizeToTray.Name = "chkMinimizeToTray";
            this.chkMinimizeToTray.TabIndex = 0;
            this.chkMinimizeToTray.Text = "Minimize to the system tray";
            this.chkMinimizeToTray.UseVisualStyleBackColor = true;
            // 
            // ctxGrid
            // 
            this.ctxGrid.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ctxAdd,
            this.ctxDelete,
            this.ctxPrintPreview});
            this.ctxGrid.Size = new System.Drawing.Size(160, 70);
            this.ctxGrid.Opening += new System.ComponentModel.CancelEventHandler(this.ctxGrid_Opening);
            // 
            // ctxAdd
            // 
            this.ctxAdd.Name = "ctxAdd";
            this.ctxAdd.Text = "Add Student";
            this.ctxAdd.Click += new System.EventHandler(this.Add_Click);
            // 
            // ctxDelete
            // 
            this.ctxDelete.Name = "ctxDelete";
            this.ctxDelete.Text = "Delete Student";
            this.ctxDelete.Click += new System.EventHandler(this.Delete_Click);
            // 
            // ctxPrintPreview
            // 
            this.ctxPrintPreview.Name = "ctxPrintPreview";
            this.ctxPrintPreview.Text = "Print Preview...";
            this.ctxPrintPreview.Click += new System.EventHandler(this.PrintPreview_Click);
            // 
            // ctxTray
            // 
            this.ctxTray.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.trayOpen,
            this.trayExit});
            this.ctxTray.Size = new System.Drawing.Size(110, 48);
            // 
            // trayOpen
            // 
            this.trayOpen.Name = "trayOpen";
            this.trayOpen.Text = "Open";
            this.trayOpen.Click += new System.EventHandler(this.trayOpen_Click);
            // 
            // trayExit
            // 
            this.trayExit.Name = "trayExit";
            this.trayExit.Text = "Exit";
            this.trayExit.Click += new System.EventHandler(this.Exit_Click);
            // 
            // bindingSource1
            // 
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // toolTip1
            // 
            // 
            // timerClock
            // 
            this.timerClock.Interval = 1000;
            this.timerClock.Tick += new System.EventHandler(this.timerClock_Tick);
            // 
            // bgwImport
            // 
            this.bgwImport.WorkerReportsProgress = true;
            this.bgwImport.DoWork += new System.ComponentModel.DoWorkEventHandler(this.bgwImport_DoWork);
            this.bgwImport.ProgressChanged += new System.ComponentModel.ProgressChangedEventHandler(this.bgwImport_ProgressChanged);
            this.bgwImport.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.bgwImport_RunWorkerCompleted);
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.Filter = "CSV files (*.csv)|*.csv";
            this.openFileDialog1.Title = "Import students";
            // 
            // saveFileDialog1
            // 
            this.saveFileDialog1.DefaultExt = "csv";
            this.saveFileDialog1.FileName = "students.csv";
            this.saveFileDialog1.Filter = "CSV files (*.csv)|*.csv";
            this.saveFileDialog1.Title = "Export students";
            // 
            // fontDialog1
            // 
            // 
            // colorDialog1
            // 
            // 
            // printDocument1
            // 
            this.printDocument1.DocumentName = "Student Report";
            this.printDocument1.BeginPrint += new System.Drawing.Printing.PrintEventHandler(this.printDocument1_BeginPrint);
            this.printDocument1.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.printDocument1_PrintPage);
            // 
            // printPreviewDialog1
            // 
            this.printPreviewDialog1.ClientSize = new System.Drawing.Size(800, 600);
            this.printPreviewDialog1.Document = this.printDocument1;
            this.printPreviewDialog1.Enabled = true;
            // 
            // notifyIcon1
            // 
            this.notifyIcon1.ContextMenuStrip = this.ctxTray;
            this.notifyIcon1.Text = "Student Affairs Workstation";
            this.notifyIcon1.DoubleClick += new System.EventHandler(this.trayOpen_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(940, 600);
            this.Controls.Add(this.tabMain);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "KBU Student Affairs Workstation";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.Resize += new System.EventHandler(this.Form1_Resize);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStudents)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingNavigator1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numLevel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.tabMain.ResumeLayout(false);
            this.tabMain.PerformLayout();
            this.tabData.ResumeLayout(false);
            this.tabData.PerformLayout();
            this.tabPreferences.ResumeLayout(false);
            this.tabPreferences.PerformLayout();
            this.splitMain.Panel1.ResumeLayout(false);
            this.splitMain.Panel1.PerformLayout();
            this.splitMain.Panel2.ResumeLayout(false);
            this.splitMain.Panel2.PerformLayout();
            this.splitMain.ResumeLayout(false);
            this.pnlFilter.ResumeLayout(false);
            this.pnlFilter.PerformLayout();
            this.grpDetail.ResumeLayout(false);
            this.grpDetail.PerformLayout();
            this.grpAppearance.ResumeLayout(false);
            this.grpAppearance.PerformLayout();
            this.grpBehavior.ResumeLayout(false);
            this.grpBehavior.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem mnuFile;
        private System.Windows.Forms.ToolStripMenuItem mnuImport;
        private System.Windows.Forms.ToolStripMenuItem mnuExport;
        private System.Windows.Forms.ToolStripSeparator mnuSep1;
        private System.Windows.Forms.ToolStripMenuItem mnuPrintPreview;
        private System.Windows.Forms.ToolStripSeparator mnuSep2;
        private System.Windows.Forms.ToolStripMenuItem mnuExit;
        private System.Windows.Forms.ToolStripMenuItem mnuEdit;
        private System.Windows.Forms.ToolStripMenuItem mnuAdd;
        private System.Windows.Forms.ToolStripMenuItem mnuDelete;
        private System.Windows.Forms.ToolStripMenuItem mnuTools;
        private System.Windows.Forms.ToolStripMenuItem mnuFont;
        private System.Windows.Forms.ToolStripMenuItem mnuColor;
        private System.Windows.Forms.ToolStripMenuItem mnuHelp;
        private System.Windows.Forms.ToolStripMenuItem mnuAbout;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton tsbImport;
        private System.Windows.Forms.ToolStripButton tsbExport;
        private System.Windows.Forms.ToolStripSeparator tsSep1;
        private System.Windows.Forms.ToolStripButton tsbAdd;
        private System.Windows.Forms.ToolStripButton tsbDelete;
        private System.Windows.Forms.ToolStripSeparator tsSep2;
        private System.Windows.Forms.ToolStripButton tsbPrintPreview;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel lblStatus;
        private System.Windows.Forms.ToolStripStatusLabel lblRecords;
        private System.Windows.Forms.ToolStripProgressBar progressImport;
        private System.Windows.Forms.ToolStripStatusLabel lblClock;
        private System.Windows.Forms.TabControl tabMain;
        private System.Windows.Forms.TabPage tabData;
        private System.Windows.Forms.TabPage tabPreferences;
        private System.Windows.Forms.SplitContainer splitMain;
        private System.Windows.Forms.Panel pnlFilter;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblDeptFilter;
        private System.Windows.Forms.ComboBox cmbDeptFilter;
        private System.Windows.Forms.DataGridView dgvStudents;
        private System.Windows.Forms.BindingNavigator bindingNavigator1;
        private System.Windows.Forms.GroupBox grpDetail;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblDept;
        private System.Windows.Forms.ComboBox cmbDept;
        private System.Windows.Forms.Label lblGpa;
        private System.Windows.Forms.TextBox txtGpa;
        private System.Windows.Forms.Label lblLevel;
        private System.Windows.Forms.NumericUpDown numLevel;
        private System.Windows.Forms.Label lblEnrolled;
        private System.Windows.Forms.DateTimePicker dtpEnrolled;
        private System.Windows.Forms.Label lblNotes;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.GroupBox grpAppearance;
        private System.Windows.Forms.Button btnFont;
        private System.Windows.Forms.Label lblFontSample;
        private System.Windows.Forms.Button btnColor;
        private System.Windows.Forms.Panel pnlColorSample;
        private System.Windows.Forms.GroupBox grpBehavior;
        private System.Windows.Forms.CheckBox chkMinimizeToTray;
        private System.Windows.Forms.ContextMenuStrip ctxGrid;
        private System.Windows.Forms.ToolStripMenuItem ctxAdd;
        private System.Windows.Forms.ToolStripMenuItem ctxDelete;
        private System.Windows.Forms.ToolStripMenuItem ctxPrintPreview;
        private System.Windows.Forms.ContextMenuStrip ctxTray;
        private System.Windows.Forms.ToolStripMenuItem trayOpen;
        private System.Windows.Forms.ToolStripMenuItem trayExit;
        private System.Windows.Forms.BindingSource bindingSource1;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.Timer timerClock;
        private System.ComponentModel.BackgroundWorker bgwImport;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
        private System.Windows.Forms.FontDialog fontDialog1;
        private System.Windows.Forms.ColorDialog colorDialog1;
        private System.Drawing.Printing.PrintDocument printDocument1;
        private System.Windows.Forms.PrintPreviewDialog printPreviewDialog1;
        private System.Windows.Forms.NotifyIcon notifyIcon1;
    }
}

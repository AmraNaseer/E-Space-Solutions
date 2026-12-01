namespace WindowsFormsApplication1
{
    partial class Form_Trip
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form_Trip));
            this.Panel1 = new System.Windows.Forms.Panel();
            this.Label3 = new System.Windows.Forms.Label();
            this.Label5 = new System.Windows.Forms.Label();
            this.pictureBox5 = new System.Windows.Forms.PictureBox();
            this.LinkLabel_Exit = new System.Windows.Forms.LinkLabel();
            this.Label16 = new System.Windows.Forms.Label();
            this.Label1 = new System.Windows.Forms.Label();
            this.Panel3 = new System.Windows.Forms.Panel();
            this.DateTimePicker_RDate = new System.Windows.Forms.DateTimePicker();
            this.DateTimePicker_LDate = new System.Windows.Forms.DateTimePicker();
            this.ComboBox_Jet_Unique_Code = new System.Windows.Forms.ComboBox();
            this.eJetBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.eSpace_SolutionsDataSet = new WindowsFormsApplication1.ESpace_SolutionsDataSet();
            this.Button_Col_Save = new System.Windows.Forms.Button();
            this.TextBox_TripID = new System.Windows.Forms.TextBox();
            this.Label13 = new System.Windows.Forms.Label();
            this.Label11 = new System.Windows.Forms.Label();
            this.Label8 = new System.Windows.Forms.Label();
            this.Label6 = new System.Windows.Forms.Label();
            this.DataGridView1 = new System.Windows.Forms.DataGridView();
            this.tripIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.launchDateDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.returnDateDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.jetUniqueCodeDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tripBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.Label2 = new System.Windows.Forms.Label();
            this.tripTableAdapter = new WindowsFormsApplication1.ESpace_SolutionsDataSetTableAdapters.TripTableAdapter();
            this.e_JetTableAdapter = new WindowsFormsApplication1.ESpace_SolutionsDataSetTableAdapters.E_JetTableAdapter();
            this.Panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).BeginInit();
            this.Panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.eJetBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.eSpace_SolutionsDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tripBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // Panel1
            // 
            this.Panel1.BackColor = System.Drawing.Color.Teal;
            this.Panel1.Controls.Add(this.Label3);
            this.Panel1.Controls.Add(this.Label5);
            this.Panel1.Controls.Add(this.pictureBox5);
            this.Panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.Panel1.Location = new System.Drawing.Point(0, 0);
            this.Panel1.Name = "Panel1";
            this.Panel1.Size = new System.Drawing.Size(1321, 124);
            this.Panel1.TabIndex = 32;
            // 
            // Label3
            // 
            this.Label3.AutoSize = true;
            this.Label3.Font = new System.Drawing.Font("Segoe Marker", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label3.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.Label3.Location = new System.Drawing.Point(1078, 18);
            this.Label3.Name = "Label3";
            this.Label3.Size = new System.Drawing.Size(181, 92);
            this.Label3.TabIndex = 27;
            this.Label3.Text = "Data Entry\r\nOperator\r\n";
            // 
            // Label5
            // 
            this.Label5.AutoSize = true;
            this.Label5.Font = new System.Drawing.Font("Script MT Bold", 21.9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label5.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.Label5.Location = new System.Drawing.Point(444, 9);
            this.Label5.Name = "Label5";
            this.Label5.Size = new System.Drawing.Size(562, 88);
            this.Label5.TabIndex = 24;
            this.Label5.Text = "E-Space Solutions";
            // 
            // pictureBox5
            // 
            this.pictureBox5.Image = global::WindowsFormsApplication1.Properties.Resources.app;
            this.pictureBox5.Location = new System.Drawing.Point(236, -128);
            this.pictureBox5.Name = "pictureBox5";
            this.pictureBox5.Size = new System.Drawing.Size(263, 385);
            this.pictureBox5.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox5.TabIndex = 23;
            this.pictureBox5.TabStop = false;
            // 
            // LinkLabel_Exit
            // 
            this.LinkLabel_Exit.AutoSize = true;
            this.LinkLabel_Exit.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LinkLabel_Exit.LinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.LinkLabel_Exit.Location = new System.Drawing.Point(1198, 151);
            this.LinkLabel_Exit.Name = "LinkLabel_Exit";
            this.LinkLabel_Exit.Size = new System.Drawing.Size(92, 46);
            this.LinkLabel_Exit.TabIndex = 36;
            this.LinkLabel_Exit.TabStop = true;
            this.LinkLabel_Exit.Text = "Exit";
            this.LinkLabel_Exit.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.LinkLabel_Exit_LinkClicked);
            // 
            // Label16
            // 
            this.Label16.AutoSize = true;
            this.Label16.Font = new System.Drawing.Font("Times New Roman", 11.1F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label16.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.Label16.Location = new System.Drawing.Point(60, 185);
            this.Label16.Name = "Label16";
            this.Label16.Size = new System.Drawing.Size(170, 43);
            this.Label16.TabIndex = 35;
            this.Label16.Text = "New Trip";
            // 
            // Label1
            // 
            this.Label1.AutoSize = true;
            this.Label1.Font = new System.Drawing.Font("MS UI Gothic", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label1.ForeColor = System.Drawing.Color.Teal;
            this.Label1.Location = new System.Drawing.Point(540, 136);
            this.Label1.Name = "Label1";
            this.Label1.Size = new System.Drawing.Size(208, 80);
            this.Label1.TabIndex = 34;
            this.Label1.Text = "Trips";
            // 
            // Panel3
            // 
            this.Panel3.BackColor = System.Drawing.SystemColors.ControlLight;
            this.Panel3.Controls.Add(this.DateTimePicker_RDate);
            this.Panel3.Controls.Add(this.DateTimePicker_LDate);
            this.Panel3.Controls.Add(this.ComboBox_Jet_Unique_Code);
            this.Panel3.Controls.Add(this.Button_Col_Save);
            this.Panel3.Controls.Add(this.TextBox_TripID);
            this.Panel3.Controls.Add(this.Label13);
            this.Panel3.Controls.Add(this.Label11);
            this.Panel3.Controls.Add(this.Label8);
            this.Panel3.Controls.Add(this.Label6);
            this.Panel3.Location = new System.Drawing.Point(46, 231);
            this.Panel3.Name = "Panel3";
            this.Panel3.Size = new System.Drawing.Size(1237, 641);
            this.Panel3.TabIndex = 33;
            // 
            // DateTimePicker_RDate
            // 
            this.DateTimePicker_RDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.900001F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DateTimePicker_RDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.DateTimePicker_RDate.Location = new System.Drawing.Point(313, 392);
            this.DateTimePicker_RDate.Name = "DateTimePicker_RDate";
            this.DateTimePicker_RDate.Size = new System.Drawing.Size(233, 45);
            this.DateTimePicker_RDate.TabIndex = 26;
            // 
            // DateTimePicker_LDate
            // 
            this.DateTimePicker_LDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.900001F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DateTimePicker_LDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.DateTimePicker_LDate.Location = new System.Drawing.Point(325, 295);
            this.DateTimePicker_LDate.Name = "DateTimePicker_LDate";
            this.DateTimePicker_LDate.Size = new System.Drawing.Size(233, 45);
            this.DateTimePicker_LDate.TabIndex = 25;
            // 
            // ComboBox_Jet_Unique_Code
            // 
            this.ComboBox_Jet_Unique_Code.DataSource = this.eJetBindingSource;
            this.ComboBox_Jet_Unique_Code.DisplayMember = "Jet_Unique_Code";
            this.ComboBox_Jet_Unique_Code.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ComboBox_Jet_Unique_Code.FormattingEnabled = true;
            this.ComboBox_Jet_Unique_Code.Location = new System.Drawing.Point(376, 191);
            this.ComboBox_Jet_Unique_Code.Name = "ComboBox_Jet_Unique_Code";
            this.ComboBox_Jet_Unique_Code.Size = new System.Drawing.Size(278, 44);
            this.ComboBox_Jet_Unique_Code.TabIndex = 24;
            this.ComboBox_Jet_Unique_Code.ValueMember = "Jet_Unique_Code";
            // 
            // eJetBindingSource
            // 
            this.eJetBindingSource.DataMember = "E_Jet";
            this.eJetBindingSource.DataSource = this.eSpace_SolutionsDataSet;
            // 
            // eSpace_SolutionsDataSet
            // 
            this.eSpace_SolutionsDataSet.DataSetName = "ESpace_SolutionsDataSet";
            this.eSpace_SolutionsDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // Button_Col_Save
            // 
            this.Button_Col_Save.BackColor = System.Drawing.Color.DarkCyan;
            this.Button_Col_Save.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.Button_Col_Save.Font = new System.Drawing.Font("Modern No. 20", 9.900001F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Button_Col_Save.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.Button_Col_Save.Location = new System.Drawing.Point(974, 510);
            this.Button_Col_Save.Name = "Button_Col_Save";
            this.Button_Col_Save.Size = new System.Drawing.Size(195, 76);
            this.Button_Col_Save.TabIndex = 16;
            this.Button_Col_Save.Text = "Save";
            this.Button_Col_Save.UseVisualStyleBackColor = false;
            this.Button_Col_Save.Click += new System.EventHandler(this.Button_Col_Save_Click);
            // 
            // TextBox_TripID
            // 
            this.TextBox_TripID.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.900001F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TextBox_TripID.Location = new System.Drawing.Point(253, 104);
            this.TextBox_TripID.Name = "TextBox_TripID";
            this.TextBox_TripID.Size = new System.Drawing.Size(401, 45);
            this.TextBox_TripID.TabIndex = 13;
            // 
            // Label13
            // 
            this.Label13.AutoSize = true;
            this.Label13.Font = new System.Drawing.Font("Times New Roman", 9.900001F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label13.Location = new System.Drawing.Point(76, 295);
            this.Label13.Name = "Label13";
            this.Label13.Size = new System.Drawing.Size(226, 38);
            this.Label13.TabIndex = 10;
            this.Label13.Text = "Launch Date :";
            // 
            // Label11
            // 
            this.Label11.AutoSize = true;
            this.Label11.Font = new System.Drawing.Font("Times New Roman", 9.900001F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label11.Location = new System.Drawing.Point(76, 392);
            this.Label11.Name = "Label11";
            this.Label11.Size = new System.Drawing.Size(218, 38);
            this.Label11.TabIndex = 8;
            this.Label11.Text = "Return Date :";
            // 
            // Label8
            // 
            this.Label8.AutoSize = true;
            this.Label8.Font = new System.Drawing.Font("Times New Roman", 9.900001F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label8.Location = new System.Drawing.Point(76, 192);
            this.Label8.Name = "Label8";
            this.Label8.Size = new System.Drawing.Size(280, 38);
            this.Label8.TabIndex = 5;
            this.Label8.Text = "Jet Unique Code :";
            // 
            // Label6
            // 
            this.Label6.AutoSize = true;
            this.Label6.Font = new System.Drawing.Font("Times New Roman", 9.900001F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label6.Location = new System.Drawing.Point(76, 101);
            this.Label6.Name = "Label6";
            this.Label6.Size = new System.Drawing.Size(147, 38);
            this.Label6.TabIndex = 2;
            this.Label6.Text = "Trip ID :";
            // 
            // DataGridView1
            // 
            this.DataGridView1.AllowUserToAddRows = false;
            this.DataGridView1.AllowUserToDeleteRows = false;
            this.DataGridView1.AutoGenerateColumns = false;
            this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.tripIDDataGridViewTextBoxColumn,
            this.launchDateDataGridViewTextBoxColumn,
            this.returnDateDataGridViewTextBoxColumn,
            this.jetUniqueCodeDataGridViewTextBoxColumn});
            this.DataGridView1.DataSource = this.tripBindingSource;
            this.DataGridView1.Location = new System.Drawing.Point(46, 988);
            this.DataGridView1.Name = "DataGridView1";
            this.DataGridView1.ReadOnly = true;
            this.DataGridView1.RowTemplate.Height = 40;
            this.DataGridView1.Size = new System.Drawing.Size(1237, 557);
            this.DataGridView1.TabIndex = 38;
            // 
            // tripIDDataGridViewTextBoxColumn
            // 
            this.tripIDDataGridViewTextBoxColumn.DataPropertyName = "Trip_ID";
            this.tripIDDataGridViewTextBoxColumn.HeaderText = "Trip_ID";
            this.tripIDDataGridViewTextBoxColumn.Name = "tripIDDataGridViewTextBoxColumn";
            this.tripIDDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // launchDateDataGridViewTextBoxColumn
            // 
            this.launchDateDataGridViewTextBoxColumn.DataPropertyName = "Launch_Date";
            this.launchDateDataGridViewTextBoxColumn.HeaderText = "Launch_Date";
            this.launchDateDataGridViewTextBoxColumn.Name = "launchDateDataGridViewTextBoxColumn";
            this.launchDateDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // returnDateDataGridViewTextBoxColumn
            // 
            this.returnDateDataGridViewTextBoxColumn.DataPropertyName = "Return_Date";
            this.returnDateDataGridViewTextBoxColumn.HeaderText = "Return_Date";
            this.returnDateDataGridViewTextBoxColumn.Name = "returnDateDataGridViewTextBoxColumn";
            this.returnDateDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // jetUniqueCodeDataGridViewTextBoxColumn
            // 
            this.jetUniqueCodeDataGridViewTextBoxColumn.DataPropertyName = "Jet_Unique_Code";
            this.jetUniqueCodeDataGridViewTextBoxColumn.HeaderText = "Jet_Unique_Code";
            this.jetUniqueCodeDataGridViewTextBoxColumn.Name = "jetUniqueCodeDataGridViewTextBoxColumn";
            this.jetUniqueCodeDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // tripBindingSource
            // 
            this.tripBindingSource.DataMember = "Trip";
            this.tripBindingSource.DataSource = this.eSpace_SolutionsDataSet;
            // 
            // Label2
            // 
            this.Label2.AutoSize = true;
            this.Label2.Font = new System.Drawing.Font("Times New Roman", 11.1F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label2.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.Label2.Location = new System.Drawing.Point(49, 931);
            this.Label2.Name = "Label2";
            this.Label2.Size = new System.Drawing.Size(222, 43);
            this.Label2.TabIndex = 37;
            this.Label2.Text = "Trip History";
            // 
            // tripTableAdapter
            // 
            this.tripTableAdapter.ClearBeforeFill = true;
            // 
            // e_JetTableAdapter
            // 
            this.e_JetTableAdapter.ClearBeforeFill = true;
            // 
            // Form_Trip
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(16F, 31F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1321, 1584);
            this.Controls.Add(this.DataGridView1);
            this.Controls.Add(this.Label2);
            this.Controls.Add(this.LinkLabel_Exit);
            this.Controls.Add(this.Label16);
            this.Controls.Add(this.Label1);
            this.Controls.Add(this.Panel3);
            this.Controls.Add(this.Panel1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form_Trip";
            this.Text = "Trip";
            this.Load += new System.EventHandler(this.Form_Trip_Load);
            this.Panel1.ResumeLayout(false);
            this.Panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).EndInit();
            this.Panel3.ResumeLayout(false);
            this.Panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.eJetBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.eSpace_SolutionsDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tripBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        internal System.Windows.Forms.Panel Panel1;
        internal System.Windows.Forms.Label Label3;
        internal System.Windows.Forms.Label Label5;
        internal System.Windows.Forms.PictureBox pictureBox5;
        internal System.Windows.Forms.LinkLabel LinkLabel_Exit;
        internal System.Windows.Forms.Label Label16;
        internal System.Windows.Forms.Label Label1;
        internal System.Windows.Forms.Panel Panel3;
        internal System.Windows.Forms.DateTimePicker DateTimePicker_RDate;
        internal System.Windows.Forms.DateTimePicker DateTimePicker_LDate;
        internal System.Windows.Forms.ComboBox ComboBox_Jet_Unique_Code;
        internal System.Windows.Forms.Button Button_Col_Save;
        internal System.Windows.Forms.TextBox TextBox_TripID;
        internal System.Windows.Forms.Label Label13;
        internal System.Windows.Forms.Label Label11;
        internal System.Windows.Forms.Label Label8;
        internal System.Windows.Forms.Label Label6;
        internal System.Windows.Forms.DataGridView DataGridView1;
        internal System.Windows.Forms.Label Label2;
        private ESpace_SolutionsDataSet eSpace_SolutionsDataSet;
        private System.Windows.Forms.BindingSource tripBindingSource;
        private ESpace_SolutionsDataSetTableAdapters.TripTableAdapter tripTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn tripIDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn launchDateDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn returnDateDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn jetUniqueCodeDataGridViewTextBoxColumn;
        private System.Windows.Forms.BindingSource eJetBindingSource;
        private ESpace_SolutionsDataSetTableAdapters.E_JetTableAdapter e_JetTableAdapter;
    }
}
namespace WindowsFormsApplication1
{
    partial class Form_Houses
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form_Houses));
            this.Label1 = new System.Windows.Forms.Label();
            this.Panel1 = new System.Windows.Forms.Panel();
            this.Label3 = new System.Windows.Forms.Label();
            this.Label5 = new System.Windows.Forms.Label();
            this.pictureBox5 = new System.Windows.Forms.PictureBox();
            this.Panel3 = new System.Windows.Forms.Panel();
            this.TextBox_Colony_L_N = new System.Windows.Forms.TextBox();
            this.TextBox_No_Of_Rooms = new System.Windows.Forms.TextBox();
            this.Label16 = new System.Windows.Forms.Label();
            this.Button_Col_Save = new System.Windows.Forms.Button();
            this.TextBox_S_Feet = new System.Windows.Forms.TextBox();
            this.Label13 = new System.Windows.Forms.Label();
            this.Label8 = new System.Windows.Forms.Label();
            this.Label6 = new System.Windows.Forms.Label();
            this.Label2 = new System.Windows.Forms.Label();
            this.DataGridView_House = new System.Windows.Forms.DataGridView();
            this.colonyLotNoDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.noofRoomsDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.squareFeetDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnDelete = new System.Windows.Forms.DataGridViewButtonColumn();
            this.houseBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.eSpace_SolutionsDataSet = new WindowsFormsApplication1.ESpace_SolutionsDataSet();
            this.LinkLabel_Exit = new System.Windows.Forms.LinkLabel();
            this.houseTableAdapter = new WindowsFormsApplication1.ESpace_SolutionsDataSetTableAdapters.HouseTableAdapter();
            this.Panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).BeginInit();
            this.Panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DataGridView_House)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.houseBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.eSpace_SolutionsDataSet)).BeginInit();
            this.SuspendLayout();
            // 
            // Label1
            // 
            this.Label1.AutoSize = true;
            this.Label1.Font = new System.Drawing.Font("MS UI Gothic", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label1.ForeColor = System.Drawing.Color.Teal;
            this.Label1.Location = new System.Drawing.Point(417, 144);
            this.Label1.Name = "Label1";
            this.Label1.Size = new System.Drawing.Size(509, 80);
            this.Label1.TabIndex = 30;
            this.Label1.Text = "House Details";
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
            this.Panel1.Size = new System.Drawing.Size(1341, 124);
            this.Panel1.TabIndex = 31;
            // 
            // Label3
            // 
            this.Label3.AutoSize = true;
            this.Label3.Font = new System.Drawing.Font("Segoe Marker", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label3.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.Label3.Location = new System.Drawing.Point(1119, 9);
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
            // Panel3
            // 
            this.Panel3.BackColor = System.Drawing.SystemColors.ControlLight;
            this.Panel3.Controls.Add(this.TextBox_Colony_L_N);
            this.Panel3.Controls.Add(this.TextBox_No_Of_Rooms);
            this.Panel3.Controls.Add(this.Label16);
            this.Panel3.Controls.Add(this.Button_Col_Save);
            this.Panel3.Controls.Add(this.TextBox_S_Feet);
            this.Panel3.Controls.Add(this.Label13);
            this.Panel3.Controls.Add(this.Label8);
            this.Panel3.Controls.Add(this.Label6);
            this.Panel3.Location = new System.Drawing.Point(39, 263);
            this.Panel3.Name = "Panel3";
            this.Panel3.Size = new System.Drawing.Size(1261, 513);
            this.Panel3.TabIndex = 32;
            // 
            // TextBox_Colony_L_N
            // 
            this.TextBox_Colony_L_N.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.900001F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TextBox_Colony_L_N.Location = new System.Drawing.Point(392, 76);
            this.TextBox_Colony_L_N.Name = "TextBox_Colony_L_N";
            this.TextBox_Colony_L_N.Size = new System.Drawing.Size(401, 45);
            this.TextBox_Colony_L_N.TabIndex = 32;
            // 
            // TextBox_No_Of_Rooms
            // 
            this.TextBox_No_Of_Rooms.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.900001F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TextBox_No_Of_Rooms.Location = new System.Drawing.Point(294, 155);
            this.TextBox_No_Of_Rooms.Name = "TextBox_No_Of_Rooms";
            this.TextBox_No_Of_Rooms.Size = new System.Drawing.Size(499, 45);
            this.TextBox_No_Of_Rooms.TabIndex = 31;
            // 
            // Label16
            // 
            this.Label16.AutoSize = true;
            this.Label16.Font = new System.Drawing.Font("Times New Roman", 11.1F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label16.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.Label16.Location = new System.Drawing.Point(64, 0);
            this.Label16.Name = "Label16";
            this.Label16.Size = new System.Drawing.Size(201, 43);
            this.Label16.TabIndex = 30;
            this.Label16.Text = "New House";
            // 
            // Button_Col_Save
            // 
            this.Button_Col_Save.BackColor = System.Drawing.Color.DarkCyan;
            this.Button_Col_Save.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.Button_Col_Save.Font = new System.Drawing.Font("Modern No. 20", 9.900001F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Button_Col_Save.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.Button_Col_Save.Location = new System.Drawing.Point(1014, 405);
            this.Button_Col_Save.Name = "Button_Col_Save";
            this.Button_Col_Save.Size = new System.Drawing.Size(195, 76);
            this.Button_Col_Save.TabIndex = 16;
            this.Button_Col_Save.Text = "Save";
            this.Button_Col_Save.UseVisualStyleBackColor = false;
            this.Button_Col_Save.Click += new System.EventHandler(this.Button_Col_Save_Click);
            // 
            // TextBox_S_Feet
            // 
            this.TextBox_S_Feet.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.900001F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TextBox_S_Feet.Location = new System.Drawing.Point(267, 240);
            this.TextBox_S_Feet.Name = "TextBox_S_Feet";
            this.TextBox_S_Feet.Size = new System.Drawing.Size(526, 45);
            this.TextBox_S_Feet.TabIndex = 13;
            // 
            // Label13
            // 
            this.Label13.AutoSize = true;
            this.Label13.Font = new System.Drawing.Font("Times New Roman", 9.900001F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label13.Location = new System.Drawing.Point(40, 240);
            this.Label13.Name = "Label13";
            this.Label13.Size = new System.Drawing.Size(211, 38);
            this.Label13.TabIndex = 10;
            this.Label13.Text = "Square Feet :";
            // 
            // Label8
            // 
            this.Label8.AutoSize = true;
            this.Label8.Font = new System.Drawing.Font("Times New Roman", 9.900001F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label8.Location = new System.Drawing.Point(40, 162);
            this.Label8.Name = "Label8";
            this.Label8.Size = new System.Drawing.Size(235, 38);
            this.Label8.TabIndex = 5;
            this.Label8.Text = "No Of Rooms :";
            // 
            // Label6
            // 
            this.Label6.AutoSize = true;
            this.Label6.Font = new System.Drawing.Font("Times New Roman", 9.900001F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label6.Location = new System.Drawing.Point(40, 83);
            this.Label6.Name = "Label6";
            this.Label6.Size = new System.Drawing.Size(346, 38);
            this.Label6.TabIndex = 2;
            this.Label6.Text = "Colony_Lot_Number :";
            // 
            // Label2
            // 
            this.Label2.AutoSize = true;
            this.Label2.Font = new System.Drawing.Font("Times New Roman", 11.1F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label2.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.Label2.Location = new System.Drawing.Point(31, 812);
            this.Label2.Name = "Label2";
            this.Label2.Size = new System.Drawing.Size(252, 43);
            this.Label2.TabIndex = 33;
            this.Label2.Text = "House History";
            // 
            // DataGridView_House
            // 
            this.DataGridView_House.AllowUserToAddRows = false;
            this.DataGridView_House.AllowUserToDeleteRows = false;
            this.DataGridView_House.AutoGenerateColumns = false;
            this.DataGridView_House.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DataGridView_House.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colonyLotNoDataGridViewTextBoxColumn,
            this.noofRoomsDataGridViewTextBoxColumn,
            this.squareFeetDataGridViewTextBoxColumn,
            this.ColumnDelete});
            this.DataGridView_House.DataSource = this.houseBindingSource;
            this.DataGridView_House.Location = new System.Drawing.Point(39, 858);
            this.DataGridView_House.Name = "DataGridView_House";
            this.DataGridView_House.ReadOnly = true;
            this.DataGridView_House.RowTemplate.Height = 40;
            this.DataGridView_House.Size = new System.Drawing.Size(1261, 397);
            this.DataGridView_House.TabIndex = 34;
            this.DataGridView_House.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DataGridView1_CellContentClick);
            // 
            // colonyLotNoDataGridViewTextBoxColumn
            // 
            this.colonyLotNoDataGridViewTextBoxColumn.DataPropertyName = "Colony_Lot_No";
            this.colonyLotNoDataGridViewTextBoxColumn.HeaderText = "Colony_Lot_No";
            this.colonyLotNoDataGridViewTextBoxColumn.Name = "colonyLotNoDataGridViewTextBoxColumn";
            this.colonyLotNoDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // noofRoomsDataGridViewTextBoxColumn
            // 
            this.noofRoomsDataGridViewTextBoxColumn.DataPropertyName = "No_of_Rooms";
            this.noofRoomsDataGridViewTextBoxColumn.HeaderText = "No_of_Rooms";
            this.noofRoomsDataGridViewTextBoxColumn.Name = "noofRoomsDataGridViewTextBoxColumn";
            this.noofRoomsDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // squareFeetDataGridViewTextBoxColumn
            // 
            this.squareFeetDataGridViewTextBoxColumn.DataPropertyName = "Square_Feet";
            this.squareFeetDataGridViewTextBoxColumn.HeaderText = "Square_Feet";
            this.squareFeetDataGridViewTextBoxColumn.Name = "squareFeetDataGridViewTextBoxColumn";
            this.squareFeetDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // ColumnDelete
            // 
            this.ColumnDelete.HeaderText = "Delete";
            this.ColumnDelete.Name = "ColumnDelete";
            this.ColumnDelete.ReadOnly = true;
            this.ColumnDelete.Text = "Delete";
            this.ColumnDelete.UseColumnTextForButtonValue = true;
            // 
            // houseBindingSource
            // 
            this.houseBindingSource.DataMember = "House";
            this.houseBindingSource.DataSource = this.eSpace_SolutionsDataSet;
            // 
            // eSpace_SolutionsDataSet
            // 
            this.eSpace_SolutionsDataSet.DataSetName = "ESpace_SolutionsDataSet";
            this.eSpace_SolutionsDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // LinkLabel_Exit
            // 
            this.LinkLabel_Exit.AutoSize = true;
            this.LinkLabel_Exit.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LinkLabel_Exit.LinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.LinkLabel_Exit.Location = new System.Drawing.Point(1208, 144);
            this.LinkLabel_Exit.Name = "LinkLabel_Exit";
            this.LinkLabel_Exit.Size = new System.Drawing.Size(92, 46);
            this.LinkLabel_Exit.TabIndex = 35;
            this.LinkLabel_Exit.TabStop = true;
            this.LinkLabel_Exit.Text = "Exit";
            this.LinkLabel_Exit.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.LinkLabel_Exit_LinkClicked);
            // 
            // houseTableAdapter
            // 
            this.houseTableAdapter.ClearBeforeFill = true;
            // 
            // Form_Houses
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(16F, 31F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1341, 1294);
            this.Controls.Add(this.LinkLabel_Exit);
            this.Controls.Add(this.DataGridView_House);
            this.Controls.Add(this.Label2);
            this.Controls.Add(this.Panel3);
            this.Controls.Add(this.Panel1);
            this.Controls.Add(this.Label1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form_Houses";
            this.Text = "Houses";
            this.Load += new System.EventHandler(this.Form_Houses_Load);
            this.Panel1.ResumeLayout(false);
            this.Panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).EndInit();
            this.Panel3.ResumeLayout(false);
            this.Panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DataGridView_House)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.houseBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.eSpace_SolutionsDataSet)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        internal System.Windows.Forms.Label Label1;
        internal System.Windows.Forms.Panel Panel1;
        internal System.Windows.Forms.Label Label3;
        internal System.Windows.Forms.Label Label5;
        internal System.Windows.Forms.PictureBox pictureBox5;
        internal System.Windows.Forms.Panel Panel3;
        internal System.Windows.Forms.TextBox TextBox_Colony_L_N;
        internal System.Windows.Forms.TextBox TextBox_No_Of_Rooms;
        internal System.Windows.Forms.Label Label16;
        internal System.Windows.Forms.Button Button_Col_Save;
        internal System.Windows.Forms.TextBox TextBox_S_Feet;
        internal System.Windows.Forms.Label Label13;
        internal System.Windows.Forms.Label Label8;
        internal System.Windows.Forms.Label Label6;
        internal System.Windows.Forms.Label Label2;
        internal System.Windows.Forms.DataGridView DataGridView_House;
        internal System.Windows.Forms.LinkLabel LinkLabel_Exit;
        private ESpace_SolutionsDataSet eSpace_SolutionsDataSet;
        private System.Windows.Forms.BindingSource houseBindingSource;
        private ESpace_SolutionsDataSetTableAdapters.HouseTableAdapter houseTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn colonyLotNoDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn noofRoomsDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn squareFeetDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewButtonColumn ColumnDelete;
    }
}
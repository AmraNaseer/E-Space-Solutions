namespace WindowsFormsApplication1
{
    partial class Form_Pilots_and_Jets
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form_Pilots_and_Jets));
            this.Panel1 = new System.Windows.Forms.Panel();
            this.Label3 = new System.Windows.Forms.Label();
            this.Label5 = new System.Windows.Forms.Label();
            this.pictureBox5 = new System.Windows.Forms.PictureBox();
            this.Label1 = new System.Windows.Forms.Label();
            this.Panel3 = new System.Windows.Forms.Panel();
            this.Label17 = new System.Windows.Forms.Label();
            this.Panel2 = new System.Windows.Forms.Panel();
            this.ComboBox_EnginePower = new System.Windows.Forms.ComboBox();
            this.TextBox_No_Of_Seats = new System.Windows.Forms.TextBox();
            this.TextBox_Jet_Weight = new System.Windows.Forms.TextBox();
            this.TextBox_MadeYear = new System.Windows.Forms.TextBox();
            this.TextBox_PowerSource = new System.Windows.Forms.TextBox();
            this.Label15 = new System.Windows.Forms.Label();
            this.Label14 = new System.Windows.Forms.Label();
            this.Label13 = new System.Windows.Forms.Label();
            this.Label11 = new System.Windows.Forms.Label();
            this.Label9 = new System.Windows.Forms.Label();
            this.TextBox_JetCode = new System.Windows.Forms.TextBox();
            this.Label6 = new System.Windows.Forms.Label();
            this.Button_Col_Delete = new System.Windows.Forms.Button();
            this.Button_Col_Update = new System.Windows.Forms.Button();
            this.Button_Col_Save = new System.Windows.Forms.Button();
            this.TextBox_Pilot_rank = new System.Windows.Forms.TextBox();
            this.TextBox_Qualificatn = new System.Windows.Forms.TextBox();
            this.TextBox_PilotName = new System.Windows.Forms.TextBox();
            this.TextBox_Space_H = new System.Windows.Forms.TextBox();
            this.Label12 = new System.Windows.Forms.Label();
            this.Label10 = new System.Windows.Forms.Label();
            this.Label8 = new System.Windows.Forms.Label();
            this.TextBox_PilotID = new System.Windows.Forms.TextBox();
            this.Label7 = new System.Windows.Forms.Label();
            this.Label4 = new System.Windows.Forms.Label();
            this.Label2 = new System.Windows.Forms.Label();
            this.Label16 = new System.Windows.Forms.Label();
            this.LinkLabel_Exit = new System.Windows.Forms.LinkLabel();
            this.Panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).BeginInit();
            this.Panel3.SuspendLayout();
            this.Panel2.SuspendLayout();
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
            this.Panel1.Size = new System.Drawing.Size(1399, 124);
            this.Panel1.TabIndex = 30;
            // 
            // Label3
            // 
            this.Label3.AutoSize = true;
            this.Label3.Font = new System.Drawing.Font("Segoe Marker", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label3.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.Label3.Location = new System.Drawing.Point(1184, 18);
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
            // Label1
            // 
            this.Label1.AutoSize = true;
            this.Label1.Font = new System.Drawing.Font("MS UI Gothic", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label1.ForeColor = System.Drawing.Color.Teal;
            this.Label1.Location = new System.Drawing.Point(382, 127);
            this.Label1.Name = "Label1";
            this.Label1.Size = new System.Drawing.Size(552, 80);
            this.Label1.TabIndex = 31;
            this.Label1.Text = "Pilots and Jets";
            // 
            // Panel3
            // 
            this.Panel3.BackColor = System.Drawing.SystemColors.ControlLight;
            this.Panel3.Controls.Add(this.Label17);
            this.Panel3.Controls.Add(this.Panel2);
            this.Panel3.Controls.Add(this.Button_Col_Delete);
            this.Panel3.Controls.Add(this.Button_Col_Update);
            this.Panel3.Controls.Add(this.Button_Col_Save);
            this.Panel3.Controls.Add(this.TextBox_Pilot_rank);
            this.Panel3.Controls.Add(this.TextBox_Qualificatn);
            this.Panel3.Controls.Add(this.TextBox_PilotName);
            this.Panel3.Controls.Add(this.TextBox_Space_H);
            this.Panel3.Controls.Add(this.Label12);
            this.Panel3.Controls.Add(this.Label10);
            this.Panel3.Controls.Add(this.Label8);
            this.Panel3.Controls.Add(this.TextBox_PilotID);
            this.Panel3.Controls.Add(this.Label7);
            this.Panel3.Controls.Add(this.Label4);
            this.Panel3.Controls.Add(this.Label2);
            this.Panel3.Location = new System.Drawing.Point(30, 290);
            this.Panel3.Name = "Panel3";
            this.Panel3.Size = new System.Drawing.Size(1349, 1123);
            this.Panel3.TabIndex = 32;
            // 
            // Label17
            // 
            this.Label17.AutoSize = true;
            this.Label17.Font = new System.Drawing.Font("Times New Roman", 11.1F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label17.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.Label17.Location = new System.Drawing.Point(32, 447);
            this.Label17.Name = "Label17";
            this.Label17.Size = new System.Drawing.Size(191, 43);
            this.Label17.TabIndex = 34;
            this.Label17.Text = "Jet Details";
            // 
            // Panel2
            // 
            this.Panel2.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.Panel2.Controls.Add(this.ComboBox_EnginePower);
            this.Panel2.Controls.Add(this.TextBox_No_Of_Seats);
            this.Panel2.Controls.Add(this.TextBox_Jet_Weight);
            this.Panel2.Controls.Add(this.TextBox_MadeYear);
            this.Panel2.Controls.Add(this.TextBox_PowerSource);
            this.Panel2.Controls.Add(this.Label15);
            this.Panel2.Controls.Add(this.Label14);
            this.Panel2.Controls.Add(this.Label13);
            this.Panel2.Controls.Add(this.Label11);
            this.Panel2.Controls.Add(this.Label9);
            this.Panel2.Controls.Add(this.TextBox_JetCode);
            this.Panel2.Controls.Add(this.Label6);
            this.Panel2.Location = new System.Drawing.Point(31, 504);
            this.Panel2.Name = "Panel2";
            this.Panel2.Size = new System.Drawing.Size(1286, 459);
            this.Panel2.TabIndex = 25;
            // 
            // ComboBox_EnginePower
            // 
            this.ComboBox_EnginePower.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ComboBox_EnginePower.FormattingEnabled = true;
            this.ComboBox_EnginePower.Items.AddRange(new object[] {
            "Nuclear Engine",
            "Nuclear Engine & Hydro Spiltter Engine",
            "Hydro-Nuc Engine"});
            this.ComboBox_EnginePower.Location = new System.Drawing.Point(295, 224);
            this.ComboBox_EnginePower.Name = "ComboBox_EnginePower";
            this.ComboBox_EnginePower.Size = new System.Drawing.Size(410, 44);
            this.ComboBox_EnginePower.TabIndex = 34;
            // 
            // TextBox_No_Of_Seats
            // 
            this.TextBox_No_Of_Seats.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.900001F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TextBox_No_Of_Seats.Location = new System.Drawing.Point(326, 93);
            this.TextBox_No_Of_Seats.Name = "TextBox_No_Of_Seats";
            this.TextBox_No_Of_Seats.Size = new System.Drawing.Size(379, 45);
            this.TextBox_No_Of_Seats.TabIndex = 33;
            // 
            // TextBox_Jet_Weight
            // 
            this.TextBox_Jet_Weight.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.900001F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TextBox_Jet_Weight.Location = new System.Drawing.Point(246, 159);
            this.TextBox_Jet_Weight.Name = "TextBox_Jet_Weight";
            this.TextBox_Jet_Weight.Size = new System.Drawing.Size(459, 45);
            this.TextBox_Jet_Weight.TabIndex = 32;
            // 
            // TextBox_MadeYear
            // 
            this.TextBox_MadeYear.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.900001F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TextBox_MadeYear.Location = new System.Drawing.Point(248, 287);
            this.TextBox_MadeYear.Name = "TextBox_MadeYear";
            this.TextBox_MadeYear.Size = new System.Drawing.Size(457, 45);
            this.TextBox_MadeYear.TabIndex = 31;
            // 
            // TextBox_PowerSource
            // 
            this.TextBox_PowerSource.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.900001F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TextBox_PowerSource.Location = new System.Drawing.Point(272, 358);
            this.TextBox_PowerSource.Name = "TextBox_PowerSource";
            this.TextBox_PowerSource.Size = new System.Drawing.Size(433, 45);
            this.TextBox_PowerSource.TabIndex = 30;
            // 
            // Label15
            // 
            this.Label15.AutoSize = true;
            this.Label15.Font = new System.Drawing.Font("Times New Roman", 9.900001F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label15.Location = new System.Drawing.Point(47, 93);
            this.Label15.Name = "Label15";
            this.Label15.Size = new System.Drawing.Size(273, 38);
            this.Label15.TabIndex = 29;
            this.Label15.Text = "Number of seats :";
            // 
            // Label14
            // 
            this.Label14.AutoSize = true;
            this.Label14.Font = new System.Drawing.Font("Times New Roman", 9.900001F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label14.Location = new System.Drawing.Point(47, 159);
            this.Label14.Name = "Label14";
            this.Label14.Size = new System.Drawing.Size(191, 38);
            this.Label14.TabIndex = 28;
            this.Label14.Text = "Jet Weight :";
            // 
            // Label13
            // 
            this.Label13.AutoSize = true;
            this.Label13.Font = new System.Drawing.Font("Times New Roman", 9.900001F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label13.Location = new System.Drawing.Point(41, 224);
            this.Label13.Name = "Label13";
            this.Label13.Size = new System.Drawing.Size(248, 38);
            this.Label13.TabIndex = 27;
            this.Label13.Text = " Engine Power :";
            // 
            // Label11
            // 
            this.Label11.AutoSize = true;
            this.Label11.Font = new System.Drawing.Font("Times New Roman", 9.900001F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label11.Location = new System.Drawing.Point(47, 287);
            this.Label11.Name = "Label11";
            this.Label11.Size = new System.Drawing.Size(195, 38);
            this.Label11.TabIndex = 26;
            this.Label11.Text = "Made Year :";
            // 
            // Label9
            // 
            this.Label9.AutoSize = true;
            this.Label9.Font = new System.Drawing.Font("Times New Roman", 9.900001F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label9.Location = new System.Drawing.Point(38, 358);
            this.Label9.Name = "Label9";
            this.Label9.Size = new System.Drawing.Size(230, 38);
            this.Label9.TabIndex = 25;
            this.Label9.Text = "Power source :";
            // 
            // TextBox_JetCode
            // 
            this.TextBox_JetCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.900001F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TextBox_JetCode.Location = new System.Drawing.Point(343, 28);
            this.TextBox_JetCode.Name = "TextBox_JetCode";
            this.TextBox_JetCode.Size = new System.Drawing.Size(362, 45);
            this.TextBox_JetCode.TabIndex = 24;
            // 
            // Label6
            // 
            this.Label6.AutoSize = true;
            this.Label6.Font = new System.Drawing.Font("Times New Roman", 9.900001F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label6.Location = new System.Drawing.Point(47, 28);
            this.Label6.Name = "Label6";
            this.Label6.Size = new System.Drawing.Size(280, 38);
            this.Label6.TabIndex = 2;
            this.Label6.Text = "Jet Unique Code :";
            // 
            // Button_Col_Delete
            // 
            this.Button_Col_Delete.BackColor = System.Drawing.Color.DarkCyan;
            this.Button_Col_Delete.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.Button_Col_Delete.Font = new System.Drawing.Font("Modern No. 20", 9.900001F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Button_Col_Delete.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.Button_Col_Delete.Location = new System.Drawing.Point(1122, 1016);
            this.Button_Col_Delete.Name = "Button_Col_Delete";
            this.Button_Col_Delete.Size = new System.Drawing.Size(195, 76);
            this.Button_Col_Delete.TabIndex = 23;
            this.Button_Col_Delete.Text = "Delete";
            this.Button_Col_Delete.UseVisualStyleBackColor = false;
            // 
            // Button_Col_Update
            // 
            this.Button_Col_Update.BackColor = System.Drawing.Color.DarkCyan;
            this.Button_Col_Update.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.Button_Col_Update.Font = new System.Drawing.Font("Modern No. 20", 9.900001F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Button_Col_Update.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.Button_Col_Update.Location = new System.Drawing.Point(891, 1016);
            this.Button_Col_Update.Name = "Button_Col_Update";
            this.Button_Col_Update.Size = new System.Drawing.Size(195, 76);
            this.Button_Col_Update.TabIndex = 22;
            this.Button_Col_Update.Text = "Update";
            this.Button_Col_Update.UseVisualStyleBackColor = false;
            // 
            // Button_Col_Save
            // 
            this.Button_Col_Save.BackColor = System.Drawing.Color.DarkCyan;
            this.Button_Col_Save.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.Button_Col_Save.Font = new System.Drawing.Font("Modern No. 20", 9.900001F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Button_Col_Save.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.Button_Col_Save.Location = new System.Drawing.Point(658, 1016);
            this.Button_Col_Save.Name = "Button_Col_Save";
            this.Button_Col_Save.Size = new System.Drawing.Size(195, 76);
            this.Button_Col_Save.TabIndex = 16;
            this.Button_Col_Save.Text = "Save";
            this.Button_Col_Save.UseVisualStyleBackColor = false;
            this.Button_Col_Save.Click += new System.EventHandler(this.Button_Col_Save_Click);
            // 
            // TextBox_Pilot_rank
            // 
            this.TextBox_Pilot_rank.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.900001F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TextBox_Pilot_rank.Location = new System.Drawing.Point(277, 264);
            this.TextBox_Pilot_rank.Name = "TextBox_Pilot_rank";
            this.TextBox_Pilot_rank.Size = new System.Drawing.Size(459, 45);
            this.TextBox_Pilot_rank.TabIndex = 20;
            // 
            // TextBox_Qualificatn
            // 
            this.TextBox_Qualificatn.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.900001F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TextBox_Qualificatn.Location = new System.Drawing.Point(303, 171);
            this.TextBox_Qualificatn.Multiline = true;
            this.TextBox_Qualificatn.Name = "TextBox_Qualificatn";
            this.TextBox_Qualificatn.Size = new System.Drawing.Size(433, 61);
            this.TextBox_Qualificatn.TabIndex = 19;
            // 
            // TextBox_PilotName
            // 
            this.TextBox_PilotName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.900001F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TextBox_PilotName.Location = new System.Drawing.Point(277, 101);
            this.TextBox_PilotName.Name = "TextBox_PilotName";
            this.TextBox_PilotName.Size = new System.Drawing.Size(459, 45);
            this.TextBox_PilotName.TabIndex = 15;
            // 
            // TextBox_Space_H
            // 
            this.TextBox_Space_H.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.900001F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TextBox_Space_H.Location = new System.Drawing.Point(303, 343);
            this.TextBox_Space_H.Name = "TextBox_Space_H";
            this.TextBox_Space_H.Size = new System.Drawing.Size(433, 45);
            this.TextBox_Space_H.TabIndex = 13;
            // 
            // Label12
            // 
            this.Label12.AutoSize = true;
            this.Label12.Font = new System.Drawing.Font("Times New Roman", 9.900001F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label12.Location = new System.Drawing.Point(72, 161);
            this.Label12.Name = "Label12";
            this.Label12.Size = new System.Drawing.Size(225, 38);
            this.Label12.TabIndex = 9;
            this.Label12.Text = "Qualification :";
            // 
            // Label10
            // 
            this.Label10.AutoSize = true;
            this.Label10.Font = new System.Drawing.Font("Times New Roman", 9.900001F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label10.Location = new System.Drawing.Point(78, 264);
            this.Label10.Name = "Label10";
            this.Label10.Size = new System.Drawing.Size(193, 38);
            this.Label10.TabIndex = 7;
            this.Label10.Text = "Pilot Rank :";
            // 
            // Label8
            // 
            this.Label8.AutoSize = true;
            this.Label8.Font = new System.Drawing.Font("Times New Roman", 9.900001F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label8.Location = new System.Drawing.Point(24, 365);
            this.Label8.Name = "Label8";
            this.Label8.Size = new System.Drawing.Size(0, 38);
            this.Label8.TabIndex = 5;
            // 
            // TextBox_PilotID
            // 
            this.TextBox_PilotID.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.900001F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TextBox_PilotID.Location = new System.Drawing.Point(229, 33);
            this.TextBox_PilotID.Name = "TextBox_PilotID";
            this.TextBox_PilotID.Size = new System.Drawing.Size(507, 45);
            this.TextBox_PilotID.TabIndex = 4;
            // 
            // Label7
            // 
            this.Label7.AutoSize = true;
            this.Label7.Font = new System.Drawing.Font("Times New Roman", 9.900001F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label7.Location = new System.Drawing.Point(78, 343);
            this.Label7.Name = "Label7";
            this.Label7.Size = new System.Drawing.Size(221, 38);
            this.Label7.TabIndex = 3;
            this.Label7.Text = "Space Hours :";
            // 
            // Label4
            // 
            this.Label4.AutoSize = true;
            this.Label4.Font = new System.Drawing.Font("Times New Roman", 9.900001F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label4.Location = new System.Drawing.Point(72, 101);
            this.Label4.Name = "Label4";
            this.Label4.Size = new System.Drawing.Size(199, 38);
            this.Label4.TabIndex = 1;
            this.Label4.Text = "Pilot Name :";
            // 
            // Label2
            // 
            this.Label2.AutoSize = true;
            this.Label2.Font = new System.Drawing.Font("Times New Roman", 9.900001F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label2.Location = new System.Drawing.Point(72, 33);
            this.Label2.Name = "Label2";
            this.Label2.Size = new System.Drawing.Size(151, 38);
            this.Label2.TabIndex = 0;
            this.Label2.Text = "Pilot ID :";
            // 
            // Label16
            // 
            this.Label16.AutoSize = true;
            this.Label16.Font = new System.Drawing.Font("Times New Roman", 11.1F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label16.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.Label16.Location = new System.Drawing.Point(34, 233);
            this.Label16.Name = "Label16";
            this.Label16.Size = new System.Drawing.Size(219, 43);
            this.Label16.TabIndex = 33;
            this.Label16.Text = "Pilot Details";
            // 
            // LinkLabel_Exit
            // 
            this.LinkLabel_Exit.AutoSize = true;
            this.LinkLabel_Exit.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LinkLabel_Exit.LinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.LinkLabel_Exit.Location = new System.Drawing.Point(1287, 144);
            this.LinkLabel_Exit.Name = "LinkLabel_Exit";
            this.LinkLabel_Exit.Size = new System.Drawing.Size(92, 46);
            this.LinkLabel_Exit.TabIndex = 34;
            this.LinkLabel_Exit.TabStop = true;
            this.LinkLabel_Exit.Text = "Exit";
            this.LinkLabel_Exit.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.LinkLabel_Exit_LinkClicked);
            // 
            // Form_Pilots_and_Jets
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(16F, 31F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1399, 1437);
            this.Controls.Add(this.LinkLabel_Exit);
            this.Controls.Add(this.Label16);
            this.Controls.Add(this.Panel3);
            this.Controls.Add(this.Label1);
            this.Controls.Add(this.Panel1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form_Pilots_and_Jets";
            this.Text = "Pilots_and_Jets";
            this.Panel1.ResumeLayout(false);
            this.Panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).EndInit();
            this.Panel3.ResumeLayout(false);
            this.Panel3.PerformLayout();
            this.Panel2.ResumeLayout(false);
            this.Panel2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        internal System.Windows.Forms.Panel Panel1;
        internal System.Windows.Forms.Label Label5;
        internal System.Windows.Forms.PictureBox pictureBox5;
        internal System.Windows.Forms.Label Label1;
        internal System.Windows.Forms.Panel Panel3;
        internal System.Windows.Forms.Label Label17;
        internal System.Windows.Forms.Panel Panel2;
        internal System.Windows.Forms.ComboBox ComboBox_EnginePower;
        internal System.Windows.Forms.TextBox TextBox_No_Of_Seats;
        internal System.Windows.Forms.TextBox TextBox_Jet_Weight;
        internal System.Windows.Forms.TextBox TextBox_MadeYear;
        internal System.Windows.Forms.TextBox TextBox_PowerSource;
        internal System.Windows.Forms.Label Label15;
        internal System.Windows.Forms.Label Label14;
        internal System.Windows.Forms.Label Label13;
        internal System.Windows.Forms.Label Label11;
        internal System.Windows.Forms.Label Label9;
        internal System.Windows.Forms.TextBox TextBox_JetCode;
        internal System.Windows.Forms.Label Label6;
        internal System.Windows.Forms.Button Button_Col_Save;
        internal System.Windows.Forms.TextBox TextBox_Pilot_rank;
        internal System.Windows.Forms.TextBox TextBox_Qualificatn;
        internal System.Windows.Forms.TextBox TextBox_PilotName;
        internal System.Windows.Forms.TextBox TextBox_Space_H;
        internal System.Windows.Forms.Label Label12;
        internal System.Windows.Forms.Label Label10;
        internal System.Windows.Forms.Label Label8;
        internal System.Windows.Forms.TextBox TextBox_PilotID;
        internal System.Windows.Forms.Label Label7;
        internal System.Windows.Forms.Label Label4;
        internal System.Windows.Forms.Label Label2;
        internal System.Windows.Forms.Label Label16;
        internal System.Windows.Forms.LinkLabel LinkLabel_Exit;
        internal System.Windows.Forms.Label Label3;
        internal System.Windows.Forms.Button Button_Col_Delete;
        internal System.Windows.Forms.Button Button_Col_Update;
    }
}
namespace WindowsFormsApplication1
{
    partial class Form_Colonist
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form_Colonist));
            this.Panel1 = new System.Windows.Forms.Panel();
            this.Label4 = new System.Windows.Forms.Label();
            this.Label5 = new System.Windows.Forms.Label();
            this.PictureBox1 = new System.Windows.Forms.PictureBox();
            this.LinkLabel_Logout = new System.Windows.Forms.LinkLabel();
            this.DataGridHouse = new System.Windows.Forms.DataGridView();
            this.Label3 = new System.Windows.Forms.Label();
            this.DataGridJobDetails = new System.Windows.Forms.DataGridView();
            this.Label2 = new System.Windows.Forms.Label();
            this.DataGridColonistDetails = new System.Windows.Forms.DataGridView();
            this.Label1 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.linkLabel1 = new System.Windows.Forms.LinkLabel();
            this.Panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DataGridHouse)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DataGridJobDetails)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DataGridColonistDetails)).BeginInit();
            this.SuspendLayout();
            // 
            // Panel1
            // 
            this.Panel1.BackColor = System.Drawing.Color.Teal;
            this.Panel1.Controls.Add(this.Label4);
            this.Panel1.Controls.Add(this.Label5);
            this.Panel1.Controls.Add(this.PictureBox1);
            this.Panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.Panel1.Location = new System.Drawing.Point(0, 0);
            this.Panel1.Name = "Panel1";
            this.Panel1.Size = new System.Drawing.Size(1753, 124);
            this.Panel1.TabIndex = 1;
            // 
            // Label4
            // 
            this.Label4.AutoSize = true;
            this.Label4.Font = new System.Drawing.Font("Segoe Marker", 15.9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label4.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.Label4.Location = new System.Drawing.Point(1412, 30);
            this.Label4.Name = "Label4";
            this.Label4.Size = new System.Drawing.Size(209, 61);
            this.Label4.TabIndex = 26;
            this.Label4.Text = "Colonists";
            // 
            // Label5
            // 
            this.Label5.AutoSize = true;
            this.Label5.Font = new System.Drawing.Font("Script MT Bold", 21.9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label5.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.Label5.Location = new System.Drawing.Point(577, 9);
            this.Label5.Name = "Label5";
            this.Label5.Size = new System.Drawing.Size(562, 88);
            this.Label5.TabIndex = 24;
            this.Label5.Text = "E-Space Solutions";
            // 
            // PictureBox1
            // 
            this.PictureBox1.Image = global::WindowsFormsApplication1.Properties.Resources.app;
            this.PictureBox1.Location = new System.Drawing.Point(371, -128);
            this.PictureBox1.Name = "PictureBox1";
            this.PictureBox1.Size = new System.Drawing.Size(263, 385);
            this.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.PictureBox1.TabIndex = 23;
            this.PictureBox1.TabStop = false;
            // 
            // LinkLabel_Logout
            // 
            this.LinkLabel_Logout.AutoSize = true;
            this.LinkLabel_Logout.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LinkLabel_Logout.LinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.LinkLabel_Logout.Location = new System.Drawing.Point(1514, -163);
            this.LinkLabel_Logout.Name = "LinkLabel_Logout";
            this.LinkLabel_Logout.Size = new System.Drawing.Size(149, 46);
            this.LinkLabel_Logout.TabIndex = 15;
            this.LinkLabel_Logout.TabStop = true;
            this.LinkLabel_Logout.Text = "Logout";
            // 
            // DataGridHouse
            // 
            this.DataGridHouse.AllowUserToAddRows = false;
            this.DataGridHouse.AllowUserToDeleteRows = false;
            this.DataGridHouse.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DataGridHouse.Location = new System.Drawing.Point(31, 1168);
            this.DataGridHouse.Name = "DataGridHouse";
            this.DataGridHouse.ReadOnly = true;
            this.DataGridHouse.RowTemplate.Height = 40;
            this.DataGridHouse.Size = new System.Drawing.Size(1691, 435);
            this.DataGridHouse.TabIndex = 14;
            // 
            // Label3
            // 
            this.Label3.AutoSize = true;
            this.Label3.Font = new System.Drawing.Font("Mongolian Baiti", 15.9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label3.ForeColor = System.Drawing.Color.Teal;
            this.Label3.Location = new System.Drawing.Point(32, 1109);
            this.Label3.Name = "Label3";
            this.Label3.Size = new System.Drawing.Size(329, 56);
            this.Label3.TabIndex = 13;
            this.Label3.Text = "House Details";
            // 
            // DataGridJobDetails
            // 
            this.DataGridJobDetails.AllowUserToAddRows = false;
            this.DataGridJobDetails.AllowUserToDeleteRows = false;
            this.DataGridJobDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DataGridJobDetails.Location = new System.Drawing.Point(31, 749);
            this.DataGridJobDetails.Name = "DataGridJobDetails";
            this.DataGridJobDetails.ReadOnly = true;
            this.DataGridJobDetails.RowTemplate.Height = 40;
            this.DataGridJobDetails.Size = new System.Drawing.Size(1691, 265);
            this.DataGridJobDetails.TabIndex = 12;
            // 
            // Label2
            // 
            this.Label2.AutoSize = true;
            this.Label2.Font = new System.Drawing.Font("Mongolian Baiti", 15.9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label2.ForeColor = System.Drawing.Color.Teal;
            this.Label2.Location = new System.Drawing.Point(32, 690);
            this.Label2.Name = "Label2";
            this.Label2.Size = new System.Drawing.Size(266, 56);
            this.Label2.TabIndex = 11;
            this.Label2.Text = "Job Details";
            // 
            // DataGridColonistDetails
            // 
            this.DataGridColonistDetails.AllowUserToAddRows = false;
            this.DataGridColonistDetails.AllowUserToDeleteRows = false;
            this.DataGridColonistDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DataGridColonistDetails.Location = new System.Drawing.Point(31, 223);
            this.DataGridColonistDetails.Name = "DataGridColonistDetails";
            this.DataGridColonistDetails.ReadOnly = true;
            this.DataGridColonistDetails.RowTemplate.Height = 40;
            this.DataGridColonistDetails.Size = new System.Drawing.Size(1691, 370);
            this.DataGridColonistDetails.TabIndex = 10;
            this.DataGridColonistDetails.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DataGridColonistDetails_CellContentClick);
            // 
            // Label1
            // 
            this.Label1.AutoSize = true;
            this.Label1.Font = new System.Drawing.Font("Mongolian Baiti", 15.9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label1.ForeColor = System.Drawing.Color.Teal;
            this.Label1.Location = new System.Drawing.Point(-47, -153);
            this.Label1.Name = "Label1";
            this.Label1.Size = new System.Drawing.Size(481, 56);
            this.Label1.TabIndex = 9;
            this.Label1.Text = "Personal Information";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Mongolian Baiti", 15.9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.Teal;
            this.label6.Location = new System.Drawing.Point(32, 164);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(1017, 56);
            this.label6.TabIndex = 16;
            this.label6.Text = "Personal Information and Colony Information";
            // 
            // linkLabel1
            // 
            this.linkLabel1.AutoSize = true;
            this.linkLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.linkLabel1.LinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.linkLabel1.Location = new System.Drawing.Point(1573, 127);
            this.linkLabel1.Name = "linkLabel1";
            this.linkLabel1.Size = new System.Drawing.Size(149, 46);
            this.linkLabel1.TabIndex = 17;
            this.linkLabel1.TabStop = true;
            this.linkLabel1.Text = "Logout";
            this.linkLabel1.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabel1_LinkClicked);
            // 
            // Form_Colonist
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(16F, 31F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1753, 1631);
            this.Controls.Add(this.linkLabel1);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.LinkLabel_Logout);
            this.Controls.Add(this.DataGridHouse);
            this.Controls.Add(this.Label3);
            this.Controls.Add(this.DataGridJobDetails);
            this.Controls.Add(this.Label2);
            this.Controls.Add(this.DataGridColonistDetails);
            this.Controls.Add(this.Label1);
            this.Controls.Add(this.Panel1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form_Colonist";
            this.Text = "Colonist";
            this.Load += new System.EventHandler(this.Form_Colonist_Load);
            this.Panel1.ResumeLayout(false);
            this.Panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DataGridHouse)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DataGridJobDetails)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DataGridColonistDetails)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        internal System.Windows.Forms.Panel Panel1;
        internal System.Windows.Forms.Label Label4;
        internal System.Windows.Forms.Label Label5;
        internal System.Windows.Forms.PictureBox PictureBox1;
        internal System.Windows.Forms.LinkLabel LinkLabel_Logout;
        internal System.Windows.Forms.DataGridView DataGridHouse;
        internal System.Windows.Forms.Label Label3;
        internal System.Windows.Forms.DataGridView DataGridJobDetails;
        internal System.Windows.Forms.Label Label2;
        internal System.Windows.Forms.DataGridView DataGridColonistDetails;
        internal System.Windows.Forms.Label Label1;
        internal System.Windows.Forms.Label label6;
        internal System.Windows.Forms.LinkLabel linkLabel1;
    }
}
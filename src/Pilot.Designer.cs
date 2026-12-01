namespace WindowsFormsApplication1
{
    partial class Form_Pilot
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form_Pilot));
            this.Panel1 = new System.Windows.Forms.Panel();
            this.Label4 = new System.Windows.Forms.Label();
            this.Label5 = new System.Windows.Forms.Label();
            this.PictureBox6 = new System.Windows.Forms.PictureBox();
            this.LinkLabel_Logout = new System.Windows.Forms.LinkLabel();
            this.DataGridView_Work = new System.Windows.Forms.DataGridView();
            this.DataGridView_EJet = new System.Windows.Forms.DataGridView();
            this.Label3 = new System.Windows.Forms.Label();
            this.Label2 = new System.Windows.Forms.Label();
            this.DataGridView_TripDetails = new System.Windows.Forms.DataGridView();
            this.Label1 = new System.Windows.Forms.Label();
            this.Panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PictureBox6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DataGridView_Work)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DataGridView_EJet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DataGridView_TripDetails)).BeginInit();
            this.SuspendLayout();
            // 
            // Panel1
            // 
            this.Panel1.BackColor = System.Drawing.Color.DarkSlateGray;
            this.Panel1.Controls.Add(this.Label4);
            this.Panel1.Controls.Add(this.Label5);
            this.Panel1.Controls.Add(this.PictureBox6);
            this.Panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.Panel1.Location = new System.Drawing.Point(0, 0);
            this.Panel1.Name = "Panel1";
            this.Panel1.Size = new System.Drawing.Size(1798, 118);
            this.Panel1.TabIndex = 1;
            // 
            // Label4
            // 
            this.Label4.AutoSize = true;
            this.Label4.Font = new System.Drawing.Font("Segoe Marker", 15.9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label4.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.Label4.Location = new System.Drawing.Point(1335, 32);
            this.Label4.Name = "Label4";
            this.Label4.Size = new System.Drawing.Size(139, 61);
            this.Label4.TabIndex = 27;
            this.Label4.Text = "Pilots";
            // 
            // Label5
            // 
            this.Label5.AutoSize = true;
            this.Label5.Font = new System.Drawing.Font("Script MT Bold", 21.9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label5.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.Label5.Location = new System.Drawing.Point(519, 21);
            this.Label5.Name = "Label5";
            this.Label5.Size = new System.Drawing.Size(562, 88);
            this.Label5.TabIndex = 22;
            this.Label5.Text = "E-Space Solutions";
            // 
            // PictureBox6
            // 
            this.PictureBox6.Image = global::WindowsFormsApplication1.Properties.Resources.app1;
            this.PictureBox6.Location = new System.Drawing.Point(312, -130);
            this.PictureBox6.Name = "PictureBox6";
            this.PictureBox6.Size = new System.Drawing.Size(263, 385);
            this.PictureBox6.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.PictureBox6.TabIndex = 20;
            this.PictureBox6.TabStop = false;
            // 
            // LinkLabel_Logout
            // 
            this.LinkLabel_Logout.AutoSize = true;
            this.LinkLabel_Logout.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LinkLabel_Logout.LinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.LinkLabel_Logout.Location = new System.Drawing.Point(1607, 134);
            this.LinkLabel_Logout.Name = "LinkLabel_Logout";
            this.LinkLabel_Logout.Size = new System.Drawing.Size(149, 46);
            this.LinkLabel_Logout.TabIndex = 14;
            this.LinkLabel_Logout.TabStop = true;
            this.LinkLabel_Logout.Text = "Logout";
            this.LinkLabel_Logout.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.LinkLabel_Logout_LinkClicked);
            // 
            // DataGridView_Work
            // 
            this.DataGridView_Work.AllowUserToAddRows = false;
            this.DataGridView_Work.AllowUserToDeleteRows = false;
            this.DataGridView_Work.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DataGridView_Work.Location = new System.Drawing.Point(41, 1291);
            this.DataGridView_Work.Name = "DataGridView_Work";
            this.DataGridView_Work.ReadOnly = true;
            this.DataGridView_Work.RowTemplate.Height = 40;
            this.DataGridView_Work.Size = new System.Drawing.Size(1581, 324);
            this.DataGridView_Work.TabIndex = 13;
            // 
            // DataGridView_EJet
            // 
            this.DataGridView_EJet.AllowUserToAddRows = false;
            this.DataGridView_EJet.AllowUserToDeleteRows = false;
            this.DataGridView_EJet.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DataGridView_EJet.Location = new System.Drawing.Point(41, 783);
            this.DataGridView_EJet.Name = "DataGridView_EJet";
            this.DataGridView_EJet.ReadOnly = true;
            this.DataGridView_EJet.RowTemplate.Height = 40;
            this.DataGridView_EJet.Size = new System.Drawing.Size(1586, 348);
            this.DataGridView_EJet.TabIndex = 12;
            // 
            // Label3
            // 
            this.Label3.AutoSize = true;
            this.Label3.Font = new System.Drawing.Font("Mongolian Baiti", 15.9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label3.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.Label3.Location = new System.Drawing.Point(31, 1232);
            this.Label3.Name = "Label3";
            this.Label3.Size = new System.Drawing.Size(358, 56);
            this.Label3.TabIndex = 11;
            this.Label3.Text = "Work Schedule";
            // 
            // Label2
            // 
            this.Label2.AutoSize = true;
            this.Label2.Font = new System.Drawing.Font("Mongolian Baiti", 15.9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label2.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.Label2.Location = new System.Drawing.Point(31, 715);
            this.Label2.Name = "Label2";
            this.Label2.Size = new System.Drawing.Size(302, 56);
            this.Label2.TabIndex = 10;
            this.Label2.Text = "E-Jet Details";
            // 
            // DataGridView_TripDetails
            // 
            this.DataGridView_TripDetails.AllowUserToAddRows = false;
            this.DataGridView_TripDetails.AllowUserToDeleteRows = false;
            this.DataGridView_TripDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DataGridView_TripDetails.Location = new System.Drawing.Point(41, 207);
            this.DataGridView_TripDetails.Name = "DataGridView_TripDetails";
            this.DataGridView_TripDetails.ReadOnly = true;
            this.DataGridView_TripDetails.RowTemplate.Height = 40;
            this.DataGridView_TripDetails.Size = new System.Drawing.Size(1601, 420);
            this.DataGridView_TripDetails.TabIndex = 9;
            this.DataGridView_TripDetails.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DataGridView1_CellContentClick);
            // 
            // Label1
            // 
            this.Label1.AutoSize = true;
            this.Label1.Font = new System.Drawing.Font("Mongolian Baiti", 15.9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label1.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.Label1.Location = new System.Drawing.Point(49, 148);
            this.Label1.Name = "Label1";
            this.Label1.Size = new System.Drawing.Size(293, 56);
            this.Label1.TabIndex = 8;
            this.Label1.Text = "Pilot Details";
            // 
            // Form_Pilot
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(16F, 31F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1798, 1654);
            this.Controls.Add(this.LinkLabel_Logout);
            this.Controls.Add(this.DataGridView_Work);
            this.Controls.Add(this.DataGridView_EJet);
            this.Controls.Add(this.Label3);
            this.Controls.Add(this.Label2);
            this.Controls.Add(this.DataGridView_TripDetails);
            this.Controls.Add(this.Label1);
            this.Controls.Add(this.Panel1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form_Pilot";
            this.Text = "Pilot";
            this.Load += new System.EventHandler(this.Form_Pilot_Load);
            this.Panel1.ResumeLayout(false);
            this.Panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PictureBox6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DataGridView_Work)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DataGridView_EJet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DataGridView_TripDetails)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        internal System.Windows.Forms.Panel Panel1;
        internal System.Windows.Forms.Label Label4;
        internal System.Windows.Forms.Label Label5;
        internal System.Windows.Forms.PictureBox PictureBox6;
        internal System.Windows.Forms.LinkLabel LinkLabel_Logout;
        internal System.Windows.Forms.DataGridView DataGridView_Work;
        internal System.Windows.Forms.DataGridView DataGridView_EJet;
        internal System.Windows.Forms.Label Label3;
        internal System.Windows.Forms.Label Label2;
        internal System.Windows.Forms.DataGridView DataGridView_TripDetails;
        internal System.Windows.Forms.Label Label1;
    }
}
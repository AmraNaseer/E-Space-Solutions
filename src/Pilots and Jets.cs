using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApplication1
{
    public partial class Form_Pilots_and_Jets : Form
    {
        SqlConnection conn;
        public Form_Pilots_and_Jets()
        {
            InitializeComponent();
            conn = new SqlConnection("Data Source=YOUR_SQL_SERVER_NAME;Initial Catalog=ESpace_Solutions;Integrated Security=True");
        }

        private void LinkLabel_Exit_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            Form_Operator frm = new Form_Operator();
            frm.Show();
        }

        private void Button_Col_Save_Click(object sender, EventArgs e)
        {
            conn.Open();
            SqlCommand cmd = new SqlCommand("Insert into E_Jet(Jet_Unique_Code, No_Of_Seats, Jet_Weight, Engine_Power, Made_Year, Power_Source) VALUES (@Jet_Unique_Code, @No_Of_Seats, @Jet_Weight, @Engine_Power, @Made_Year, @Power_Source)", conn);
            cmd.Parameters.AddWithValue("@Jet_Unique_Code", TextBox_JetCode.Text);
            cmd.Parameters.AddWithValue("@No_Of_Seats", TextBox_No_Of_Seats.Text);
            cmd.Parameters.AddWithValue("@Jet_Weight", TextBox_Jet_Weight.Text);

            cmd.Parameters.AddWithValue("@Engine_Power", ComboBox_EnginePower.SelectedItem.ToString());
            cmd.Parameters.AddWithValue("@Made_Year", TextBox_MadeYear.Text);
            cmd.Parameters.AddWithValue("@Power_Source", TextBox_PowerSource.Text);

            try
            {
                int result = cmd.ExecuteNonQuery();
                MessageBox.Show("E-Jet record saved Succesfully", "Add New E-Jet ", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
            }
            catch (Exception e1)
            {
                MessageBox.Show("E-Jet record Not saved Erorr :" + e1.Message, "Add New E-Jet", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            conn.Close();


            conn.Open();
            SqlCommand cmd1 = new SqlCommand("Insert into Pilot(Pilot_ID, Pilot_Name, Qualification, Pilot_Rank, Space_Hours, Jet_Unique_Code) VALUES (@Pilot_ID, @Pilot_Name, @Qualification, @Pilot_Rank, @Space_Hours, @Jet_Unique_Code)", conn);
            cmd1.Parameters.AddWithValue("@Pilot_ID", TextBox_PilotID.Text );
            cmd1.Parameters.AddWithValue("@Pilot_Name", TextBox_PilotName.Text );
            cmd1.Parameters.AddWithValue("@Qualification", TextBox_Qualificatn.Text );

            cmd1.Parameters.AddWithValue("@Pilot_Rank", TextBox_Pilot_rank.Text );
            cmd1.Parameters.AddWithValue("@Space_Hours", TextBox_Space_H.Text);
            cmd1.Parameters.AddWithValue("@Jet_Unique_Code", TextBox_JetCode.Text );
           
            try
            {
                int result = cmd1.ExecuteNonQuery();
                MessageBox.Show("Pilot record saved Succesfully", "Add New Pilot ", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
            }
            catch (Exception e1)
            {
                MessageBox.Show("Pilot record Not saved Erorr :" + e1.Message, "Add New Pilot", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            conn.Close();

            TextBox_PilotID.Text = string.Empty;
            TextBox_PilotName.Text = string.Empty;
            TextBox_Qualificatn.Text = string.Empty;
            TextBox_Space_H.Text = string.Empty;
            TextBox_Pilot_rank.Text = string.Empty;
            TextBox_JetCode.Text = string.Empty;
            TextBox_No_Of_Seats.Text = string.Empty;
            TextBox_MadeYear.Text = string.Empty;
            TextBox_Jet_Weight.Text = string.Empty;
            TextBox_PowerSource.Text = string.Empty;
            ComboBox_EnginePower.Text = string.Empty;
            
        }
    }
}

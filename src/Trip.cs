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
    public partial class Form_Trip : Form
    {
        SqlConnection conn;

        public Form_Trip()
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

        private void Form_Trip_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'eSpace_SolutionsDataSet.E_Jet' table. You can move, or remove it, as needed.
            this.e_JetTableAdapter.Fill(this.eSpace_SolutionsDataSet.E_Jet);
            // TODO: This line of code loads data into the 'eSpace_SolutionsDataSet.Trip' table. You can move, or remove it, as needed.
            this.tripTableAdapter.Fill(this.eSpace_SolutionsDataSet.Trip);

        }

        private void Button_Col_Save_Click(object sender, EventArgs e)
        {
            conn.Open();
            SqlCommand cmd = new SqlCommand("Insert into Trip(Trip_ID,Jet_Unique_Code,Launch_Date,Return_Date) VALUES (@Trip_ID,@Jet_Unique_Code,@Launch_Date,@Return_Date)", conn);
            cmd.Parameters.AddWithValue("@Trip_ID", TextBox_TripID.Text);
            cmd.Parameters.AddWithValue("@Jet_Unique_Code", ComboBox_Jet_Unique_Code.SelectedValue);
            cmd.Parameters.AddWithValue("@Launch_Date", DateTimePicker_LDate.Value);
            cmd.Parameters.AddWithValue("@Return_Date", DateTimePicker_RDate.Value);

            try
            {
                int result = cmd.ExecuteNonQuery();
                MessageBox.Show("Trip record saved Succesfully", " New Trip ", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
            }
            catch (Exception e1)
            {
                MessageBox.Show("Trip record Not saved Erorr :" + e1.Message, " New Trip", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            conn.Close();

            TextBox_TripID.Text = string.Empty;
            ComboBox_Jet_Unique_Code.Text = string.Empty;
            DateTimePicker_LDate.Value = DateTime.Today;
            DateTimePicker_RDate.Value = DateTime.Today;
        }
    }
}

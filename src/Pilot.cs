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
    public partial class Form_Pilot : Form
    {
        SqlConnection conn;
        string Pilot_id;
        public Form_Pilot(string Pil_id)
        {
            InitializeComponent();
            Pilot_id = Pil_id;
            conn = new SqlConnection("Data Source=YOUR_SQL_SERVER_NAME;Initial Catalog=ESpace_Solutions;Integrated Security=True");
            Load_Data();
        }

        private void Load_Data()
        {
            conn.Open();
            string sql = "select * from Pilot where [Pilot_ID]=" + Pilot_id;
            SqlCommand cmd = new SqlCommand(sql, conn);
            SqlDataReader da = cmd.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Load(da);
            this.DataGridView_TripDetails.DataSource = dt;
            conn.Close();


            string Ejet_Code = dt.Rows[0]["Jet_Unique_Code"].ToString();

            conn.Open();
            string sql2 = "select * from [E_Jet] where [Jet_Unique_Code]=" + Ejet_Code;
            SqlCommand cmd2 = new SqlCommand(sql2, conn);
            SqlDataReader da2 = cmd2.ExecuteReader();
            DataTable dt2 = new DataTable();
            dt2.Load(da2);
            this.DataGridView_EJet.DataSource = dt2;
            conn.Close();

            string Jet_Code = dt2.Rows[0]["Jet_Unique_Code"].ToString();

            conn.Open();
            string sql3 = "select * from [Trip] where [Jet_Unique_Code]=" + Jet_Code +" and [Launch_Date] >= GETDATE()";
            SqlCommand cmd3 = new SqlCommand(sql3, conn);
            SqlDataReader da3 = cmd3.ExecuteReader();
            DataTable dt3 = new DataTable();
            dt3.Load(da3);
            this.DataGridView_Work.DataSource = dt3;
            conn.Close();
           
        }

        private void LinkLabel_Logout_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            Login_Form frm = new Login_Form();
            frm.Show();
        }

        private void Form_Pilot_Load(object sender, EventArgs e)
        {
            

        }

        private void DataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}

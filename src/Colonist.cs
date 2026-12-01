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
    public partial class Form_Colonist : Form
    {
        SqlConnection conn;
        string colonist_id;

        public Form_Colonist(string col_id)
        {
            InitializeComponent();
            colonist_id = col_id;
            conn = new SqlConnection("Data Source=YOUR_SQL_SERVER_NAME;Initial Catalog=ESpace_Solutions;Integrated Security=True");
            Load_Data();
        }

        private void Load_Data()
        {
            conn.Open();
            string sql = "select * from Colonist_Details where [Colonist_ID]="+colonist_id;
            SqlCommand cmd = new SqlCommand(sql, conn);
            SqlDataReader da = cmd.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Load(da);
            this.DataGridColonistDetails.DataSource = dt;
            conn.Close();

            string col_lot_no = dt.Rows[0]["Colony_Lot_No"].ToString();

            conn.Open();
            string sql2 = "select * from [Colonist_Job_details] where [Colonist_ID]=" + colonist_id;
            SqlCommand cmd2 = new SqlCommand(sql2, conn);
            SqlDataReader da2 = cmd2.ExecuteReader();
            DataTable dt2 = new DataTable();
            dt2.Load(da2);
            this.DataGridJobDetails.DataSource = dt2;
            conn.Close();

            conn.Open();
            string sql3 = "select * from [House] where [Colony_Lot_No]=" + col_lot_no;
            SqlCommand cmd3 = new SqlCommand(sql3, conn);
            SqlDataReader da3 = cmd3.ExecuteReader();
            DataTable dt3 = new DataTable();
            dt3.Load(da3);
            this.DataGridHouse.DataSource = dt3;
            conn.Close();
        }
        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
           this.Hide();
           Login_Form frm = new Login_Form();
           frm.Show();
        }

        private void Form_Colonist_Load(object sender, EventArgs e)
        {
            
        }

        private void DataGridColonistDetails_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}

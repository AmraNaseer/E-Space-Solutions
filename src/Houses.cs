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
    public partial class Form_Houses : Form
    {
        SqlConnection conn;

        public Form_Houses()
        {
            InitializeComponent();
            conn = new SqlConnection("Data Source=YOUR_SQL_SERVER_NAME;Initial Catalog=ESpace_Solutions;Integrated Security=True");
            View_House_Load();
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
            SqlCommand cmd = new SqlCommand("Insert into House(Colony_Lot_No,No_of_Rooms,Square_Feet) VALUES (@Colony_Lot_No,@No_of_Rooms,@Square_Feet)", conn);
            cmd.Parameters.AddWithValue("@Colony_Lot_No", TextBox_Colony_L_N.Text);
            cmd.Parameters.AddWithValue("@No_of_Rooms", TextBox_No_Of_Rooms.Text);
            cmd.Parameters.AddWithValue("@Square_Feet", TextBox_S_Feet.Text);

           
            try
            {
                int result = cmd.ExecuteNonQuery();
                MessageBox.Show("House record saved Succesfully", "Add New House ", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
            }
            catch (Exception e1)
            {
                MessageBox.Show("House record Not saved Erorr :" + e1.Message, "Add New House", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            conn.Close();

            TextBox_Colony_L_N.Text = string.Empty;
            TextBox_No_Of_Rooms.Text = string.Empty;
            TextBox_S_Feet.Text = string.Empty;

            View_House_Load();
        }

        private void Form_Houses_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'eSpace_SolutionsDataSet.House' table. You can move, or remove it, as needed.
            this.houseTableAdapter.Fill(this.eSpace_SolutionsDataSet.House);

        }

        private void View_House_Load()
        {

            conn.Open();
            string sql = "select * from House ";
            SqlCommand cmd = new SqlCommand(sql, conn);
            SqlDataReader da = cmd.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Load(da);
            this.DataGridView_House.DataSource = dt;
            conn.Close();


        }

        private void DataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            var grid = (DataGridView)sender;


            if (grid.Columns[e.ColumnIndex].Name != "ColumnDelete")
                return;

            DataTable dt = (DataTable)grid.DataSource;
            string Colony_Lot_Number = dt.Rows[e.RowIndex][0].ToString();
            //string No_Of_Rooms = dt.Rows[e.RowIndex]["No_Of_Rooms"].ToString();
            //string Square_Feet = dt.Rows[e.RowIndex]["Square_Feet"].ToString();

            if (MessageBox.Show("Do you want to Delete House details of Colony Lot No " + Colony_Lot_Number + " ?", "Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;

            conn.Open();
            SqlCommand cmd = new SqlCommand("Delete from House where Colony_Lot_No =" + Colony_Lot_Number, conn);

            try
            {
                int result = cmd.ExecuteNonQuery();


            }
            catch (Exception e1)
            {
                MessageBox.Show("Record Not Deleted Erorr :" + e1.Message, "Leave Aproval", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            conn.Close();
           
            this.DataGridView_House.Update();
            this.DataGridView_House.Refresh();
            View_House_Load();
        }
    }
}

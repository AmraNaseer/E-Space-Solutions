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
    public partial class Login_Form : Form
    {
        SqlConnection conn;

        public Login_Form()
        {
            InitializeComponent();
            conn = new SqlConnection("Data Source=YOUR_SQL_SERVER_NAME;Initial Catalog=ESpace_Solutions;Integrated Security=True");
        }

        private void Label5_Click(object sender, EventArgs e)
        {

        }

        private void Button1_Click(object sender, EventArgs e)
        {
            if (CheckBox_Operator.Checked )
            {
                if (TextBox_UserID.Text == "REPLACE_OPERATOR_USERNAME" && TextBox_Password.Text == "REPLACE_OPERATOR_PASSWORD")
                {
                    Form_Operator frm = new Form_Operator();
                    frm.Show();
                    this.Hide();
                    return;
                }
                else 
                     MessageBox.Show("Invalid Username or Password.Please Enter valid Username and Password", "Invalid Credentials", MessageBoxButtons.OK, MessageBoxIcon.Error);
            
            }

            

            if (CheckBox_Suprident.Checked)
            { 
                if( TextBox_UserID.Text == "REPLACE_SUPERINTENDENT_USERNAME" && TextBox_Password.Text == "REPLACE_SUPERINTENDENT_PASSWORD")
               { 
                Form_Suprintendent frm = new Form_Suprintendent();
                frm.Show();
                this.Hide();
                return;
             }
                else 
                     MessageBox.Show("Invalid Username or Password.Please Enter valid Username and Password", "Invalid Credentials", MessageBoxButtons.OK, MessageBoxIcon.Error);
            
            }


            if (CheckBox_Admin.Checked)
            {
                if (TextBox_UserID.Text == "REPLACE_ADMIN_USERNAME" && TextBox_Password.Text == "REPLACE_ADMIN_USERNAME45#")
                {
                    Form_Administrator frm = new Form_Administrator();
                    frm.Show();
                    this.Hide();
                    return;
                }
                 else 
                     MessageBox.Show("Invalid Username or Password.Please Enter valid Username and Password", "Invalid Credentials", MessageBoxButtons.OK, MessageBoxIcon.Error);
            
            }
            
         

            


            if (CheckBox_Colonist.Checked )
            {
                conn.Open();
                SqlCommand cmd2 = new SqlCommand("select  Colonist_ID from Colonist_Details where Colonist_ID ='" + TextBox_UserID.Text + "'", conn);
                SqlDataReader da2 = cmd2.ExecuteReader();
                string UserID = "";
                while (da2.Read())
                {
                    UserID = da2.GetValue(0).ToString();
                }

                conn.Close();

                if (TextBox_UserID.Text == UserID && TextBox_Password.Text == "REPLACE_COLONIST_PASSWORD")
                {
                    Form_Colonist frm = new Form_Colonist(TextBox_UserID.Text);
                    frm.Show();
                    this.Hide();
                }
                else
                    MessageBox.Show("Invalid Username or Password.Please Enter valid Username and Password", "Invalid Credentials", MessageBoxButtons.OK, MessageBoxIcon.Error);
            
            }

            

            if (CheckBox_Pilot.Checked )
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("select  Pilot_ID from Pilot where Pilot_ID ='" + TextBox_UserID.Text + "'", conn);
                SqlDataReader da = cmd.ExecuteReader();
                string PilotID = "";
                while (da.Read())
                {
                    PilotID = da.GetValue(0).ToString();
                }

                conn.Close();
                if (TextBox_UserID.Text == PilotID && TextBox_Password.Text == "REPLACE_PILOT_PASSWORD")
                {
                    Form_Pilot frm = new Form_Pilot(TextBox_UserID.Text);
                    frm.Show();
                    this.Hide();
                }
                else
                    MessageBox.Show("Invalid Username or Password.Please Enter valid Username and Password", "Invalid Credentials", MessageBoxButtons.OK, MessageBoxIcon.Error);
            

            }
            
     
        }

        private void TextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void CheckBox_Operator_CheckedChanged(object sender, EventArgs e)
        {
           if (CheckBox_Operator.Checked)
           {
               CheckBox_Colonist.Checked = false;
               CheckBox_Pilot.Checked = false;
               CheckBox_Suprident.Checked = false;
               CheckBox_Admin.Checked = false;

           }
        }

        private void CheckBox_Pilot_CheckedChanged(object sender, EventArgs e)
        {
            if (CheckBox_Pilot.Checked)
            {
                CheckBox_Colonist.Checked = false;
                CheckBox_Operator.Checked = false;
                CheckBox_Suprident.Checked = false;
                CheckBox_Admin.Checked = false;

            }
        }

        private void CheckBox_Colonist_CheckedChanged(object sender, EventArgs e)
        {
            if (CheckBox_Colonist.Checked)
            {
                CheckBox_Pilot.Checked = false;
                CheckBox_Operator.Checked = false;
                CheckBox_Suprident.Checked = false;
                CheckBox_Admin.Checked = false;

            }
        }

        private void CheckBox_Admin_CheckedChanged(object sender, EventArgs e)
        {
            if (CheckBox_Admin.Checked)
            {
                CheckBox_Pilot.Checked = false;
                CheckBox_Operator.Checked = false;
                CheckBox_Suprident.Checked = false;
                CheckBox_Colonist.Checked = false;

            }
        }

        private void CheckBox_Suprident_CheckedChanged(object sender, EventArgs e)
        {
            if (CheckBox_Suprident.Checked)
            {
                CheckBox_Pilot.Checked = false;
                CheckBox_Operator.Checked = false;
                CheckBox_Admin.Checked = false;
                CheckBox_Colonist.Checked = false;

            }
        }
    }
}

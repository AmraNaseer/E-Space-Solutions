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
    public partial class Form_Colonist_and_Dependents : Form
    {
        SqlConnection conn;

        public Form_Colonist_and_Dependents()
        {
            InitializeComponent();
            conn = new SqlConnection("Data Source=YOUR_SQL_SERVER_NAME;Initial Catalog=ESpace_Solutions;Integrated Security=True");
        }

        private void Colonist_and_Dependents_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'eSpace_SolutionsDataSet.Colonist_Details' table. You can move, or remove it, as needed.
            this.colonist_DetailsTableAdapter.Fill(this.eSpace_SolutionsDataSet.Colonist_Details);
            // TODO: This line of code loads data into the 'eSpace_SolutionsDataSet.Trip' table. You can move, or remove it, as needed.
            this.tripTableAdapter.Fill(this.eSpace_SolutionsDataSet.Trip);
            // TODO: This line of code loads data into the 'eSpace_SolutionsDataSet.House' table. You can move, or remove it, as needed.
            this.houseTableAdapter.Fill(this.eSpace_SolutionsDataSet.House);

        }

        private void Panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Label28_Click(object sender, EventArgs e)
        {

        }

        private void Button_Dep_Delete_Click(object sender, EventArgs e)
        {

        }

        private void Label16_Click(object sender, EventArgs e)
        {

        }

        private void Label27_Click(object sender, EventArgs e)
        {

        }

        private void Label1_Click(object sender, EventArgs e)
        {

        }

        private void LinkLabel_Exit_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            Form_Operator frm = new Form_Operator();
            frm.Show();
        }

        private void Label3_Click(object sender, EventArgs e)
        {

        }

        private void Button_Col_Save_Click(object sender, EventArgs e)
        {
            conn.Open();
            string gender = "Male";
            if (RadioButton_Col_Female.Checked == true)
                gender = "Female";
            SqlCommand cmd = new SqlCommand("Insert into Colonist_Details(Colonist_ID,F_Name,M_Name,Surname,D_O_B,Qualification,Earth_Address,Contact_No,Col_Gender,Civil_Status,No_Of_Familymem,Colony_Lot_No,Trip_ID ) VALUES (@Colonist_ID,@F_Name,@M_Name,@Surname,@D_O_B,@Qualification,@Earth_Address,@Contact_No,@Col_Gender,@Civil_Status,@No_Of_Familymem,@Colony_Lot_No,@Trip_ID )", conn);
            cmd.Parameters.AddWithValue("@Colonist_ID", TextBox_Col_ID_Col.Text);
            cmd.Parameters.AddWithValue("@F_Name", TextBox_FName.Text);
            cmd.Parameters.AddWithValue("@M_Name", TextBox_MName.Text);
            cmd.Parameters.AddWithValue("@Surname", TextBox_SName.Text);
            cmd.Parameters.AddWithValue("@D_O_B", DateTimePicker_Col_D_O_B.Value);
            cmd.Parameters.AddWithValue("@Qualification", TextBox_Qualificatn.Text);
            cmd.Parameters.AddWithValue("@Earth_Address", TextBox_Col_Address.Text);
            cmd.Parameters.AddWithValue("@Contact_No", TextBox_ContctNo.Text);
            cmd.Parameters.AddWithValue("@Col_Gender", gender);
            cmd.Parameters.AddWithValue("@Civil_Status", TextBox_CivilStatus.Text);
            cmd.Parameters.AddWithValue("@No_Of_Familymem", TextBox_No_Of_Fam.Text);
            cmd.Parameters.AddWithValue("@Colony_Lot_No", ComboBox_Col_CLN.SelectedValue);
            cmd.Parameters.AddWithValue("@Trip_ID", ComboBox_Col_Trip_ID.SelectedValue);

            try
            {
                int result = cmd.ExecuteNonQuery();
                MessageBox.Show("Colonist record saved Succesfully", "Colonist Record ", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
            }
            catch (Exception e1)
            {
                MessageBox.Show("Colonist record Not saved Erorr :" + e1.Message, "Colonist Record", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            conn.Close();

            TextBox_Col_ID_Col.Text = string.Empty;
            TextBox_FName.Text = string.Empty;
            TextBox_MName.Text = string.Empty;
            TextBox_SName.Text = string.Empty;
            TextBox_CivilStatus.Text = string.Empty;
            TextBox_Col_Address.Text = string.Empty;
            TextBox_ContctNo.Text = string.Empty;
            TextBox_No_Of_Fam.Text = string.Empty;
            TextBox_Qualificatn.Text = string.Empty;
            DateTimePicker_Col_D_O_B.Value = DateTime.Today;
            ComboBox_Col_CLN.Text = string.Empty;
            RadioButton_Col_Male.Checked  = false;
            RadioButton_Col_Female.Checked = false;
            ComboBox_Col_Trip_ID.Text = string.Empty;



            conn.Open();
            SqlCommand cmd1 = new SqlCommand("Insert into Job(Job_ID,Job_Name) VALUES (@Job_ID,@Job_Name)", conn);
            cmd1.Parameters.AddWithValue("@Job_ID", TextBox_Col_JobID.Text);
            cmd1.Parameters.AddWithValue("@Job_Name", TextBox_Col_JobName.Text);
            


            try
            {
                int result = cmd1.ExecuteNonQuery();
                MessageBox.Show("Job record saved Succesfully", " Job Record ", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
            }
            catch (Exception e1)
            {
                MessageBox.Show("Job record Not saved Erorr :" + e1.Message, "Job Record", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            conn.Close();


           
        }

        private void Button_Dep_Save_Click(object sender, EventArgs e)
        {
             conn.Open();
             string gender = "Male";
             if (RadioButton_Dep_Female.Checked == true)
                 gender = "Female";
            SqlCommand cmd2 = new SqlCommand("Insert into Dependent_Details(Colonist_ID,Trip_ID,Dep_Name,D_O_B,Gender,Relationship_to_Colonist ) VALUES (@Colonist_ID,@Trip_ID,@Dep_Name,@D_O_B,@Gender,@Relationship_to_Colonist)", conn);
            cmd2.Parameters.AddWithValue("@Colonist_ID", comboBox_Dep_ColID.SelectedValue);
            cmd2.Parameters.AddWithValue("@Trip_ID", comboBox_Dep_TripID.SelectedValue);
            cmd2.Parameters.AddWithValue("@Dep_Name", TextBox_Dep_Name.Text);
            cmd2.Parameters.AddWithValue("@D_O_B", dateTimePicker_Dep_DOB.Value);
            cmd2.Parameters.AddWithValue("@Gender", gender);
            cmd2.Parameters.AddWithValue("@Relationship_to_Colonist", TextBox_Relationshp.Text);
            

            try
            {
                int result = cmd2.ExecuteNonQuery();
                MessageBox.Show("Dependent record saved Succesfully", "Add Dependent ", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
            }
            catch (Exception e1)
            {
                MessageBox.Show("Dependent record Not saved Erorr :" + e1.Message, "Add Dependent", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            conn.Close();

            comboBox_Dep_ColID.Text = string.Empty;
            TextBox_Dep_Name.Text = string.Empty;
            TextBox_Relationshp.Text = string.Empty;
            ComboBox_Col_Trip_ID.Text = string.Empty;
            dateTimePicker_Dep_DOB.Value = DateTime.Today;
            RadioButton_Dep_Male.Checked = false;
            RadioButton_Dep_Female.Checked = false;

        }
    }
}

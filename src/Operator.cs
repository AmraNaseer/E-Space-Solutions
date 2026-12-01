using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApplication1
{
    public partial class Form_Operator : Form
    {
        public Form_Operator()
        {
            InitializeComponent();
        }

        private void Label2_Click(object sender, EventArgs e)
        {

        }

        private void PictureBox1_Click(object sender, EventArgs e)
        {
            Form_Colonist_and_Dependents frm = new Form_Colonist_and_Dependents();
            frm.Show();
            this.Hide();
        }

        private void PictureBox2_Click(object sender, EventArgs e)
        {
            Form_Pilots_and_Jets frm = new Form_Pilots_and_Jets ();
            frm.Show();
            this.Hide();
        }

        private void PictureBox3_Click(object sender, EventArgs e)
        {
            Form_Houses frm = new Form_Houses();
            frm.Show();
            this.Hide();
        }

        private void PictureBox4_Click(object sender, EventArgs e)
        {
            Form_Trip frm = new Form_Trip();
            frm.Show();
            this.Hide();
        }

        private void LinkLabel_Logout_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            Login_Form frm = new Login_Form();
            frm.Show();
        }
    }
}

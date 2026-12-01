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
    public partial class Form_Administrator : Form
    {
        public Form_Administrator()
        {
            InitializeComponent();
        }

        private void LinkLabel_Logout_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            Login_Form frm = new Login_Form();
            frm.Show();
        }
    }
}

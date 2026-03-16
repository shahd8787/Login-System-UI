using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Login_project
{
    public partial class Sign_Form : Form
    {
        public Sign_Form()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void txt_FirstN_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void btn_continue2_Click(object sender, EventArgs e)
        {

            if (txt_FirstN.Text == "" && txt_LastN.Text == "" && txt_Email2.Text == "" && txt_password2.Text == "")
            {
                btn_continue2.Enabled = false;
                return;
            }
            else
            {   
                txt_FirstN.Enabled = false;
                txt_LastN.Enabled = false;
                txt_Email2.Enabled = false;
                txt_password2.Enabled = false;


                MessageBox.Show("Registration Completed Successfully" , "Sign in" , MessageBoxButtons.OK );

            }

        }

        private void btn_have_account_Click(object sender, EventArgs e)
        {
            Login_Form loginform2 = new Login_Form();
            loginform2.ShowDialog();
        }
    }
}

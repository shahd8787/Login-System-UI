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
    public partial class Login_Form : System.Windows.Forms.Form
    {
        public Login_Form()
        {
            InitializeComponent();
        }

        private void Login_Form_Load(object sender, EventArgs e)
        {

        }

        private void btn_Sgin_Click(object sender, EventArgs e)
        {
            if ( txt_Email1.Text == "" && txt_password1.Text == "")
            {
                btn_continue1.Enabled = false;
                return;
            }
            else
            {
                txt_Email1.Enabled = false;
                txt_password1.Enabled = false;

                if (btn_continue1.Tag.ToString() == txt_password1.Text)
                {
                    MessageBox.Show("Login Successfully", "Login", MessageBoxButtons.OK);
                }
                else
                {
                    MessageBox.Show("Wrong Password !", "Login", MessageBoxButtons.OK , MessageBoxIcon.Error);
                }


            }
        }

        private void btn_register_Click(object sender, EventArgs e)
        {
            Sign_Form Signform2 = new Sign_Form();
            Signform2.ShowDialog();
        }
    }
}

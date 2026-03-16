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
    public partial class interFace_Form : System.Windows.Forms.Form
    {
        public interFace_Form()
        {
            InitializeComponent();
        }

        private void interFace_Form_Load(object sender, EventArgs e)
        {

        }

        private void btn_login_Click(object sender, EventArgs e)
        {
            Login_Form loginForm = new Login_Form();
            loginForm.ShowDialog();
        }

        private void btn_Sgin_Click(object sender, EventArgs e)
        {
            Sign_Form signForm = new Sign_Form();
            signForm.ShowDialog();
        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AppLogin
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

       

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked == true)
            {
                tb_password.UseSystemPasswordChar = false;
            }
            else
            {
                tb_password.UseSystemPasswordChar = true;
            }
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            
        }

        private void bt_login1_Click(object sender, EventArgs e)
        {
            String username = "Panwipa";
            String password = "1234";
            String get_username = tb_username.Text;
            String get_password = tb_password.Text;

            if (username.Equals(get_username) && password.Equals(get_password))
            {
                Formuser formuser = new Formuser();
                formuser.Show();
                this.Hide();
                //MessageBox.Show("Wellcome" + get_username, "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Invalid Username or Password", "Alert", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cosmetic_Shop_MS
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void CrossBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ResetBtn_Click(object sender, EventArgs e)
        {
            UNameTb.Text = " ";
            PasswordTb.Text = " ";
        }

        private void LogBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (UNameTb.Text == " " && PasswordTb.Text == " ")
                {
                    MessageBox.Show("Missing Information");
                } else if (UNameTb.Text == "Admin" && PasswordTb.Text == "Password")
                {
                    MessageBox.Show("Login Successful");
                    Customer obj = new Customer();
                    obj.Show();
                    this.Hide();
                }
                else
                {
                }
            }
        }
    }
}

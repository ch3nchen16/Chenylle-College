using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MyCollegeCA
{
    public partial class Form1 : Form
    {
        HashCode hc = new HashCode();

        public Form1()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = "admin";
            string password = "1010222571875253404516994247219412521494146120148";
            //password = "bandit"

            string user = txtUser.Text;
            //string pass = txtPass.Text; //need to encrypt
            string pass = hc.Passhash(txtPass.Text);

            //does this equal that
            if (user == username)//does the user equal username 
            {
                if (pass == password)
                {
                    MessageBox.Show("You are logged in");
                    lblPass.Enabled = false;
                    lblUser.Enabled = false;
                    txtPass.Enabled = false;
                    txtUser.Enabled = false;
                    btnLogin.Enabled = false;
                    txtUser.Clear();
                    txtPass.Clear();

                    Option opt = new Option();
                    opt.ShowDialog();

                    //txtHash.Text = hc.passhash(pass);



                }
                else
                {
                    MessageBox.Show("Wrong password");
                }

            }
            else
            {
                MessageBox.Show("Wrong username");
            }




        
        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ColossalConcerts
{
    public partial class Login : Form
    {
        int FanAttempts = 0 ;
        int AdminAttempts = 0;
        
        public Login()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void clearToolStripMenuItem_Click(object sender, EventArgs e)
        {
            cmbLogin.SelectedIndex = -1;
            txtPassword.Text = "";
            cmbLogin.Focus();
        }

        private void loginToolStripMenuItem_Click(object sender, EventArgs e)
        {
                // convert the selected index from combobox to an integer value 
                int intSelectedIndex = cmbLogin.SelectedIndex;
                // Call the method for login validation
                bool blnFormInput = true;
                blnFormInput = ValidateFormInput(blnFormInput, intSelectedIndex);
                if (blnFormInput == true )
                {
                    if (intSelectedIndex == 0)
                    {
                        Admin f1 = new Admin();
                        this.Visible = false;
                        f1.ShowDialog();
                        this.Close();
                    }
                    
                    if (intSelectedIndex == 1)
                    {
                        Booking f1 = new Booking();
                        this.Visible = false;
                        f1.ShowDialog();
                        this.Close();
                    }
                }

        }

        private bool ValidateFormInput (bool blnFormInput, int intSelectedIndex)
        {
            if (intSelectedIndex == 0 && txtPassword.Text != "KHENSI")
            {
                AdminAttempts++;
                if (AdminAttempts >= 3)
                {
                    MessageBox.Show("Too many failed attempts for Fan. Program closing");
                    Application.Exit();
                }
                else
                {
                    MessageBox.Show("Incorrect Admin password.Attempts left:" + (3 - AdminAttempts));
                }
                blnFormInput = false;
            }

            if (intSelectedIndex == 1 && txtPassword.Text != "FAN")
            {
                FanAttempts++;
                if (FanAttempts >= 3)
                {
                    MessageBox.Show("Too many failed attempts for Fan. Program closing");
                    Application.Exit();
                }
                else
                {
                    MessageBox.Show("Incorrect Fan password. Attempts left:" + (3 - FanAttempts));
                }
                    
                blnFormInput = false;
            }
            return blnFormInput;
        }

        

    }
}

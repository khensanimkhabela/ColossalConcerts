using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ColossalConcerts
{
    public partial class Admin : Form
    {
        public Admin()
        {
            InitializeComponent();
        }

        public static string InputBox(string prompt, string title, string defaultValue)
        {
            InputBoxDialog ib = new InputBoxDialog();
            ib.FormPrompt = prompt;
            ib.FormCaption = title;
            ib.DefaultValue = defaultValue;
            ib.ShowDialog();
            string s = ib.InputResponse;
            ib.Close();
            return s;
        }


        private void btnReturn_Click(object sender, EventArgs e)
        {
            Login f1 = new Login ();
            this.Visible = false;
            f1.ShowDialog();
        }

        private void btnAddConcert_Click(object sender, EventArgs e)
        {
            string[] ConcertNameArray = new string[3];
            double[] GoldenCirclePriceArray = new double[3];

        for (int i=0; i < 3; i++)
            {
                ConcertNameArray [i] = InputBox("Please enter the concert name", "Concert Name", "");
                GoldenCirclePriceArray [i]  = Convert.ToInt32(InputBox("Please enter the concert prices", "Concert Prices", ""));

                BookingClassArray.ConcertName = ConcertNameArray;
                BookingClassArray.GoldenCirclePrice = GoldenCirclePriceArray;

            }
        }

        private void Admin_Load(object sender, EventArgs e)
        {

        }
    }
}

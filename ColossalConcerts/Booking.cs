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
    public partial class Booking : Form
    {
        public Booking()
        {
            InitializeComponent();
        }

        //declare constant
        double GeneralRATE = 0.80;
        double SeatedRATE = 0.75;
        double ProgRATE = 150;
        double LimoDrinksRATE = 1500;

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


        private void rdbDbn_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void clearToolStripMenuItem_Click(object sender, EventArgs e)
        {
            cmbConcert.SelectedIndex = -1;
            nudNumPeople.Value = 0;
            lblOutputMessage.Text = "XXXXX";
            lblCost.Text = "0.00";
            ckbLimo.Checked = false;
            ckbProgramme.Checked = false;
            rdbCPT.Checked = false;
            rdbDbn.Checked = false;
            rdbJoburg.Checked = false;
            rdbGoldCircle.Checked = false;
            rdbGeneral.Checked = false;
            rdbSeated.Checked = false;
            dateTimePicker1.Value = DateTime.Now;
        }

        private void Booking_Load(object sender, EventArgs e)
        {
            int intConcertCount;
            for (intConcertCount = 0; intConcertCount < BookingClassArray.ConcertName.Length; ++intConcertCount)
            {
                cmbConcert.Items.Add(BookingClassArray.ConcertName[intConcertCount]);
            }
        }

        private void bookingToolStripMenuItem_Click(object sender, EventArgs e)
        {

            //declare local variable 
            double AmtDue = 0;

            // set the boolean value to true 
            bool blnFormInput = true;

            // call the method to validate the form 
            blnFormInput = ValidateFormInput(blnFormInput);

            if (blnFormInput == true)
            {

                // Grab the index of the concert the user slected in the combobox
                int selectedConcertIndex = cmbConcert.SelectedIndex;

                //Use that index to pull the price from the global array 
                double GoldenCircleTicketPrice = BookingClassArray.GoldenCirclePrice[selectedConcertIndex];

                //call the method to calculate tickets
                AmtDue = CalculateTickets(AmtDue, GoldenCircleTicketPrice);

                //call the method to calculate the additional services
                AmtDue = CalculateAdditionalService(AmtDue);

                //Get the selected city 
                string selectedCity = "";
                if (rdbCPT.Checked)
                { selectedCity = "Cape Town"; }
                else if (rdbDbn.Checked)
                { selectedCity = "Durban"; }
                else if (rdbJoburg.Checked)
                { selectedCity = "Johannesburg"; }

                //Call the method to display output 
                DisplayOutput(AmtDue, selectedCity);
            }
        }

        private bool ValidateFormInput (bool blnFormInput)
        {
            if (cmbConcert.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a concert");
                blnFormInput = false;
            }

            if (nudNumPeople.Value < 0 )
            {
                MessageBox.Show("The number of people must be greater than zero");
                blnFormInput = false;
            }

            if (dateTimePicker1.Value < DateTime.Today.AddDays(14))
            {
                MessageBox.Show("Must book at least 14 days in advance");
                blnFormInput = false;
            }

            if (rdbCPT.Checked == false && rdbDbn.Checked == false && rdbJoburg.Checked == false)
            {
                MessageBox.Show("Please select a city");
                blnFormInput = false;
            }

            if (rdbGeneral.Checked == false && rdbGoldCircle.Checked == false && rdbSeated.Checked == false)
            {
                MessageBox.Show("Please select a seating");
                blnFormInput = false;
            }

            return blnFormInput;
        }

        private double CalculateTickets (double AmtDue, double GoldenCircleTicketPrice)
        {
            if (rdbGoldCircle.Checked)
            {
                AmtDue += GoldenCircleTicketPrice * (int)nudNumPeople.Value;
            }

            if (rdbGeneral.Checked)
            {
                AmtDue += (GoldenCircleTicketPrice * GeneralRATE) * (int)nudNumPeople.Value;
            }

            if (rdbSeated.Checked)
            {
                AmtDue += (GoldenCircleTicketPrice * SeatedRATE) * (int)nudNumPeople.Value;
            }

            return AmtDue;
        }
    
        private double CalculateAdditionalService (double AmtDue)
        {
            if (ckbProgramme.Checked)
            {
                AmtDue = AmtDue + ProgRATE;
            }

            if (ckbLimo.Checked)
            {
                AmtDue = AmtDue + LimoDrinksRATE;
            }
            return AmtDue; 
        }

        private void DisplayOutput (double AmtDue, string selectedCity)
        {
            lblOutputMessage.Text = "YOU HAVE BOOKED " + nudNumPeople.Value + " TICKET(S) FOR " + cmbConcert.SelectedItem.ToString() + " ON " + dateTimePicker1.Value.ToString("dddd d MMMM yyyy") + " IN " + selectedCity;
            lblCost.Text = AmtDue.ToString("C2");
        }
    }
}

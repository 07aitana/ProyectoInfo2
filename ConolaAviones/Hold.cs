using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using FlightLib;

namespace AirTrafficSimForms
{
    // =====================================================================
    // [EXTRA] Hold (Emma). Not part of the compulsory V3.
    // =====================================================================
    public partial class HoldForm : Form
    {
        FlightPlanList flightPlans;

        public HoldForm()
        {
            InitializeComponent();
        }

        public void SetFlightPlans(FlightPlanList flightPlans)
        {
            this.flightPlans = flightPlans;
        }

        // Checks the form and puts the flight on hold if the data is right (sender and e are unused).
        private void HoldBtn_Click(object sender, EventArgs e)
        {
            try
            {
                string id = IdBox.Text;
                int cycles = Convert.ToInt32(CyclesBox.Text);

                int result = flightPlans.HoldFlight(id, cycles);

                if (result == 0)
                {
                    new GameMessageForm().ShowSuccess("Flight " + id + " will wait " + cycles + " cycles.");
                    this.Close();
                }
                else if (result == -1)
                {
                    new GameMessageForm().ShowError("There is no flight with this ID.");
                }
                else if (result == -2)
                {
                    new GameMessageForm().ShowError("This flight has already arrived, it cannot hold.");
                }
                else
                {
                    new GameMessageForm().ShowError("The hold must be between 1 and 10 cycles.");
                }
            }
            catch (Exception)
            {
                new GameMessageForm().ShowError("The hold must be a whole number of cycles (for example 3).");
            }
        }

        // Closes the form (sender and e are unused).
        private void CloseBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

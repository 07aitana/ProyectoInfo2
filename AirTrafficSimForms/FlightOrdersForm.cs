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
    // [EXTRA] Training mode (Emma). Not part of the compulsory V3.
    // =====================================================================
    // AI NOTE: written with Claude (Anthropic) as part of the training mode. Reviewed by Emma.
    public partial class FlightOrdersForm : Form
    {
        TrainingGame game;
        FlightPlan flight;

        public FlightOrdersForm()
        {
            InitializeComponent();
        }

        // Receives the game and the flight, and shows its current values.
        public void SetFlight(TrainingGame game, FlightPlan flight)
        {
            this.game = game;
            this.flight = flight;

            labelSubtitle.Text = "Flight " + flight.GetId() + " (" + flight.GetAirline() + ")";
            SpeedBox.Text = Convert.ToString(Math.Round(flight.GetSpeed()));
            LevelBox.Text = Convert.ToString(flight.GetLevel());
            HoldBox.Text = Convert.ToString(Math.Round(flight.GetHoldCycles() * game.GetCycleTime()));
        }

        // Checks the boxes and gives the orders to the flight if they are right (sender and e are unused).
        private void ApplyBtn_Click(object sender, EventArgs e)
        {
            try
            {
                double speed = Convert.ToDouble(SpeedBox.Text);
                int level = Convert.ToInt32(LevelBox.Text);
                int hold = Convert.ToInt32(HoldBox.Text);

                int result = game.GiveOrders(flight.GetId(), speed, level, hold);

                if (result == 0)
                {
                    this.Close();
                }
                else if (result == -1 || result == -2)
                {
                    new GameMessageForm().ShowError("This flight is not in the air any more.");
                    this.Close();
                }
                else if (result == -3)
                {
                    new GameMessageForm().ShowError("The speed must be between 200 and 900 km/h.");
                }
                else if (result == -4)
                {
                    new GameMessageForm().ShowError("The level must be between 100 and 450.");
                }
                else
                {
                    new GameMessageForm().ShowError("The hold must be between 0 and 30 minutes.");
                }
            }
            catch (Exception)
            {
                new GameMessageForm().ShowError("Speed must be a number, and level and hold whole numbers.");
            }
        }

        // Closes the form without changing anything (sender and e are unused).
        private void CloseBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        // ===== [EXTRA] Enter key (Emma) =====
        // Enter goes to the next box, and in the last box it presses Apply orders (sender is the box).
        private void Box_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                if (sender == HoldBox)
                {
                    ApplyBtn.PerformClick();
                }
                else
                {
                    SelectNextControl((Control)sender, true, true, true, true);
                }
            }
        }
    }
}

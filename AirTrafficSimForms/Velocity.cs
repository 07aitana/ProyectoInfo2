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
    public partial class Velocity : Form
    {
        double speed;
        FlightPlanList flightPlans;

        int selectedRowIndex = -1;

        // Sets up the form for changing flight speeds.
        public Velocity()
        {
            InitializeComponent();
        }

        // Returns the last speed read from the form in km/h.
        public double GetSpeed()
        {
            return this.speed;
        }

        // Sets the flightPlans whose speeds can be changed.
        public void SetFlightPlans(FlightPlanList flightPlans)
        {
            this.flightPlans = flightPlans;
        }

        // Checks the new speed and updates the selected flight and its table row (sender and e are unused).

        private void UpDateBtn_Click(object sender, EventArgs e)
        {
            if (selectedRowIndex == -1)
            {
                new GameMessageForm().ShowError("Please select a flight.");
                return;
            }

            try
            {
                speed = Convert.ToDouble(VelocityChangeBox.Text);

                if (speed <= 0)
                {
                    new GameMessageForm().ShowError("Please enter a positive velocity.");
                    return;
                }

                string id = Convert.ToString(flightsGrid.Rows[selectedRowIndex].Cells[0].Value);
                FlightPlan flight = flightPlans.FindFlightById(id);

                // Saves the old speed before changing it.
                double oldSpeed = flight.GetSpeed();
                int oldLevel = flight.GetLevel();

                // Records the change only if the speed is different.
                if (oldSpeed != speed)
                {
                    SpeedChange change = new SpeedChange(
                        flight.GetId(),
                        flight.GetAirline(),
                        oldSpeed,
                        speed,
                        oldLevel,
                        oldLevel);

                    flightPlans.AddSpeedChange(change);
                }

                // Applies the new speed.
                flight.SetSpeed(speed);

                flightsGrid.Rows[selectedRowIndex].Cells[1].Value = speed;

                new GameMessageForm().ShowSuccess("Velocity updated successfully");
            }
            catch (Exception)
            {
                new GameMessageForm().ShowError("Please enter a valid velocity.");
            }
        }


        // Fills the table with the flights, their speeds and positions (sender and e are unused).
        private void Velocity_Load(object sender, EventArgs e)
        {
            flightsGrid.AllowUserToAddRows = false;
            flightsGrid.ReadOnly = true;

            flightsGrid.ColumnCount = 5;
            flightsGrid.RowCount = flightPlans.GetFlightCount();

            flightsGrid.Columns[0].HeaderText = "Id";
            flightsGrid.Columns[1].HeaderText = "Speed (km/h)";
            flightsGrid.Columns[2].HeaderText = "X";
            flightsGrid.Columns[3].HeaderText = "Y";
            flightsGrid.Columns[4].HeaderText = "Level";

            for (int i = 0; i < flightPlans.GetFlightCount(); i++)
            {
                FlightPlan flight = flightPlans.GetFlightPlan(i);

                flightsGrid.Rows[i].Cells[0].Value = flight.GetId();
                flightsGrid.Rows[i].Cells[1].Value = flight.GetSpeed();
                flightsGrid.Rows[i].Cells[2].Value =
                    flight.GetCurrentPosition().GetX().ToString("F2");
                flightsGrid.Rows[i].Cells[3].Value =
                    flight.GetCurrentPosition().GetY().ToString("F2");
                flightsGrid.Rows[i].Cells[4].Value = flight.GetLevel();
            }

            flightsGrid.ClearSelection();
        }

        // Saves the row number from e so the right flight is updated (sender is unused).
        private void flightsGrid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                selectedRowIndex = e.RowIndex;
            }
            else
            {
                new GameMessageForm().ShowError("Please click on a flight, not on the header.");
            }
        }
    }
}

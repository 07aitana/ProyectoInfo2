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
using UserDatabase;

namespace AirTrafficSimForms
{
    public partial class FlightDataGridForm : Form
    {
        FlightPlanList flightPlans;

        // Sets up the flight table form.
        public FlightDataGridForm()
        {
            InitializeComponent();
        }

        // Sets the flightPlans to show in the table.
        public void SetFlightPlans(FlightPlanList flightPlans)
        {
            this.flightPlans = flightPlans;
        }

        // Fills the table with the flights and their current positions (sender and e are unused).
        private void FlightData_Load(object sender, EventArgs e)
        {
            flightsGrid.AllowUserToAddRows = false;

            flightsGrid.ColumnCount = 8;
            flightsGrid.RowCount = flightPlans.GetFlightCount();

            flightsGrid.Columns[0].HeaderText = "Id";
            flightsGrid.Columns[1].HeaderText = "Airline";
            flightsGrid.Columns[2].HeaderText = "Speed (km/h)";
            flightsGrid.Columns[3].HeaderText = "X";
            flightsGrid.Columns[4].HeaderText = "Y";
            flightsGrid.Columns[5].HeaderText = "Level";
            flightsGrid.Columns[6].HeaderText = "Airline phone";
            flightsGrid.Columns[7].HeaderText = "Airline email";

            DatabaseManager db = new DatabaseManager();

            for (int i = 0; i < flightPlans.GetFlightCount(); i++)
            {
                FlightPlan flight = flightPlans.GetFlightPlan(i);

                flightsGrid.Rows[i].Cells[0].Value = flight.GetId();
                flightsGrid.Rows[i].Cells[1].Value = flight.GetAirline();
                flightsGrid.Rows[i].Cells[2].Value = flight.GetSpeed();
                flightsGrid.Rows[i].Cells[3].Value = flight.GetCurrentPosition().GetX().ToString("F2");
                flightsGrid.Rows[i].Cells[4].Value = flight.GetCurrentPosition().GetY().ToString("F2");
                flightsGrid.Rows[i].Cells[5].Value = flight.GetLevel();
                DataRow contact = db.ReadCompanyContact(flight.GetAirline());

                if (contact == null)
                {
                    flightsGrid.Rows[i].Cells[6].Value = "Unknown";
                    flightsGrid.Rows[i].Cells[7].Value = "Unknown";
                }
                else
                {
                    flightsGrid.Rows[i].Cells[6].Value = contact["phone"];
                    flightsGrid.Rows[i].Cells[7].Value = contact["email"];
                }
            }

            flightsGrid.ClearSelection();
        }

        // Uses the row in e to show distances from that flight to the others (sender is unused).
        private void flightsGrid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                new GameMessageForm().ShowError("Please click on a flight, not on the header.");
                return;
            }

            string id = Convert.ToString(flightsGrid.Rows[e.RowIndex].Cells[0].Value);
            FlightPlan flight1 = flightPlans.FindFlightById(id);

            string message = "Distances from flight " + flight1.GetId() + ":\n\n";

            for (int i = 0; i < flightPlans.GetFlightCount(); i++)
            {
                FlightPlan flight2 = flightPlans.GetFlightPlan(i);

                if (flight2.GetId() != flight1.GetId())
                {
                    double distance = flight1.DistanceTo(flight2);

                    message += flight2.GetId() + ": " + distance.ToString("F2") + "\n";
                }
            }

            new GameMessageForm().ShowInfo("\u2708  FLIGHT DISTANCES", message);
        }

        // Closes the flight table (sender and e are unused).
        
        private void CloseBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

using FlightLib;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AirTrafficSimForms
{
    public partial class SpeedChangesForm : Form
    {
        public SpeedChangesForm()
        {
            InitializeComponent();
        }

        // Receives the changes and displays them in the table.
        public void SetSpeedChanges(List<SpeedChange> changes)
        {
            changesGrid.Columns.Clear();
            changesGrid.Rows.Clear();

            changesGrid.Columns.Add("FlightID", "Flight ID");
            changesGrid.Columns.Add("Company", "Company");
            changesGrid.Columns.Add("OldSpeed", "Old speed");
            changesGrid.Columns.Add("NewSpeed", "New speed");
            changesGrid.Columns.Add("OldLevel", "Old level");
            changesGrid.Columns.Add("NewLevel", "New level");

            for (int i = 0; i < changes.Count; i++)
            {
                SpeedChange change = changes[i];

                changesGrid.Rows.Add(
                    change.GetFlightId(),
                    change.GetCompany(),
                    change.GetOldSpeed(),
                    change.GetNewSpeed(),
                    change.GetOldLevel(),
                    change.GetNewLevel());
            }
        }

    }
}

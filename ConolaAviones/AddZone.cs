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
    public partial class AddZoneForm : Form
    {
        // TODO (Emma): attribute with the list where the new zones are added.

        // Sets up the form for adding a restricted zone.
        public AddZoneForm()
        {
            InitializeComponent();
        }

        // TODO (Emma): SetZones method that receives the list of zones.

        // Checks the form and adds the zone if its name is new (sender and e are unused).
        private void AddZoneBtn_Click(object sender, EventArgs e)
        {
            // TODO (Emma)
        }

        // Fills the boxes with an example zone (sender and e are unused).
        private void AutoFillBtn_Click(object sender, EventArgs e)
        {
            // TODO (Emma)
        }

        // Closes the form (sender and e are unused).
        private void CloseBtn_Click(object sender, EventArgs e)
        {
            // TODO (Emma)
        }
    }
}

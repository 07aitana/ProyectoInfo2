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
    // [EXTRA] Restricted zones (Emma). Not part of the compulsory V3.
    // =====================================================================
    public partial class AddZoneForm : Form
    {
        ZoneList zones;

        public AddZoneForm()
        {
            InitializeComponent();
        }

        public void SetZones(ZoneList zones)
        {
            this.zones = zones;
        }

        // Checks the form and adds the zone if its name is new.
        private void AddZoneBtn_Click(object sender, EventArgs e)
        {
            try
            {
                string name = NameBox.Text;
                double x = Convert.ToDouble(XBox.Text);
                double y = Convert.ToDouble(YBox.Text);
                double radius = Convert.ToDouble(RadiusBox.Text);
                int minLevel = Convert.ToInt32(MinLevelBox.Text);
                int maxLevel = Convert.ToInt32(MaxLevelBox.Text);

                if (name == "" || name.Contains(" "))
                {
                    new GameMessageForm().ShowError("The zone name cannot be empty or contain spaces.");
                    return;
                }

                if (radius <= 0)
                {
                    new GameMessageForm().ShowError("The radius cannot be 0 or negative");
                    return;
                }

                if (minLevel < 0 || maxLevel > 600 || minLevel >= maxLevel)
                {
                    new GameMessageForm().ShowError("The levels must be between 0 and 600, and the lowest smaller than the highest\n(for example from 100 to 250).");
                    return;
                }

                Zone newZone = new Zone(name, x, y, radius, minLevel, maxLevel);
                bool added = zones.AddZone(newZone);

                if (!added)
                {
                    new GameMessageForm().ShowError("A zone with this name already exists.");
                    return;
                }

                new GameMessageForm().ShowSuccess("Zone added successfully");
                NameBox.Clear();
                XBox.Clear();
                YBox.Clear();
                RadiusBox.Clear();
                MinLevelBox.Clear();
                MaxLevelBox.Clear();
            }
            catch (Exception)
            {
                new GameMessageForm().ShowError("Error adding the zone. X, Y and the radius must be numbers, and the levels whole numbers.");
            }
        }

        // Fills the boxes with an example zone
        private void AutoFillBtn_Click(object sender, EventArgs e)
        {
            NameBox.Text = "Military_F32";
            XBox.Text = "200";
            YBox.Text = "250";
            RadiusBox.Text = "25";
            MinLevelBox.Text = "100";
            MaxLevelBox.Text = "250";
        }

        private void CloseBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        // ===== [EXTRA] Enter key (Emma) =====
        // Enter goes to the next box, and in the last box it presses Add zone (sender is the box).
        private void Box_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                if (sender == MaxLevelBox)
                {
                    AddZoneBtn.PerformClick();
                }
                else
                {
                    SelectNextControl((Control)sender, true, true, true, true);
                }
            }
        }
    }
}

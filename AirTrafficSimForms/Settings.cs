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
    public partial class SettingsForm : Form
    {
        double SafetyDistance;
        double CycleTime;

        // Sets up the simulation settings form.
        public SettingsForm()
        {
            InitializeComponent();
        }

        // Saves the safety distance and cycle time if both are finite and above zero (sender and e are unused).
        private void btnLoad_Click(object sender, EventArgs e)
        {
            if (txtSafetyDistance.Text == "" ||
                txtCycleTime.Text == "")
            {
                new GameMessageForm().ShowError("All fields must be completed.");
                return;
            }

            try
            {
                double safetyDistance = Convert.ToDouble(txtSafetyDistance.Text);
                double cycleTime = Convert.ToDouble(txtCycleTime.Text);

                if (double.IsNaN(safetyDistance) || double.IsInfinity(safetyDistance) ||
                    double.IsNaN(cycleTime) || double.IsInfinity(cycleTime) ||
                    safetyDistance <= 0 || cycleTime <= 0)
                {
                    new GameMessageForm().ShowError("Values must be greater than zero.");
                    return;
                }

                SafetyDistance = safetyDistance;
                CycleTime = cycleTime;

                new GameMessageForm().ShowSuccess("Parameters loaded correctly.");

                txtSafetyDistance.Clear();
                txtCycleTime.Clear();
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch
            {
                new GameMessageForm().ShowError("The numerical data are not correct.");
            }
        }

        // Returns the safety distance in kilometers.
        public double GetSafetyDistance()
        {
            return SafetyDistance;
        }

        // Returns the length of one simulation step in minutes.
        public double GetCycleTime()
        {
            return CycleTime;
        }


        // ===== [EXTRA] Enter key (Emma) =====
        // Enter goes to the next box, and in the last box it presses Save (sender is the box).
        private void Box_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                if (sender == txtCycleTime)
                {
                    btnLoad.PerformClick();
                }
                else
                {
                    SelectNextControl((Control)sender, true, true, true, true);
                }
            }
        }
    }
}

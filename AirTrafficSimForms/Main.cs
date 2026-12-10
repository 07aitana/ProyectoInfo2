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
    public partial class MainForm : Form
    {
        FlightPlanList flightPlans = new FlightPlanList();
        double cycleTime;
        double safetyDistance;
        bool settingsLoaded;
        private string username; // [EXTRA training] name for the ranking

        // Sets up the main menu.
        public MainForm()
        {
            InitializeComponent();
        }

        // Lets the user choose a flight file and shows whether it loaded (sender and e are unused).
        private void LoadFlightsBtn_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "Text files (*.txt)|*.txt";
            openFileDialog1.Title = "Select a flight data file";

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string filePath = openFileDialog1.FileName;

                    int result = flightPlans.LoadFlights(filePath);

                    if (result == 0)
                    {
                        new GameMessageForm().ShowSuccess(flightPlans.GetFlightCount() + " flights loaded successfully.");
                    }
                    else if (result == -1)
                    {
                        new GameMessageForm().ShowError("The file does not exist.");
                    }
                    else if (result == -2)
                    {
                        new GameMessageForm().ShowError("The file does not contain any flight.");
                    }
                    else if (result == -3)
                    {
                        new GameMessageForm().ShowError("The file has a wrong line. Each line must be:\nID Company Xinitial Yinitial Xfinal Yfinal Speed Level\n(speed and level must be greater than 0).\nNo flights have been loaded.");
                    }
                    else
                    {
                        new GameMessageForm().ShowError("The file has two flights with the same ID. No flights have been loaded.");
                    }
                }
                catch (Exception)
                {
                    new GameMessageForm().ShowError("Error loading the file. Please check its contents.");
                }
            }
        }

        // Opens settings and saves the values if the user confirms (sender and e are unused).
        private void SettingsBtn_Click(object sender, EventArgs e)
        {
            SettingsForm settings = new SettingsForm();

            if (settings.ShowDialog() == DialogResult.OK)
            {
                cycleTime = settings.GetCycleTime();
                safetyDistance = settings.GetSafetyDistance();
                settingsLoaded = true;
            }
        }

        // Starts the simulation if flights and settings are ready (sender and e are unused).
        private void SimulationBtn_Click(object sender, EventArgs e)
        {
            if (!settingsLoaded)
            {
                new GameMessageForm().ShowError("First enter the safety distance and cycle time.");
                return;
            }

            if (flightPlans.GetFlightCount() == 0)
            {
                new GameMessageForm().ShowError("You must load the flight plans first.");
                return;
            }

            SimulationForm simulationForm = new SimulationForm();
            simulationForm.ConfigureSimulation(flightPlans, cycleTime, safetyDistance);
            simulationForm.SetZones(zones); // [EXTRA zones]
            simulationForm.ShowDialog();
        }

        // Opens the form for adding a flight by hand (sender and e are unused).
        private void AddFlightBtn_Click(object sender, EventArgs e)
        {
            AddFlightForm addFlightForm = new AddFlightForm();
            addFlightForm.SetFlightPlans(flightPlans);
            addFlightForm.ShowDialog();
        }

        // [V3] Opens the list of speed changes (sender and e are unused).
        private void SpeedChangesBtn_Click(object sender, EventArgs e)
        {
            SpeedChangesForm changesForm = new SpeedChangesForm();

            changesForm.SetSpeedChanges(flightPlans.GetSpeedChanges());

            changesForm.ShowDialog();
        }

        // [V3] Opens the airline companies database (sender and e are unused).
        private void companiesButton_Click(object sender, EventArgs e)
        {
            Companies form = new Companies();
            form.ShowDialog();
        }


        // #####################################################################################
        // #  [EXTRA] FUNCTIONALITIES THAT ARE NOT PART OF THE COMPULSORY V3 (Emma)            #
        // #  Restricted zones and training mode. You can ignore them in a V3 exam.            #
        // #####################################################################################

        ZoneList zones = new ZoneList();

        // [EXTRA zones] Lets the user choose a restricted zones file and shows whether it loaded (sender and e are unused).
        private void LoadZonesBtn_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "Text files (*.txt)|*.txt";
            openFileDialog1.Title = "Select a restricted zones file";

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    int result = zones.LoadZones(openFileDialog1.FileName);

                    if (result == 0)
                    {
                        new GameMessageForm().ShowSuccess(zones.GetZoneCount() + " zones loaded successfully.");
                    }
                    else if (result == -1)
                    {
                        new GameMessageForm().ShowError("The file does not exist.");
                    }
                    else if (result == -2)
                    {
                        new GameMessageForm().ShowError("The file does not contain any zone.");
                    }
                    else if (result == -3)
                    {
                        new GameMessageForm().ShowError("The file has a wrong line. Each line must be:\nName X Y Radius MinLevel MaxLevel\n(radius greater than 0 and MinLevel smaller than MaxLevel).\nNo zones have been loaded.");
                    }
                    else
                    {
                        new GameMessageForm().ShowError("The file has two zones with the same name. No zones have been loaded.");
                    }
                }
                catch (Exception)
                {
                    new GameMessageForm().ShowError("Error loading the zones file. Please check its contents.");
                }
            }
        }

        // [EXTRA zones] Opens the form for adding a restricted zone by hand (sender and e are unused).
        private void AddZoneBtn_Click(object sender, EventArgs e)
        {
            AddZoneForm addZoneForm = new AddZoneForm();
            addZoneForm.SetZones(zones);
            addZoneForm.ShowDialog();
        }

        // [EXTRA training] Opens the training mode, where the user plays as a controller (sender and e are unused).
        private void TrainingBtn_Click(object sender, EventArgs e)
        {
            TrainingForm trainingForm = new TrainingForm();
            trainingForm.SetZones(zones);
            trainingForm.SetUsername(username);
            trainingForm.ShowDialog();
        }


        // [EXTRA training] Stores the name of the user who logged in, for the training ranking.
        public void SetUsername(string username)
        {
            this.username = username;
        }
    }
}

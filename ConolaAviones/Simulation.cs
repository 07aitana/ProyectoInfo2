using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using FlightLib;
using System.Drawing.Drawing2D;

namespace AirTrafficSimForms
{
    public partial class SimulationForm : Form
    {
        FlightPlanList flightPlans;
        double CycleTime;
        double SafetyDistance;
        double minX;
        double maxX;
        double minY;
        double maxY;
        bool predictedConflictsChecked = false;
        bool separationAlertShown = false;

        // Sets up the simulation form.
        public SimulationForm()
        {
            InitializeComponent();
        }

        // Sets the flightPlans to run, the cycleTime in minutes and the safetyDistance in km.
        // Works out how much space the drawing needs.
        public void ConfigureSimulation(FlightPlanList flightPlans, double cycleTime, double safetyDistance)
        {
            this.flightPlans = flightPlans;
            originalFlights = flightPlans.Copy(); // [EXTRA full restart]
            this.CycleTime = cycleTime;
            this.SafetyDistance = safetyDistance;

            CalculateDrawingBounds();
        }

        // Finds how much space is needed to draw all the routes and safety circles.
        private void CalculateDrawingBounds()
        {
            minX = double.MaxValue;
            maxX = double.MinValue;
            minY = double.MaxValue;
            maxY = double.MinValue;

            for (int i = 0; i < flightPlans.GetFlightCount(); i++)
            {
                FlightPlan flight = flightPlans.GetFlightPlan(i);

                double xInicial = flight.GetInitialPosition().GetX();
                double yInicial = flight.GetInitialPosition().GetY();

                double xFinal = flight.GetDestination().GetX();
                double yFinal = flight.GetDestination().GetY();

                minX = Math.Min(minX, Math.Min(xInicial, xFinal));
                maxX = Math.Max(maxX, Math.Max(xInicial, xFinal));

                minY = Math.Min(minY, Math.Min(yInicial, yFinal));
                maxY = Math.Max(maxY, Math.Max(yInicial, yFinal));
            }

            double SecurutyRadio = SafetyDistance / 2;

            minX = minX - SecurutyRadio;
            maxX = maxX + SecurutyRadio;

            minY = minY - SecurutyRadio;
            maxY = maxY + SecurutyRadio;

            // [EXTRA zones]
            for (int i = 0; i < zones.GetZoneCount(); i++)
            {
                Zone zone = zones.GetZone(i);

                double x = zone.GetPosition().GetX();
                double y = zone.GetPosition().GetY();
                double radius = zone.GetRadius();

                minX = Math.Min(minX, x - radius);
                maxX = Math.Max(maxX, x + radius);

                minY = Math.Min(minY, y - radius);
                maxY = Math.Max(maxY, y + radius);
            }

            if (maxX == minX)
            {
                maxX = minX + 1;
            }

            if (maxY == minY)
            {
                maxY = minY + 1;
            }
        }

        // Uses e.Graphics to draw the routes, planes and safety circles (sender is unused).
        private void panelAirspace_Paint(object sender, PaintEventArgs e)
        {
            if (flightPlans == null || flightPlans.GetFlightCount() == 0)
            {
                return;
            }

            Graphics g = e.Graphics;

            Pen pen = new Pen(Color.Black, 2);
            g.DrawRectangle(
                pen,
                10,
                10,
                panelAirspace.Width - 20,
                panelAirspace.Height - 20
            );

            double margin = 40;

            double width = panelAirspace.Width - 2 * margin;
            double height = panelAirspace.Height - 2 * margin;

            double scaleX = width / (maxX - minX);
            double scaleY = height / (maxY - minY);
            double scale = Math.Min(scaleX, scaleY);
            DrawZones(g, margin, scale); // [EXTRA zones]
            DrawAirports(g, margin, scale); // [EXTRA sequencer]

            // Each circle has half the safety distance as its radius.
            int radius = Convert.ToInt32(SafetyDistance / 2 * scale);

            for (int i = 0; i < flightPlans.GetFlightCount(); i++)
            {
                FlightPlan flight = flightPlans.GetFlightPlan(i);

                double xInicial = flight.GetInitialPosition().GetX();
                double yInicial = flight.GetInitialPosition().GetY();

                double x = flight.GetCurrentPosition().GetX();
                double y = flight.GetCurrentPosition().GetY();

                // [EXTRA smooth drawing]
                Position drawn = GetDrawPosition(i);
                x = drawn.GetX();
                y = drawn.GetY();
                bool drawnArrived = IsDrawnArrived(i);

                // Flip Y because screen coordinates increase from top to bottom.
                int pxInicial = Convert.ToInt32(margin + (xInicial - minX) * scale);
                int pyInicial = Convert.ToInt32(margin + (maxY - yInicial) * scale);

                int px = Convert.ToInt32(margin + (x - minX) * scale);
                int py = Convert.ToInt32(margin + (maxY - y) * scale);

                double xFinal = flight.GetDestination().GetX();
                double yFinal = flight.GetDestination().GetY();

                int pxFinal = Convert.ToInt32(margin + (xFinal - minX) * scale);
                int pyFinal = Convert.ToInt32(margin + (maxY - yFinal) * scale);

                Pen traveledPathPen = new Pen(Color.Black, 2);
                g.DrawLine(traveledPathPen, pxInicial, pyInicial, px, py);
                Pen remainingPathPen = new Pen(Color.Blue, 2);
                g.DrawLine(remainingPathPen, px, py, pxFinal, pyFinal);

                Color separationColor = Color.Green;

                for (int j = 0; j < flightPlans.GetFlightCount(); j++)
                {
                    if (i != j)
                    {
                        FlightPlan otherFlight = flightPlans.GetFlightPlan(j);

                        if (flight.IsInConflictWith(otherFlight, SafetyDistance))
                        {
                            separationColor = Color.Red;
                        }
                    }
                }

                Pen penSafety = new Pen(separationColor, 2);
                g.DrawEllipse(
                    penSafety,
                    px - radius,
                    py - radius,
                    radius * 2,
                    radius * 2
                );

                if (drawnArrived)
                {
                    DrawPlane(g, Brushes.Green, px, py, pxInicial, pyInicial, pxFinal, pyFinal); // [EXTRA smooth drawing]

                    DrawLabel(g, flight.GetId() + " FL" + flight.GetLevel() + " (ARRIVED)", Brushes.Green, px, py); // [EXTRA readable labels]
                }

                else if (flight.GetHoldCycles() > 0)
                {
                    // [EXTRA hold]
                    DrawPlane(g, Brushes.DarkOrange, px, py, pxInicial, pyInicial, pxFinal, pyFinal);

                    DrawLabel(g, flight.GetId() + " FL" + flight.GetLevel() + " (HOLD " + flight.GetHoldCycles() + ")", Brushes.DarkOrange, px, py); // [EXTRA readable labels]
                }

                else
                {
                    DrawPlane(g, Brushes.Blue, px, py, pxInicial, pyInicial, pxFinal, pyFinal); // [EXTRA smooth drawing]

                    DrawLabel(g, flight.GetId() + " FL" + flight.GetLevel(), Brushes.Blue, px, py); // [EXTRA readable labels]
                }

                DrawLandingOrder(g, flight, px, py); // [EXTRA sequencer]
            }
        }

        // Moves the flights one step and warns if they get too close (sender and e are unused).
        private void btnmove_Click(object sender, EventArgs e)
        {
            CheckForZoneCrossings(); // [EXTRA zones]
            CheckForPredictedConflicts();

            flightPlans.Advance(CycleTime);

            panelAirspace.Invalidate();

            CheckSeparationAlert();
            CheckZoneAlert(); // [EXTRA zones]
        }

        // Checks for future conflicts and starts the timer (sender and e are unused).
        private void btnStart_Click(object sender, EventArgs e)
        {
            CheckForZoneCrossings(); // [EXTRA zones]
            CheckForPredictedConflicts();

            timer1.Interval = 1000 / framesPerCycle; // [EXTRA smooth drawing]
            frame = framesPerCycle; // [EXTRA smooth drawing] continue from where the planes are now
            timer1.Start();
        }

        // Checks once for future conflicts and offers to change speeds if needed.
        private void CheckForPredictedConflicts()
        {
            if (!predictedConflictsChecked)
            {
                predictedConflictsChecked = true;

                if (flightPlans.HasPredictedConflicts(SafetyDistance))
                {
                    DialogResult answer = new GameMessageForm().ShowQuestion("\u26A0  CONFLICT DETECTED",
                        "If nothing changes, some flights will come closer than the safety distance.\n\n"
                        + "Do you want to see the recommended changes of speed and level?",
                        "Solve it", "Not now");

                    if (answer == DialogResult.Yes)
                    {
                        OfferConflictResolution();
                    }
                }
            }
        }

        // Stops the timer to pause the simulation (sender and e are unused).
        private void btnStop_Click(object sender, EventArgs e)
        {
            timer1.Stop();
        }

        // Moves the flights one step and stops the timer when all have arrived (sender and e are unused).
        private void timer1_Tick(object sender, EventArgs e)
        {
            // [EXTRA smooth drawing]
            if (DrawNextFrame())
            {
                return;
            }
            SavePreviousPositions(); // [EXTRA smooth drawing]

            flightPlans.Advance(CycleTime);

            panelAirspace.Invalidate();

            CheckSeparationAlert();
            CheckZoneAlert(); // [EXTRA zones]

            if (flightPlans.AllFlightsHaveArrived())
            {
                timer1.Stop();
                new GameMessageForm().ShowInfo("\u2708  SIMULATION FINISHED", "All the flights have arrived at their destination.");
            }
        }

        // Opens the flight table (sender and e are unused).
        private void btnData_Click(object sender, EventArgs e)
        {
            FlightDataGridForm flightDataForm = new FlightDataGridForm();

            flightDataForm.SetFlightPlans(flightPlans);

            flightDataForm.Show();
        }

        // Uses the click position in e to open details for a nearby plane (sender is unused).
        private void panelAirspace_MouseClick(object sender, MouseEventArgs e)
        {
            double margin = 40;

            double width = panelAirspace.Width - 2 * margin;
            double height = panelAirspace.Height - 2 * margin;

            double scaleX = width / (maxX - minX);
            double scaleY = height / (maxY - minY);
            double scale = Math.Min(scaleX, scaleY);
            
            for (int i = 0; i < flightPlans.GetFlightCount(); i++)
            {
                FlightPlan flight = flightPlans.GetFlightPlan(i);

                double x = flight.GetCurrentPosition().GetX();
                double y = flight.GetCurrentPosition().GetY();

                int px = Convert.ToInt32(margin + (x - minX) * scale);
                int py = Convert.ToInt32(margin + (maxY - y) * scale);

                double distancia = Math.Sqrt(
                    Math.Pow(e.X - px, 2) +
                    Math.Pow(e.Y - py, 2)
                );

                if (distancia < 15)
                {
                    AircraftInformationForm aircraftInformationForm = new AircraftInformationForm();
                    aircraftInformationForm.SetFlightPlan(flight);
                    aircraftInformationForm.Show();
                    return;
                }
            }
        }

        // Shows whether any flights will get too close (sender and e are unused).
        private void btnCheck_Click(object sender, EventArgs e)
        {
            if (flightPlans.HasPredictedConflicts(SafetyDistance))
            {
                new GameMessageForm().ShowWarning("CONFLICT", "The flights WILL be in conflict if nothing changes.");
            }
            else
            {
                new GameMessageForm().ShowSuccess("The flights will NOT be in conflict.");
            }
        }

        // Opens the speed editor and resets the conflict checks when it closes (sender and e are unused).
        private void ChangeVelocityBtn_Click(object sender, EventArgs e)
        {
            Velocity velocityForm = new Velocity();

            velocityForm.SetFlightPlans(flightPlans);
            velocityForm.ShowDialog();

            predictedConflictsChecked = false;
            separationAlertShown = false;

            panelAirspace.Invalidate();
        }

        // Tries new speeds on a copy and applies them if the user agrees.
        private void OfferConflictResolution()
        {
            FlightPlanList proposedFlights = flightPlans.Copy();

            if (proposedFlights.TryResolveConflicts(SafetyDistance))
            {
                string message = "";

                for (int a = 0; a < flightPlans.GetFlightCount(); a++)
                {
                    FlightPlan original = flightPlans.GetFlightPlan(a);
                    FlightPlan updatedFlight = proposedFlights.GetFlightPlan(a);

                    if (original.GetSpeed() != updatedFlight.GetSpeed() || original.GetLevel() != updatedFlight.GetLevel())
                    {
                        message += "\u2708  " + original.GetId() + ":";

                        if (original.GetSpeed() != updatedFlight.GetSpeed())
                        {
                            message += "   speed " + original.GetSpeed().ToString("F0") + " \u2192 " + updatedFlight.GetSpeed().ToString("F0") + " km/h";
                        }

                        if (original.GetLevel() != updatedFlight.GetLevel())
                        {
                            message += "   level FL" + original.GetLevel() + " \u2192 FL" + updatedFlight.GetLevel();
                        }

                        message += "\n";
                    }
                }

                message += "\nDo you want to apply these changes?";

                DialogResult answer = new GameMessageForm().ShowQuestion("\u2708  RECOMMENDED CHANGES", message,
                    "Apply changes", "Cancel");

                if (answer == DialogResult.Yes)
                {
                    flightPlans.CopySpeedsFrom(proposedFlights);

                    if (!flightPlans.HasPredictedConflicts(SafetyDistance))
                    {
                        new GameMessageForm().ShowSuccess("Speed changes applied. Conflicts solved.");
                    }
                    else
                    {
                        new GameMessageForm().ShowWarning("STILL IN CONFLICT", "The changes have been applied, but some conflicts still exist.");
                    }

                    panelAirspace.Invalidate();
                }
                else
                {
                    new GameMessageForm().ShowInfo("CANCELLED", "No speed or level has been changed.");
                }
            }
            else
            {
                new GameMessageForm().ShowWarning("NOT SOLVED", "The conflicts could not be solved automatically. Try changing a speed, a level or a hold by hand.");
            }
        }

        // Pauses and warns once each time flights get too close.
        private void CheckSeparationAlert()
        {
            if (flightPlans.HasCurrentConflicts(SafetyDistance))
            {
                if (!separationAlertShown)
                {
                    separationAlertShown = true;

                    timer1.Stop();

                    new GameMessageForm().ShowWarning("SEPARATION ALARM",
                        "Two flights are closer than the safety distance!\n\n"
                        + "The simulation has been paused. Change a speed, a level or a hold, or press Start to continue.");
                }
            }
            else
            {
                separationAlertShown = false;
            }
        }

        // Stops the timer and moves all flights back to their starting points (sender and e are unused).
        private void btnRestart_Click(object sender, EventArgs e)
        {
            timer1.Stop();
            flightPlans.Reset();
            flightPlans.RestoreSpeedsAndLevels(originalFlights); // [EXTRA full restart]
            separationAlertShown = false;
            predictedConflictsChecked = false;
            zonesChecked = false;   // [EXTRA zones]
            zoneAlertShown = false; // [EXTRA zones]
            panelAirspace.Invalidate();
        }

        // Stops the timer and puts the flights back one step if possible (sender and e are unused).
        private void btnUndo_Click(object sender, EventArgs e)
        {
            timer1.Stop();
            if (flightPlans.UndoLastStep())
            {
                    panelAirspace.Invalidate();
            }
            else
            {
                new GameMessageForm().ShowInfo("UNDO", "There is no step to undo.");
            }
        }

        // Stops the timer and lets the user save the flights to a text file (sender and e are unused).
        private void btnSave_Click(object sender, EventArgs e)
        {
            timer1.Stop();

            saveFileDialog1.Filter = "Text files (*.txt)|*.txt";
            saveFileDialog1.Title = "Save the flight plans";

            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    flightPlans.SaveFlights(saveFileDialog1.FileName);
                    new GameMessageForm().ShowSuccess("Flights saved successfully");
                }
                catch (Exception)
                {
                    new GameMessageForm().ShowError("Error saving the file");
                }
            }
        }

        // Proposes speed changes so that flights to the same destination arrive separated by the
        // minutes written in txtSeparation, and applies them if the user agrees (sender and e are unused).
        private void btnArrivalSequence_Click(object sender, EventArgs e)
        {
            double separation;
            try
            {
                separation = Convert.ToDouble(txtSeparation.Text);
            }
            catch (Exception)
            {
                new GameMessageForm().ShowError("Please write the separation between arrivals in minutes (a number).");
                return;
            }

            if (separation <= 0)
            {
                new GameMessageForm().ShowError("The separation must be greater than 0.");
                return;
            }

            timer1.Stop();

            // The new speeds are calculated on a copy, like the conflict resolution
            FlightPlanList proposedFlights = flightPlans.Copy();
            bool changed = proposedFlights.SequenceArrivals(separation);
            string report = proposedFlights.GetArrivalReport();

            // [EXTRA sequencer] Clear messages (Emma)
            if (!flightPlans.HasSharedDestinations())
            {
                ShowNoSharedDestinations();
                return;
            }

            if (!changed)
            {
                ShowSequenceMessage("\u2714 ARRIVALS OK", "The flights already land far enough apart",
                    report + "No speed changes are needed.", Color.ForestGreen, false);
                return;
            }

            if (ShowSequenceChanges(proposedFlights, separation) == DialogResult.Yes)
            {
                flightPlans.CopySpeedsFrom(proposedFlights);
                panelAirspace.Invalidate();

                // A speed change can create a new conflict, so we check the conflicts again
                predictedConflictsChecked = false;
                CheckForPredictedConflicts();
            }
        }


        // #####################################################################################
        // #  [EXTRA] FUNCTIONALITIES THAT ARE NOT PART OF THE COMPULSORY V3 (Emma)            #
        // #  You can ignore everything below in a V3 exam.                                    #
        // #####################################################################################

        // ===== [EXTRA] Restricted zones (Emma) =====

        ZoneList zones = new ZoneList();
        bool zoneAlertShown = false;
        bool zonesChecked = false;

        // Receives the restricted zones to draw and check.
        public void SetZones(ZoneList zones)
        {
            this.zones = zones;

            CalculateDrawingBounds();
        }

        // Draws the restricted zones as red hatched circles.
        private void DrawZones(Graphics g, double margin, double scale)
        {
            Pen zonePen = new Pen(Color.Red, 2);
            zonePen.DashStyle = DashStyle.Dash;

            HatchBrush zoneHatch = new HatchBrush(HatchStyle.BackwardDiagonal, Color.LightCoral, Color.Transparent);

            for (int i = 0; i < zones.GetZoneCount(); i++)
            {
                Zone zone = zones.GetZone(i);

                double x = zone.GetPosition().GetX();
                double y = zone.GetPosition().GetY();

                int px = Convert.ToInt32(margin + (x - minX) * scale);
                int py = Convert.ToInt32(margin + (maxY - y) * scale);
                int r = Convert.ToInt32(zone.GetRadius() * scale);

                g.FillEllipse(zoneHatch, px - r, py - r, r * 2, r * 2);
                g.DrawEllipse(zonePen, px - r, py - r, r * 2, r * 2);
                g.DrawString(zone.GetName() + " (" + zone.GetLevelsText() + ")", this.Font, Brushes.Red, px - r, py - r - 15);
            }
        }

        // Before the first move, finds the flights that will enter a zone and offers to change their level.
        private void CheckForZoneCrossings()
        {
            if (zonesChecked || zones.GetZoneCount() == 0)
            {
                return;
            }
            zonesChecked = true;

            string warnings = flightPlans.GetZoneWarnings(zones, CycleTime);
            if (warnings == "")
            {
                return;
            }

            GameMessageForm question = new GameMessageForm();
            question.SetMessage("\u26A0 RESTRICTED ZONES", "Some flights will fly through a forbidden area",
                warnings + "\nThey can avoid it by flying above or below the zone. "
                + "The closest free level will be chosen for each flight.",
                "", Color.Firebrick, "Change levels", true);
            question.SetQuestion("Change levels", "Keep them");
            question.UseLightTheme();

            if (question.ShowDialog() == DialogResult.Yes)
            {
                // Levels before the change, to show what has changed
                List<int> oldLevels = new List<int>();
                for (int i = 0; i < flightPlans.GetFlightCount(); i++)
                {
                    oldLevels.Add(flightPlans.GetFlightPlan(i).GetLevel());
                }

                flightPlans.MoveOutOfZones(zones, CycleTime);

                string changes = "";
                for (int i = 0; i < flightPlans.GetFlightCount(); i++)
                {
                    FlightPlan flight = flightPlans.GetFlightPlan(i);
                    if (flight.GetLevel() != oldLevels[i])
                    {
                        changes += "\u2708  " + flight.GetId() + ":  FL" + oldLevels[i] + "  \u2192  FL" + flight.GetLevel() + "\n";
                    }
                }

                GameMessageForm result = new GameMessageForm();
                string stillInside = flightPlans.GetZoneWarnings(zones, CycleTime);
                if (stillInside == "")
                {
                    result.SetMessage("\u2714 LEVELS CHANGED", "No flight will enter a restricted zone",
                        changes, "", Color.ForestGreen, "OK", false);
                }
                else
                {
                    result.SetMessage("\u26A0 NOT ENOUGH", "Some flights still enter a zone",
                        changes + "\nStill inside a zone:\n" + stillInside, "", Color.Firebrick, "OK", false);
                }
                result.UseLightTheme();
                result.ShowDialog();
                panelAirspace.Invalidate();

                // A level change can create or solve conflicts, so the conflicts are checked again
                predictedConflictsChecked = false;
            }
        }

        // Pauses and warns once each time a flight enters a restricted zone.
        private void CheckZoneAlert()
        {
            string message = flightPlans.CheckZones(zones);

            if (message != "")
            {
                if (!zoneAlertShown)
                {
                    zoneAlertShown = true;

                    timer1.Stop();

                    GameMessageForm alarm = new GameMessageForm();
                    alarm.SetMessage("\u26D4 ZONE ALARM", "A flight has entered a restricted zone",
                        message + "\nThe simulation has been paused. Change its level or press Start to continue.",
                        "", Color.Firebrick, "OK", false);
                    alarm.UseLightTheme();
                    alarm.ShowDialog();
                }
            }
            else
            {
                zoneAlertShown = false;
            }
        }

        // ===== [EXTRA] Hold (Emma) =====

        // Opens the form to make a flight wait some cycles, then checks the conflicts again (sender and e are unused).
        private void btnHold_Click(object sender, EventArgs e)
        {
            // Pause while the user chooses the flight
            timer1.Stop();

            HoldForm holdForm = new HoldForm();
            holdForm.SetFlightPlans(flightPlans);
            holdForm.ShowDialog();

            panelAirspace.Invalidate();

            if (flightPlans.HasConflictsWhenSimulating(SafetyDistance, CycleTime))
            {
                GameMessageForm result = new GameMessageForm();
                result.SetMessage("\u26A0 STILL IN CONFLICT", "The hold is not enough",
                    "Some flights will still be too close. Try another hold, or change a speed or a level.",
                    "", Color.DarkOrange, "OK", false);
                result.UseLightTheme();
                result.ShowDialog();
            }
            else
            {
                GameMessageForm result = new GameMessageForm();
                result.SetMessage("\u2714 NO CONFLICTS", "The hold has solved the problem",
                    "No conflicts are expected now. Press Start to continue the simulation.",
                    "", Color.ForestGreen, "OK", false);
                result.UseLightTheme();
                result.ShowDialog();
            }
        }

        // ===== [EXTRA] Smooth drawing with plane shapes (Emma) =====
        // The flights move once per cycle (as in V2); between cycles the drawing goes from the old to the new position.

        List<Position> previousPositions = new List<Position>();
        int framesPerCycle = 10;
        int frame = 10;

        // Called by the timer. Returns true if this tick only has to draw the planes a bit further,
        // or false if it is time to really move the flights one cycle.
        private bool DrawNextFrame()
        {
            if (frame < framesPerCycle)
            {
                frame++;
                panelAirspace.Invalidate();
                return true;
            }
            frame = 1;
            return false;
        }

        // Saves where every flight is now.
        private void SavePreviousPositions()
        {
            previousPositions = new List<Position>();
            for (int i = 0; i < flightPlans.GetFlightCount(); i++)
            {
                Position p = flightPlans.GetFlightPlan(i).GetCurrentPosition();
                previousPositions.Add(new Position(p.GetX(), p.GetY()));
            }
        }

        // Returns where flight i is drawn now: while the timer runs, part of the way from its previous
        // position to its real one; when the simulation is stopped, its real position.
        private Position GetDrawPosition(int i)
        {
            Position real = flightPlans.GetFlightPlan(i).GetCurrentPosition();
            if (!timer1.Enabled || frame >= framesPerCycle || i >= previousPositions.Count)
            {
                return real;
            }

            double part = frame * 1.0 / framesPerCycle;
            double x = previousPositions[i].GetX() + (real.GetX() - previousPositions[i].GetX()) * part;
            double y = previousPositions[i].GetY() + (real.GetY() - previousPositions[i].GetY()) * part;
            return new Position(x, y);
        }

        // Returns true if flight i has arrived and its drawing is already at the destination.
        private bool IsDrawnArrived(int i)
        {
            FlightPlan flight = flightPlans.GetFlightPlan(i);
            if (!flight.HasArrived())
            {
                return false;
            }
            Position drawn = GetDrawPosition(i);
            return drawn.GetX() == flight.GetDestination().GetX() && drawn.GetY() == flight.GetDestination().GetY();
        }

        // Draws a plane at (px, py) pointing along its route.
        // The shape is written as points (forward, side) and turned with the cosine and sine of the route,
        // the same way Advance uses them to move the flight.
        private void DrawPlane(Graphics g, Brush brush, int px, int py, int pxStart, int pyStart, int pxEnd, int pyEnd)
        {
            double dx = pxEnd - pxStart;
            double dy = pyEnd - pyStart;
            double length = Math.Sqrt(dx * dx + dy * dy);
            double cos = 1;
            double sin = 0;
            if (length > 0)
            {
                cos = dx / length;
                sin = dy / length;
            }

            int[] forward = { 12, 3, 1, -2, -1, -8, -10, -12, -11, -12, -10, -8, -1, -2, 1, 3 };
            int[] side = { 0, 2, 10, 10, 2, 2, 6, 6, 0, -6, -6, -2, -2, -10, -10, -2 };

            Point[] points = new Point[forward.Length];
            for (int i = 0; i < forward.Length; i++)
            {
                double x = px + forward[i] * cos - side[i] * sin;
                double y = py + forward[i] * sin + side[i] * cos;
                points[i] = new Point(Convert.ToInt32(x), Convert.ToInt32(y));
            }
            g.FillPolygon(brush, points);
        }

        // ===== [EXTRA] Clearer arrival sequencer (Emma) =====

        // Explains what the sequencer does when no airport has more than one arrival.
        private void ShowNoSharedDestinations()
        {
            ShowSequenceMessage("\u2708 ARRIVAL SEQUENCE", "No airport has more than one arrival",
                "The sequencer orders the flights that land at the same airport (the same destination) "
                + "and slows down the ones that would land too close to the previous one.\n\n"
                + "In the flights loaded now every flight goes to a different destination, "
                + "so there is nothing to order.\n\n"
                + "Try it with FlightData.txt or Pruebas\\13_secuenciador.txt.",
                Color.RoyalBlue, false);
        }

        // Shows a message of the sequencer. If question is true it has the buttons Apply / Cancel
        // and returns DialogResult.Yes if the user wants to apply the changes.
        private DialogResult ShowSequenceMessage(string title, string subtitle, string text, Color color, bool question)
        {
            GameMessageForm message = new GameMessageForm();
            message.SetMessage(title, subtitle, text, "", color, "OK", question);
            if (question)
            {
                message.SetQuestion("Apply changes", "Cancel");
            }
            message.UseLightTheme();
            return message.ShowDialog();
        }

        // Draws an airport at each destination where more than one flight is going to land,
        // with the number of flights that will land there.
        private void DrawAirports(Graphics g, double margin, double scale)
        {
            for (int i = 0; i < flightPlans.GetFlightCount(); i++)
            {
                FlightPlan flight = flightPlans.GetFlightPlan(i);
                int count = flightPlans.GetFlightsToSameDestination(flight);

                // Each airport is drawn only once: by the flight that lands first there
                if (count > 1 && flightPlans.GetLandingOrder(flight) == 1)
                {
                    int ax = Convert.ToInt32(margin + (flight.GetDestination().GetX() - minX) * scale);
                    int ay = Convert.ToInt32(margin + (maxY - flight.GetDestination().GetY()) * scale);

                    g.FillEllipse(new SolidBrush(Color.FromArgb(45, Color.RoyalBlue)), ax - 34, ay - 34, 68, 68);
                    g.DrawEllipse(new Pen(Color.RoyalBlue, 2), ax - 34, ay - 34, 68, 68);

                    // Runway: dark strip with white dashes
                    g.FillRectangle(Brushes.DimGray, ax - 26, ay - 7, 52, 14);
                    Pen dashes = new Pen(Color.White, 2);
                    dashes.DashStyle = DashStyle.Dash;
                    g.DrawLine(dashes, ax - 22, ay, ax + 22, ay);

                    DrawLabel(g, "AIRPORT \u2022 " + count + " arrivals", Brushes.RoyalBlue, ax - 60, ay + 40);
                }
            }
        }

        // Draws the landing order (#1, #2...) next to a flight that shares its destination with others.
        private void DrawLandingOrder(Graphics g, FlightPlan flight, int px, int py)
        {
            int order = flightPlans.GetLandingOrder(flight);
            if (order == 0)
            {
                return;
            }

            g.FillEllipse(Brushes.RoyalBlue, px - 38, py + 4, 28, 28);
            g.DrawEllipse(new Pen(Color.White, 2), px - 38, py + 4, 28, 28);
            Font orderFont = new Font("Segoe UI", 9, FontStyle.Bold);
            SizeF size = g.MeasureString("#" + order, orderFont);
            g.DrawString("#" + order, orderFont, Brushes.White, px - 24 - size.Width / 2, py + 18 - size.Height / 2);
        }

        // ===== [EXTRA] Readable labels (Emma) =====

        // Writes text in a white box with a border, so it can be read over routes and circles.
        // (x, y) is the plane: the box goes up and to the right of it.
        private void DrawLabel(Graphics g, string text, Brush brush, int x, int y)
        {
            Font labelFont = new Font("Segoe UI", 9, FontStyle.Bold);
            SizeF size = g.MeasureString(text, labelFont);
            int bx = x + 14;
            int by = y - 26;
            int width = Convert.ToInt32(size.Width) + 6;
            int height = Convert.ToInt32(size.Height) + 2;

            g.FillRectangle(new SolidBrush(Color.FromArgb(225, Color.White)), bx, by, width, height);
            g.DrawRectangle(new Pen(brush, 1), bx, by, width, height);
            g.DrawString(text, labelFont, brush, bx + 3, by + 1);
        }

        // ===== [EXTRA] Full restart (Emma) =====
        // Restart also gives back the speeds and levels of the beginning, so the conflicts can be solved again.

        FlightPlanList originalFlights = new FlightPlanList(); // flights as they were when the simulation opened

        // Shows the changes of the sequencer: one line for each flight that slows down and a chart with the
        // landing times before (red if too close) and after (green), so it is easy to see why it is needed.
        private DialogResult ShowSequenceChanges(FlightPlanList proposed, double separation)
        {
            string text = "";
            for (int i = 0; i < flightPlans.GetFlightCount(); i++)
            {
                FlightPlan before = flightPlans.GetFlightPlan(i);
                FlightPlan after = proposed.GetFlightPlan(i);
                if (Math.Round(before.GetSpeed()) != Math.Round(after.GetSpeed()))
                {
                    text += "\u2708  " + before.GetId() + " slows down:  " + before.GetSpeed().ToString("F0")
                        + " \u2192 " + after.GetSpeed().ToString("F0") + " km/h\n";
                }
            }
            text += "\nSo there are at least " + separation + " minutes between two landings at the same airport:";

            GameMessageForm message = new GameMessageForm();
            message.SetMessage("\u2708 ARRIVAL SEQUENCE", "Flights to the same airport land one after another",
                text, "", Color.RoyalBlue, "Apply changes", true);
            message.SetQuestion("Apply changes", "Cancel");
            message.UseLightTheme();
            message.SetPicture(DrawSequenceChart(proposed, separation));
            return message.ShowDialog();
        }

        // Draws a chart with one block per airport: a time line with the landing minute of each flight
        // now (BEFORE) and with the new speeds (AFTER). Too close landings are red, good ones green.
        private Bitmap DrawSequenceChart(FlightPlanList proposed, double separation)
        {
            // Airports (destinations) with more than one flight
            List<Position> airports = new List<Position>();
            for (int i = 0; i < flightPlans.GetFlightCount(); i++)
            {
                FlightPlan flight = flightPlans.GetFlightPlan(i);
                if (flightPlans.GetFlightsToSameDestination(flight) > 1)
                {
                    bool found = false;
                    for (int k = 0; k < airports.Count; k++)
                    {
                        if (airports[k].GetX() == flight.GetDestination().GetX() && airports[k].GetY() == flight.GetDestination().GetY())
                        {
                            found = true;
                        }
                    }
                    if (!found)
                    {
                        airports.Add(flight.GetDestination());
                    }
                }
            }

            int width = 480;
            int blockHeight = 120;
            Bitmap chart = new Bitmap(width, Math.Max(1, airports.Count) * blockHeight);
            Graphics g = Graphics.FromImage(chart);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);
            Font font = new Font("Segoe UI", 8, FontStyle.Bold);
            Font titleFont = new Font("Segoe UI", 9, FontStyle.Bold);

            for (int a = 0; a < airports.Count; a++)
            {
                int top = a * blockHeight;

                // Flights of this airport, their minute of landing before and after
                List<string> ids = new List<string>();
                List<double> before = new List<double>();
                List<double> after = new List<double>();
                double minTime = double.MaxValue;
                double maxTime = double.MinValue;
                for (int i = 0; i < flightPlans.GetFlightCount(); i++)
                {
                    FlightPlan flight = flightPlans.GetFlightPlan(i);
                    if (!flight.HasArrived() && flight.GetDestination().GetX() == airports[a].GetX()
                        && flight.GetDestination().GetY() == airports[a].GetY())
                    {
                        ids.Add(flight.GetId());
                        before.Add(flightPlans.GetMinutesToArrival(flight));
                        after.Add(proposed.GetMinutesToArrival(proposed.GetFlightPlan(i)));
                        minTime = Math.Min(minTime, Math.Min(before[before.Count - 1], after[after.Count - 1]));
                        maxTime = Math.Max(maxTime, Math.Max(before[before.Count - 1], after[after.Count - 1]));
                    }
                }
                minTime = Math.Floor(minTime) - 2;
                maxTime = Math.Ceiling(maxTime) + 2;

                g.DrawString("AIRPORT (" + airports[a].GetX() + ", " + airports[a].GetY() + ")", titleFont, Brushes.RoyalBlue, 0, top);

                int left = 70;
                int right = width - 15;
                int yBefore = top + 45;
                int yAfter = top + 90;
                g.DrawString("BEFORE", font, Brushes.Firebrick, 0, yBefore - 7);
                g.DrawString("AFTER", font, Brushes.ForestGreen, 0, yAfter - 7);
                g.DrawLine(Pens.LightGray, left, yBefore, right, yBefore);
                g.DrawLine(Pens.LightGray, left, yAfter, right, yAfter);

                for (int k = 0; k < ids.Count; k++)
                {
                    int xBefore = Convert.ToInt32(left + (before[k] - minTime) / (maxTime - minTime) * (right - left));
                    int xAfter = Convert.ToInt32(left + (after[k] - minTime) / (maxTime - minTime) * (right - left));

                    // Red if it lands too close to another flight of this airport
                    bool tooClose = false;
                    for (int m = 0; m < ids.Count; m++)
                    {
                        if (m != k && Math.Abs(before[m] - before[k]) < separation - 0.01)
                        {
                            tooClose = true;
                        }
                    }
                    Brush beforeBrush = Brushes.ForestGreen;
                    if (tooClose)
                    {
                        beforeBrush = Brushes.Firebrick;
                    }

                    // Arrow from the old minute to the new one if it changes
                    if (Math.Abs(after[k] - before[k]) > 0.05)
                    {
                        Pen arrow = new Pen(Color.Silver, 1);
                        arrow.DashStyle = DashStyle.Dash;
                        g.DrawLine(arrow, xBefore, yBefore + 6, xAfter, yAfter - 6);
                    }

                    g.FillEllipse(beforeBrush, xBefore - 6, yBefore - 6, 12, 12);
                    g.FillEllipse(Brushes.ForestGreen, xAfter - 6, yAfter - 6, 12, 12);
                    g.DrawString(ids[k], font, beforeBrush, xBefore - 14, yBefore - 22 - (k % 2) * 10);
                    g.DrawString(ids[k] + " " + after[k].ToString("F0") + "'", font, Brushes.ForestGreen, xAfter - 14, yAfter + 7);
                }
            }
            return chart;
        }

        // ===== [EXTRA] Pause when another window opens (Emma) =====

        // When another window opens (flight data, change speed, a message...) or the user goes to another
        // program, the simulation pauses, so nothing happens while the user is not looking (sender and e are unused).
        private void SimulationForm_Deactivate(object sender, EventArgs e)
        {
            timer1.Stop();
        }
    }
}

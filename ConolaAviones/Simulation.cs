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

                    g.DrawString(" "+
                        flight.GetId() + " FL" + flight.GetLevel() + " (ARRIVED)",
                        this.Font,
                        Brushes.Green,
                        px + 10,
                        py - 10
                    );
                }

                else if (flight.GetHoldCycles() > 0)
                {
                    // [EXTRA hold]
                    DrawPlane(g, Brushes.DarkOrange, px, py, pxInicial, pyInicial, pxFinal, pyFinal);

                    g.DrawString(" " +
                        flight.GetId() + " FL" + flight.GetLevel() + " (HOLD " + flight.GetHoldCycles() + ")",
                        this.Font,
                        Brushes.DarkOrange,
                        px + 10,
                        py - 10
                    );
                }

                else
                {
                    DrawPlane(g, Brushes.Blue, px, py, pxInicial, pyInicial, pxFinal, pyFinal); // [EXTRA smooth drawing]

                    g.DrawString(" "+
                        flight.GetId() + " FL" + flight.GetLevel(),
                        this.Font,
                        Brushes.Blue,
                        px + 10,
                        py - 10
                    );
                }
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
                    DialogResult answer = MessageBox.Show(
                        "The flights will be in conflict. Do you want to solve it?",
                        "Conflict detected",
                        MessageBoxButtons.YesNo);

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
                MessageBox.Show("The simulation has finished");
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
                MessageBox.Show("The flights WILL be in conflict.");
            }
            else
            {
                MessageBox.Show("The flights will NOT be in conflict.");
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
                string message = "Recommended changes:\n\n";

                for (int a = 0; a < flightPlans.GetFlightCount(); a++)
                {
                    FlightPlan original = flightPlans.GetFlightPlan(a);
                    FlightPlan updatedFlight = proposedFlights.GetFlightPlan(a);

                    if (original.GetSpeed() != updatedFlight.GetSpeed() || original.GetLevel() != updatedFlight.GetLevel())
                    {
                        message += "Flight: " + original.GetId() + "\n";

                        if (original.GetSpeed() != updatedFlight.GetSpeed())
                        {
                            message += "Old speed: " + original.GetSpeed() + "\n";
                            message += "New speed: " + updatedFlight.GetSpeed() + "\n";
                        }

                        if (original.GetLevel() != updatedFlight.GetLevel())
                        {
                            message += "Old level: FL" + original.GetLevel() + "\n";
                            message += "New level: FL" + updatedFlight.GetLevel() + "\n";
                        }

                        message += "\n";
                    }
                }

                message += "Do you want to apply these changes?";

                DialogResult answer = MessageBox.Show(
                    message,
                    "Speed recommendations",
                    MessageBoxButtons.YesNo
                );

                if (answer == DialogResult.Yes)
                {
                    flightPlans.CopySpeedsFrom(proposedFlights);

                    if (!flightPlans.HasPredictedConflicts(SafetyDistance))
                    {
                        MessageBox.Show("Speed changes applied. Conflicts solved.");
                    }
                    else
                    {
                        MessageBox.Show("The conflicts still exist.");
                    }

                    panelAirspace.Invalidate();
                }
                else
                {
                    MessageBox.Show("Speed changes cancelled.");
                }
            }
            else
            {
                MessageBox.Show("The conflicts could not be solved.");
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

                    MessageBox.Show(
                        "WARNING: the flights are closer than the safety distance!\nThe simulation has been paused. Press Start to continue."
                    );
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
                MessageBox.Show("There is no step to undo");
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
                    MessageBox.Show("Flights saved successfully");
                }
                catch (Exception)
                {
                    MessageBox.Show("Error saving the file");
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
                MessageBox.Show("Please write the separation between arrivals in minutes (a number).");
                return;
            }

            if (separation <= 0)
            {
                MessageBox.Show("The separation must be greater than 0.");
                return;
            }

            timer1.Stop();

            // The new speeds are calculated on a copy, like the conflict resolution
            FlightPlanList proposedFlights = flightPlans.Copy();
            bool changed = proposedFlights.SequenceArrivals(separation);
            string report = proposedFlights.GetArrivalReport();

            if (!changed)
            {
                MessageBox.Show(report + "No speed changes are needed.", "Arrival sequence");
                return;
            }

            DialogResult answer = MessageBox.Show(
                report + "Do you want to apply these speed changes?",
                "Arrival sequence",
                MessageBoxButtons.YesNo);

            if (answer == DialogResult.Yes)
            {
                flightPlans.CopySpeedsFrom(proposedFlights);
                panelAirspace.Invalidate();
                MessageBox.Show("Speed changes applied.");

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

            DialogResult answer = MessageBox.Show(
                "These flights will enter a restricted zone:\n\n" + warnings
                + "\nDo you want to move them to the closest free level (above or below the zones)?",
                "Restricted zones",
                MessageBoxButtons.YesNo);

            if (answer == DialogResult.Yes)
            {
                int moved = flightPlans.MoveOutOfZones(zones, CycleTime);
                string stillInside = flightPlans.GetZoneWarnings(zones, CycleTime);
                if (stillInside == "")
                {
                    MessageBox.Show(moved + " flights have changed their level. No flight will enter a zone.");
                }
                else
                {
                    MessageBox.Show(moved + " flights have changed their level, but these still enter a zone:\n\n" + stillInside);
                }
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

                    MessageBox.Show(
                        "WARNING: restricted zone!\n" + message + "The simulation has been paused. Press Start to continue."
                    );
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
                MessageBox.Show("There will still be conflicts. Try another hold, speed or level.");
            }
            else
            {
                MessageBox.Show("No conflicts are expected. Press Start to continue.");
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
    }
}

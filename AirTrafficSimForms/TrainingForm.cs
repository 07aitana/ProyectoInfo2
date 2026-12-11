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
using System.Drawing.Drawing2D;
using System.Data.SQLite;
using UserDatabase;

namespace AirTrafficSimForms
{
    // =====================================================================
    // [EXTRA] Training mode (Emma). Not part of the compulsory V3.
    // Form of the game: it only draws and collects the clicks; the rules are in TrainingGame.
    // =====================================================================
    // AI NOTE: written with Claude (Anthropic). Prompt: "training mode with a radar screen where the player
    // gives orders to the flights to avoid conflicts". Reviewed and adapted by Emma.
    public partial class TrainingForm : Form
    {
        TrainingGame game;
        ZoneList zones = new ZoneList();
        string scenarioPath;
        private string username;
        private bool scoreSaved;
        double minX;
        double maxX;
        double minY;
        double maxY;
        double margin = 40;
        int explosionFrame = -1;
        int animTick;

        Color radarBack = Color.FromArgb(6, 14, 26);
        Color radarRing = Color.FromArgb(18, 64, 58);
        Color radarSweep = Color.FromArgb(0, 255, 140);
        Color colorOk = Color.FromArgb(90, 220, 255);
        Color colorWarning = Color.Gold;
        Color colorAlarm = Color.FromArgb(255, 70, 70);
        Color colorHold = Color.FromArgb(255, 160, 60);
        Font tagFont = new Font("Consolas", 8.5F, FontStyle.Bold);
        Font hudFont = new Font("Consolas", 10F, FontStyle.Bold);
        int explosionFrames = 40;
        // The map is drawn on the form itself because it has DoubleBuffered = true (so it does not blink)
        int mapLeft = 20;
        int mapTop = 80;
        int mapSize = 600;

        // Sets up the training mode form.
        public TrainingForm()
        {
            InitializeComponent();

            flightsGrid.Columns.Add("Id", "Flight");
            flightsGrid.Columns.Add("Speed", "Speed");
            flightsGrid.Columns.Add("Level", "Level");
            flightsGrid.Columns.Add("Hold", "Hold");
            flightsGrid.Columns.Add("Status", "Status");

            // Status needs more space
            flightsGrid.Columns[0].FillWeight = 85;
            flightsGrid.Columns[1].FillWeight = 80;
            flightsGrid.Columns[2].FillWeight = 85;
            flightsGrid.Columns[3].FillWeight = 85;
            flightsGrid.Columns[4].FillWeight = 125;

            ShowInstructions();
        }

        // Shows how to play before the game starts.
        private void ShowInstructions()
        {
            string text = "1.  Choose the difficulty: Easy, Normal or Hard.\n"
                + "2.  Press Load scenario and open Training.txt.\n"
                + "3.  Press Start. The flights appear one by one.\n"
                + "4.  Click a plane (or its row in the table) to give orders:\n"
                + "       speed  |  flight level  |  hold\n\n"
                + "     \u25CF Green: everything is fine\n"
                + "     \u25CF Yellow: danger is coming, act now!\n"
                + "     \u25CF Red: ALARM, two planes too close or inside a zone\n"
                + "     \u25CF Orange plane: holding\n\n"
                + "     +10  each plane that lands   (+5 if you never touched it)\n"
                + "      -2   each order you give\n"
                + "     -20  each alarm\n\n"
                + "If two planes at the same level touch each other...\n"
                + "\u2620  CRASH  \u2192  GAME OVER";

            GameMessageForm message = new GameMessageForm();
            message.SetMessage("HOW TO PLAY", "You are the air traffic controller \u2708", text, "",
                Color.MidnightBlue, "Let's go!", false);
            message.ShowDialog();
        }

        public void SetZones(ZoneList zones)
        {
            this.zones = zones;
        }

        // Stores the player name passed from the main menu.
        public void SetUsername(string username)
        {
            this.username = username;
        }

        // Lets the user choose a scenario file and prepares a new game (sender and e are unused).
        private void btnLoad_Click(object sender, EventArgs e)
        {
            timer1.Stop();
            openFileDialog1.Filter = "Text files (*.txt)|*.txt";
            openFileDialog1.Title = "Select a training scenario";

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                if (NewGame(openFileDialog1.FileName))
                {
                    labelStatus.ForeColor = colorOk;
                    labelStatus.Text = "READY! Press Start";
                }
            }
        }

        // Creates a new game from the file filePath and returns true if the file was right.
        private bool NewGame(string filePath)
        {
            TrainingGame newGame = new TrainingGame();
            newGame.SetDifficulty(GetSelectedDifficulty());
            int result;
            try
            {
                result = newGame.LoadScenario(filePath);
            }
            catch (Exception)
            {
                result = -3;
            }

            if (result == -1)
            {
                new GameMessageForm().ShowError("The file does not exist.");
            }
            else if (result == -2)
            {
                new GameMessageForm().ShowError("The file does not contain any flight.");
            }
            else if (result == -3)
            {
                new GameMessageForm().ShowError("The file has a wrong line. Each line must be:\nID Company Xinitial Yinitial Xfinal Yfinal Speed Level");
            }
            else if (result == -4)
            {
                new GameMessageForm().ShowError("The file has two flights with the same ID.");
            }

            if (result != 0)
            {
                return false;
            }

            game = newGame;
            timerExplosion.Stop();
            explosionFrame = -1;
            labelStatus.ForeColor = colorAlarm;
            game.SetZones(zones);
            scenarioPath = filePath;
            labelStatus.Text = "";
            CalculateDrawingBounds();
            UpdateLabels();
            this.Invalidate();
            return true;
        }

        // Finds the limits of all the routes of the scenario, so every flight fits in the panel.
        private void CalculateDrawingBounds()
        {
            FlightPlanList scenario = game.GetScenario();
            minX = double.MaxValue;
            maxX = double.MinValue;
            minY = double.MaxValue;
            maxY = double.MinValue;

            for (int i = 0; i < scenario.GetFlightCount(); i++)
            {
                FlightPlan flight = scenario.GetFlightPlan(i);
                double x1 = flight.GetInitialPosition().GetX();
                double y1 = flight.GetInitialPosition().GetY();
                double x2 = flight.GetDestination().GetX();
                double y2 = flight.GetDestination().GetY();

                minX = Math.Min(minX, Math.Min(x1, x2));
                maxX = Math.Max(maxX, Math.Max(x1, x2));
                minY = Math.Min(minY, Math.Min(y1, y2));
                maxY = Math.Max(maxY, Math.Max(y1, y2));
            }

            for (int i = 0; i < zones.GetZoneCount(); i++)
            {
                Zone zone = zones.GetZone(i);
                double x = zone.GetPosition().GetX();
                double y = zone.GetPosition().GetY();
                double r = zone.GetRadius();
                minX = Math.Min(minX, x - r);
                maxX = Math.Max(maxX, x + r);
                minY = Math.Min(minY, y - r);
                maxY = Math.Max(maxY, y + r);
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

        // Returns how many pixels are one km, so the whole scenario fits in the panel.
        private double GetScale()
        {
            double scaleX = (mapSize - 2 * margin) / (maxX - minX);
            double scaleY = (mapSize - 2 * margin) / (maxY - minY);
            return Math.Min(scaleX, scaleY);
        }

        // Shows the score, the counters and the table of flights.
        private void UpdateLabels()
        {
            labelScore.Text = "Score: " + game.GetScore();
            labelAlarms.Text = "Alarms: " + game.GetAlarms() + " / " + game.GetMaxAlarms();
            labelCycles.Text = "Time left: " + Math.Round(game.GetCyclesLeft() * game.GetCycleTime()) + " min";
            labelWaiting.Text = "Flights waiting: " + game.GetFlightsWaiting();
            labelOrders.Text = "Orders: " + game.GetOrdersGiven();
            UpdateFlightsTable();
        }

        // Fills the table with the flights in the air, each row with the colour of its status.
        private void UpdateFlightsTable()
        {
            FlightPlanList flights = game.GetFlights();

            int inAir = 0;
            for (int i = 0; i < flights.GetFlightCount(); i++)
            {
                if (!flights.GetFlightPlan(i).HasArrived())
                {
                    inAir++;
                }
            }

            // The rows are created again only when a flight appears or lands
            if (flightsGrid.Rows.Count != inAir)
            {
                flightsGrid.Rows.Clear();
                for (int i = 0; i < inAir; i++)
                {
                    flightsGrid.Rows.Add();
                }
            }

            int row = 0;
            for (int i = 0; i < flights.GetFlightCount(); i++)
            {
                FlightPlan flight = flights.GetFlightPlan(i);
                if (flight.HasArrived())
                {
                    continue;
                }

                string status = game.GetFlightStatus(flight);
                flightsGrid.Rows[row].Cells[0].Value = flight.GetId();
                flightsGrid.Rows[row].Cells[1].Value = Math.Round(flight.GetSpeed());
                flightsGrid.Rows[row].Cells[2].Value = "FL" + flight.GetLevel();
                flightsGrid.Rows[row].Cells[3].Value = Math.Round(flight.GetHoldCycles() * game.GetCycleTime()) + " min";
                flightsGrid.Rows[row].Cells[4].Value = status;

                Color rowColor = Color.FromArgb(20, 28, 44);
                if (status == "CONFLICT" || status == "IN ZONE")
                {
                    rowColor = Color.FromArgb(95, 25, 30);
                }
                else if (status == "Warning")
                {
                    rowColor = Color.FromArgb(85, 75, 15);
                }
                else if (status == "Holding")
                {
                    rowColor = Color.FromArgb(90, 55, 20);
                }
                flightsGrid.Rows[row].DefaultCellStyle.BackColor = rowColor;
                row++;
            }
            flightsGrid.ClearSelection();
        }

        // Returns the difficulty chosen with the radio buttons: 0 easy, 1 normal, 2 hard.
        private int GetSelectedDifficulty()
        {
            if (rbEasy.Checked)
            {
                return 0;
            }
            if (rbHard.Checked)
            {
                return 2;
            }
            return 1;
        }

        // When the difficulty changes, the same scenario starts again with the new rules (sender and e are unused).
        private void rbDifficulty_CheckedChanged(object sender, EventArgs e)
        {
            if (scenarioPath != null)
            {
                timer1.Stop();
                NewGame(scenarioPath);
            }
        }

        // Starts or continues the game; if it had finished, the same scenario starts again (sender and e are unused).
        private void btnStart_Click(object sender, EventArgs e)
        {
            if (game == null)
            {
                labelStatus.ForeColor = colorOk;
                labelStatus.Text = "First load a scenario!";
                return;
            }

            if (game.IsOver())
            {
                if (!NewGame(scenarioPath))
                {
                    return;
                }
            }

            labelStatus.ForeColor = colorAlarm;
            labelStatus.Text = "";
            timer1.Start();
        }

        // Pauses the game (sender and e are unused).
        private void btnPause_Click(object sender, EventArgs e)
        {
            timer1.Stop();
        }

        // Plays one cycle of the game and ends it when it is over (sender and e are unused).
        private void timer1_Tick(object sender, EventArgs e)
        {
            animTick++;
            string warning = game.Tick();

            if (warning != "")
            {
                labelStatus.Text = warning;
            }
            else if (game.CountConflictPairs() == 0 && game.CountZoneEntries() == 0)
            {
                labelStatus.Text = "";
            }

            UpdateLabels();
            this.Invalidate();

            if (game.IsOver())
            {
                timer1.Stop();
                scoreSaved = TrySaveScore(game.GetScore());
                if (game.GetCrash() != "")
                {
                    // First the explosion; the game over message comes when it finishes
                    explosionFrame = 0;
                    timerExplosion.Start();
                }
                else
                {
                    EndGame();
                }
            }
        }

        // Moves the crash animation one drawing and shows the game over when it ends (sender and e are unused).
        private void timerExplosion_Tick(object sender, EventArgs e)
        {
            explosionFrame++;
            this.Invalidate();

            if (explosionFrame >= explosionFrames)
            {
                timerExplosion.Stop();
                EndGame();
            }
        }

        // Draws the explosion at the crash point: flash, balls of fire, flying pieces and a big CRASH! text.
        private void DrawExplosion(Graphics g, double scale)
        {
            Position crash = game.GetCrashPosition();
            int cx = Convert.ToInt32(mapLeft + margin + (crash.GetX() - minX) * scale);
            int cy = Convert.ToInt32(mapTop + margin + (maxY - crash.GetY()) * scale);

            if (explosionFrame < 4)
            {
                g.FillRectangle(new SolidBrush(Color.FromArgb(180 - explosionFrame * 40, Color.White)), mapLeft, mapTop, mapSize, mapSize);
            }

            int alpha = 255 - explosionFrame * 255 / explosionFrames;
            int r1 = 10 + explosionFrame * 3;
            int r2 = 6 + explosionFrame * 2;
            int r3 = 3 + explosionFrame;
            g.FillEllipse(new SolidBrush(Color.FromArgb(alpha, Color.Red)), cx - r1, cy - r1, r1 * 2, r1 * 2);
            g.FillEllipse(new SolidBrush(Color.FromArgb(alpha, Color.Orange)), cx - r2, cy - r2, r2 * 2, r2 * 2);
            g.FillEllipse(new SolidBrush(Color.FromArgb(alpha, Color.Yellow)), cx - r3, cy - r3, r3 * 2, r3 * 2);

            Pen piecePen = new Pen(Color.FromArgb(alpha, Color.DimGray), 3);
            for (int i = 0; i < 12; i++)
            {
                double angle = i * Math.PI / 6;
                double start = explosionFrame * 3.5;
                double end = start + 8;
                g.DrawLine(piecePen,
                    Convert.ToInt32(cx + Math.Cos(angle) * start), Convert.ToInt32(cy + Math.Sin(angle) * start),
                    Convert.ToInt32(cx + Math.Cos(angle) * end), Convert.ToInt32(cy + Math.Sin(angle) * end));
            }

            Font bigFont = new Font("Segoe UI", 54, FontStyle.Bold);
            SizeF textSize = g.MeasureString("CRASH!", bigFont);
            int tx = Convert.ToInt32(mapLeft + (mapSize - textSize.Width) / 2);
            int ty = Convert.ToInt32(mapTop + (mapSize - textSize.Height) / 2);
            g.DrawString("CRASH!", bigFont, Brushes.Black, tx + 3, ty + 3);
            g.DrawString("CRASH!", bigFont, Brushes.Red, tx, ty);
        }

        // AI assistance (Codex): connected the completed game to the saved scores and ranking.
        // Saves the final points for the player and reports whether the write succeeded.
        private bool TrySaveScore(int points)
        {
            DatabaseManager db = new DatabaseManager();

            try
            {
                if (!db.OpenConnection())
                    return false;

                try
                {
                    return db.SaveScore(username, points);
                }
                finally
                {
                    db.CloseConnection();
                }
            }
            catch (SQLiteException)
            {
                return false;
            }
        }

        // Shows the final score, opens the ranking and restarts if the player requested it.
        private void EndGame()
        {
            string title;
            string subtitle;
            Color color;
            if (game.GetCrash() != "")
            {
                title = "\u2620 CRASH! \u2620";
                subtitle = "GAME OVER  -  " + game.GetCrash();
                color = Color.DarkRed;
            }
            else if (game.GetAlarms() >= game.GetMaxAlarms())
            {
                title = "GAME OVER";
                subtitle = "Too many alarms: the airspace is not safe";
                color = Color.Firebrick;
            }
            else if (game.GetCyclesLeft() <= 0)
            {
                title = "TIME'S UP";
                subtitle = "Some flights did not arrive in time";
                color = Color.DarkOrange;
            }
            else
            {
                title = "\u2605 WELL DONE! \u2605";
                subtitle = "Every flight has landed safely";
                color = Color.ForestGreen;
            }

            string summary = "Difficulty: " + game.GetDifficulty() + "\n\n"
                + "\u2708   Flights landed: " + game.GetLanded() + " of " + game.GetScenario().GetFlightCount() + "\n"
                + "\u2605   Landed without any order (bonus): " + game.GetUntouchedArrivals() + "\n"
                + "\u270E   Orders given: " + game.GetOrdersGiven() + "\n"
                + "\u26A0   Alarms: " + game.GetAlarms();

            if (!scoreSaved)
                summary += "\n\nYour score could not be saved.";

            DialogResult result;
            using (GameMessageForm message = new GameMessageForm())
            {
                message.SetMessage(title, subtitle, summary, "Score: " + game.GetScore(), color, "Ranking", true);
                result = message.ShowDialog(this);
            }

            using (Ranking ranking = new Ranking())
            {
                ranking.SetUsername(username);
                ranking.ShowDialog(this);
            }

            if (result == DialogResult.Retry && NewGame(scenarioPath))
                timer1.Start();
        }

        // Draws the radar screen with the zones, routes, planes and the explosion (sender is unused).
        private void TrainingForm_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            g.SetClip(new Rectangle(mapLeft, mapTop, mapSize, mapSize));
            DrawRadarBackground(g);

            if (game == null)
            {
                DrawCenteredText(g, "LOAD A SCENARIO TO START", hudFont, colorOk);
                g.ResetClip();
                return;
            }

            double scale = GetScale();
            DrawZones(g, scale);

            FlightPlanList flights = game.GetFlights();
            int radius = Convert.ToInt32(game.GetSafetyDistance() / 2 * scale);

            // 1. Routes and destinations
            Pen routePen = new Pen(Color.FromArgb(70, colorOk), 1);
            routePen.DashStyle = DashStyle.Dash;
            for (int i = 0; i < flights.GetFlightCount(); i++)
            {
                FlightPlan flight = flights.GetFlightPlan(i);
                if (flight.HasArrived())
                {
                    continue;
                }
                Point p = ToScreen(flight.GetCurrentPosition(), scale);
                Point d = ToScreen(flight.GetDestination(), scale);
                g.DrawLine(routePen, p, d);
                g.DrawRectangle(new Pen(Color.FromArgb(150, colorOk), 1), d.X - 4, d.Y - 4, 8, 8);
            }

            // 2. Red line between flights in conflict
            Pen conflictPen = new Pen(colorAlarm, 2);
            conflictPen.DashStyle = DashStyle.Dot;
            for (int i = 0; i < flights.GetFlightCount(); i++)
            {
                for (int j = i + 1; j < flights.GetFlightCount(); j++)
                {
                    FlightPlan a = flights.GetFlightPlan(i);
                    FlightPlan b = flights.GetFlightPlan(j);
                    if (a.IsInConflictWith(b, game.GetSafetyDistance()))
                    {
                        g.DrawLine(conflictPen, ToScreen(a.GetCurrentPosition(), scale), ToScreen(b.GetCurrentPosition(), scale));
                    }
                }
            }

            // 3. Planes with their safety circle and label
            for (int i = 0; i < flights.GetFlightCount(); i++)
            {
                FlightPlan flight = flights.GetFlightPlan(i);
                if (flight.HasArrived())
                {
                    continue;
                }

                Point p = ToScreen(flight.GetCurrentPosition(), scale);
                Point d = ToScreen(flight.GetDestination(), scale);
                string status = game.GetFlightStatus(flight);
                Color color = GetStatusColor(status);

                if (status == "OK" || status == "Holding")
                {
                    g.DrawEllipse(new Pen(Color.FromArgb(90, color), 1), p.X - radius, p.Y - radius, radius * 2, radius * 2);
                }
                else
                {
                    // Blinking circle
                    int pulse = radius + (animTick % 10) - 5;
                    g.FillEllipse(new SolidBrush(Color.FromArgb(40, color)), p.X - pulse, p.Y - pulse, pulse * 2, pulse * 2);
                    g.DrawEllipse(new Pen(color, 2), p.X - pulse, p.Y - pulse, pulse * 2, pulse * 2);
                }

                DrawPlane(g, new SolidBrush(color), p.X, p.Y, d.X, d.Y);
                DrawTag(g, flight, p, color);
            }

            // 4. Clock and scale
            DrawHud(g, scale);

            // 5. Explosion on top
            if (explosionFrame >= 0)
            {
                DrawExplosion(g, scale);
            }

            g.ResetClip();
        }

        // Changes a position in km to a point on the screen (pixels).
        private Point ToScreen(Position p, double scale)
        {
            int x = Convert.ToInt32(mapLeft + margin + (p.GetX() - minX) * scale);
            int y = Convert.ToInt32(mapTop + margin + (maxY - p.GetY()) * scale);
            return new Point(x, y);
        }

        private Color GetStatusColor(string status)
        {
            if (status == "CONFLICT" || status == "IN ZONE")
            {
                return colorAlarm;
            }
            if (status == "Warning")
            {
                return colorWarning;
            }
            if (status == "Holding")
            {
                return colorHold;
            }
            return colorOk;
        }

        // Draws the radar background: rings, cross and the turning sweep line.
        private void DrawRadarBackground(Graphics g)
        {
            g.FillRectangle(new SolidBrush(radarBack), mapLeft, mapTop, mapSize, mapSize);

            int cx = mapLeft + mapSize / 2;
            int cy = mapTop + mapSize / 2;
            Pen ringPen = new Pen(radarRing, 1);

            for (int r = 60; r <= mapSize / 2 + 120; r = r + 60)
            {
                g.DrawEllipse(ringPen, cx - r, cy - r, r * 2, r * 2);
            }
            g.DrawLine(ringPen, cx, mapTop, cx, mapTop + mapSize);
            g.DrawLine(ringPen, mapLeft, cy, mapLeft + mapSize, cy);

            // Sweep line with a trail that fades
            double angle = animTick * 3 * Math.PI / 180;
            int length = mapSize;
            for (int k = 0; k < 20; k++)
            {
                double a = angle - k * 0.035;
                int alpha = 120 - k * 6;
                Pen sweepPen = new Pen(Color.FromArgb(alpha, radarSweep), 2);
                g.DrawLine(sweepPen, cx, cy,
                    Convert.ToInt32(cx + Math.Cos(a) * length), Convert.ToInt32(cy + Math.Sin(a) * length));
            }

            g.DrawRectangle(new Pen(Color.FromArgb(40, 90, 120), 2), mapLeft + 1, mapTop + 1, mapSize - 2, mapSize - 2);
        }

        // Draws the label of a plane like a real radar: a box with the ID, level and speed.
        private void DrawTag(Graphics g, FlightPlan flight, Point p, Color color)
        {
            string line1 = flight.GetId();
            string line2 = "FL" + flight.GetLevel() + " " + Math.Round(flight.GetSpeed());
            if (flight.GetHoldCycles() > 0)
            {
                line2 = line2 + " H" + Math.Round(flight.GetHoldCycles() * game.GetCycleTime());
            }

            SizeF size1 = g.MeasureString(line1, tagFont);
            SizeF size2 = g.MeasureString(line2, tagFont);
            int width = Convert.ToInt32(Math.Max(size1.Width, size2.Width)) + 6;
            int height = Convert.ToInt32(size1.Height + size2.Height) + 2;
            int bx = p.X + 18;
            int by = p.Y - height - 14;

            g.DrawLine(new Pen(Color.FromArgb(160, color), 1), p.X + 6, p.Y - 6, bx, by + height);
            g.FillRectangle(new SolidBrush(Color.FromArgb(190, 8, 16, 30)), bx, by, width, height);
            g.DrawRectangle(new Pen(color, 1), bx, by, width, height);
            g.DrawString(line1, tagFont, new SolidBrush(color), bx + 3, by + 1);
            g.DrawString(line2, tagFont, Brushes.Gainsboro, bx + 3, by + 1 + size1.Height);
        }

        // Draws the clock of the game, the difficulty and a scale bar of 50 km.
        private void DrawHud(Graphics g, double scale)
        {
            int minutes = Convert.ToInt32(Math.Floor(game.GetMinutesPlayed()));
            string clock = "T+ " + (minutes / 60).ToString("00") + ":" + (minutes % 60).ToString("00");
            g.DrawString(clock, hudFont, new SolidBrush(radarSweep), mapLeft + 12, mapTop + 10);
            g.DrawString(game.GetDifficulty().ToUpper(), hudFont, new SolidBrush(colorOk), mapLeft + 12, mapTop + 30);

            int barLength = Convert.ToInt32(50 * scale);
            int bx = mapLeft + 15;
            int by = mapTop + mapSize - 20;
            Pen barPen = new Pen(Color.Gainsboro, 2);
            g.DrawLine(barPen, bx, by, bx + barLength, by);
            g.DrawLine(barPen, bx, by - 5, bx, by + 5);
            g.DrawLine(barPen, bx + barLength, by - 5, bx + barLength, by + 5);
            g.DrawString("50 km", hudFont, Brushes.Gainsboro, bx + barLength + 6, by - 9);
        }

        private void DrawCenteredText(Graphics g, string text, Font font, Color color)
        {
            SizeF size = g.MeasureString(text, font);
            g.DrawString(text, font, new SolidBrush(color),
                mapLeft + (mapSize - size.Width) / 2, mapTop + (mapSize - size.Height) / 2);
        }

        // Draws the restricted zones as red hatched circles with the name and the forbidden levels.
        private void DrawZones(Graphics g, double scale)
        {
            Pen zonePen = new Pen(Color.FromArgb(255, 80, 80), 2);
            zonePen.DashStyle = DashStyle.Dash;
            HatchBrush zoneHatch = new HatchBrush(HatchStyle.BackwardDiagonal, Color.FromArgb(120, 255, 60, 60), Color.FromArgb(25, 255, 0, 0));

            ZoneList gameZones = game.GetZones();
            for (int i = 0; i < gameZones.GetZoneCount(); i++)
            {
                Zone zone = gameZones.GetZone(i);
                int px = Convert.ToInt32(mapLeft + margin + (zone.GetPosition().GetX() - minX) * scale);
                int py = Convert.ToInt32(mapTop + margin + (maxY - zone.GetPosition().GetY()) * scale);
                int r = Convert.ToInt32(zone.GetRadius() * scale);

                g.FillEllipse(zoneHatch, px - r, py - r, r * 2, r * 2);
                g.DrawEllipse(zonePen, px - r, py - r, r * 2, r * 2);
                g.DrawString(zone.GetName() + " " + zone.GetLevelsText(), tagFont, new SolidBrush(Color.FromArgb(255, 110, 110)), px - r, py - r - 16);
            }
        }

        // Draws a plane at (px, py) pointing to (pxFinal, pyFinal), turned with the cosine and sine of the route.
        private void DrawPlane(Graphics g, Brush brush, int px, int py, int pxFinal, int pyFinal)
        {
            double dx = pxFinal - px;
            double dy = pyFinal - py;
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

        // If the user clicks a plane, pauses and opens the form to give it orders (sender is unused).
        private void TrainingForm_MouseClick(object sender, MouseEventArgs e)
        {
            if (game == null)
            {
                return;
            }

            double scale = GetScale();
            FlightPlanList flights = game.GetFlights();

            for (int i = 0; i < flights.GetFlightCount(); i++)
            {
                FlightPlan flight = flights.GetFlightPlan(i);
                if (flight.HasArrived())
                {
                    continue;
                }

                int px = Convert.ToInt32(mapLeft + margin + (flight.GetCurrentPosition().GetX() - minX) * scale);
                int py = Convert.ToInt32(mapTop + margin + (maxY - flight.GetCurrentPosition().GetY()) * scale);
                double distance = Math.Sqrt((e.X - px) * (e.X - px) + (e.Y - py) * (e.Y - py));

                if (distance < 15)
                {
                    OpenOrders(flight);
                    return;
                }
            }
        }

        // If the user clicks a row of the table, opens the orders of that flight (sender is unused).
        private void flightsGrid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (game == null || e.RowIndex < 0)
            {
                return;
            }

            string id = Convert.ToString(flightsGrid.Rows[e.RowIndex].Cells[0].Value);
            FlightPlan flight = game.GetFlights().FindFlightById(id);
            if (flight != null && !flight.HasArrived())
            {
                OpenOrders(flight);
            }
        }

        // Pauses the game, opens the form to give orders to flight and continues if it was running.
        private void OpenOrders(FlightPlan flight)
        {
            bool wasRunning = timer1.Enabled;
            timer1.Stop();

            FlightOrdersForm ordersForm = new FlightOrdersForm();
            ordersForm.SetFlight(game, flight);
            ordersForm.ShowDialog();

            UpdateLabels();
            this.Invalidate();
            if (wasRunning && !game.IsOver())
            {
                timer1.Start();
            }
        }

        // Stops the game and closes the form (sender and e are unused).
        private void btnClose_Click(object sender, EventArgs e)
        {
            timer1.Stop();
            this.Close();
        }

        // Pauses the game when another window opens or the user goes to another program (sender and e are unused).
        private void TrainingForm_Deactivate(object sender, EventArgs e)
        {
            timer1.Stop();
        }
    }
}

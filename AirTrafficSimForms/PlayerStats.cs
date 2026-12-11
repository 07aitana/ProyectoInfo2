using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using UserDatabase;

namespace AirTrafficSimForms
{
    // #####################################################################################
    // #  [EXTRA] Statistics of one training player (Emma). You can ignore it in a V3 exam. #
    // #####################################################################################
    // AI NOTE: written with Claude (Anthropic). Prompt: "show the statistics of a player of
    // the training ranking with the data we already save, with the look of a pilot cockpit".
    // Reviewed by Emma.
    public partial class PlayerStats : Form
    {
        string player;
        int games;
        int best;
        int worst;
        double average;
        int position;
        int lastPoints;
        string lastDate = "";
        int[] lastGames = new int[0];
        string error = "";
        int grow;
        int sweep;

        Color amber = Color.FromArgb(255, 170, 0);
        Color green = Color.FromArgb(60, 255, 120);
        Color red = Color.FromArgb(255, 70, 60);
        Font plateFont = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        Font nameFont = new Font("Segoe UI", 20F, FontStyle.Bold);
        Font dialFont = new Font("Segoe UI", 7.5F, FontStyle.Bold);
        Font gaugeLabelFont = new Font("Segoe UI", 8F, FontStyle.Bold);
        Font readoutFont = new Font("Consolas", 12F, FontStyle.Bold);
        Font lightSmallFont = new Font("Segoe UI", 7.5F, FontStyle.Bold);
        Font lightBigFont = new Font("Consolas", 15F, FontStyle.Bold);
        Font screenFont = new Font("Consolas", 8.5F, FontStyle.Bold);

        public PlayerStats()
        {
            InitializeComponent();
        }

        // Chooses the player whose statistics are shown.
        public void SetPlayer(string player)
        {
            this.player = player;
        }

        // Reads the games of the player and calculates the statistics (sender and e are unused).
        private void PlayerStats_Load(object sender, EventArgs e)
        {
            DatabaseManager db = new DatabaseManager();
            if (!db.OpenConnection())
            {
                error = "DATABASE NOT FOUND";
                return;
            }

            DataTable scores = db.GetPlayerScores(player);
            if (scores == null)
            {
                db.CloseConnection();
                error = "COULD NOT LOAD THE DATA";
                return;
            }

            games = scores.Rows.Count;
            if (games > 0)
            {
                CalculateStats(scores);
                position = db.GetPlayerPosition(best);
            }
            db.CloseConnection();

            timerAnim.Start();
        }

        // Best, worst, average, last game and the points of the last 10 games (oldest first).
        private void CalculateStats(DataTable scores)
        {
            best = Convert.ToInt32(scores.Rows[0]["points"]);
            worst = best;
            int total = 0;

            for (int i = 0; i < games; i++)
            {
                int points = Convert.ToInt32(scores.Rows[i]["points"]);
                total = total + points;
                if (points > best)
                {
                    best = points;
                }
                if (points < worst)
                {
                    worst = points;
                }
            }
            average = (double)total / games;

            lastPoints = Convert.ToInt32(scores.Rows[games - 1]["points"]);
            lastDate = Convert.ToString(scores.Rows[games - 1]["date"]);

            int count = Math.Min(10, games);
            lastGames = new int[count];
            for (int i = 0; i < count; i++)
            {
                lastGames[i] = Convert.ToInt32(scores.Rows[games - count + i]["points"]);
            }
        }

        // Moves the needles at the start and the sweep line of the screen (sender and e are unused).
        private void timerAnim_Tick(object sender, EventArgs e)
        {
            if (grow < 30)
            {
                grow++;
            }
            sweep = (sweep + 6) % 600;
            Invalidate();
        }

        // Draws the whole cockpit panel (sender is unused).
        private void PlayerStats_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            DrawHeader(g);

            if (error != "" || games == 0)
            {
                string text = error;
                if (text == "")
                {
                    text = "NO GAMES YET";
                }
                DrawPlate(g, 15, 300, 610, 90);
                DrawLight(g, 170, 320, 300, 50, "STATUS", text, amber, true);
                return;
            }

            // Score gauges share the same scale so they can be compared
            int min = Math.Min(0, worst);
            min = (int)Math.Floor(min / 10.0) * 10;
            int step = (int)Math.Ceiling((Math.Max(best, 10) - min) / 50.0) * 5;
            int max = min + step * 10;
            int gamesStep = (int)Math.Ceiling(games / 10.0);

            DrawPlate(g, 15, 58, 610, 232);
            DrawGauge(g, 113, 165, 82, "AVERAGE", average, min, max, average.ToString("F1"), true);
            DrawGauge(g, 320, 165, 82, "BEST SCORE", best, min, max, Convert.ToString(best), true);
            DrawGauge(g, 527, 165, 82, "GAMES", games, 0, gamesStep * 10, Convert.ToString(games), false);

            DrawPlate(g, 15, 298, 610, 62);
            DrawLight(g, 25, 306, 190, 46, "RANKING", "#" + position, green, position >= 1 && position <= 3);
            DrawLight(g, 225, 306, 190, 46, "WORST SCORE", Convert.ToString(worst), red, worst < 0);
            string arrow = "▲";
            if (lastPoints < average)
            {
                arrow = "▼";
            }
            DrawLight(g, 425, 306, 190, 46, "LAST GAME", lastPoints + " " + arrow, green, lastPoints >= average);

            DrawScreen(g, 15, 368, 610, 228);
        }

        // Metal plate with the title, the name of the player and four screws.
        private void DrawHeader(Graphics g)
        {
            DrawPlate(g, 15, 8, 610, 44);
            g.DrawString("PLAYER STATS", plateFont, new SolidBrush(amber), 35, 22);
            string name = player.ToUpper();
            if (position == 1 && games > 0)
            {
                name = "♛ " + name;
            }
            SizeF size = g.MeasureString(name, nameFont);
            g.DrawString(name, nameFont, Brushes.White, ClientSize.Width / 2 - size.Width / 2, 12);
        }

        // Dark panel with a light border and a screw in every corner.
        private void DrawPlate(Graphics g, int x, int y, int width, int height)
        {
            g.FillRectangle(new SolidBrush(Color.FromArgb(24, 27, 31)), x, y, width, height);
            g.DrawRectangle(new Pen(Color.FromArgb(70, 76, 84), 2), x, y, width, height);
            DrawScrew(g, x + 7, y + 7);
            DrawScrew(g, x + width - 7, y + 7);
            DrawScrew(g, x + 7, y + height - 7);
            DrawScrew(g, x + width - 7, y + height - 7);
        }

        private void DrawScrew(Graphics g, int x, int y)
        {
            g.FillEllipse(new SolidBrush(Color.FromArgb(110, 116, 124)), x - 3, y - 3, 7, 7);
            g.DrawLine(new Pen(Color.FromArgb(40, 44, 50)), x - 2, y, x + 3, y);
        }

        // Round instrument: dial with marks and numbers, coloured zones, digital readout and needle.
        private void DrawGauge(Graphics g, int cx, int cy, int r, string label, double value, int min, int max, string readout, bool zones)
        {
            // Bezel and black face
            g.FillEllipse(new SolidBrush(Color.FromArgb(60, 64, 70)), cx - r - 6, cy - r - 6, 2 * r + 12, 2 * r + 12);
            g.FillEllipse(Brushes.Black, cx - r, cy - r, 2 * r, 2 * r);

            // Coloured zones: red under 0, amber to the middle, green above
            if (zones)
            {
                int zero = AngleOf(0, min, max);
                int middle = AngleOf(min + (max - min) / 2, min, max);
                Rectangle arc = new Rectangle(cx - r + 10, cy - r + 10, 2 * r - 20, 2 * r - 20);
                if (zero > 135)
                {
                    g.DrawArc(new Pen(red, 5), arc, 135, zero - 135);
                }
                g.DrawArc(new Pen(amber, 5), arc, zero, middle - zero);
                g.DrawArc(new Pen(Color.FromArgb(40, 200, 90), 5), arc, middle, 405 - middle);
            }

            // Marks and numbers (11 big marks, small marks between them)
            for (int i = 0; i <= 20; i++)
            {
                double angle = (135 + i * 13.5) * Math.PI / 180;
                int length = 6;
                if (i % 2 == 0)
                {
                    length = 12;
                }
                float x1 = cx + (float)(Math.Cos(angle) * (r - 3));
                float y1 = cy + (float)(Math.Sin(angle) * (r - 3));
                float x2 = cx + (float)(Math.Cos(angle) * (r - 3 - length));
                float y2 = cy + (float)(Math.Sin(angle) * (r - 3 - length));
                g.DrawLine(new Pen(Color.White, 2), x1, y1, x2, y2);

                if (i % 4 == 0)
                {
                    string number = Convert.ToString(min + (max - min) * i / 20);
                    SizeF size = g.MeasureString(number, dialFont);
                    float nx = cx + (float)(Math.Cos(angle) * (r - 30)) - size.Width / 2;
                    float ny = cy + (float)(Math.Sin(angle) * (r - 30)) - size.Height / 2;
                    g.DrawString(number, dialFont, Brushes.White, nx, ny);
                }
            }

            // Label and digital readout
            SizeF labelSize = g.MeasureString(label, gaugeLabelFont);
            g.DrawString(label, gaugeLabelFont, Brushes.Gainsboro, cx - labelSize.Width / 2, cy + 50);
            g.FillRectangle(new SolidBrush(Color.FromArgb(20, 20, 20)), cx - 29, cy + 20, 58, 24);
            g.DrawRectangle(new Pen(Color.FromArgb(80, 80, 80)), cx - 29, cy + 20, 58, 24);
            SizeF readSize = g.MeasureString(readout, readoutFont);
            g.DrawString(readout, readoutFont, new SolidBrush(amber), cx - readSize.Width / 2, cy + 22);

            // Needle that moves from the minimum to the value when the window opens
            double shown = min + (value - min) * grow / 30.0;
            double needle = AngleOf(shown, min, max) * Math.PI / 180;
            PointF[] shape =
            {
                new PointF(cx + (float)(Math.Cos(needle) * (r - 14)), cy + (float)(Math.Sin(needle) * (r - 14))),
                new PointF(cx + (float)(Math.Cos(needle + 1.57) * 4), cy + (float)(Math.Sin(needle + 1.57) * 4)),
                new PointF(cx - (float)(Math.Cos(needle) * 14), cy - (float)(Math.Sin(needle) * 14)),
                new PointF(cx + (float)(Math.Cos(needle - 1.57) * 4), cy + (float)(Math.Sin(needle - 1.57) * 4))
            };
            g.FillPolygon(new SolidBrush(Color.FromArgb(255, 120, 0)), shape);
            g.FillEllipse(new SolidBrush(Color.FromArgb(150, 150, 150)), cx - 7, cy - 7, 14, 14);
        }

        // Angle of the dial (in degrees, from 135 to 405) for a value between min and max.
        private int AngleOf(double value, int min, int max)
        {
            if (value < min)
            {
                value = min;
            }
            if (value > max)
            {
                value = max;
            }
            return (int)(135 + 270 * (value - min) / (max - min));
        }

        // Warning light: when it is on, the box glows with its colour.
        private void DrawLight(Graphics g, int x, int y, int width, int height, string label, string value, Color color, bool on)
        {
            Color text = Color.FromArgb(110, color);
            if (on)
            {
                g.FillRectangle(new SolidBrush(Color.FromArgb(55, color)), x, y, width, height);
                text = color;
            }
            else
            {
                g.FillRectangle(new SolidBrush(Color.FromArgb(14, 16, 18)), x, y, width, height);
            }
            g.DrawRectangle(new Pen(Color.FromArgb(90, 96, 104), 2), x, y, width, height);

            g.DrawString(label, lightSmallFont, new SolidBrush(text), x + 8, y + 4);
            SizeF size = g.MeasureString(value, lightBigFont);
            g.DrawString(value, lightBigFont, new SolidBrush(text), x + width - size.Width - 8, y + height - size.Height - 2);
        }

        // Green radar screen with a line chart of the last games and a sweep line.
        private void DrawScreen(Graphics g, int x, int y, int width, int height)
        {
            DrawPlate(g, x, y, width, height);
            int sx = x + 14;
            int sy = y + 14;
            int sw = width - 28;
            int sh = height - 28;
            g.FillRectangle(new SolidBrush(Color.FromArgb(4, 22, 10)), sx, sy, sw, sh);

            // Grid
            Pen grid = new Pen(Color.FromArgb(0, 70, 30));
            for (int i = 1; i < 10; i++)
            {
                g.DrawLine(grid, sx + i * sw / 10, sy, sx + i * sw / 10, sy + sh);
            }
            for (int i = 1; i < 5; i++)
            {
                g.DrawLine(grid, sx, sy + i * sh / 5, sx + sw, sy + i * sh / 5);
            }
            g.DrawString("LAST " + lastGames.Length + " GAMES", screenFont, new SolidBrush(green), sx + 8, sy + 6);
            g.DrawString("LAST GAME " + lastDate, screenFont, new SolidBrush(Color.FromArgb(40, 170, 80)), sx + 8, sy + sh - 18);

            // Vertical scale of the chart (0 is always included)
            int top = 0;
            int bottom = 0;
            for (int i = 0; i < lastGames.Length; i++)
            {
                top = Math.Max(top, lastGames[i]);
                bottom = Math.Min(bottom, lastGames[i]);
            }
            if (top == bottom)
            {
                top = 1;
            }
            int chartTop = sy + 32;
            int chartHeight = sh - 62;
            double scale = chartHeight / (double)(top - bottom);
            int zeroY = chartTop + (int)(top * scale);

            Pen zeroPen = new Pen(Color.FromArgb(40, 170, 80));
            zeroPen.DashStyle = DashStyle.Dash;
            g.DrawLine(zeroPen, sx, zeroY, sx + sw, zeroY);

            // Points of the chart, revealed from left to right when the window opens
            int count = lastGames.Length * grow / 30;
            PointF[] points = new PointF[count];
            for (int i = 0; i < count; i++)
            {
                float px = sx + sw * (i + 0.5f) / 10;
                float py = zeroY - (float)(lastGames[i] * scale);
                points[i] = new PointF(px, py);
            }
            if (count > 1)
            {
                g.DrawLines(new Pen(Color.FromArgb(50, green), 7), points);
                g.DrawLines(new Pen(green, 2), points);
            }
            for (int i = 0; i < count; i++)
            {
                Color dot = green;
                if (lastGames[i] < 0)
                {
                    dot = red;
                }
                g.FillEllipse(new SolidBrush(dot), points[i].X - 4, points[i].Y - 4, 8, 8);
                string text = Convert.ToString(lastGames[i]);
                SizeF size = g.MeasureString(text, screenFont);
                g.DrawString(text, screenFont, new SolidBrush(dot), points[i].X - size.Width / 2, points[i].Y - 20);
            }

            // Sweep line with a fading trail
            int lineX = sx + sweep * sw / 600;
            for (int i = 0; i < 6; i++)
            {
                int trailX = lineX - i * 4;
                if (trailX > sx)
                {
                    g.DrawLine(new Pen(Color.FromArgb(120 - i * 20, green), 2), trailX, sy, trailX, sy + sh);
                }
            }
        }
    }
}

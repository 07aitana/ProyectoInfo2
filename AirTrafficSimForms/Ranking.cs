using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using UserDatabase;

namespace AirTrafficSimForms
{

    public partial class Ranking : Form
    {
        public Ranking()
        {
            InitializeComponent();

            rankingGrid.Columns.Add("rank", "Rank");
            rankingGrid.Columns.Add("player", "Player");
            rankingGrid.Columns.Add("points", "Points");
            rankingGrid.Columns.Add("date", "Date");

            rankingGrid.Columns["rank"].FillWeight = 45F;
            rankingGrid.Columns["player"].FillWeight = 130F;
            rankingGrid.Columns["points"].FillWeight = 65F;
            rankingGrid.Columns["date"].FillWeight = 125F;

            foreach (DataGridViewColumn column in rankingGrid.Columns)
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
        }

        // Reads the top scores and displays them when the form opens.
        private void Ranking_Load(object sender, EventArgs e)
        {
            DatabaseManager db = new DatabaseManager();
            DataTable scores = null;

            try
            {
                if (!db.OpenConnection())
                {
                    statusLabel.Text = "Database file not found (users.db).";
                    return;
                }

                try
                {
                    scores = db.GetRanking();
                }
                finally
                {
                    db.CloseConnection();
                }
            }
            catch (SQLiteException)
            {
                statusLabel.Text = "Could not load the training ranking.";
                return;
            }

            if (scores == null)
            {
                statusLabel.Text = "Could not load the training ranking.";
                return;
            }

            int position = 1;
            foreach (DataRow score in scores.Rows)
            {
                rankingGrid.Rows.Add(position, score["username"], score["points"], score["date"]);
                position++;
            }

            rankingGrid.ClearSelection();
            statusLabel.Visible = scores.Rows.Count == 0;
        }

        // Closes the ranking window.
        private void CloseBtn_Click(object sender, EventArgs e)
        {
            Close();
        }


        // #####################################################################################
        // #  [EXTRA] Dramatic look of the ranking: podium, lights and confetti (Emma)          #
        // #####################################################################################
        // AI NOTE: written with Claude (Anthropic). Prompt: "make the ranking very dramatic and
        // extravagant". Only the drawing was added; the database part is Aitana's. Reviewed by Emma.

        int shine;
        Color gold = Color.FromArgb(255, 200, 40);
        Color silver = Color.FromArgb(205, 215, 230);
        Color bronze = Color.FromArgb(215, 130, 60);
        Font titleFont = new Font("Segoe UI", 28F, FontStyle.Bold);
        Font subtitleFont = new Font("Segoe UI", 9F, FontStyle.Bold);
        Font nameFont = new Font("Segoe UI", 13F, FontStyle.Bold);
        Font pointsFont = new Font("Segoe UI", 10F, FontStyle.Bold);
        Font placeFont = new Font("Segoe UI", 34F, FontStyle.Bold);

        // When the window appears the rows are already loaded: colours them and starts the animation.
        private void Ranking_Shown(object sender, EventArgs e)
        {
            StyleRows();
            timerShine.Start();
        }

        // Gold, silver and bronze for the first three rows, and red points if they are negative.
        private void StyleRows()
        {
            for (int i = 0; i < rankingGrid.Rows.Count; i++)
            {
                DataGridViewRow row = rankingGrid.Rows[i];
                Color color = Color.Gainsboro;
                string place = "#" + (i + 1);

                if (i == 0)
                {
                    color = gold;
                    place = "♛ 1";
                }
                else if (i == 1)
                {
                    color = silver;
                    place = "★ 2";
                }
                else if (i == 2)
                {
                    color = bronze;
                    place = "★ 3";
                }

                row.Cells["rank"].Value = place;
                row.DefaultCellStyle.ForeColor = color;
                row.DefaultCellStyle.SelectionForeColor = color;
                if (i < 3)
                {
                    row.DefaultCellStyle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
                }

                if (Convert.ToInt32(row.Cells["points"].Value) < 0)
                {
                    row.Cells["points"].Style.ForeColor = Color.FromArgb(255, 80, 80);
                    row.Cells["points"].Style.SelectionForeColor = Color.FromArgb(255, 80, 80);
                }
            }
            rankingGrid.ClearSelection();
        }

        // Moves the animation one step and draws the top part again (sender and e are unused).
        private void timerShine_Tick(object sender, EventArgs e)
        {
            shine++;
            Invalidate(new Rectangle(0, 0, ClientSize.Width, 340));
        }

        // Draws the hall of fame: rays, spotlights, confetti, the title and the podium (sender is unused).
        private void Ranking_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.SetClip(new Rectangle(0, 0, ClientSize.Width, 340));

            int cx = ClientSize.Width / 2;
            int floor = 330;

            DrawRays(g, cx, 230);
            DrawSpotlights(g, cx, floor);
            DrawConfetti(g);
            DrawTitle(g, cx);

            DrawPodiumPlace(g, 1, cx - 235, 150, 85, silver, floor);
            DrawPodiumPlace(g, 0, cx - 75, 150, 120, gold, floor);
            DrawPodiumPlace(g, 2, cx + 85, 150, 60, bronze, floor);

            // Gold line under the podium
            g.FillRectangle(new SolidBrush(gold), 20, floor, ClientSize.Width - 40, 3);
            g.ResetClip();
        }

        // Golden rays turning slowly behind the winner.
        private void DrawRays(Graphics g, int cx, int cy)
        {
            for (int i = 0; i < 12; i++)
            {
                double angle = shine * 0.008 + i * Math.PI / 6;
                PointF[] ray =
                {
                    new PointF(cx, cy),
                    new PointF(cx + (float)(Math.Cos(angle - 0.11) * 800), cy + (float)(Math.Sin(angle - 0.11) * 800)),
                    new PointF(cx + (float)(Math.Cos(angle + 0.11) * 800), cy + (float)(Math.Sin(angle + 0.11) * 800))
                };
                g.FillPolygon(new SolidBrush(Color.FromArgb(16, gold)), ray);
            }
        }

        // Two spotlights from the top corners that swing over the podium.
        private void DrawSpotlights(Graphics g, int cx, int floor)
        {
            int swing = (int)(Math.Sin(shine * 0.05) * 90);
            PointF[] left = { new PointF(10, 0), new PointF(70, 0), new PointF(cx + swing + 70, floor), new PointF(cx + swing - 70, floor) };
            PointF[] right = { new PointF(ClientSize.Width - 70, 0), new PointF(ClientSize.Width - 10, 0), new PointF(cx - swing + 70, floor), new PointF(cx - swing - 70, floor) };
            g.FillPolygon(new SolidBrush(Color.FromArgb(28, Color.White)), left);
            g.FillPolygon(new SolidBrush(Color.FromArgb(28, Color.White)), right);
        }

        // Pieces of confetti that fall and twinkling stars.
        private void DrawConfetti(Graphics g)
        {
            Color[] colors = { gold, Color.DeepPink, Color.Cyan, Color.LimeGreen, Color.White, Color.OrangeRed };

            for (int i = 0; i < 40; i++)
            {
                int x = (i * 71 + (int)(Math.Sin(shine * 0.05 + i) * 12)) % ClientSize.Width;
                int y = (i * 37 + shine * (2 + i % 3)) % 340;
                int width = 4 + i % 4;
                int height = 2 + (shine / 4 + i) % 6;
                g.FillRectangle(new SolidBrush(colors[i % colors.Length]), x, y, width, height);
            }

            for (int i = 0; i < 18; i++)
            {
                int x = 15 + (i * 113) % (ClientSize.Width - 30);
                int y = 8 + (i * 59) % 150;
                int alpha = (int)(127 + 127 * Math.Sin(shine * 0.15 + i * 1.7));
                int size = 3 + i % 4;
                Pen pen = new Pen(Color.FromArgb(alpha, Color.White), 2);
                g.DrawLine(pen, x - size, y, x + size, y);
                g.DrawLine(pen, x, y - size, x, y + size);
            }
        }

        // Big pulsing golden title with a glow around it.
        private void DrawTitle(Graphics g, int cx)
        {
            string title = "★ HALL OF FAME ★";
            SizeF size = g.MeasureString(title, titleFont);
            float x = cx - size.Width / 2;
            float y = 14;

            for (int d = 6; d > 0; d = d - 2)
            {
                Brush glow = new SolidBrush(Color.FromArgb(35, 255, 120, 0));
                g.DrawString(title, titleFont, glow, x - d, y);
                g.DrawString(title, titleFont, glow, x + d, y);
                g.DrawString(title, titleFont, glow, x, y - d);
                g.DrawString(title, titleFont, glow, x, y + d);
            }

            int pulse = (int)(55 * Math.Sin(shine * 0.12));
            g.DrawString(title, titleFont, new SolidBrush(Color.FromArgb(255, 200 + pulse / 2, 40 + pulse / 2 + 30)), x, y);

            string subtitle = "THE  LEGENDARY  AIR  TRAFFIC  CONTROLLERS";
            SizeF subSize = g.MeasureString(subtitle, subtitleFont);
            g.DrawString(subtitle, subtitleFont, new SolidBrush(Color.FromArgb(230, 190, 110)), cx - subSize.Width / 2, y + size.Height);
        }

        // Draws one step of the podium for row i of the table: the block, the place number,
        // the name and the points on top (and a crown for the winner).
        private void DrawPodiumPlace(Graphics g, int i, int x, int width, int height, Color color, int floor)
        {
            int top = floor - height;
            string name = "---";
            string points = "";
            if (i < rankingGrid.Rows.Count)
            {
                name = Convert.ToString(rankingGrid.Rows[i].Cells["player"].Value);
                points = rankingGrid.Rows[i].Cells["points"].Value + " pts";
            }

            // Glow behind the winner
            if (i == 0)
            {
                int glow = 70 + (int)(30 * Math.Sin(shine * 0.1));
                g.FillEllipse(new SolidBrush(Color.FromArgb(50, gold)), x - 40, top - 130, width + 80, 150);
                g.FillEllipse(new SolidBrush(Color.FromArgb(glow, gold)), x + 10, top - 105, width - 20, 100);
            }

            // Block with a lighter top
            Color dark = Color.FromArgb(color.R * 6 / 10, color.G * 6 / 10, color.B * 6 / 10);
            g.FillRectangle(new SolidBrush(dark), x, top, width, height);
            g.FillRectangle(new SolidBrush(color), x, top, width, 10);
            g.DrawRectangle(new Pen(color, 2), x, top, width, height);

            string place = Convert.ToString(i + 1);
            SizeF placeSize = g.MeasureString(place, placeFont);
            g.DrawString(place, placeFont, new SolidBrush(Color.FromArgb(150, 20, 10, 0)), x + width / 2 - placeSize.Width / 2, top + 10);

            // Name and points over the block
            SizeF nameSize = g.MeasureString(name, nameFont);
            SizeF pointsSize = g.MeasureString(points, pointsFont);
            g.DrawString(name, nameFont, new SolidBrush(color), x + width / 2 - nameSize.Width / 2, top - 48);
            g.DrawString(points, pointsFont, Brushes.White, x + width / 2 - pointsSize.Width / 2, top - 24);

            // Crown that floats over the winner
            if (i == 0)
            {
                int cx = x + width / 2;
                int cy = top - 62 + (int)(Math.Sin(shine * 0.1) * 5);
                PointF[] crown =
                {
                    new PointF(cx - 26, cy), new PointF(cx - 30, cy - 26), new PointF(cx - 13, cy - 12),
                    new PointF(cx, cy - 32), new PointF(cx + 13, cy - 12), new PointF(cx + 30, cy - 26),
                    new PointF(cx + 26, cy)
                };
                g.FillPolygon(new SolidBrush(gold), crown);
                g.DrawPolygon(new Pen(Color.FromArgb(160, 100, 0), 2), crown);
                g.FillEllipse(Brushes.Red, cx - 4, cy - 10, 8, 8);
            }
        }

        // ----- [EXTRA] Player stats (Emma) -----

        string username;

        // Stores the name of the user who is playing, to show their stats by default.
        public void SetUsername(string username)
        {
            this.username = username;
        }

        // Opens the stats of the selected player, or of the user if no row is selected (sender and e are unused).
        private void StatsBtn_Click(object sender, EventArgs e)
        {
            string selected = username;
            if (rankingGrid.SelectedRows.Count > 0)
            {
                selected = Convert.ToString(rankingGrid.SelectedRows[0].Cells["player"].Value);
            }
            else if (selected == null && rankingGrid.Rows.Count > 0)
            {
                selected = Convert.ToString(rankingGrid.Rows[0].Cells["player"].Value);
            }

            if (selected == null)
            {
                new GameMessageForm().ShowInfo("No player", "Play a training game first to see your statistics.");
                return;
            }
            OpenStats(selected);
        }

        // Double click on a row opens the stats of that player (sender is unused).
        private void rankingGrid_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                OpenStats(Convert.ToString(rankingGrid.Rows[e.RowIndex].Cells["player"].Value));
            }
        }

        // Shows the statistics window of one player.
        private void OpenStats(string selected)
        {
            PlayerStats stats = new PlayerStats();
            stats.SetPlayer(selected);
            stats.ShowDialog(this);
        }
    }
}

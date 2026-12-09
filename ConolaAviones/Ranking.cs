using System;
using System.Data;
using System.Data.SQLite;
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
            GestionUsuarios db = new GestionUsuarios();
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
    }
}

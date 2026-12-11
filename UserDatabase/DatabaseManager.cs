using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SQLite;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserDatabase
{
    public class DatabaseManager
    {
        SQLiteConnection cnx;

        // Opens the user database and returns true, or returns false if the file is missing.
        public bool OpenConnection()
        {
            string path = "..\\..\\..\\Database\\users.db";

            if (File.Exists(path))
            {
                string dataSource = "Data Source=" + path + ";Version=3;";
                cnx = new SQLiteConnection(dataSource);
                cnx.Open();
                return true;
            }
            else
            {
                return false;
            }
        }

        // Closes the database connection.
        public void CloseConnection()
        {
            cnx.Close();
        }

        // Returns true if username is already in the database.
        public bool UserExists(string username)
        {
            DataTable dt = new DataTable();

            string sql = "SELECT * FROM users WHERE username = '" + username + "'";

            SQLiteDataAdapter adp = new SQLiteDataAdapter(sql, cnx);

            adp.Fill(dt);

            if (dt.Rows.Count > 0)
                return true;
            else
                return false;
        }

        // Saves username and password and returns true if the account was added.
        public bool RegisterUser(string username, string password)
        {
            string sql = "INSERT INTO users (username, password) VALUES ('" + username + "', '" + password + "')";

            SQLiteCommand command = new SQLiteCommand(sql, cnx);
            int result = command.ExecuteNonQuery();

            if (result > 0)
                return true;
            else
                return false;
        }

        // Returns true if username and password match an account.
        public bool ValidateLogin(string username, string password)
        {
            DataTable dt = new DataTable();

            string sql = "SELECT * FROM users WHERE username = '" + username + "' AND password = '" + password + "'";

            SQLiteDataAdapter adp = new SQLiteDataAdapter(sql, cnx);

            adp.Fill(dt);

            if (dt.Rows.Count > 0)
                return true;
            else
                return false;
        }

        // Returns the information of a company given its name.
        // Returns null if a database error occurs.
        public DataTable GetCompany(string name)
        {
            try
            {
                DataTable dt = new DataTable();

                string sql = "SELECT * FROM companies WHERE name = '" + name + "'";

                SQLiteDataAdapter adp = new SQLiteDataAdapter(sql, cnx);

                adp.Fill(dt);

                return dt;
            }
            catch
            {
                return null;
            }
        }


        // Returns the information of all companies.
        // Returns null if a database error occurs.
        public DataTable GetAllCompanies()
        {
            try
            {
                DataTable dt = new DataTable();

                string sql = "SELECT * FROM companies";

                SQLiteDataAdapter adp = new SQLiteDataAdapter(sql, cnx);

                adp.Fill(dt);

                return dt;
            }
            catch
            {
                return null;
            }
        }

        // Looks for the contact of a company by name. Returns null if the company is not found.
        public DataRow ReadCompanyContact(string name)
        {
            bool connectionOpened = false;

            try
            {
                connectionOpened = OpenConnection();

                if (!connectionOpened)
                    return null;

                DataTable companies = GetCompany(name);

                if (companies == null || companies.Rows.Count == 0)
                    return null;

                return companies.Rows[0];
            }
            catch (SQLiteException)
            {
                return null;
            }
            finally
            {
                if (connectionOpened)
                    CloseConnection();
            }
        }

        // Adds a new company to the database.
        // Returns true if the company is added successfully.
        public bool AddCompany(string name, string phone, string email)
        {
            try
            {
                DataTable dt = GetCompany(name);

                if (dt == null || dt.Rows.Count > 0)
                {
                    return false;
                }
                else
                {
                    string sql = "INSERT INTO companies VALUES ('"
                        + name + "', '" + phone + "', '" + email + "')";

                    SQLiteCommand cmd = new SQLiteCommand(sql, cnx);

                    int rows = cmd.ExecuteNonQuery();

                    if (rows == 1)
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
            }
            catch
            {
                return false;
            }
        }


        // Deletes a company given its name.
        // Returns true if the company is deleted successfully.
        public bool DeleteCompany(string name)
        {
            try
            {
                DataTable dt = GetCompany(name);

                if (dt == null || dt.Rows.Count == 0)
                {
                    return false;
                }
                else
                {
                    string sql = "DELETE FROM companies WHERE name = '" + name + "'";

                    SQLiteCommand cmd = new SQLiteCommand(sql, cnx);

                    int rows = cmd.ExecuteNonQuery();

                    if (rows == 1)
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
            }
            catch
            {
                return false;
            }
        }



        // #####################################################################################
        // #  [EXTRA] Training ranking (Aitana). You can ignore it in a V3 exam.                #
        // #####################################################################################

        // AI assistance (Codex): proposed the scores table and the save and ranking queries.
        // Creates the scores table if it does not exist. Requires an open connection.
        private void EnsureScoresTable()
        {
            string sql = "CREATE TABLE IF NOT EXISTS scores ("
                + "username TEXT NOT NULL, "
                + "points INTEGER NOT NULL, "
                + "date TEXT NOT NULL)";

            using (SQLiteCommand command = new SQLiteCommand(sql, cnx))
            {
                command.ExecuteNonQuery();
            }
        }

        // Saves one game result. Returns true if the score was saved.
        public bool SaveScore(string username, int points)
        {
            if (string.IsNullOrWhiteSpace(username))
                return false;

            try
            {
                EnsureScoresTable();

                string sql = "INSERT INTO scores (username, points, date) "
                    + "VALUES (@username, @points, datetime('now', 'localtime'))";

                using (SQLiteCommand command = new SQLiteCommand(sql, cnx))
                {
                    command.Parameters.AddWithValue("@username", username);
                    command.Parameters.AddWithValue("@points", points);
                    return command.ExecuteNonQuery() == 1;
                }
            }
            catch (SQLiteException)
            {
                return false;
            }
        }

        // Returns the best score per player for the top ten players, or null on error.
        public DataTable GetRanking()
        {
            try
            {
                EnsureScoresTable();

                string sql = "SELECT score.username, score.points, score.date FROM scores AS score "
                    + "WHERE score.rowid = (SELECT attempt.rowid FROM scores AS attempt "
                    + "WHERE attempt.username = score.username "
                    + "ORDER BY attempt.points DESC, attempt.rowid ASC LIMIT 1) "
                    + "ORDER BY score.points DESC, score.rowid ASC LIMIT 10";

                DataTable ranking = new DataTable();

                using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(sql, cnx))
                {
                    adapter.Fill(ranking);
                }

                return ranking;
            }
            catch (SQLiteException)
            {
                return null;
            }
        }

        // [EXTRA player stats] Returns all the games of one player (oldest first), or null on error.
        public DataTable GetPlayerScores(string username)
        {
            try
            {
                EnsureScoresTable();

                string sql = "SELECT points, date FROM scores WHERE username = @username ORDER BY rowid ASC";
                DataTable scores = new DataTable();

                SQLiteDataAdapter adapter = new SQLiteDataAdapter(sql, cnx);
                adapter.SelectCommand.Parameters.AddWithValue("@username", username);
                adapter.Fill(scores);

                return scores;
            }
            catch (SQLiteException)
            {
                return null;
            }
        }

        // [EXTRA player stats] Position in the ranking for a best score: 1 + players with a better best score.
        public int GetPlayerPosition(int best)
        {
            try
            {
                string sql = "SELECT username FROM scores GROUP BY username HAVING MAX(points) > @best";
                DataTable better = new DataTable();

                SQLiteDataAdapter adapter = new SQLiteDataAdapter(sql, cnx);
                adapter.SelectCommand.Parameters.AddWithValue("@best", best);
                adapter.Fill(better);

                return better.Rows.Count + 1;
            }
            catch (SQLiteException)
            {
                return 0;
            }
        }
    }
}

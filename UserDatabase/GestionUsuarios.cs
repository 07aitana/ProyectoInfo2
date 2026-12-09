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
    public class GestionUsuarios
    {
        SQLiteConnection cnx;

        // Opens the user database and returns true, or returns false if the file is missing.
        public bool OpenConnection()
        {
            string ruta = "..\\..\\..\\basedatos\\users.db";

            if (File.Exists(ruta))
            {
                string dataSource = "Data Source=" + ruta + ";Version=3;";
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

        // Busca el contacto por nombre. Devuelve null si la compañía no se encuentra.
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

    }
}

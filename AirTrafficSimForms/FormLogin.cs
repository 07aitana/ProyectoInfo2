using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using UserDatabase;

namespace AirTrafficSimForms
{
    public partial class FormLogin : Form
    {
        // Sets up the login form.
        public FormLogin()
        {
            InitializeComponent();
        }

        // Checks the username and password and opens the main menu if they match (sender and e are unused).
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Text;
            bool loginSucceeded = false;

            if (username == "" || password == "")
            {
                new GameMessageForm().ShowError("Please fill in all fields.");
            }
            else if (username.Contains("'") || password.Contains("'"))
            {
                // A single quote would break the quoted SQL value.
                new GameMessageForm().ShowError("The username and the password cannot contain the character '");
            }
            else
            {
                try
                {
                    DatabaseManager db = new DatabaseManager();

                    if (db.OpenConnection())
                    {
                        loginSucceeded = db.ValidateLogin(username, password);
                        db.CloseConnection();

                        if (!loginSucceeded)
                        {
                            new GameMessageForm().ShowError("Incorrect username or password.");
                        }
                    }
                    else
                    {
                        new GameMessageForm().ShowError("Database file not found (users.db).");
                    }
                }
                catch (Exception)
                {
                    new GameMessageForm().ShowError("Error reading the user database (users.db).");
                }
            }

            if (loginSucceeded)
            {
                new GameMessageForm().ShowSuccess("Login successful.");

                this.Hide();
                MainForm main = new MainForm();
                main.SetUsername(username); // [EXTRA training]
                main.ShowDialog();
                this.Close();
            }
        }

        // Opens the sign-up form (sender and e are unused).
        private void btnRegister_Click(object sender, EventArgs e)
        {
            FormRegister register = new FormRegister();
            register.ShowDialog();
        }


        // ===== [EXTRA] Enter key (Emma) =====
        // Enter goes to the next box, and in the last box it presses Log In (sender is the box).
        private void Box_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                if (sender == txtPassword)
                {
                    btnLogin.PerformClick();
                }
                else
                {
                    SelectNextControl((Control)sender, true, true, true, true);
                }
            }
        }
    }
}

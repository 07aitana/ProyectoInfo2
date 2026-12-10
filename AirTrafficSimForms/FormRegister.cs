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
    public partial class FormRegister : Form
    {
        // Sets up the sign-up form.
        public FormRegister()
        {
            InitializeComponent();
        }

        // Checks the form and creates an account if the username is free (sender and e are unused).
        private void btnCreateAccount_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            if (username == "" || password == "" || confirmPassword == "")
            {
                new GameMessageForm().ShowError("Please fill in all fields.");
            }
            else if (username.Contains("'") || password.Contains("'"))
            {
                new GameMessageForm().ShowError("The username and the password cannot contain the character '");
            }
            else if (password != confirmPassword)
            {
                new GameMessageForm().ShowError("Passwords do not match.");
            }
            else
            {
                try
                {
                    DatabaseManager db = new DatabaseManager();

                    if (db.OpenConnection())
                    {
                        if (db.UserExists(username))
                        {
                            new GameMessageForm().ShowError("Username already exists.");
                            db.CloseConnection();
                        }
                        else
                        {
                            db.RegisterUser(username, password);
                            db.CloseConnection();
                            new GameMessageForm().ShowSuccess("Account created successfully.");
                            this.Close();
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
        }


        // ===== [EXTRA] Enter key (Emma) =====
        // Enter goes to the next box, and in the last box it presses Create account (sender is the box).
        private void Box_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                if (sender == txtConfirmPassword)
                {
                    btnCreateAccount.PerformClick();
                }
                else
                {
                    SelectNextControl((Control)sender, true, true, true, true);
                }
            }
        }
    }
}

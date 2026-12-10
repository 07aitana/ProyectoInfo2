using System.Windows.Forms;
using System.Data;
using UserDatabase;

namespace AirTrafficSimForms
{
    // AI NOTE: layout generated with the help of Codex.
    // Prompt summary: create a WinForms form in English to manage airline companies,
    // with the style of the existing forms, an empty read-only table, name, phone and
    // email fields, and buttons to add, delete and close. Only the visual design was generated.
    public partial class Companies : Form
    {
        public Companies()
        {
            InitializeComponent();
        }

        private void closeButton_Click(object sender, System.EventArgs e)
        {
            this.Close();
        }
        // Loads and refreshes the companies displayed in the grid.
        private void RefreshCompanies()
        {
            try
            {
                DatabaseManager db = new DatabaseManager();

                if (db.OpenConnection())
                {
                    DataTable dt = db.GetAllCompanies();

                    db.CloseConnection();

                    if (dt == null)
                    {
                        new GameMessageForm().ShowError("Error reading the companies database.");
                    }
                    else
                    {
                        companiesGrid.DataSource = dt;
                    }
                }
                else
                {
                    new GameMessageForm().ShowError("Database file not found (users.db).");
                }
            }
            catch
            {
                new GameMessageForm().ShowError("Error accessing the database.");
            }
        }

        private void companiesGrid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                nameBox.Text = companiesGrid.Rows[e.RowIndex].Cells["name"].Value.ToString();

                phoneBox.Text = companiesGrid.Rows[e.RowIndex].Cells["phone"].Value.ToString();

                emailBox.Text = companiesGrid.Rows[e.RowIndex].Cells["email"].Value.ToString();
            }
        }

        private void Companies_Load(object sender, System.EventArgs e)
        {
            RefreshCompanies();
        }

        private void addButton_Click(object sender, System.EventArgs e)
        {
            string name = nameBox.Text.Trim();
            string phone = phoneBox.Text.Trim();
            string email = emailBox.Text.Trim();

            // Check empty fields.
            if (name == "" || phone == "" || email == "")
            {
                new GameMessageForm().ShowError("Please complete all fields.");
                return;
            }

            // Check telephone format.
            for (int i = 0; i < phone.Length; i++)
            {
                if (!char.IsDigit(phone[i]))
                {
                    new GameMessageForm().ShowError("The telephone must contain only numbers.");
                    return;
                }
            }

            // Check email format.
            if (!email.Contains("@"))
            {
                new GameMessageForm().ShowError("Invalid email address.");
                return;
            }

            DatabaseManager db = new DatabaseManager();

            try
            {
                if (db.OpenConnection())
                {
                    DataTable dt = db.GetCompany(name);

                    if (dt == null)
                    {
                        new GameMessageForm().ShowError("Error reading the database.");
                    }
                    else if (dt.Rows.Count > 0)
                    {
                        new GameMessageForm().ShowError("This company already exists.");
                    }
                    else
                    {
                        if (db.AddCompany(name, phone, email))
                        {
                            new GameMessageForm().ShowSuccess("Company added successfully.");

                            nameBox.Clear();
                            phoneBox.Clear();
                            emailBox.Clear();
                        }
                        else
                        {
                            new GameMessageForm().ShowError("Could not add the company.");
                        }
                    }

                    db.CloseConnection();

                    RefreshCompanies();
                }
                else
                {
                    new GameMessageForm().ShowError("Could not open the database.");
                }
            }
            catch
            {
                new GameMessageForm().ShowError("Error accessing the database.");
            }
        }

        private void deleteButton_Click(object sender, System.EventArgs e)
        {
            string name = nameBox.Text.Trim();

            // Check if the company name is empty.
            if (name == "")
            {
                new GameMessageForm().ShowError("Please enter the company name.");
                return;
            }

            DatabaseManager db = new DatabaseManager();

            try
            {
                if (db.OpenConnection())
                {
                    DataTable dt = db.GetCompany(name);

                    if (dt == null)
                    {
                        new GameMessageForm().ShowError("Error reading the database.");
                    }
                    else if (dt.Rows.Count == 0)
                    {
                        new GameMessageForm().ShowError("This company does not exist.");
                    }
                    else
                    {
                        if (db.DeleteCompany(name))
                        {
                            new GameMessageForm().ShowSuccess("Company deleted successfully.");

                            nameBox.Clear();
                            phoneBox.Clear();
                            emailBox.Clear();
                        }
                        else
                        {
                            new GameMessageForm().ShowError("Could not delete the company.");
                        }
                    }

                    db.CloseConnection();

                    RefreshCompanies();
                }
                else
                {
                    new GameMessageForm().ShowError("Could not open the database.");
                }
            }
            catch
            {
                new GameMessageForm().ShowError("Error accessing the database.");
            }
        }
    }
}

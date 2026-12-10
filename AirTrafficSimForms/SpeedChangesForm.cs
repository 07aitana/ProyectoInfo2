using FlightLib;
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
using System.IO;

namespace AirTrafficSimForms
{
    public partial class SpeedChangesForm : Form
    {
        List<SpeedChange> speedChanges;
        public SpeedChangesForm()
        {
            InitializeComponent();
        }

        // Receives the changes and displays them in the table.
        public void SetSpeedChanges(List<SpeedChange> changes)
        {
            speedChanges = changes;

            changesGrid.Columns.Clear();
            changesGrid.Rows.Clear();

            changesGrid.Columns.Add("FlightID", "Flight ID");
            changesGrid.Columns.Add("Company", "Company");
            changesGrid.Columns.Add("OldSpeed", "Old speed");
            changesGrid.Columns.Add("NewSpeed", "New speed");
            changesGrid.Columns.Add("OldLevel", "Old level");
            changesGrid.Columns.Add("NewLevel", "New level");

            for (int i = 0; i < changes.Count; i++)
            {
                SpeedChange change = changes[i];

                changesGrid.Rows.Add(
                    change.GetFlightId(),
                    change.GetCompany(),
                    change.GetOldSpeed(),
                    change.GetNewSpeed(),
                    change.GetOldLevel(),
                    change.GetNewLevel());
            }
        }


        // Exports the speed and flight level changes to a text file.
        private void ExportBtn_Click(object sender, EventArgs e)
        {
            if (speedChanges == null || speedChanges.Count == 0)
            {
                new GameMessageForm().ShowInfo("Nothing to export", "There are no speed or level changes to export yet.");
                return;
            }

            SaveFileDialog saveDialog = new SaveFileDialog();

            saveDialog.Filter = "Text files (*.txt)|*.txt";
            saveDialog.Title = "Export speed changes";
            saveDialog.FileName = "SpeedChanges.txt";

            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                StreamWriter writer = null;
                try
                {
                    DatabaseManager db = new DatabaseManager();

                    writer = new StreamWriter(saveDialog.FileName);

                    for (int i = 0; i < speedChanges.Count; i++)
                    {
                        SpeedChange change = speedChanges[i];

                        DataRow contact = db.ReadCompanyContact(change.GetCompany());

                        string phone = "Unknown";
                        string email = "Unknown";

                        if (contact != null)
                        {
                            phone = contact["phone"].ToString();
                            email = contact["email"].ToString();
                        }

                        writer.WriteLine("Flight ID: " + change.GetFlightId());
                        writer.WriteLine("Company: " + change.GetCompany());
                        writer.WriteLine("Old speed: " + change.GetOldSpeed());
                        writer.WriteLine("New speed: " + change.GetNewSpeed());
                        writer.WriteLine("Old level: FL" + change.GetOldLevel());
                        writer.WriteLine("New level: FL" + change.GetNewLevel());
                        writer.WriteLine("Phone: " + phone);
                        writer.WriteLine("Email: " + email);
                        writer.WriteLine("--------------------------------");
                    }

                    writer.Close();

                    new GameMessageForm().ShowSuccess("File exported successfully.\nThe airlines can now be informed of every change.");
                }
                catch (Exception)
                {
                    // Closes the file if it was opened before the error
                    if (writer != null)
                    {
                        writer.Close();
                    }
                    new GameMessageForm().ShowError("Error exporting the file.");
                }
            }
        }

    }
}

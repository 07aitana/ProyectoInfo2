using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlightLib
{
    public class SpeedChange
    {
        string flightId;
        string company;
        double oldSpeed;
        double newSpeed;
        int oldLevel;
        int newLevel;

        // Creates a record of a flight speed or level change.
        public SpeedChange(string flightId, string company,
            double oldSpeed, double newSpeed,
            int oldLevel, int newLevel)
        {
            this.flightId = flightId;
            this.company = company;
            this.oldSpeed = oldSpeed;
            this.newSpeed = newSpeed;
            this.oldLevel = oldLevel;
            this.newLevel = newLevel;
        }

        // Returns the flight ID.
        public string GetFlightId()
        {
            return flightId;
        }

        // Returns the airline company.
        public string GetCompany()
        {
            return company;
        }

        // Returns the old speed.
        public double GetOldSpeed()
        {
            return oldSpeed;
        }

        // Returns the new speed.
        public double GetNewSpeed()
        {
            return newSpeed;
        }

        // Returns the old flight level.
        public int GetOldLevel()
        {
            return oldLevel;
        }

        // Returns the new flight level.
        public int GetNewLevel()
        {
            return newLevel;
        }
    }
}


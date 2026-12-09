using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlightLib
{    
    public class Zone
    {
        string name;
        Position center;
        double radius;
        int minLevel;
        int maxLevel;

        public Zone(string name, double x, double y, double radius, int minLevel, int maxLevel)
        {
            this.name = name;
            this.center = new Position(x, y);
            this.radius = radius;
            this.minLevel = minLevel;
            this.maxLevel = maxLevel;
        }

        public string GetName()
        {
            return name;
        }

        public Position GetPosition()
        {
            return center;
        }

        public double GetRadius()
        {
            return radius;
        }

        public int GetMinLevel()
        {
            return minLevel;
        }

        public int GetMaxLevel()
        {
            return maxLevel;
        }

        // Returns the forbidden levels as text, for example "FL100-FL250".
        public string GetLevelsText()
        {
            return "FL" + minLevel + "-FL" + maxLevel;
        }

        // Returns true if the distance from p to the center is less than the radius.
        public bool IsInside(Position p)
        {
            bool inside = false;
            if (this.center.DistanceTo(p) < this.radius)
            {
                inside = true;
            }
            return inside;
        }

        // Returns true if flight is inside the circle and at a forbidden level (above or below it can pass).
        public bool Affects(FlightPlan flight)
        {
            bool affects = false;
            if (flight.GetLevel() >= this.minLevel && flight.GetLevel() <= this.maxLevel
                && IsInside(flight.GetCurrentPosition()))
            {
                affects = true;
            }
            return affects;
        }
    }
}

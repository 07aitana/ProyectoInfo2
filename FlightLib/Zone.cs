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
        Position center ;
        double radius; 
        
        public Zone(string name, double x, double y, double radius)
        {
            this.name = name;
            this.center = new Position(x, y);
            this.radius = radius;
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

        // the method returns true if the distance to the center is less than the radius 
        public bool IsInside(Position p)
        {
            bool inside = false;
            if (this.center.DistanceTo(p) < this.radius)
            {
                inside = true;
            }
            return inside;
        }
    }
}

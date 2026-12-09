using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlightLib
{
    public class ZoneList
    {
        List<Zone> zones = new List<Zone>();

        // Adds zone z if its name is new. Returns false if the name already exists.
        public bool AddZone(Zone z)
        {
            bool found = false;
            for (int i = 0; i < zones.Count; i++)
            {
                if (z.GetName() == zones[i].GetName())
                {
                    found = true;
                }                
            }

            if (!found)
            {
                zones.Add(z);
                return true;
            }
            return false;
        }

        // Returns the zone at index i, or null if i is outside the list.
        public Zone GetZone(int i)
        {
            if (i < 0 || i >= zones.Count)
            {
                return null;
            }
            return zones[i];
        }

        public int GetZoneCount()
        {
            return zones.Count;
        }

        // Reads the zones of filePath (each line: Name X Y Radius MinLevel MaxLevel).
        // Returns 0 OK, -1 no file, -2 no zones, -3 wrong line, -4 repeated name. If there is an error, nothing is loaded.
        public int LoadZones(string filePath)
        {
            if (!File.Exists(filePath))
            {
                return -1;
            }

            List<Zone> loadedZones = new List<Zone>();
            int result = 0;

            StreamReader r = new StreamReader(filePath);
            string linea = r.ReadLine();

            while (linea != null && result == 0)
            {
                if (!string.IsNullOrWhiteSpace(linea))
                {
                    string[] fields = linea.Split();

                    if (fields.Length != 6)
                    {
                        result = -3;
                    }
                    else
                    {
                        try
                        {
                            Zone z = new Zone(fields[0],
                                Convert.ToDouble(fields[1]),
                                Convert.ToDouble(fields[2]),
                                Convert.ToDouble(fields[3]),
                                Convert.ToInt32(fields[4]),
                                Convert.ToInt32(fields[5]));

                            if (z.GetRadius() <= 0 || z.GetMinLevel() < 0 || z.GetMinLevel() >= z.GetMaxLevel())
                            {
                                result = -3;
                            }
                            else
                            {
                                bool duplicateName = false;
                                int i = 0;
                                while (i < loadedZones.Count && !duplicateName)
                                {
                                    if (loadedZones[i].GetName() == z.GetName())
                                    {
                                        duplicateName = true;
                                    }
                                    i++;
                                }

                                if (duplicateName)
                                {
                                    result = -4;
                                }
                                else
                                {
                                    loadedZones.Add(z);
                                }
                            }
                        }
                        catch (Exception)
                        {
                            result = -3;
                        }
                    }
                }
                linea = r.ReadLine();
            }
            r.Close();

            if (result == 0 && loadedZones.Count == 0)
            {
                result = -2;
            }

            if (result == 0)
            {
                zones = loadedZones;
            }

            return result;
        }

    }
}

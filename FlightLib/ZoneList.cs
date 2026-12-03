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
        List<Zone> listZones = new List<Zone>();

        public void AddZone(Zone z)
        {
            listZones.Add(z);
        }

        public Zone GetZone(int i)
        {
            if (i < 0 || i >= listZones.Count)
            {
                return null;
            }
            return listZones[i];
        }

        public int GetZoneCount()
        {
            return listZones.Count;
        }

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

                    if (fields.Length != 4)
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
                                Convert.ToDouble(fields[3]));

                            if (z.GetRadius() <= 0)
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
                listZones = loadedZones;
            }

            return result;
        }
    }
}

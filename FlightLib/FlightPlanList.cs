using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlightLib
{
    public class FlightPlanList
    {
        List<FlightPlan> flightPlans = new List<FlightPlan>();
        Stack<List<Position>> positionHistory = new Stack<List<Position>>(); // one list of positions per simulation step

        // Adds flight p, clears the undo history and returns 0.
        public int AddFlight(FlightPlan p)
        {
            flightPlans.Add(p);
            positionHistory.Clear();
            return 0;
        }

        // Returns the flight at index i, or null if the index is outside the list.
        public FlightPlan GetFlightPlan(int i)
        {
            if (i < 0 || i >= flightPlans.Count)
            {
                return null;
            }
            else
            {
                return flightPlans[i];
            }
        }

        // Returns the flight with that id, or null if it is missing.
        public FlightPlan FindFlightById(string id)
        {
            int i = 0;
            while (i < flightPlans.Count)
            {
                if (flightPlans[i].GetId() == id)
                {
                    return flightPlans[i];
                }
                i++;
            }
            return null;
        }

        // Returns a new list of flights that start at the originals' current positions.
        public FlightPlanList Copy()
        {
            FlightPlanList copy = new FlightPlanList();

            for (int i = 0; i < flightPlans.Count; i++)
            {
                FlightPlan p = flightPlans[i];

                FlightPlan nuevo = new FlightPlan(
                    p.GetId(),
                    p.GetAirline(),
                    p.GetCurrentPosition().GetX(),
                    p.GetCurrentPosition().GetY(),
                    p.GetDestination().GetX(),
                    p.GetDestination().GetY(),
                    p.GetSpeed(),
                    p.GetLevel());

                copy.AddFlight(nuevo);
            }

            return copy;
        }

        // Copies speeds from the list otra. Both lists must have the same flight order.
        public void CopySpeedsFrom(FlightPlanList list)
        {
            for (int i = 0; i < flightPlans.Count; i++)
            {
                flightPlans[i].SetSpeed(list.GetFlightPlan(i).GetSpeed());
            }
        }

        // Returns the number of flights in the list.
        public int GetFlightCount()
        {
            return flightPlans.Count;
        }

        // Removes all flights from the list.
        public void ClearFlights()
        {
            flightPlans.Clear();
        }

        // Saves positions for undo, then moves the flights still in the air for elapsedMinutes.
        public void Advance(double elapsedMinutes)
        {
            // If every flight has arrived nothing moves, so no step is saved
            if (AllFlightsHaveArrived())
            {
                return;
            }

            // Save a copy of every flight's position as one step, so it can be undone
            List<Position> step = new List<Position>();
            for (int k = 0; k < flightPlans.Count; k++)
            {
                double x = flightPlans[k].GetCurrentPosition().GetX();
                double y = flightPlans[k].GetCurrentPosition().GetY();
                step.Add(new Position(x, y));
            }
            positionHistory.Push(step);

            // Move every flight (FlightPlan.Advance already does nothing if the flight has arrived)
            for (int i = 0; i < flightPlans.Count; i++)
            {
                flightPlans[i].Advance(elapsedMinutes);
            }
        }

        // Prints each flight's details.
        public void PrintToConsole()
        {
            int i = 0;
            while (i < flightPlans.Count)
            {
                flightPlans[i].PrintToConsole();
                i++;
            }
        }

        // Loads flights from filePath (8 fields per line: ID Airline Xstart Ystart Xend Yend Speed Level)
        // and replaces the list only if the whole file is valid.
        // Returns 0 if loaded, -1 if missing, -2 if empty, -3 for invalid data or -4 for duplicate IDs.
        public int LoadFlights(string filePath)
        {
            if (!File.Exists(filePath))
            {
                return -1;
            }

            List<FlightPlan> loadedFlights = new List<FlightPlan>();
            int result = 0;

            StreamReader f = new StreamReader(filePath);
            string linea = f.ReadLine();

            while (linea != null && result == 0)
            {
                if (!string.IsNullOrWhiteSpace(linea))
                {
                    string[] fields = linea.Split();

                    if (fields.Length != 8)
                    {
                        result = -3;
                    }
                    else
                    {
                        try
                        {
                            FlightPlan p = new FlightPlan(
                                fields[0], fields[1],
                                Convert.ToDouble(fields[2]),
                                Convert.ToDouble(fields[3]),
                                Convert.ToDouble(fields[4]),
                                Convert.ToDouble(fields[5]),
                                Convert.ToDouble(fields[6]),
                                Convert.ToInt32(fields[7]));

                            if (p.GetSpeed() <= 0 || p.GetLevel() <= 0)
                            {
                                result = -3;
                            }
                            else
                            {
                                bool duplicateId = false;
                                int i = 0;
                                while (i < loadedFlights.Count && !duplicateId)
                                {
                                    if (loadedFlights[i].GetId() == p.GetId())
                                    {
                                        duplicateId = true;
                                    }
                                    i++;
                                }

                                if (duplicateId)
                                {
                                    result = -4;
                                }
                                else
                                {
                                    loadedFlights.Add(p);
                                }
                            }
                        }
                        catch (Exception)
                        {
                            result = -3;
                        }
                    }
                }
                linea = f.ReadLine();
            }
            f.Close();

            if (result == 0 && loadedFlights.Count == 0)
            {
                result = -2;
            }

            if (result == 0)
            {
                flightPlans = loadedFlights;
                positionHistory.Clear();
            }

            return result;
        }

        // Returns true if any two flights will come closer than safetyDistance (km).
        public bool HasPredictedConflicts(double safetyDistance)
        {
            for (int i = 0; i < flightPlans.Count; i++)
            {
                for (int j = i + 1; j < flightPlans.Count; j++)
                {
                    if (flightPlans[i].WillConflictWith(flightPlans[j], safetyDistance))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        // Returns true when all flights are at their destinations.
        public bool AllFlightsHaveArrived()
        {
            for (int i = 0; i < flightPlans.Count; i++)
            {
                if (!flightPlans[i].HasArrived())
                {
                    return false;
                }
            }

            return true;
        }

        // Moves all flights back to their starting points and clears the undo history.
        public void Reset()
        {
            for (int i = 0; i < flightPlans.Count; i++)
            {
                flightPlans[i].Reset();
            }
            positionHistory.Clear();
        }

        // Returns true if it puts the flights back where they were before the last step.
        public bool UndoLastStep()
        {
            if (positionHistory.Count == 0)
            {
                return false;
            }

            // Take the last saved step and give each flight its position back
            List<Position> step = positionHistory.Pop();
            for (int i = 0; i < flightPlans.Count; i++)
            {
                flightPlans[i].SetCurrentPosition(step[i]);
            }
            return true;
        }

        // Saves the flights and their current positions to filePath.
        public void SaveFlights(string filePath)
        {
            StreamWriter w = new StreamWriter(filePath);

            for (int i = 0; i < flightPlans.Count; ++i)
            {
                FlightPlan p = flightPlans[i];

                w.WriteLine("{0} {1} {2} {3} {4} {5} {6} {7}",
                p.GetId(),
                p.GetAirline(),
                p.GetCurrentPosition().GetX(),
                p.GetCurrentPosition().GetY(),
                p.GetDestination().GetX(),
                p.GetDestination().GetY(),
                p.GetSpeed(),
                p.GetLevel());
            }
            w.Close();
        }

        // For each pair of flights, slows the second one down until they are at least safetyDistance km apart.
        // Returns true if no future conflicts remain.
        public bool TryResolveConflicts(double safetyDistance)
        {
            for (int i = 0; i < flightPlans.Count; i++)
            {
                for (int j = i + 1; j < flightPlans.Count; j++)
                {
                    // Slow down flight j by 10% until it no longer conflicts with flight i
                    // (at most 20 times, in case it cannot be solved)
                    int attempts = 0;
                    while (flightPlans[i].WillConflictWith(flightPlans[j], safetyDistance) && attempts < 20)
                    {
                        flightPlans[j].SetSpeed(flightPlans[j].GetSpeed() * 0.9);
                        attempts++;
                    }
                }
            }

            return !HasPredictedConflicts(safetyDistance);
        }

        // Returns true if any two flights are closer than safetyDistance (km) right now.
        public bool HasCurrentConflicts(double safetyDistance)
        {
            for (int i = 0; i < flightPlans.Count; i++)
            {
                for (int j = i + 1; j < flightPlans.Count; j++)
                {
                    if (flightPlans[i].IsInConflictWith(flightPlans[j], safetyDistance))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        // Returns one line for each flight that is inside a restricted zone,
        // or "" if no flight is inside any zone.
        public string CheckZones(ZoneList zones)
        {
            string message = "";

            for (int i = 0; i < flightPlans.Count; ++i)
            {
                for (int j = 0; j < zones.GetZoneCount(); ++j)
                {
                    if (zones.GetZone(j).IsInside(flightPlans[i].GetCurrentPosition()) == true)
                    {
                        message += flightPlans[i].GetId() + " is inside " + zones.GetZone(j).GetName() + "\n";
                    }
                }
            }

            return message;
        }
    }
}

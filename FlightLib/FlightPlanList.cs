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
        List<SpeedChange> speedChanges = new List<SpeedChange>();
        Stack<List<Position>> positionHistory = new Stack<List<Position>>(); // one list of positions per simulation step

        string arrivalReport = ""; // [EXTRA sequencer (Paula)]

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

                FlightPlan copiedFlight = new FlightPlan(
                    p.GetId(),
                    p.GetAirline(),
                    p.GetCurrentPosition().GetX(),
                    p.GetCurrentPosition().GetY(),
                    p.GetDestination().GetX(),
                    p.GetDestination().GetY(),
                    p.GetSpeed(),
                    p.GetLevel());

                copiedFlight.SetHoldCycles(p.GetHoldCycles()); // [EXTRA hold]

                copy.AddFlight(copiedFlight);
            }

            return copy;
        }

        
        public void CopySpeedsFrom(FlightPlanList list)
        {
            // Copies speeds and flight levels and records the changes.
            for (int i = 0; i < flightPlans.Count; i++)
            {
                FlightPlan oldFlight = flightPlans[i];
                FlightPlan newFlight = list.GetFlightPlan(i);

                // Checks whether the speed or flight level has changed.
                if (oldFlight.GetSpeed() != newFlight.GetSpeed() ||
                    oldFlight.GetLevel() != newFlight.GetLevel())
                {
                    SpeedChange change = new SpeedChange(
                        oldFlight.GetId(),
                        oldFlight.GetAirline(),
                        oldFlight.GetSpeed(),
                        newFlight.GetSpeed(),
                        oldFlight.GetLevel(),
                        newFlight.GetLevel());

                    AddSpeedChange(change);
                }

                // Applies the new speed and flight level.
                oldFlight.SetSpeed(newFlight.GetSpeed());
                oldFlight.SetLevel(newFlight.GetLevel());
            }
        }

        // Adds a speed or flight level change to the list.
        public void AddSpeedChange(SpeedChange change)
        {
            speedChanges.Add(change);
        }

        // Returns the list of speed and flight level changes.
        public List<SpeedChange> GetSpeedChanges()
        {
            return speedChanges;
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
            SaveHolds(); // [EXTRA hold]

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
            string line = f.ReadLine();

            while (line != null && result == 0)
            {
                if (!string.IsNullOrWhiteSpace(line))
                {
                    string[] fields = line.Split();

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
                line = f.ReadLine();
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
            holdHistory.Clear(); // [EXTRA hold]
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
            RestoreHolds(); // [EXTRA hold]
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
                    if (flightPlans[i].WillConflictWith(flightPlans[j], safetyDistance))
                    {
                        int newLevel = flightPlans[j].GetLevel() + 10;
                        bool levelAvailable = true;

                        // Check if another flight is already at the new level
                        for (int k = 0; k < flightPlans.Count; k++)
                        {
                            if (k != j && flightPlans[k].GetLevel() == newLevel)
                            {
                                levelAvailable = false;
                            }
                        }

                        // Try to solve the conflict by increasing the flight level
                        if (levelAvailable)
                        {
                            flightPlans[j].SetLevel(newLevel);
                        }
                        else
                        {
                            // If the level is occupied, reduce speed as before
                            int attempts = 0;

                            while (flightPlans[i].WillConflictWith(flightPlans[j], safetyDistance)
                                && attempts < 20)
                            {
                                flightPlans[j].SetSpeed(flightPlans[j].GetSpeed() * 0.9);
                                attempts++;
                            }
                        }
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

        // #####################################################################################
        // #  [EXTRA] FUNCTIONALITIES THAT ARE NOT PART OF THE COMPULSORY V3                   #
        // #  Sequencer (Paula), hold and zones (Emma). You can ignore them in a V3 exam.      #
        // #####################################################################################

        // ---------------- [EXTRA] Arrival sequencer (Paula) ----------------

        // Returns the minutes flight p still needs to reach its destination at its current speed.
        private double MinutesToArrival(FlightPlan p)
        {
            double distance = p.GetCurrentPosition().DistanceTo(p.GetDestination());
            return distance / p.GetSpeed() * 60;
        }

        // Returns true if flights a and b have the same destination.
        private bool SameDestination(FlightPlan a, FlightPlan b)
        {
            bool same = false;
            if (a.GetDestination().GetX() == b.GetDestination().GetX() && a.GetDestination().GetY() == b.GetDestination().GetY())
            {
                same = true;
            }
            return same;
        }

        // Sorts the flights of group from first to last arrival (selection sort, as in BLO3).
        private void SortByArrival(List<FlightPlan> group)
        {
            int i = 0;
            while (i < group.Count)
            {
                int min = i;
                int j = i + 1;
                while (j < group.Count)
                {
                    if (MinutesToArrival(group[j]) < MinutesToArrival(group[min]))
                    {
                        min = j;
                    }
                    j = j + 1;
                }
                FlightPlan aux = group[min];
                group[min] = group[i];
                group[i] = aux;
                i = i + 1;
            }
        }

        // Changes speeds so that flights going to the same destination arrive at least
        // separationMinutes after each other. Also writes the landing order in arrivalReport.
        // Returns true if any speed was changed and false if no change was needed.
        public bool SequenceArrivals(double separationMinutes)
        {
            bool changed = false;
            arrivalReport = "";
            List<FlightPlan> grouped = new List<FlightPlan>();

            for (int i = 0; i < flightPlans.Count; i++)
            {
                FlightPlan first = flightPlans[i];

                if (!first.HasArrived() && !grouped.Contains(first))
                {
                    // Group of flights still flying to the same destination as first
                    List<FlightPlan> group = new List<FlightPlan>();
                    for (int j = i; j < flightPlans.Count; j++)
                    {
                        if (!flightPlans[j].HasArrived() && SameDestination(first, flightPlans[j]))
                        {
                            group.Add(flightPlans[j]);
                            grouped.Add(flightPlans[j]);
                        }
                    }

                    if (group.Count > 1)
                    {
                        SortByArrival(group);

                        arrivalReport += "Destination (" + first.GetDestination().GetX() + ", " + first.GetDestination().GetY() + "):\n";

                        for (int k = 0; k < group.Count; k++)
                        {
                            double oldSpeed = group[k].GetSpeed();

                            if (k > 0)
                            {
                                double previousArrival = MinutesToArrival(group[k - 1]);
                                double arrival = MinutesToArrival(group[k]);

                                if (arrival - previousArrival < separationMinutes)
                                {
                                    // New speed that makes it arrive exactly separationMinutes after the previous one
                                    double distance = group[k].GetCurrentPosition().DistanceTo(group[k].GetDestination());
                                    double newArrival = previousArrival + separationMinutes;
                                    group[k].SetSpeed(distance / newArrival * 60);
                                    changed = true;
                                }
                            }

                            arrivalReport += "  " + (k + 1) + ". " + group[k].GetId()
                                + "   arrives in " + MinutesToArrival(group[k]).ToString("F1") + " min";

                            if (group[k].GetSpeed() != oldSpeed)
                            {
                                arrivalReport += "   (speed " + oldSpeed.ToString("F0") + " -> " + group[k].GetSpeed().ToString("F0") + " km/h)";
                            }
                            arrivalReport += "\n";
                        }
                        arrivalReport += "\n";
                    }
                }
            }

            if (arrivalReport == "")
            {
                arrivalReport = "There are no flights going to the same destination.\n";
            }

            return changed;
        }

        public string GetArrivalReport()
        {
            return arrivalReport;
        }

        // (Added by Emma) Returns the minutes flight still needs to land at its current speed.
        public double GetMinutesToArrival(FlightPlan flight)
        {
            return MinutesToArrival(flight);
        }

        // (Added by Emma) Returns true if at least two flights still flying go to the same destination.
        public bool HasSharedDestinations()
        {
            for (int i = 0; i < flightPlans.Count; i++)
            {
                if (GetFlightsToSameDestination(flightPlans[i]) > 1)
                {
                    return true;
                }
            }
            return false;
        }

        // (Added by Emma) Returns how many flights still flying go to the same destination as flight
        // (flight included), or 0 if flight has already arrived.
        public int GetFlightsToSameDestination(FlightPlan flight)
        {
            if (flight.HasArrived())
            {
                return 0;
            }
            int count = 0;
            for (int i = 0; i < flightPlans.Count; i++)
            {
                if (!flightPlans[i].HasArrived() && SameDestination(flight, flightPlans[i]))
                {
                    count++;
                }
            }
            return count;
        }

        // (Added by Emma) Returns the landing order of flight among the flights going to its destination
        // (1 = lands first), or 0 if no other flight goes there.
        public int GetLandingOrder(FlightPlan flight)
        {
            if (GetFlightsToSameDestination(flight) < 2)
            {
                return 0;
            }
            int order = 1;
            for (int i = 0; i < flightPlans.Count; i++)
            {
                FlightPlan other = flightPlans[i];
                if (other != flight && !other.HasArrived() && SameDestination(flight, other)
                    && MinutesToArrival(other) < MinutesToArrival(flight))
                {
                    order++;
                }
            }
            return order;
        }

        // ===== [EXTRA] Full restart (Emma) =====

        // Gives every flight the speed and level it has in original (same flights, same order) and removes
        // the holds. The change is not saved in the list of speed changes, because it is only a restart.
        public void RestoreSpeedsAndLevels(FlightPlanList original)
        {
            for (int i = 0; i < flightPlans.Count && i < original.GetFlightCount(); i++)
            {
                flightPlans[i].SetSpeed(original.GetFlightPlan(i).GetSpeed());
                flightPlans[i].SetLevel(original.GetFlightPlan(i).GetLevel());
                flightPlans[i].SetHoldCycles(0);
            }
        }

        // ===== [EXTRA] Hold (Emma) =====

        Stack<List<int>> holdHistory = new Stack<List<int>>();

        // Saves the hold cycles of every flight (called by Advance, like the positions).
        private void SaveHolds()
        {
            List<int> holdStep = new List<int>();
            for (int k = 0; k < flightPlans.Count; k++)
            {
                holdStep.Add(flightPlans[k].GetHoldCycles());
            }
            holdHistory.Push(holdStep);
        }

        // Gives back the hold cycles of the last step (called by UndoLastStep).
        private void RestoreHolds()
        {
            if (holdHistory.Count == 0)
            {
                return;
            }
            List<int> holds = holdHistory.Pop();
            for (int i = 0; i < flightPlans.Count; i++)
            {
                flightPlans[i].SetHoldCycles(holds[i]);
            }
        }

        // Simulates a copy of the flights cycle by cycle (holds included) and returns true
        // if at some moment two flights are closer than safetyDistance (km).
        public bool HasConflictsWhenSimulating(double safetyDistance, double cycleTime)
        {
            // A copy, so the real flights do not move
            FlightPlanList test = this.Copy();

            while (!test.AllFlightsHaveArrived())
            {
                if (test.HasCurrentConflicts(safetyDistance))
                {
                    return true;
                }
                test.Advance(cycleTime);
            }

            return false;
        }

        // Puts the flight with this id on hold for cycles cycles.
        // Returns 0 if it went well, -1 if there is no flight with this id,
        // -2 if the flight has already arrived and -3 if cycles is not between 1 and 10.
        public int HoldFlight(string id, int cycles)
        {
            if (cycles < 1 || cycles > 10)
            {
                return -3;
            }

            FlightPlan flight = FindFlightById(id);
            if (flight == null)
            {
                return -1;
            }

            if (flight.HasArrived())
            {
                return -2;
            }

            flight.SetHoldCycles(cycles);
            return 0;
        }

        // ===== [EXTRA] Restricted zones (Emma) =====

        // Returns one line for each flight that is inside a restricted zone right now
        // (inside the circle and at a forbidden level), or "" if there is none.
        public string CheckZones(ZoneList zones)
        {
            string message = "";

            for (int i = 0; i < flightPlans.Count; ++i)
            {
                for (int j = 0; j < zones.GetZoneCount(); ++j)
                {
                    if (!flightPlans[i].HasArrived() && zones.GetZone(j).Affects(flightPlans[i]))
                    {
                        message += flightPlans[i].GetId() + " (FL" + flightPlans[i].GetLevel() + ") is inside "
                            + zones.GetZone(j).GetName() + " (" + zones.GetZone(j).GetLevelsText() + ")\n";
                    }
                }
            }

            return message;
        }


        // Simulates a copy of the flights with flight i at the given level and returns the index of the
        // first zone flight i enters before arriving, or -1 if it does not enter any zone.
        private int FirstZoneEntered(int i, int level, ZoneList zones, double cycleTime)
        {
            // A copy, so the real flights do not move. The copy keeps the same order of flights.
            FlightPlanList test = this.Copy();
            test.flightPlans[i].SetLevel(level);

            while (!test.flightPlans[i].HasArrived())
            {
                for (int j = 0; j < zones.GetZoneCount(); j++)
                {
                    if (zones.GetZone(j).Affects(test.flightPlans[i]))
                    {
                        return j;
                    }
                }
                test.Advance(cycleTime);
            }
            return -1;
        }

        // Returns one line for each flight that will enter a zone, or "" if none will.
        public string GetZoneWarnings(ZoneList zones, double cycleTime)
        {
            string message = "";
            for (int i = 0; i < flightPlans.Count; i++)
            {
                int j = FirstZoneEntered(i, flightPlans[i].GetLevel(), zones, cycleTime);
                if (j != -1)
                {
                    message += "\u2708  " + flightPlans[i].GetId() + " at FL" + flightPlans[i].GetLevel() + "  \u2192  "
                        + zones.GetZone(j).GetName() + " (forbidden " + zones.GetZone(j).GetLevelsText() + ")\n";
                }
            }
            return message;
        }

        // Moves every flight that would enter a zone to the closest free level (10 above or below a zone).
        // Returns how many flights have been moved.
        public int MoveOutOfZones(ZoneList zones, double cycleTime)
        {
            int moved = 0;
            for (int i = 0; i < flightPlans.Count; i++)
            {
                int oldLevel = flightPlans[i].GetLevel();
                if (FirstZoneEntered(i, oldLevel, zones, cycleTime) != -1)
                {
                    int bestLevel = -1;
                    for (int j = 0; j < zones.GetZoneCount(); j++)
                    {
                        int above = zones.GetZone(j).GetMaxLevel() + 10;
                        int below = zones.GetZone(j).GetMinLevel() - 10;

                        if (FirstZoneEntered(i, above, zones, cycleTime) == -1
                            && (bestLevel == -1 || Math.Abs(above - oldLevel) < Math.Abs(bestLevel - oldLevel)))
                        {
                            bestLevel = above;
                        }
                        if (below >= 10 && FirstZoneEntered(i, below, zones, cycleTime) == -1
                            && (bestLevel == -1 || Math.Abs(below - oldLevel) < Math.Abs(bestLevel - oldLevel)))
                        {
                            bestLevel = below;
                        }
                    }

                    if (bestLevel != -1)
                    {
                        // Saved in the V3 list of changes
                        FlightPlan flight = flightPlans[i];
                        AddSpeedChange(new SpeedChange(flight.GetId(), flight.GetAirline(),
                            flight.GetSpeed(), flight.GetSpeed(), oldLevel, bestLevel));
                        flight.SetLevel(bestLevel);
                        moved++;
                    }
                }
            }
            return moved;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlightLib
{
    public class TrainingGame
    {
        FlightPlanList pending = new FlightPlanList();
        FlightPlanList flights = new FlightPlanList();
        int nextFlight;
        int ticks;
        int score;
        int alarms;
        int conflictPairs;
        ZoneList zones = new ZoneList();
        int zoneEntries;
        List<string> arrivedIds = new List<string>();
        List<string> orderedIds = new List<string>();
        List<string> warningIds = new List<string>();
        int ordersGiven;
        int untouchedArrivals;
        string difficulty = "Normal";
        string crash = "";
        Position crashPosition;

        double cycleTime = 0.2;
        double safetyDistance = 30;
        int cyclesBetweenFlights = 75;
        int maxAlarms = 3;
        int maxTicks = 1200;
        double warningMinutes = 10;
        double crashDistance = 5;

        int pointsArrival = 10;
        int pointsBonus = 5;
        int pointsOrder = -2;
        int pointsAlarm = -20;

        // Changes the rules for the difficulty: 0 easy, 1 normal, 2 hard.
        public void SetDifficulty(int level)
        {
            if (level == 0)
            {
                difficulty = "Easy";
                cycleTime = 0.15;
                safetyDistance = 25;
                warningMinutes = 15;
                maxAlarms = 5;
            }
            else if (level == 2)
            {
                difficulty = "Hard";
                cycleTime = 0.3;
                safetyDistance = 40;
                warningMinutes = 5;
                maxAlarms = 2;
            }
            else
            {
                difficulty = "Normal";
                cycleTime = 0.2;
                safetyDistance = 30;
                warningMinutes = 10;
                maxAlarms = 3;
            }
            // Always a new flight every 15 minutes, so the scenario works the same in every difficulty
            cyclesBetweenFlights = Convert.ToInt32(15 / cycleTime);
            maxTicks = Convert.ToInt32(240 / cycleTime);
        }

        public string GetDifficulty()
        {
            return difficulty;
        }

        // Loads the scenario (same format and error codes as LoadFlights).
        public int LoadScenario(string filePath)
        {
            return pending.LoadFlights(filePath);
        }

        public void SetZones(ZoneList zones)
        {
            this.zones = zones;
        }

        public ZoneList GetZones()
        {
            return zones;
        }

        public FlightPlanList GetScenario()
        {
            return pending;
        }

        public FlightPlanList GetFlights()
        {
            return flights;
        }

        public int GetScore()
        {
            return score;
        }

        public int GetAlarms()
        {
            return alarms;
        }

        public int GetMaxAlarms()
        {
            return maxAlarms;
        }

        public int GetCyclesLeft()
        {
            return maxTicks - ticks;
        }

        public double GetCycleTime()
        {
            return cycleTime;
        }

        public string GetCrash()
        {
            return crash;
        }

        public Position GetCrashPosition()
        {
            return crashPosition;
        }

        public double GetMinutesPlayed()
        {
            return ticks * cycleTime;
        }

        public int GetLanded()
        {
            return arrivedIds.Count;
        }

        public int GetOrdersGiven()
        {
            return ordersGiven;
        }

        public int GetUntouchedArrivals()
        {
            return untouchedArrivals;
        }

        public double GetSafetyDistance()
        {
            return safetyDistance;
        }

        public int GetFlightsWaiting()
        {
            return pending.GetFlightCount() - nextFlight;
        }

        // Plays one cycle of the game. Returns a warning for the player, or "" if nothing bad happened.
        public string Tick()
        {
            ticks++;

            // 1. Move the flights
            flights.Advance(cycleTime);

            // 2. New flight: the first at once, then one every cyclesBetweenFlights
            if ((ticks == 1 || ticks % cyclesBetweenFlights == 0) && nextFlight < pending.GetFlightCount())
            {
                flights.AddFlight(pending.GetFlightPlan(nextFlight));
                nextFlight++;
            }

            // 3. Points for each flight that arrives (bonus if it had no orders)
            for (int i = 0; i < flights.GetFlightCount(); i++)
            {
                FlightPlan flight = flights.GetFlightPlan(i);
                if (flight.HasArrived() && !arrivedIds.Contains(flight.GetId()))
                {
                    arrivedIds.Add(flight.GetId());
                    score = score + pointsArrival;
                    if (!orderedIds.Contains(flight.GetId()))
                    {
                        score = score + pointsBonus;
                        untouchedArrivals++;
                    }
                }
            }

            // 4. Alarm for each new conflict
            string warning = "";
            int pairsNow = CountConflictPairs();
            if (pairsNow > conflictPairs)
            {
                alarms = alarms + (pairsNow - conflictPairs);
                score = score + pointsAlarm * (pairsNow - conflictPairs);
                warning = "CONFLICT! " + pointsAlarm;
            }
            conflictPairs = pairsNow;

            // 5. Alarm for each flight that enters a zone
            int entriesNow = CountZoneEntries();
            if (entriesNow > zoneEntries)
            {
                alarms = alarms + (entriesNow - zoneEntries);
                score = score + pointsAlarm * (entriesNow - zoneEntries);
                warning = "RESTRICTED ZONE! " + pointsAlarm;
            }
            zoneEntries = entriesNow;

            // 6. Crash: game over
            for (int i = 0; i < flights.GetFlightCount(); i++)
            {
                for (int j = i + 1; j < flights.GetFlightCount(); j++)
                {
                    FlightPlan a = flights.GetFlightPlan(i);
                    FlightPlan b = flights.GetFlightPlan(j);
                    if (crash == "" && a.IsInConflictWith(b, crashDistance))
                    {
                        crash = a.GetId() + " and " + b.GetId() + " have crashed!";
                        crashPosition = new Position(
                            (a.GetCurrentPosition().GetX() + b.GetCurrentPosition().GetX()) / 2,
                            (a.GetCurrentPosition().GetY() + b.GetCurrentPosition().GetY()) / 2);
                        warning = "CRASH!";
                    }
                }
            }

            // 7. Warnings for the next minutes
            UpdateWarnings();

            return warning;
        }

        // Returns how many pairs of flights in the air are in conflict now.
        public int CountConflictPairs()
        {
            int pairs = 0;
            for (int i = 0; i < flights.GetFlightCount(); i++)
            {
                for (int j = i + 1; j < flights.GetFlightCount(); j++)
                {
                    FlightPlan a = flights.GetFlightPlan(i);
                    FlightPlan b = flights.GetFlightPlan(j);
                    if (!a.HasArrived() && !b.HasArrived() && a.IsInConflictWith(b, safetyDistance))
                    {
                        pairs++;
                    }
                }
            }
            return pairs;
        }

        // Returns how many (flight, zone) pairs have the flight inside the zone now.
        public int CountZoneEntries()
        {
            int entries = 0;
            for (int i = 0; i < flights.GetFlightCount(); i++)
            {
                FlightPlan flight = flights.GetFlightPlan(i);
                for (int j = 0; j < zones.GetZoneCount(); j++)
                {
                    if (!flight.HasArrived() && zones.GetZone(j).Affects(flight))
                    {
                        entries++;
                    }
                }
            }
            return entries;
        }

        // Returns true if flight is inside a restricted zone right now (and at a forbidden level).
        public bool IsFlightInZone(FlightPlan flight)
        {
            for (int j = 0; j < zones.GetZoneCount(); j++)
            {
                if (!flight.HasArrived() && zones.GetZone(j).Affects(flight))
                {
                    return true;
                }
            }
            return false;
        }

        // Returns true if flight is in conflict with another flight in the air right now.
        public bool IsFlightInConflict(FlightPlan flight)
        {
            if (flight.HasArrived())
            {
                return false;
            }
            for (int i = 0; i < flights.GetFlightCount(); i++)
            {
                FlightPlan other = flights.GetFlightPlan(i);
                if (other != flight && !other.HasArrived() && flight.IsInConflictWith(other, safetyDistance))
                {
                    return true;
                }
            }
            return false;
        }

        // Moves a copy of the flights warningMinutes ahead and keeps in warningIds the ones that will have a problem.
        private void UpdateWarnings()
        {
            warningIds = new List<string>();
            FlightPlanList test = flights.Copy();
            int steps = Convert.ToInt32(warningMinutes / cycleTime);

            for (int step = 0; step < steps; step++)
            {
                test.Advance(cycleTime);
                for (int i = 0; i < test.GetFlightCount(); i++)
                {
                    FlightPlan a = test.GetFlightPlan(i);
                    for (int j = i + 1; j < test.GetFlightCount(); j++)
                    {
                        FlightPlan b = test.GetFlightPlan(j);
                        if (a.IsInConflictWith(b, safetyDistance))
                        {
                            AddWarning(a.GetId());
                            AddWarning(b.GetId());
                        }
                    }
                    for (int k = 0; k < zones.GetZoneCount(); k++)
                    {
                        if (!a.HasArrived() && zones.GetZone(k).Affects(a))
                        {
                            AddWarning(a.GetId());
                        }
                    }
                }
            }
        }

        private void AddWarning(string id)
        {
            if (!warningIds.Contains(id))
            {
                warningIds.Add(id);
            }
        }

        // Returns the state of flight: "Landed", "CONFLICT", "IN ZONE", "Warning", "Holding" or "OK".
        public string GetFlightStatus(FlightPlan flight)
        {
            if (flight.HasArrived())
            {
                return "Landed";
            }
            if (IsFlightInConflict(flight))
            {
                return "CONFLICT";
            }
            if (IsFlightInZone(flight))
            {
                return "IN ZONE";
            }
            if (warningIds.Contains(flight.GetId()))
            {
                return "Warning";
            }
            if (flight.GetHoldCycles() > 0)
            {
                return "Holding";
            }
            return "OK";
        }

        // Returns true when the game has ended (crash, too many alarms, no time left or all flights arrived).
        public bool IsOver()
        {
            if (crash != "")
            {
                return true;
            }
            if (alarms >= maxAlarms)
            {
                return true;
            }
            if (ticks >= maxTicks)
            {
                return true;
            }
            if (nextFlight == pending.GetFlightCount() && flights.AllFlightsHaveArrived())
            {
                return true;
            }
            return false;
        }

        // Gives orders to the flight with this id: new speed (km/h), new level and hold in minutes (0 = no hold).
        // Returns 0 if it went well, -1 if there is no flight with this id in the air, -2 if it has arrived,
        // -3 if the speed is not between 200 and 900, -4 if the level is not between 100 and 450
        // and -5 if the hold is not between 0 and 30 minutes.
        public int GiveOrders(string id, double speed, int level, int holdMinutes)
        {
            FlightPlan flight = flights.FindFlightById(id);
            if (flight == null)
            {
                return -1;
            }
            if (flight.HasArrived())
            {
                return -2;
            }
            if (speed < 200 || speed > 900)
            {
                return -3;
            }
            if (level < 100 || level > 450)
            {
                return -4;
            }
            if (holdMinutes < 0 || holdMinutes > 30)
            {
                return -5;
            }

            // The form shows the values rounded, so we compare rounded values to know what has changed
            bool speedChanged = Math.Round(speed) != Math.Round(flight.GetSpeed());
            bool levelChanged = level != flight.GetLevel();
            bool holdChanged = holdMinutes != Math.Round(flight.GetHoldCycles() * cycleTime);

            // Only a real change counts as an order
            if (speedChanged || levelChanged || holdChanged)
            {
                ordersGiven++;
                score = score + pointsOrder;
                if (!orderedIds.Contains(id))
                {
                    orderedIds.Add(id);
                }
            }

            if (speedChanged)
            {
                flight.SetSpeed(speed);
            }
            flight.SetLevel(level);
            if (holdChanged)
            {
                flight.SetHoldCycles(Convert.ToInt32(holdMinutes / cycleTime));
            }
            UpdateWarnings();
            return 0;
        }
    }
}

using System;
using System.Collections.Generic;
using GasStation.Core.Geometry;
using GasStation.Core.TemplateElements;

namespace GasStation.Core.Topology
{
    // Correctness rules of the coursework specification, moved out of the DataGridView adapter so
    // that the command-line demo and the tests can use them without a desktop front end.
    //
    // A car drives over open ground: the roadway with its entry and exit, the station yard and the
    // empty cells between them. Dispensers, tanks and the cash counter are the obstacles, and an
    // obstacle counts as served when a cell reachable from the entry lies next to it. That is the
    // shape the movement of the model assumes, and it is what the route rule checks: from the entry
    // to a dispenser and on to the exit.
    public static class TopologyValidator
    {
        public static IReadOnlyList<string> Check(Topology topology)
        {
            if (topology == null) throw new ArgumentNullException(nameof(topology));

            var problems = new List<string>();

            var counters = Count(topology);
            Each(problems, Topology.MinCashCountersCount, Topology.MaxCashCountersCount, "касс", counters["cashCounter"]);
            Each(problems, Topology.MinEntriesCount, Topology.MaxEntriesCount, "въездов", counters["entry"]);
            Each(problems, Topology.MinExitsCount, Topology.MaxExitsCount, "выездов", counters["exit"]);
            Each(problems, Topology.MinFuelDispensersCount, Topology.MaxFuelDispensersCount, "ТРК", counters["fuelDispenser"]);
            Each(problems, Topology.MinFuelTanksCount, Topology.MaxFuelTanksCount, "ТБ", counters["fuelTank"]);

            var order = CheckEntryAndExitOrder(topology);
            if (order != null) problems.Add(order);

            CheckRouteConnectivity(topology, problems);

            return problems;
        }

        public static void Validate(Topology topology)
        {
            var problems = Check(topology);
            if (problems.Count == 0) return;

            var first = problems[0];
            if (first.StartsWith("ОШИБКА: нет")) throw new NullReferenceException(first);
            throw new InvalidOperationException(first);
        }

        private static void Each(List<string> problems, int min, int max, string what, int actual)
        {
            if (actual < min) problems.Add("ОШИБКА, некорректная топология: мин. кол-во " + what + " -- " + min);
            if (actual > max) problems.Add("ОШИБКА, некорректная топология: макс. кол-во " + what + " -- " + max);
        }

        public static Dictionary<string, int> Count(Topology topology)
        {
            var counters = new Dictionary<string, int>
            {
                ["road"] = 0, ["serviceArea"] = 0, ["entry"] = 0, ["exit"] = 0,
                ["fuelDispenser"] = 0, ["fuelTank"] = 0, ["cashCounter"] = 0, ["blank"] = 0,
            };

            for (var y = 0; y < topology.RowsCount; y++)
            for (var x = 0; x < topology.ColsCount; x++)
            {
                var element = topology.GetElement(x, y);
                if (element is Road) counters["road"]++;
                else if (element is ServiceArea) counters["serviceArea"]++;
                else if (element is Entry) counters["entry"]++;
                else if (element is Exit) counters["exit"]++;
                else if (element is FuelDispenser) counters["fuelDispenser"]++;
                else if (element is FuelTank) counters["fuelTank"]++;
                else if (element is CashCounter) counters["cashCounter"]++;
                else counters["blank"]++;
            }

            return counters;
        }

        // The road runs along the bottom row; the 2019 constructor required the entry to sit right of
        // the exit inside the service-area border, and that behaviour is preserved as is.
        private static string CheckEntryAndExitOrder(Topology topology)
        {
            var roadRow = topology.RowsCount - 1;
            var entryCol = -1;
            var exitCol = -1;

            for (var col = 0; col < topology.ServiceAreaBorderColIndex; col++)
            {
                var element = topology.GetElement(col, roadRow);
                if (element is Entry) entryCol = col;
                else if (element is Exit) exitCol = col;
            }

            if (entryCol == -1) return "ОШИБКА: нет въезда";
            if (exitCol == -1) return "ОШИБКА: нет выезда";
            if (entryCol < exitCol) return "ОШИБКА: въезд должен располагаться правее выезда";
            return null;
        }

        private static void CheckRouteConnectivity(Topology topology, List<string> problems)
        {
            var entry = Find(topology, element => element is Entry);
            var exit = Find(topology, element => element is Exit);

            // A missing entry or exit belongs to the order rule; without a start point there is no
            // route to talk about.
            if (!entry.HasValue || !exit.HasValue) return;

            var reachable = ReachableFrom(topology, entry.Value);

            if (!reachable[exit.Value.Y, exit.Value.X])
            {
                problems.Add("ОШИБКА, некорректная топология: от въезда нет маршрута к выезду");
            }

            foreach (var dispenser in FindAll(topology, element => element is FuelDispenser))
            {
                if (!HasReachableNeighbour(topology, reachable, dispenser))
                {
                    problems.Add("ОШИБКА, некорректная топология: ТРК недостижима от въезда -- "
                                 + dispenser.X + "," + dispenser.Y);
                }
            }

            var counter = Find(topology, element => element is CashCounter);
            if (counter.HasValue && !HasReachableNeighbour(topology, reachable, counter.Value))
            {
                problems.Add("ОШИБКА, некорректная топология: касса недостижима от въезда");
            }
        }

        // Breadth-first walk over the drivable cells, four-way.
        private static bool[,] ReachableFrom(Topology topology, Point2D start)
        {
            var reachable = new bool[topology.RowsCount, topology.ColsCount];
            var waiting = new Queue<Point2D>();

            reachable[start.Y, start.X] = true;
            waiting.Enqueue(start);

            while (waiting.Count > 0)
            {
                var here = waiting.Dequeue();

                foreach (var next in Neighbours(topology, here))
                {
                    if (reachable[next.Y, next.X] || !IsDrivable(topology.GetElement(next))) continue;

                    reachable[next.Y, next.X] = true;
                    waiting.Enqueue(next);
                }
            }

            return reachable;
        }

        private static bool HasReachableNeighbour(Topology topology, bool[,] reachable, Point2D at)
        {
            foreach (var next in Neighbours(topology, at))
            {
                if (reachable[next.Y, next.X]) return true;
            }

            return false;
        }

        private static IEnumerable<Point2D> Neighbours(Topology topology, Point2D at)
        {
            if (at.X > 0) yield return new Point2D(at.X - 1, at.Y);
            if (at.X < topology.LastX) yield return new Point2D(at.X + 1, at.Y);
            if (at.Y > 0) yield return new Point2D(at.X, at.Y - 1);
            if (at.Y < topology.LastY) yield return new Point2D(at.X, at.Y + 1);
        }

        // A car moves over open ground: the roadway, the yard and the empty cells between them. Only
        // the elements themselves (dispensers, tanks, the cash counter) stand in its way, and an
        // element is served when a cell a car can reach lies next to it.
        private static bool IsDrivable(IGasStationElement element)
        {
            return element == null
                   || element is Road
                   || element is Entry
                   || element is Exit
                   || element is ServiceArea;
        }

        private static Point2D? Find(Topology topology, Func<IGasStationElement, bool> what)
        {
            foreach (var found in FindAll(topology, what)) return found;
            return null;
        }

        private static List<Point2D> FindAll(Topology topology, Func<IGasStationElement, bool> what)
        {
            var positions = new List<Point2D>();

            for (var y = 0; y < topology.RowsCount; y++)
            for (var x = 0; x < topology.ColsCount; x++)
            {
                if (what(topology.GetElement(x, y))) positions.Add(new Point2D(x, y));
            }

            return positions;
        }
    }
}

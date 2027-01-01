using System.Collections.Generic;
using GasStation.Core.Geometry;
using GasStation.Core.TemplateElements;

namespace GasStation.Core.Topology
{
    // Where a car can drive, and how to walk from one cell to another. The correctness rules and the
    // browser workshop ask this single class the same question, so a station cannot turn out correct
    // for the validator and unreachable for the animation.
    public static class GridRoute
    {
        // A car moves over open ground: the roadway, the station yard and the empty cells between them.
        // Only the elements themselves - dispensers, tanks, the cash counter - stand in its way, and an
        // element counts as served when a cell a car can reach lies next to it.
        public static bool IsDrivable(IGasStationElement element)
        {
            return element == null
                   || element is Road
                   || element is Entry
                   || element is Exit
                   || element is ServiceArea;
        }

        public static IEnumerable<Point2D> Neighbours(Topology topology, Point2D at)
        {
            if (topology == null) throw new System.ArgumentNullException(nameof(topology));

            if (at.X > 0) yield return new Point2D(at.X - 1, at.Y);
            if (at.X < topology.LastX) yield return new Point2D(at.X + 1, at.Y);
            if (at.Y > 0) yield return new Point2D(at.X, at.Y - 1);
            if (at.Y < topology.LastY) yield return new Point2D(at.X, at.Y + 1);
        }

        // Breadth-first walk over the drivable cells, four-way.
        public static bool[,] ReachableFrom(Topology topology, Point2D start)
        {
            if (topology == null) throw new System.ArgumentNullException(nameof(topology));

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

        public static bool HasReachableNeighbour(Topology topology, bool[,] reachable, Point2D at)
        {
            foreach (var next in Neighbours(topology, at))
            {
                if (reachable[next.Y, next.X]) return true;
            }

            return false;
        }

        // The cells a car walks to get from one place to another, start and end included. Both ends have
        // to be ground a car can stand on: an element such as a pump, a tank or the cash counter is never
        // a destination, and the cell in front of it is found by ServingCell instead. Null means no way.
        public static List<Point2D> Path(Topology topology, Point2D from, Point2D to)
        {
            if (topology == null) throw new System.ArgumentNullException(nameof(topology));

            if (from.Equals(to)) return new List<Point2D> { from };

            if (!Inside(topology, to) || !IsDrivable(topology.GetElement(to))) return null;
            if (!Inside(topology, from)) return null;

            var parents = new Dictionary<Point2D, Point2D>();
            var waiting = new Queue<Point2D>();

            parents[from] = from;
            waiting.Enqueue(from);

            while (waiting.Count > 0)
            {
                var here = waiting.Dequeue();

                if (here.Equals(to)) return Walk(parents, from, to);

                foreach (var next in Neighbours(topology, here))
                {
                    if (parents.ContainsKey(next) || !IsDrivable(topology.GetElement(next))) continue;

                    parents[next] = here;
                    waiting.Enqueue(next);
                }
            }

            return null;
        }

        // A cell to stop at in order to serve an obstacle: drivable, adjacent, and reachable. The first
        // one in the walk order is taken, so the same station and the same seed always send a car to the
        // same pump.
        public static Point2D? ServingCell(Topology topology, bool[,] reachable, Point2D obstacle)
        {
            foreach (var next in Neighbours(topology, obstacle))
            {
                if (reachable[next.Y, next.X]) return next;
            }

            return null;
        }

        private static bool Inside(Topology topology, Point2D at)
        {
            return at.X >= 0 && at.X <= topology.LastX && at.Y >= 0 && at.Y <= topology.LastY;
        }

        private static List<Point2D> Walk(Dictionary<Point2D, Point2D> parents, Point2D from, Point2D to)
        {
            var path = new List<Point2D>();
            var here = to;

            while (!here.Equals(from))
            {
                path.Add(here);
                here = parents[here];
            }

            path.Add(from);
            path.Reverse();
            return path;
        }
    }
}

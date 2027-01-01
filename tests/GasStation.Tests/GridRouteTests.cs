using System;
using System.Collections.Generic;
using GasStation.Core.Geometry;
using GasStation.Core.TemplateElements;
using GasStation.Core.Topology;
using Xunit;

namespace GasStation.Tests
{
    // The walk a car takes. The correctness rules and the browser workshop share GridRoute, so these
    // tests hold both sides to the same ground: what the validator calls reachable has to be walkable,
    // and what it calls unreachable has to leave the driver without a path.
    public class GridRouteTests
    {
        [Theory]
        [InlineData("small")]
        [InlineData("medium")]
        [InlineData("test")]
        [InlineData("big")]
        public void TheCommittedSamplesAllWalkFromTheEntryToTheExit(string name)
        {
            var topology = TopologySaverAndLoader.Load(System.IO.Path.Combine(SamplesDirectory(), name + TopologySaverAndLoader.DotExt));
            var entry = Find(topology, element => element is Entry);
            var exit = Find(topology, element => element is Exit);

            var path = GridRoute.Path(topology, entry, exit);

            Assert.NotNull(path);
            Assert.True(path.Count >= 2);
            AssertStepsAreAdjacent(path);
        }

        [Fact]
        public void EverySampleWalksFromTheEntryToTheExit()
        {
            var topology = TopologySamples.Valid();
            var entry = Find(topology, element => element is Entry);
            var exit = Find(topology, element => element is Exit);

            var path = GridRoute.Path(topology, entry, exit);

            Assert.NotNull(path);
            Assert.Equal(entry, path[0]);
            Assert.Equal(exit, path[path.Count - 1]);
            AssertStepsAreAdjacent(path);
        }

        [Fact]
        public void AnElementCellIsNeverAWalkingDestination()
        {
            var topology = TopologySamples.Valid();
            var entry = Find(topology, element => element is Entry);
            var dispenser = Find(topology, element => element is FuelDispenser);

            Assert.Null(GridRoute.Path(topology, entry, dispenser));

            var serving = GridRoute.ServingCell(topology, GridRoute.ReachableFrom(topology, entry), dispenser);

            Assert.NotNull(serving);
            Assert.True(GridRoute.IsDrivable(topology.GetElement(serving.Value)));
        }

        [Fact]
        public void AStationCutOffFromTheExitLosesThePathAndGainsAProblem()
        {
            var cells = TopologySamples.Cells();

            // The exit stands on the road row, so sealing it means taking away the road on both sides
            // and the yard above it: nothing a car can drive on is left next to it.
            cells[TopologySamples.RoadRow, 0] = new FuelTank();
            cells[TopologySamples.RoadRow, 2] = new FuelTank();
            cells[TopologySamples.RoadRow - 1, 1] = new FuelTank();

            var topology = TopologySamples.From(cells);
            var entry = Find(topology, element => element is Entry);
            var exit = Find(topology, element => element is Exit);

            Assert.Null(GridRoute.Path(topology, entry, exit));
            Assert.Contains(
                TopologyValidator.Check(topology),
                problem => problem.Contains("нет маршрута к выезду"));
        }

        [Fact]
        public void NeighboursStayInsideTheGridAndTouchOneCellAtATime()
        {
            var topology = TopologySamples.Valid();

            for (var y = 0; y < topology.RowsCount; y++)
            {
                for (var x = 0; x < topology.ColsCount; x++)
                {
                    var here = new Point2D(x, y);

                    foreach (var next in GridRoute.Neighbours(topology, here))
                    {
                        Assert.True(next.X >= 0 && next.X <= topology.LastX);
                        Assert.True(next.Y >= 0 && next.Y <= topology.LastY);
                        Assert.Equal(1, System.Math.Abs(next.X - x) + System.Math.Abs(next.Y - y));
                    }
                }
            }
        }

        [Fact]
        public void TheWalkIsTheSameOnEveryRunOfTheSameStation()
        {
            var topology = TopologySamples.Valid();
            var entry = Find(topology, element => element is Entry);
            var exit = Find(topology, element => element is Exit);

            var first = GridRoute.Path(topology, entry, exit);
            var second = GridRoute.Path(topology, entry, exit);

            Assert.Equal(first, second);
        }

        private static string SamplesDirectory()
        {
            var directory = new System.IO.DirectoryInfo(AppContext.BaseDirectory);

            while (directory != null && !System.IO.Directory.Exists(System.IO.Path.Combine(directory.FullName, "data", "topologies")))
            {
                directory = directory.Parent;
            }

            return System.IO.Path.Combine(directory?.FullName ?? string.Empty, "data", "topologies");
        }

        private static void AssertStepsAreAdjacent(List<Point2D> path)
        {
            for (var index = 1; index < path.Count; index++)
            {
                Assert.Equal(
                    1,
                    System.Math.Abs(path[index].X - path[index - 1].X)
                    + System.Math.Abs(path[index].Y - path[index - 1].Y));
            }
        }

        private static Point2D Find(Topology topology, System.Func<IGasStationElement, bool> what)
        {
            for (var y = 0; y < topology.RowsCount; y++)
            {
                for (var x = 0; x < topology.ColsCount; x++)
                {
                    if (what(topology.GetElement(x, y))) return new Point2D(x, y);
                }
            }

            throw new System.InvalidOperationException("the sample does not carry that element");
        }
    }
}

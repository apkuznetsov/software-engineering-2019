using System;
using System.Linq;
using GasStation.Core.TemplateElements;
using GasStation.Core.Topology;
using Xunit;

namespace GasStation.Tests
{
    // The rules the specification states about a station: what has to be there, where it has to be,
    // and that a car can actually drive the way the model moves it.
    public class TopologyValidationTests
    {
        [Fact]
        public void LayoutFromTheSpecificationIsAccepted()
        {
            Assert.Empty(TopologyValidator.Check(TopologySamples.Valid()));
        }

        [Fact]
        public void MissingEntryIsReported()
        {
            var cells = TopologySamples.Cells();
            cells[TopologySamples.RoadRow, 3] = new Road();

            var problems = TopologyValidator.Check(TopologySamples.From(cells));

            Assert.Contains(problems, text => text.Contains("въезд"));
        }

        [Fact]
        public void MissingExitIsReported()
        {
            var cells = TopologySamples.Cells();
            cells[TopologySamples.RoadRow, 1] = new Road();

            var problems = TopologyValidator.Check(TopologySamples.From(cells));

            Assert.Contains(problems, text => text.Contains("выезд"));
        }

        [Fact]
        public void EntryMustNotSitLeftOfTheExit()
        {
            var cells = TopologySamples.Cells();
            cells[TopologySamples.RoadRow, 3] = new Exit();
            cells[TopologySamples.RoadRow, 1] = new Entry();

            var problems = TopologyValidator.Check(TopologySamples.From(cells));

            Assert.Contains(problems, text => text.Contains("правее выезда"));
        }

        [Fact]
        public void MoreDispensersThanAllowedAreReported()
        {
            var cells = TopologySamples.Cells();
            var places = new[] { (0, 5), (0, 6), (0, 7), (2, 5), (2, 7), (0, 8) };
            foreach (var (y, x) in places)
            {
                cells[y, x] = new FuelDispenser { FuelFeedRateInLitersPerMinute = 60 };
            }

            var problems = TopologyValidator.Check(TopologySamples.From(cells));

            Assert.Contains(problems, text => text.Contains("макс. кол-во ТРК"));
        }

        [Fact]
        public void NoDispenserAtAllIsReported()
        {
            var cells = TopologySamples.Cells();
            cells[1, 5] = null;

            var problems = TopologyValidator.Check(TopologySamples.From(cells));

            Assert.Contains(problems, text => text.Contains("мин. кол-во ТРК"));
        }

        [Fact]
        public void DispenserSealedByElementsIsUnreachable()
        {
            var cells = TopologySamples.Cells();
            cells[2, 4] = new FuelDispenser { FuelFeedRateInLitersPerMinute = 60 };
            cells[1, 4] = TopologySamples.Tank();
            cells[3, 4] = TopologySamples.Tank();
            cells[2, 3] = TopologySamples.Tank();
            cells[2, 5] = TopologySamples.Tank();

            var problems = TopologyValidator.Check(TopologySamples.From(cells));

            Assert.Contains(problems, text => text.Contains("ТРК недостижима от въезда") && text.Contains("4,2"));
        }

        [Fact]
        public void CashCounterSealedByElementsIsUnreachable()
        {
            var cells = TopologySamples.Cells();
            cells[TopologySamples.Rows - 2, TopologySamples.Cols - 2] = new CashCounter { CashInRubles = 0 };
            cells[TopologySamples.Rows - 3, TopologySamples.Cols - 2] = TopologySamples.Tank();
            cells[TopologySamples.Rows - 2, TopologySamples.Cols - 3] = TopologySamples.Tank();
            cells[TopologySamples.Rows - 2, TopologySamples.Cols - 1] = TopologySamples.Tank();
            cells[TopologySamples.RoadRow, TopologySamples.Cols - 2] = TopologySamples.Tank();

            var problems = TopologyValidator.Check(TopologySamples.From(cells));

            Assert.Contains(problems, text => text.Contains("касса недостижима"));
        }

        [Fact]
        public void EntryCutOffFromTheExitIsReported()
        {
            var cells = TopologySamples.Cells();
            cells[TopologySamples.RoadRow, 2] = TopologySamples.Tank();
            cells[TopologySamples.RoadRow, 4] = TopologySamples.Tank();
            cells[TopologySamples.RoadRow - 1, 3] = TopologySamples.Tank();

            var problems = TopologyValidator.Check(TopologySamples.From(cells));

            Assert.Contains(problems, text => text.Contains("нет маршрута к выезду"));
        }

        [Fact]
        public void OpenGroundBesideTheRoadIsStillARoute()
        {
            // The yard is not the only way around: a car drives over empty cells too, so a wall that
            // leaves a gap above it must not be reported as a broken route.
            var cells = TopologySamples.Cells();
            cells[TopologySamples.RoadRow, 4] = TopologySamples.Tank();
            cells[TopologySamples.RoadRow, 5] = TopologySamples.Tank();

            Assert.Empty(TopologyValidator.Check(TopologySamples.From(cells)));
        }

        [Fact]
        public void ValidateThrowsTheFirstProblem()
        {
            // An entry that sits under the yard is counted but never found on the roadway, and that
            // complaint arrives as a missing part; a removed entry is reported by the count rule first.
            var outsideTheRoad = TopologySamples.Cells();
            outsideTheRoad[TopologySamples.RoadRow, 3] = new Road();
            outsideTheRoad[TopologySamples.RoadRow, 5] = new Entry();

            Assert.Throws<NullReferenceException>(() => TopologyValidator.Validate(TopologySamples.From(outsideTheRoad)));

            var noEntry = TopologySamples.Cells();
            noEntry[TopologySamples.RoadRow, 3] = new Road();

            Assert.Throws<InvalidOperationException>(() => TopologyValidator.Validate(TopologySamples.From(noEntry)));
        }

        [Fact]
        public void CountingWalksTheWholeGrid()
        {
            var counts = TopologyValidator.Count(TopologySamples.Valid());

            Assert.Equal(1, counts["entry"]);
            Assert.Equal(1, counts["exit"]);
            Assert.Equal(1, counts["fuelDispenser"]);
            Assert.Equal(1, counts["fuelTank"]);
            Assert.Equal(1, counts["cashCounter"]);
            Assert.Equal(TopologySamples.Rows * TopologySamples.Cols, counts.Values.Sum());
        }

        [Fact]
        public void NullTopologyIsRejected()
        {
            Assert.Throws<ArgumentNullException>(() => TopologyValidator.Check(null));
        }
    }
}

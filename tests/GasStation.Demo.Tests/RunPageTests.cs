using System.Linq;
using Bunit;
using GasStation.Demo.Pages;
using Xunit;

namespace GasStation.Demo.Tests
{
    // The run page is a thin shell over StationRun, and it is checked through the same door the browser
    // uses: the step button drives the clock, so a test never waits on wall time. What is asserted here
    // is that the page draws the station, the highway and the vehicles the domain says are there.
    public class RunPageTests
    {
        [Fact]
        public void TheAddressChoosesWhetherTheRunStartsItself()
        {
            Assert.True(Run.ShouldAutoplay("https://apkuznetsov.github.io/software-engineering-2019/run?autoplay=1"));
            Assert.True(Run.ShouldAutoplay("https://localhost/run?autoplay"));
            Assert.False(Run.ShouldAutoplay("https://localhost/run"));
            Assert.False(Run.ShouldAutoplay("https://localhost/run?seed=7"));
        }

        [Fact]
        public void ThePageDrawsTheGridAndTheHighwayBelowIt()
        {
            using var context = new BunitContext();
            var cut = context.Render<Run>();

            var station = cut.FindAll("[data-role=cell]").Count;
            var highway = cut.FindAll("[data-role=road]").Count;

            Assert.True(station >= 70, "the grid is smaller than the sample declares");
            Assert.Equal(0, station % highway);
            Assert.True(highway >= 10, "the highway row is missing");
        }

        [Fact]
        public void EveryElementOfTheSampleCarriesItsOwnGlyph()
        {
            using var context = new BunitContext();
            var cut = context.Render<Run>();

            foreach (var code in new[] { "road", "serviceArea", "entry", "exit", "fuelDispenser", "fuelTank", "cashCounter" })
            {
                Assert.NotEmpty(cut.FindAll("[data-role=icon-" + code + "]"));
            }
        }

        [Fact]
        public void SteppingTheRunMovesVehiclesOntoTheGrid()
        {
            using var context = new BunitContext();
            var cut = context.Render<Run>();

            cut.InvokeAsync(() => cut.Instance.Step(400));
            cut.Render();

            Assert.DoesNotContain("entered 0", cut.Find("[data-role=stats]").TextContent);
            Assert.NotEmpty(cut.FindAll("[data-role=icon-car], [data-role=icon-truck]"));
        }

        [Fact]
        public void FuelIsSoldAndPaidForOnTheSeededRun()
        {
            using var context = new BunitContext();
            var cut = context.Render<Run>();

            cut.InvokeAsync(() => cut.Instance.Step(1500));
            cut.Render();

            var stats = cut.Find("[data-role=stats]").TextContent;
            Assert.DoesNotContain("refuelled 0", stats);
            Assert.DoesNotContain("litres 0", stats);
            Assert.DoesNotContain("roubles 0", stats);
        }

        [Fact]
        public void TheSameSecondsOnTheSameSampleGiveTheSameNumbers()
        {
            using var context = new BunitContext();
            var first = context.Render<Run>();
            first.InvokeAsync(() => first.Instance.Step(300));
            first.Render();
            var afterFirst = first.Find("[data-role=stats]").TextContent;

            first.Find("[data-role=restart]").Click();
            first.InvokeAsync(() => first.Instance.Step(300));
            first.Render();

            Assert.Equal(afterFirst, first.Find("[data-role=stats]").TextContent);
        }

        [Fact]
        public void TheEventLogTellsWhatTheRunIsDoing()
        {
            using var context = new BunitContext();
            var cut = context.Render<Run>();

            cut.InvokeAsync(() => cut.Instance.Step(600));
            cut.Render();

            Assert.Contains(cut.FindAll("[data-role=log] li").Select(li => li.TextContent), line => line.Contains("s:"));
        }
    }
}

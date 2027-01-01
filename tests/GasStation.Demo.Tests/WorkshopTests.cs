using System.Linq;
using Bunit;
using GasStation.Demo.Pages;
using Xunit;

namespace GasStation.Demo.Tests
{
    // The workshop is the only front end a visitor can run without installing anything, so the page
    // that says "the rules here are the real ones" is checked against the real domain: the drawn grid,
    // the embedded samples, the refusal messages and the numbers one seed produces.
    public class WorkshopTests
    {
        private static readonly string[] BrushOrder =
        {
            "blank", "road", "serviceArea", "entry", "exit", "fuelDispenser", "fuelTank", "cashCounter",
        };

        [Fact]
        public void TheDefaultGridIsDrawnAtTheDeclaredBounds()
        {
            using var context = new BunitContext();
            var cut = context.Render<Home>();

            Assert.Equal(70, cut.FindAll("[data-role=cell]").Count);
        }

        [Fact]
        public void BrushesAreNamedAfterTheElementCodes()
        {
            using var context = new BunitContext();
            var cut = context.Render<Home>();

            Assert.Equal(BrushOrder, cut.FindAll("[data-role=brush]").Select(button => button.TextContent).ToArray());
        }

        [Fact]
        public void AGridWithoutAStationIsRefusedInTheCommandsOwnWords()
        {
            using var context = new BunitContext();
            var cut = context.Render<Home>();

            var problems = cut.Find("[data-role=problems]").TextContent;
            Assert.Contains("нет въезда", problems);
            Assert.Contains("мин. кол-во касс", problems);
            Assert.Contains("мин. кол-во ТРК", problems);
        }

        [Fact]
        public void PaintingWithABrushMovesTheCounts()
        {
            using var context = new BunitContext();
            var cut = context.Render<Home>();

            cut.FindAll("[data-role=brush]")[7].Click();
            cut.FindAll("[data-role=cell]")[0].Click();

            Assert.Contains("cashCounter 1", cut.Find("[data-role=counts]").TextContent);
        }

        [Fact]
        public void TheAssemblyCarriesExactlyTheFourCommittedSamples()
        {
            using var context = new BunitContext();
            var cut = context.Render<Home>();

            Assert.Equal(
                new[] { "big", "medium", "small", "test" },
                cut.FindAll("[data-role=sample]").Select(button => button.TextContent).ToArray());
        }

        [Theory]
        [InlineData("big")]
        [InlineData("medium")]
        [InlineData("small")]
        [InlineData("test")]
        public void EveryEmbeddedSampleLoadsAsACorrectStation(string name)
        {
            using var context = new BunitContext();
            var cut = context.Render<Home>();

            cut.FindAll("[data-role=sample]").Single(button => button.TextContent == name).Click();

            Assert.Contains("topology is correct", cut.Find("[data-role=verdict]").TextContent);
        }

        [Fact]
        public void OneSeedDrawsTheNumbersTheCommandLineReports()
        {
            using var context = new BunitContext();
            var cut = context.Render<Home>();

            cut.Find("[data-role=draw]").Click();

            Assert.Equal(
                "0.668106 87.100000 0.959202 0.260245 95.480000 4.733453 0.692590 91.100000 0.104712",
                cut.Find("[data-role=drawn]").TextContent);
        }
    }
}

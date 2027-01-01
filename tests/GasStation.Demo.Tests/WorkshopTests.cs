using System.Linq;
using Bunit;
using GasStation.Demo;
using GasStation.Demo.Pages;
using Xunit;

namespace GasStation.Demo.Tests
{
    // The workshop is the only front end a visitor can run without installing anything, so the page
    // that says "the rules here are the real ones" is checked against the real domain: the drawn grid,
    // the embedded samples, the refusal messages and the numbers one seed produces. The editor is
    // rendered through its View parameter, which keeps the assertions independent of routing.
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
            var cut = Editor(context);

            Assert.Equal(70, cut.FindAll("[data-role=cell]").Count);
        }

        [Fact]
        public void BrushesAreNamedAfterTheElementCodes()
        {
            using var context = new BunitContext();
            var cut = Editor(context);

            Assert.Equal(BrushOrder, cut.FindAll("[data-role=brush]").Select(button => button.TextContent).ToArray());
        }

        [Fact]
        public void AGridWithoutAStationIsRefusedInTheCommandsOwnWords()
        {
            using var context = new BunitContext();
            var cut = Editor(context);

            var problems = cut.Find("[data-role=problems]").TextContent;
            Assert.Contains("there is no entry", problems);
            Assert.Contains("minimum number of cash counters", problems);
            Assert.Contains("minimum number of fuel dispensers", problems);
        }

        [Fact]
        public void PaintingWithABrushMovesTheCounts()
        {
            using var context = new BunitContext();
            var cut = Editor(context);

            cut.FindAll("[data-role=brush]")[7].Click();
            cut.FindAll("[data-role=cell]")[0].Click();

            Assert.Contains("cashCounter 1", cut.Find("[data-role=counts]").TextContent);
        }

        [Fact]
        public void TheAssemblyCarriesExactlyTheFourCommittedSamples()
        {
            using var context = new BunitContext();
            var cut = Editor(context);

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
            var cut = Editor(context);

            cut.FindAll("[data-role=sample]").Single(button => button.TextContent == name).Click();

            Assert.Contains("topology is correct", cut.Find("[data-role=verdict]").TextContent);
        }

        [Fact]
        public void OneSeedDrawsTheNumbersTheCommandLineReports()
        {
            using var context = new BunitContext();
            var cut = Editor(context);

            cut.Find("[data-role=draw]").Click();

            Assert.Equal(
                "0.668106 87.100000 0.959202 0.260245 95.480000 4.733453 0.692590 91.100000 0.104712",
                cut.Find("[data-role=drawn]").TextContent);
        }

        [Fact]
        public void EveryCellCarriesItsOwnGlyph()
        {
            using var context = new BunitContext();
            var cut = Editor(context);

            cut.FindAll("[data-role=brush]")[1].Click();
            cut.FindAll("[data-role=cell]")[0].Click();

            Assert.NotEmpty(cut.FindAll("[data-role=icon-road]"));
        }

        [Fact]
        public void TheSiteOpensOnTheRunningStationAndTheEditorIsOneLinkAway()
        {
            Assert.True(Home.ShowRunByDefault("https://localhost/"));
            Assert.True(Home.ShowRunByDefault("https://localhost/?view=run"));
            Assert.False(Home.ShowRunByDefault("https://localhost/?view=layout"));
            Assert.False(Home.ShowRunByDefault("https://localhost/?view=layout&autoplay=0"));
        }

        [Fact]
        public void TheRunViewReplacesTheEditorWithTheStationAtWork()
        {
            using var context = new BunitContext();
            var cut = context.Render<Home>(parameters => parameters.Add(component => component.View, "run"));

            Assert.NotEmpty(cut.FindAll("[data-role=stats]"));
            Assert.Empty(cut.FindAll("[data-role=brush]"));
        }

        [Fact]
        public void TheRefusalIsEnglishOnThePageAndTheOriginalStaysInTheHint()
        {
            using var context = new BunitContext();
            var cut = Editor(context);

            var line = cut.Find("[data-role=problems] li");

            Assert.Contains("minimum number of", line.TextContent);
            Assert.Contains("мин. кол-во", line.GetAttribute("title"));
        }

        [Theory]
        [InlineData("ОШИБКА: нет въезда", "error: there is no entry")]
        [InlineData("ОШИБКА: нет выезда", "error: there is no exit")]
        [InlineData("ОШИБКА: въезд должен располагаться правее выезда", "error: the entry has to sit to the right of the exit")]
        [InlineData("ОШИБКА, некорректная топология: мин. кол-во ТРК -- 1", "invalid topology: the minimum number of fuel dispensers is 1")]
        [InlineData("ОШИБКА, некорректная топология: макс. кол-во касс -- 1", "invalid topology: the maximum number of cash counters is 1")]
        [InlineData("ОШИБКА, некорректная топология: мин. кол-во ТБ -- 1", "invalid topology: the minimum number of fuel tanks is 1")]
        [InlineData("ОШИБКА, некорректная топология: от въезда нет маршрута к выезду", "invalid topology: no route from the entry to the exit")]
        [InlineData("ОШИБКА, некорректная топология: ТРК недостижима от въезда -- 5,1", "invalid topology: the fuel dispenser at 5,1 cannot be reached from the entry")]
        [InlineData("ОШИБКА, некорректная топология: касса недостижима от въезда", "invalid topology: the cash counter cannot be reached from the entry")]
        [InlineData("unknown element code: motorway", "unknown element code: motorway")]
        public void EveryRuleHasItsEnglishSentence(string original, string expected)
        {
            Assert.Equal(expected, ProblemText.InEnglish(original));
        }

        private static IRenderedComponent<Home> Editor(BunitContext context)
        {
            return context.Render<Home>(parameters => parameters.Add(component => component.View, "layout"));
        }
    }
}

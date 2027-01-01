using System;
using ItsGis.Geometry;
using Xunit;

namespace ItsGis.Geometry.Tests
{
    // The plugin measured a brown sign on the map and drew an arrow to the next one; the extremes of
    // a figure are what that arrow attaches to, so they are worth a test of their own.
    public class CardinalPointsTests
    {
        private static Point2F P(float x, float y) => new Point2F(x, y);

        [Fact]
        public void CornersOfARectangleGiveAllFourSides()
        {
            var points = new[] { P(0, 0), P(10, 0), P(10, 20), P(0, 20) };

            var edges = new CardinalPoints(points);

            // Two corners share every side of a rectangle, so the coordinates are what the sides owe
            // the figure; which of the two corners is kept is the subject of a separate test.
            Assert.Equal(0f, edges.North.Y);
            Assert.Equal(20f, edges.South.Y);
            Assert.Equal(0f, edges.West.X);
            Assert.Equal(10f, edges.East.X);
        }

        [Fact]
        public void OrderOfThePointsDoesNotMatter()
        {
            var forward = new CardinalPoints(new[] { P(1, 5), P(4, 2), P(9, 8), P(6, 1) });
            var backward = new CardinalPoints(new[] { P(6, 1), P(9, 8), P(4, 2), P(1, 5) });

            Assert.Equal(forward.North, backward.North);
            Assert.Equal(forward.South, backward.South);
            Assert.Equal(forward.West, backward.West);
            Assert.Equal(forward.East, backward.East);
        }

        [Fact]
        public void APointIsItsOwnEverything()
        {
            var edges = new CardinalPoints(new[] { P(3, 4) });

            Assert.Equal(P(3, 4), edges.North);
            Assert.Equal(P(3, 4), edges.South);
            Assert.Equal(P(3, 4), edges.West);
            Assert.Equal(P(3, 4), edges.East);
        }

        [Fact]
        public void CoordinatesSouthAndWestOfTheOriginAreHandled()
        {
            var edges = new CardinalPoints(new[] { P(-8, -2), P(-3, -9), P(-11, -6) });

            Assert.Equal(-9f, edges.North.Y);
            Assert.Equal(-2f, edges.South.Y);
            Assert.Equal(-11f, edges.West.X);
            Assert.Equal(-3f, edges.East.X);
        }

        [Fact]
        public void ASideSharedByTwoCornersKeepsTheFirstOfThem()
        {
            // Both corners of the top edge are equally north; the scan takes the first one it met.
            var edges = new CardinalPoints(new[] { P(7, 1), P(2, 1), P(2, 6) });

            Assert.Equal(P(7, 1), edges.North);
            Assert.Equal(P(2, 1), edges.West);
        }

        [Fact]
        public void ARealSignOutlineIsWiderThanItIsTall()
        {
            // A rectangular brown sign of 200 by 100 units, given as its outline in no particular order.
            var edges = new CardinalPoints(new[]
            {
                P(120, 40), P(40, 40), P(120, 140), P(175, 90), P(40, 140),
            });

            Assert.Equal(40f, edges.North.Y);
            Assert.Equal(140f, edges.South.Y);
            Assert.Equal(40f, edges.West.X);
            Assert.Equal(175f, edges.East.X);
        }

        [Fact]
        public void MissingArrayIsRefusedAsAnArgumentProblem()
        {
            Assert.Throws<ArgumentNullException>(() => new CardinalPoints(null));
        }

        [Fact]
        public void AnEmptyFigureHasNoSides()
        {
            Assert.Throws<ArgumentException>(() => new CardinalPoints(new Point2F[0]));
        }
    }
}

using System;

namespace ItsGis.Geometry
{
    // The four extreme points of a sign figure: the edges a distance arrow between two signs is
    // drawn from and to. Y grows downwards on the map, so the north point is the smallest one.
    // This is the point analysis of the 2020 plugin; the drawing that used it stayed with the editor.
    public class CardinalPoints
    {
        private readonly Point2F northPoint;
        private readonly Point2F southPoint;
        private readonly Point2F westPoint;
        private readonly Point2F eastPoint;

        public CardinalPoints(Point2F[] points)
        {
            if (points == null) throw new ArgumentNullException(nameof(points));
            if (points.Length == 0) throw new ArgumentException("at least one point is required", nameof(points));

            northPoint = points[0];
            southPoint = points[0];
            westPoint = points[0];
            eastPoint = points[0];

            foreach (var point in points)
            {
                if (point.Y < northPoint.Y) northPoint = point;
                if (point.Y > southPoint.Y) southPoint = point;
                if (point.X < westPoint.X) westPoint = point;
                if (point.X > eastPoint.X) eastPoint = point;
            }
        }

        public Point2F North => northPoint;

        public Point2F South => southPoint;

        public Point2F West => westPoint;

        public Point2F East => eastPoint;
    }
}

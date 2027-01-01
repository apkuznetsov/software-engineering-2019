using System;

namespace GasStation.Core.Geometry
{
    // Grid coordinate of the domain model. It stands in place of the drawing toolkit's point type so
    // that the domain assembly stays free of GDI+ and can be reused by a non-desktop front end.
    public readonly struct Point2D : IEquatable<Point2D>
    {
        public Point2D(int x, int y)
        {
            X = x;
            Y = y;
        }

        public int X { get; }

        public int Y { get; }

        public bool Equals(Point2D other) => X == other.X && Y == other.Y;

        public override bool Equals(object obj) => obj is Point2D other && Equals(other);

        public override int GetHashCode() => (X * 397) ^ Y;

        public override string ToString() => $"({X}, {Y})";
    }
}

using System;

namespace ItsGis.Geometry
{
    // A point with floating coordinates, the unit the sign editor measured in. It stands in place of
    // the drawing toolkit's point so that the geometry can be built and tested on any system.
    public readonly struct Point2F : IEquatable<Point2F>
    {
        public Point2F(float x, float y)
        {
            X = x;
            Y = y;
        }

        public float X { get; }

        public float Y { get; }

        public bool Equals(Point2F other) => X.Equals(other.X) && Y.Equals(other.Y);

        public override bool Equals(object obj) => obj is Point2F other && Equals(other);

        public override int GetHashCode() => (X.GetHashCode() * 397) ^ Y.GetHashCode();

        public override string ToString() => "(" + X + ", " + Y + ")";
    }
}

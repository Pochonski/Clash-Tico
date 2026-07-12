using System;

namespace ClashTico.Domain.ValueObjects
{
    public readonly struct TilePosition : IEquatable<TilePosition>
    {
        public readonly int X;
        public readonly int Y;

        public TilePosition(int x, int y)
        {
            X = x;
            Y = y;
        }

        public static TilePosition Zero => new TilePosition(0, 0);

        public float DistanceTo(TilePosition other)
        {
            int dx = X - other.X;
            int dy = Y - other.Y;
            return MathF.Sqrt(dx * dx + dy * dy);
        }

        public TilePosition WithOffset(int dx, int dy) => new TilePosition(X + dx, Y + dy);

        public bool IsInRangeOf(TilePosition center, int radius)
        {
            int dx = X - center.X;
            int dy = Y - center.Y;
            return (dx * dx + dy * dy) <= (radius * radius);
        }

        public bool Equals(TilePosition other) => X == other.X && Y == other.Y;
        public override bool Equals(object obj) => obj is TilePosition p && Equals(p);
        public override int GetHashCode() => HashCode.Combine(X, Y);
        public override string ToString() => $"({X},{Y})";
    }
}

using System;
using System.Collections.Generic;

namespace BlastGame.Board
{
    /// <summary>
    /// Grid uzayında bir hücre koordinatı. (0,0) = board'un SOL ALT hücresi.
    /// X sağa, Y yukarı doğru artar. Level JSON'u da sol alttan başladığı için
    /// bu yön seçimi JSON okuma matematiğini sadeleştirir.
    /// </summary>
    public readonly struct GridPosition : IEquatable<GridPosition>
    {
        public readonly int X;
        public readonly int Y;

        public GridPosition(int x, int y)
        {
            X = x;
            Y = y;
        }

        // --- Sabit yönler: SADECE 4 (dikey + yatay). Çapraz YOK. ---
        public static readonly GridPosition Up    = new GridPosition(0, 1);
        public static readonly GridPosition Down  = new GridPosition(0, -1);
        public static readonly GridPosition Left  = new GridPosition(-1, 0);
        public static readonly GridPosition Right = new GridPosition(1, 0);

        public static readonly GridPosition Invalid = new GridPosition(int.MinValue, int.MinValue);

        /// <summary>Doğrudan komşu ofsetleri: yukarı, aşağı, sol, sağ.</summary>
        private static readonly GridPosition[] s_neighbourOffsets =
        {
            new GridPosition(0, 1),
            new GridPosition(0, -1),
            new GridPosition(-1, 0),
            new GridPosition(1, 0)
        };

        public const int NeighbourCount = 4;

        /// <summary>Salt-okunur görünüm; dizi referansı dışarı sızmaz.</summary>
        public static IReadOnlyList<GridPosition> NeighbourOffsets => s_neighbourOffsets;

        /// <summary>index 0..3 -> yukarı, aşağı, sol, sağ komşusu. Alokasyonsuz.</summary>
        public GridPosition GetNeighbour(int index)
        {
            GridPosition o = s_neighbourOffsets[index];
            return new GridPosition(X + o.X, Y + o.Y);
        }

        public bool IsValid => X != int.MinValue && Y != int.MinValue;

        public static GridPosition operator +(GridPosition a, GridPosition b)
            => new GridPosition(a.X + b.X, a.Y + b.Y);

        public static GridPosition operator -(GridPosition a, GridPosition b)
            => new GridPosition(a.X - b.X, a.Y - b.Y);

        public static bool operator ==(GridPosition a, GridPosition b)
            => a.X == b.X && a.Y == b.Y;

        public static bool operator !=(GridPosition a, GridPosition b)
            => a.X != b.X || a.Y != b.Y;

        public bool Equals(GridPosition other) => X == other.X && Y == other.Y;

        public override bool Equals(object obj) => obj is GridPosition other && Equals(other);

        public override int GetHashCode()
        {
            unchecked { return (X * 397) ^ Y; }
        }

        public override string ToString() => $"({X},{Y})";
    }
}

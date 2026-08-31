using System;
using System.Collections.Generic;
using UnityEngine;
using BlastGame.Items;

namespace BlastGame.Board
{
    /// <summary>
    /// Board'un mantıksal durumu. Dışarıya SADECE davranış açar, veri yapısını açmaz.
    /// Çok hücreli (multi-cell) itemlerde, kapladığı TÜM hücreler AYNI referansı tutar.
    /// </summary>
    public sealed class BoardModel
    {
        private readonly GridItem[,] _cells;

        public int Width  { get; }
        public int Height { get; }

        public BoardModel(int width, int height)
        {
            if (width < 1 || height < 1)
                throw new ArgumentException($"Gecersiz board boyutu {width}x{height}");

            Width  = width;
            Height = height;
            _cells = new GridItem[width, height];
        }

        /// <summary>Board dışı okuma null döner; çağıran taraf sürekli sınır kontrolü yazmasın diye.</summary>
        public GridItem this[GridPosition p]
            => IsInside(p) ? _cells[p.X, p.Y] : null;

        public GridItem GetAt(int x, int y)
            => IsInside(new GridPosition(x, y)) ? _cells[x, y] : null;

        public bool IsInside(GridPosition p)
            => p.X >= 0 && p.X < Width && p.Y >= 0 && p.Y < Height;

        public bool IsEmpty(GridPosition p)
            => IsInside(p) && _cells[p.X, p.Y] == null;

        /// <summary>
        /// item'i anchor hücresi <paramref name="p"/> olacak şekilde yerleştirir.
        /// Footprint'i kadar hücrenin hepsine aynı referans yazılır.
        /// </summary>
        public void Place(GridItem item, GridPosition p)
        {
            if (item == null) throw new ArgumentNullException(nameof(item));

            Vector2Int fp = item.Footprint;
            for (int dx = 0; dx < fp.x; dx++)
            for (int dy = 0; dy < fp.y; dy++)
            {
                GridPosition c = new GridPosition(p.X + dx, p.Y + dy);
                if (!IsInside(c))
                    throw new ArgumentOutOfRangeException(nameof(p), $"{item.name} {p} icin {c} board disi");
                _cells[c.X, c.Y] = item;
            }

            item.Position = p;          // internal set -> sadece bu assembly
            item.OnPlaced(this, p);
        }

        /// <summary>
        /// p hücresindeki item'i board'dan siler. Çok hücreli item'de kapladığı
        /// TÜM hücreler temizlenir (p bunlardan herhangi biri olabilir).
        /// Sahne nesnesini yok etmez; onu çağıran (MoveExecutor) yapar.
        /// </summary>
        public void Clear(GridPosition p)
        {
            if (!IsInside(p)) return;

            GridItem item = _cells[p.X, p.Y];
            if (item == null) return;

            GridPosition anchor = item.Position;
            Vector2Int fp = item.Footprint;
            for (int dx = 0; dx < fp.x; dx++)
            for (int dy = 0; dy < fp.y; dy++)
            {
                GridPosition c = new GridPosition(anchor.X + dx, anchor.Y + dy);
                if (IsInside(c) && ReferenceEquals(_cells[c.X, c.Y], item))
                    _cells[c.X, c.Y] = null;
            }
        }

        /// <summary>
        /// Board'daki her item'i TEK KEZ döndürür (2x2 kutu 4 kez değil, 1 kez).
        /// GoalTracker ve HintService bunu kullanır.
        /// </summary>
        public IEnumerable<GridItem> EnumerateDistinctItems()
        {
            for (int y = 0; y < Height; y++)
            for (int x = 0; x < Width; x++)
            {
                GridItem item = _cells[x, y];
                if (item == null) continue;
                if (item.Position.X != x || item.Position.Y != y) continue; // sadece anchor'da say
                yield return item;
            }
        }
    }
}

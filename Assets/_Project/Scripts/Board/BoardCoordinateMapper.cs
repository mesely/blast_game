using UnityEngine;

namespace BlastGame.Board
{
    /// <summary>
    /// Hücre <-> dünya koordinatı dönüşümü. Hücre adımı sabit 1 dünya birimidir
    /// (sprite PPU'ları buna göre seçilmiştir: 142 px küp genişliği / PPU 142 = 1 birim).
    /// </summary>
    public sealed class BoardCoordinateMapper
    {
        public const float CellSize = 1f;

        private readonly int _width;
        private readonly int _height;
        private readonly Vector2 _origin;

        public BoardCoordinateMapper(int width, int height, Vector2 boardCenter)
        {
            _width = width;
            _height = height;
            _origin = new Vector2(
                boardCenter.x - width  * CellSize * 0.5f,
                boardCenter.y - height * CellSize * 0.5f);
        }

        public int Width => _width;
        public int Height => _height;

        /// <summary>Board'un sol alt köşesinin dünya konumu.</summary>
        public Vector2 Origin => _origin;

        public Vector2 Size => new Vector2(_width * CellSize, _height * CellSize);

        public Vector2 Center => _origin + Size * 0.5f;

        /// <summary>Board'un en uzun kenarı (birim). Roket parçasının board'u kesin terk
        /// etmesi için gereken en büyük mesafe (Bölüm 20.7.4).</summary>
        public float MaxSpanInUnits => Mathf.Max(_width, _height) * CellSize;

        /// <summary>Tek hücreli item'in merkez dünya konumu. TEK isim: `CellToWorld`.</summary>
        public Vector3 CellToWorld(GridPosition p, float z = 0f)
            => new Vector3(
                _origin.x + (p.X + 0.5f) * CellSize,
                _origin.y + (p.Y + 0.5f) * CellSize,
                z);

        public Vector3 CellToWorld(int x, int y, float z = 0f) => CellToWorld(new GridPosition(x, y), z);

        /// <summary>
        /// Çok hücreli item'in (ChaliceBox: 2x2) geometrik merkezi.
        /// `anchor` = SOL ALT hücre. `GridItem.Footprint` doğrudan buraya verilir; hiçbir sistem
        /// "2" sayısını sabit yazmaz (Bölüm 8.9).
        /// </summary>
        public Vector3 CellToWorld(GridPosition anchor, Vector2Int footprint, float z = 0f)
            => new Vector3(
                _origin.x + (anchor.X + footprint.x * 0.5f) * CellSize,
                _origin.y + (anchor.Y + footprint.y * 0.5f) * CellSize,
                z);

        public GridPosition WorldToGrid(Vector3 world)
            => new GridPosition(
                Mathf.FloorToInt((world.x - _origin.x) / CellSize),
                Mathf.FloorToInt((world.y - _origin.y) / CellSize));

        /// <summary>
        /// Dokunulan dünya noktası board'un İÇİNDE bir hücreye düşüyor mu?
        /// `InputRouter` bunu kullanır — `Collider2D`/`Physics2D.Raycast` YOKTUR (Bölüm 20.4).
        /// </summary>
        public bool TryWorldToCell(Vector3 world, out GridPosition position)
        {
            position = WorldToGrid(world);
            return position.X >= 0 && position.X < _width
                && position.Y >= 0 && position.Y < _height;
        }

        /// <summary>Grid'in üstünde, yeni küplerin doğduğu nokta (Bölüm 12.6).</summary>
        public Vector3 SpawnPointAbove(int column, int rowsAbove, float z = 0f)
            => CellToWorld(column, _height - 1 + rowsAbove, z);
    }
}

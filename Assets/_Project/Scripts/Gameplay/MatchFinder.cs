using System.Collections.Generic;
using BlastGame.Board;
using BlastGame.Items;

namespace BlastGame.Gameplay
{
    /// <summary>
    /// Aynı renk küplerden oluşan bağlantılı grupları bulur.
    /// Komşuluk SADECE 4 yön: [SPEC] "Adjacent cubes should be direct neighbors,
    /// either horizontally or vertically."
    /// </summary>
    public sealed class MatchFinder
    {
        // --- Tek doğruluk kaynağı: eşikler ---
        /// <summary>[SPEC] "At least 2 adjacent cubes with the same color can be blasted..."</summary>
        public const int MinBlastSize = 2;
        /// <summary>[SPEC] "If the count is equal to 4 or 5 a random (Horizontal/Vertical) Rocket will be created"</summary>
        public const int RocketThreshold = 4;
        /// <summary>[SPEC] "if the count is greater than or equal to 6 a TNT will be created"</summary>
        public const int TntThreshold = 6;

        private readonly BoardModel _board;
        private readonly bool[,] _visited;
        private readonly Stack<GridPosition> _stack = new Stack<GridPosition>(128);

        public MatchFinder(BoardModel board)
        {
            _board   = board;
            _visited = new bool[board.Width, board.Height];
        }

        /// <summary>
        /// origin hücresindeki küple aynı renkte, ona 4-komşuluk üzerinden bağlı tüm hücreleri
        /// buffer'a yazar ve grup boyutunu döndürür. origin küp değilse 0 döner.
        /// buffer çağıran tarafından yeniden kullanılabilir (alokasyon yok).
        /// </summary>
        public int FindGroup(GridPosition origin, List<GridPosition> buffer)
        {
            buffer.Clear();
            if (!(_board[origin] is CubeItem originCube)) return 0;

            ClearVisited();
            Flood(origin, originCube.Color, buffer);
            return buffer.Count;
        }

        /// <summary>Kolaylık aşırı yüklemesi; her çağrıda yeni liste ayırır (editor/test kullanımı).</summary>
        public List<GridPosition> FindGroup(GridPosition origin)
        {
            var list = new List<GridPosition>(16);
            FindGroup(origin, list);
            return list;
        }

        /// <summary>
        /// Board'daki TÜM küp gruplarını (boyutu 1 olanlar dahil) döndürür.
        /// HintService bunu kullanır; her küp hücresi tam olarak bir gruba aittir.
        /// </summary>
        public List<List<GridPosition>> FindAllGroups()
        {
            var groups = new List<List<GridPosition>>(32);
            ClearVisited();

            for (int y = 0; y < _board.Height; y++)
            for (int x = 0; x < _board.Width; x++)
            {
                if (_visited[x, y]) continue;

                var start = new GridPosition(x, y);
                if (!(_board[start] is CubeItem startCube))
                {
                    _visited[x, y] = true;   // küp olmayan hücre bir daha incelenmesin
                    continue;
                }

                var group = new List<GridPosition>(16);
                Flood(start, startCube.Color, group);
                groups.Add(group);
            }

            return groups;
        }

        /// <summary>
        /// Iteratif flood-fill (explicit Stack -> recursion yok, stack overflow riski yok).
        /// _visited'i ÇAĞIRAN temizler; FindAllGroups aynı _visited'i tüm gruplar boyunca paylaşır.
        /// </summary>
        private void Flood(GridPosition start, CubeColor color, List<GridPosition> output)
        {
            _stack.Clear();
            _stack.Push(start);
            _visited[start.X, start.Y] = true;

            while (_stack.Count > 0)
            {
                GridPosition cur = _stack.Pop();
                output.Add(cur);

                for (int i = 0; i < GridPosition.NeighbourCount; i++)   // SADECE 4 yön
                {
                    GridPosition n = cur.GetNeighbour(i);
                    if (!_board.IsInside(n)) continue;
                    if (_visited[n.X, n.Y]) continue;
                    if (!(_board[n] is CubeItem nc) || nc.Color != color) continue;

                    _visited[n.X, n.Y] = true;
                    _stack.Push(n);
                }
            }
        }

        private void ClearVisited()
        {
            System.Array.Clear(_visited, 0, _visited.Length);
        }
    }
}

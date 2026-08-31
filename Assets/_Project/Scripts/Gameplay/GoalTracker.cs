// Assets/_Project/Scripts/Gameplay/GoalTracker.cs
using System;
using System.Collections.Generic;
using BlastGame.Board;
using BlastGame.Config;
using BlastGame.Items;

namespace BlastGame.Gameplay
{
    public sealed class GoalEntry
    {
        public GoalKind Kind { get; }
        public int Total { get; }
        public int Remaining { get; private set; }
        public bool IsCleared => Remaining <= 0;

        public GoalEntry(GoalKind kind, int total) { Kind = kind; Total = total; Remaining = total; }
        internal void Decrease(int amount) { Remaining = Math.Max(0, Remaining - amount); }
    }

    /// <summary>
    /// [SPEC] "Obstacles are goals of levels."
    /// Level başında board'daki engelleri türlerine göre sayar, ilerlemeyi izler.
    /// </summary>
    public sealed class GoalTracker
    {
        private readonly Dictionary<GoalKind, GoalEntry> _entries = new Dictionary<GoalKind, GoalEntry>(3);
        private readonly List<GoalEntry> _ordered = new List<GoalEntry>(3);
        private GameConfig _config;

        /// <summary>(kind, remaining) — TopBarView bunu dinler.</summary>
        public event Action<GoalKind, int> GoalChanged;
        public event Action AllGoalsCleared;

        public IReadOnlyList<GoalEntry> Entries => _ordered;

        public bool AllCleared
        {
            get
            {
                for (int i = 0; i < _ordered.Count; i++)
                    if (!_ordered[i].IsCleared) return false;
                return true;
            }
        }

        /// <summary>Level yüklendikten SONRA, board dolu haldeyken çağrılır.</summary>
        public void BuildFrom(BoardModel board, GameConfig config)
        {
            _config = config;
            _entries.Clear();
            _ordered.Clear();

            int vase = 0, stone = 0, chaliceBoxes = 0;
            var seenBoxes = new HashSet<int>();

            for (int y = 0; y < board.Height; y++)
            for (int x = 0; x < board.Width; x++)
            {
                if (!(board[new GridPosition(x, y)] is ObstacleItem o)) continue;
                switch (o.GoalKind)
                {
                    case GoalKind.Vase:  vase++;  break;
                    case GoalKind.Stone: stone++; break;
                    case GoalKind.Chalice:
                        // 2x2 kutu 4 hücrede görünür -> instance bazında TEK say.
                        if (seenBoxes.Add(o.GetInstanceID())) chaliceBoxes++;
                        break;
                }
            }

            // Panel sırası: kadeh, taş, vazo ([IMG] p3_board_with_all_items dizilimi).
            AddEntry(GoalKind.Chalice, chaliceBoxes * config.ChaliceBoxGoal);   // kutu x 10
            AddEntry(GoalKind.Stone, stone);
            AddEntry(GoalKind.Vase, vase);
        }

        private void AddEntry(GoalKind kind, int total)
        {
            if (total <= 0) return;                 // seviyede yoksa panelde de yok
            var entry = new GoalEntry(kind, total);
            _entries[kind] = entry;
            _ordered.Add(entry);
        }

        /// <summary>
        /// Hasar KABUL edildiğinde çağrılır. Kadeh sayacı burada azalır.
        /// [IMPL] Sayaç, kutunun **gerçekten uyguladığı** miktarı okur (`LastCollectedChalices`);
        /// `info.Amount`'u KULLANMAZ. Aksi halde iki ayrı clamp oluşur: 3 kadehi kalmış bir kutuya
        /// 8 komşu küplü blast gelirse kutu 3, sayaç 8 düşürür → 5 hayalet kadeh.
        /// Kapıyı kıran hasarda `LastCollectedChalices == 0`'dır, dolayısıyla kadeh toplanmaz
        /// (`[SPEC]` "Destroying the door moves it to the next phase").
        /// </summary>
        public void OnObstacleDamaged(ObstacleItem obstacle, in DamageInfo info)
        {
            if (!(obstacle is ChaliceBoxObstacle box)) return;

            // [SPEC] "Each point of damage collects 1 chalice."
            int collected = box.LastCollectedChalices;
            if (collected <= 0) return;
            Decrease(GoalKind.Chalice, collected);
        }

        /// <summary>Engel tamamen yok olduğunda çağrılır. Vase/Stone sayacı burada azalır.</summary>
        public void OnObstacleCleared(ObstacleItem obstacle)
        {
            if (obstacle.GoalKind == GoalKind.Chalice) return;  // kadeh zaten hasar başına sayıldı
            Decrease(obstacle.GoalKind, 1);
        }

        private void Decrease(GoalKind kind, int amount)
        {
            if (!_entries.TryGetValue(kind, out GoalEntry entry)) return;
            entry.Decrease(amount);
            GoalChanged?.Invoke(kind, entry.Remaining);
            if (AllCleared) AllGoalsCleared?.Invoke();
        }
    }
}

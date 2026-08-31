// Assets/_Project/Scripts/Gameplay/BlastResolver.cs
using System.Collections.Generic;
using BlastGame.Board;
using BlastGame.Items;
using UnityEngine;

namespace BlastGame.Gameplay
{
    /// <summary>
    /// Küp gruplarının yok edilmesi + hasarın doğru engellere doğru miktarla dağıtılması.
    /// SourceId üretiminin tek sahibi burasıdır.
    /// </summary>
    public sealed class BlastResolver
    {
        private static readonly GridPosition[] Neighbours =
        {
            new GridPosition( 1,  0), new GridPosition(-1,  0),
            new GridPosition( 0,  1), new GridPosition( 0, -1)
        };

        private readonly BoardModel _board;
        private readonly GoalTracker _goals;
        private int _sourceCounter;

        // Engel başına biriktirilen komşu/etkilenen hücre sayacı (allocate etmemek için alan).
        private readonly Dictionary<ObstacleItem, HashSet<GridPosition>> _accum
            = new Dictionary<ObstacleItem, HashSet<GridPosition>>();

        public BlastResolver(BoardModel board, GoalTracker goals)
        {
            _board = board;
            _goals = goals;
            // VFX bağımlılığı YOKTUR: item'ler kendi `PlayDestroyVfx()`'lerini oynatır ve o
            // çağrılar `VfxService.InstanceOrNull?.` ile null-güvenlidir (Bölüm 4.5).
        }

        /// <summary>Her yeni blast/patlama olayı için benzersiz kimlik.</summary>
        public int NextSourceId() => ++_sourceCounter;

        // ------------------------------------------------------------ KÜP GRUBU (AdjacentBlast)

        /// <summary>
        /// Küp grubunu yok eder ve gruba 4-komşu olan engellere AdjacentBlast hasarı dağıtır.
        /// [SPEC] Vase/ChaliceBox: "Takes damage from an adjacent blast"
        /// [SPEC] Stone: "Takes damage only from a special item explosion"  -> Stone reddeder.
        /// destroyCubes=false ise küpler ÇAĞIRAN tarafından (gather animasyonu) yok edilir.
        /// </summary>
        public void ResolveCubeBlast(IReadOnlyList<CubeItem> group, bool destroyCubes)
        {
            int sourceId = NextSourceId();
            _accum.Clear();

            // 1) Komşu engelleri topla (küpler HÂLÂ board'dayken hesaplanır).
            for (int i = 0; i < group.Count; i++)
            {
                GridPosition c = group[i].Position;
                for (int n = 0; n < Neighbours.Length; n++)
                {
                    var np = new GridPosition(c.X + Neighbours[n].X, c.Y + Neighbours[n].Y);
                    if (!_board.IsInside(np)) continue;
                    if (!(_board[np] is ObstacleItem obstacle)) continue;

                    if (!_accum.TryGetValue(obstacle, out HashSet<GridPosition> cells))
                    {
                        cells = new HashSet<GridPosition>();
                        _accum[obstacle] = cells;
                    }
                    cells.Add(c);   // KOMŞU KÜPÜN hücresi -> "number of adjacent cubes"
                }
            }

            // 2) Küpleri yok et.
            for (int i = 0; i < group.Count; i++)
            {
                CubeItem cube = group[i];
                _board.Clear(cube.Position);
                if (!destroyCubes) continue;
                cube.PlayDestroyVfx();
                Object.Destroy(cube.gameObject);
            }

            // 3) Hasarı dağıt: her engel TEK bir DamageInfo alır (aynı sourceId, birikmiş Amount).
            foreach (KeyValuePair<ObstacleItem, HashSet<GridPosition>> kv in _accum)
                Dispatch(kv.Key, new DamageInfo(DamageSourceType.AdjacentBlast, kv.Value.Count, sourceId));

            _accum.Clear();
        }

        // ------------------------------------------------- PATLAMA ETKİ ALANI (SpecialExplosion)

        /// <summary>
        /// Patlamanın DOKUNDUĞU tek bir hücreyi çözer. ExplosionResolver.Detonate hücre hücre çağırır.
        /// Özel itemler bu metoda GELMEZ (zincir kuyruğuna gider), sadece küp/engel gelir.
        /// </summary>
        public void ApplyExplosionHit(GridPosition cell, int sourceId)
        {
            GridItem item = _board[cell];
            if (item == null) return;

            if (item is CubeItem cube)
            {
                _board.Clear(cell);
                cube.PlayDestroyVfx();
                Object.Destroy(cube.gameObject);
                return;
            }

            if (item is ObstacleItem obstacle)
            {
                // ChaliceBox 2x2: aynı patlamanın 2..4 hücresi de dolaba düşebilir. Her dokunuş
                // AYRI 1 birim hasardır ("damage equal to the number of affected cells") ama
                // Vase için SourceId koruması ikinciyi reddedecektir.
                Dispatch(obstacle, new DamageInfo(DamageSourceType.SpecialExplosion, 1, sourceId));
            }
        }

        // ------------------------------------------------------------------------ ortak dağıtım

        private void Dispatch(ObstacleItem obstacle, in DamageInfo info)
        {
            if (obstacle == null || obstacle.IsDestroyed) return;
            if (info.Amount <= 0) return;

            // TryTakeDamage FALSE ise: kaynak işlemiyor / aynı blast tekrarı / zaten ölü.
            if (!obstacle.TryTakeDamage(info)) return;

            _goals.OnObstacleDamaged(obstacle, info);

            if (obstacle.IsDestroyed)
            {
                foreach (GridPosition p in obstacle.OccupiedCells) _board.Clear(p);
                obstacle.PlayDestroyVfx();
                _goals.OnObstacleCleared(obstacle);
                Object.Destroy(obstacle.gameObject, obstacle.DestroyVfxDelay);
            }
        }
    }
}

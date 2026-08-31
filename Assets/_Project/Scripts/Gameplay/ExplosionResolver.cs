// Assets/_Project/Scripts/Gameplay/ExplosionResolver.cs  (yardımcı tipler)

using System.Collections;
using System.Collections.Generic;
using BlastGame.Board;
using BlastGame.Config;
using BlastGame.Items;
using BlastGame.Vfx;
using UnityEngine;

namespace BlastGame.Gameplay
{
    /// <summary>Patlamanın DOKUNDUĞU tek bir hücre + o hücreye ne zaman dokunduğu.</summary>
    public readonly struct CellHit
    {
        public readonly GridPosition Cell;
        public readonly float Delay;   // saniye, patlamanın t=0 anına göre
        public CellHit(GridPosition cell, float delay) { Cell = cell; Delay = delay; }
    }

    /// <summary>Uçan roket yarısı üreten bir hat (VFX için).</summary>
    public readonly struct RocketBeam
    {
        public readonly GridPosition Origin;
        public readonly RocketOrientation Orientation;
        public RocketBeam(GridPosition origin, RocketOrientation orientation)
        { Origin = origin; Orientation = orientation; }
    }

    public enum ExplosionVisual
    {
        SingleRocket,
        SingleTnt,
        RocketRocketCombo,
        TntTntCombo,
        TntRocketCombo
    }

    /// <summary>Bir patlamanın tam tanımı. Kural (Cells) ve görsel (Beams/Visual) burada birleşir.</summary>
    public sealed class ExplosionShape
    {
        public GridPosition Center { get; }
        public ExplosionVisual Visual { get; }
        public IReadOnlyList<CellHit> Hits { get; }        // Delay'e göre ARTAN sıralı
        public IReadOnlyList<RocketBeam> Beams { get; }    // boş olabilir (saf TNT patlamaları)
        public HashSet<GridPosition> Cells { get; }        // Hits'in hücre kümesi (saf sonuç)
        public float Duration { get; }

        public ExplosionShape(GridPosition center, ExplosionVisual visual,
                              List<CellHit> hits, List<RocketBeam> beams)
        {
            Center = center;
            Visual = visual;
            hits.Sort((a, b) => a.Delay.CompareTo(b.Delay));
            Hits = hits;
            Beams = beams;
            Cells = new HashSet<GridPosition>();
            float max = 0f;
            for (int i = 0; i < hits.Count; i++)
            {
                Cells.Add(hits[i].Cell);
                if (hits[i].Delay > max) max = hits[i].Delay;
            }
            Duration = max;
        }
    }
}

// Assets/_Project/Scripts/Gameplay/ExplosionResolver.cs

namespace BlastGame.Gameplay
{
    /// <summary>
    /// Tüm patlama şekillerini üretir (saf geometri) ve zincirle birlikte uygular.
    /// PUBLIC API:
    ///   RocketCells / TntCells / RocketRocketComboCells / TntTntComboCells / TntRocketComboCells
    ///       -> saf HashSet&lt;GridPosition&gt;, test edilebilir
    ///   BuildSingleShape(SpecialItem, GridPosition)     -> tekil patlama şekli
    ///   BuildComboShape(ComboType, GridPosition)        -> combo patlama şekli
    ///   Detonate(ExplosionShape, BlastResolver)         -> zincirli uygulama (coroutine)
    /// </summary>
    public sealed class ExplosionResolver
    {
        private readonly BoardModel _board;
        private readonly GameConfig _config;
        private readonly AnimationConfig _anim;
        private readonly VfxService _vfx;

        public ExplosionResolver(BoardModel board, GameConfig config, AnimationConfig anim, VfxService vfx)
        {
            _board = board;
            _config = config;
            _anim = anim;
            _vfx = vfx;
        }

        // ================================================================ SAF ŞEKİL FONKSİYONLARI

        /// <summary>[SPEC] Roket: bulunduğu satırın/sütununun TAMAMI.</summary>
        public HashSet<GridPosition> RocketCells(GridPosition center, RocketOrientation orientation)
        {
            var set = new HashSet<GridPosition>();
            if (orientation == RocketOrientation.Horizontal)
            {
                for (int x = 0; x < _board.Width; x++)
                    set.Add(new GridPosition(x, center.Y));
            }
            else
            {
                for (int y = 0; y < _board.Height; y++)
                    set.Add(new GridPosition(center.X, y));
            }
            return set;
        }

        /// <summary>[SPEC] "TNTs explode in a 5x5 area." -> yarıçap 2.</summary>
        public HashSet<GridPosition> TntCells(GridPosition center)
            => SquareCells(center, _config.TntExplosionRadius);          // 2

        /// <summary>[SPEC] "2 perpendicular rockets in a + shape." -> tam satır + tam sütun.</summary>
        public HashSet<GridPosition> RocketRocketComboCells(GridPosition center)
        {
            var set = RocketCells(center, RocketOrientation.Horizontal);
            set.UnionWith(RocketCells(center, RocketOrientation.Vertical));
            return set;
        }

        /// <summary>[SPEC] "explodes in a 7x7 area." -> yarıçap 3.</summary>
        public HashSet<GridPosition> TntTntComboCells(GridPosition center)
            => SquareCells(center, _config.TntComboExplosionRadius);     // 3

        /// <summary>
        /// [SPEC] "3x3 array of exploding rockets in a + shape."
        /// [IMG] p3_tnt_rocket_combo.png: 12 uçan parça = 6 roket = 3 yatay + 3 dikey.
        /// Board dışına taşan hat KIRPILIR (kaydırılmaz).
        /// </summary>
        public HashSet<GridPosition> TntRocketComboCells(GridPosition center)
        {
            var set = new HashSet<GridPosition>();
            int span = _config.TntRocketArmSpan;                          // 1
            for (int dy = -span; dy <= span; dy++)
            {
                int y = center.Y + dy;
                if (y < 0 || y >= _board.Height) continue;                // hat yok
                for (int x = 0; x < _board.Width; x++) set.Add(new GridPosition(x, y));
            }
            for (int dx = -span; dx <= span; dx++)
            {
                int x = center.X + dx;
                if (x < 0 || x >= _board.Width) continue;                 // hat yok
                for (int y = 0; y < _board.Height; y++) set.Add(new GridPosition(x, y));
            }
            return set;
        }

        private HashSet<GridPosition> SquareCells(GridPosition center, int radius)
        {
            var set = new HashSet<GridPosition>();
            int xMin = Mathf.Max(0, center.X - radius);
            int xMax = Mathf.Min(_board.Width - 1, center.X + radius);
            int yMin = Mathf.Max(0, center.Y - radius);
            int yMax = Mathf.Min(_board.Height - 1, center.Y + radius);
            for (int y = yMin; y <= yMax; y++)
                for (int x = xMin; x <= xMax; x++)
                    set.Add(new GridPosition(x, y));
            return set;
        }

        // ================================================================ ŞEKİL (hit + beam) İNŞASI

        public ExplosionShape BuildSingleShape(SpecialItem item, GridPosition center)
        {
            if (item is RocketItem rocket)
                return BuildRocketShape(center, rocket.Orientation, ExplosionVisual.SingleRocket);

            return BuildRadialShape(center, TntCells(center), ExplosionVisual.SingleTnt);
        }

        public ExplosionShape BuildComboShape(ComboType type, GridPosition center)
        {
            switch (type)
            {
                case ComboType.RocketRocket:
                {
                    var hits = new List<CellHit>();
                    var beams = new List<RocketBeam>();
                    AddRocketLine(hits, beams, center, RocketOrientation.Horizontal);
                    AddRocketLine(hits, beams, center, RocketOrientation.Vertical);
                    return Dedupe(center, ExplosionVisual.RocketRocketCombo, hits, beams);
                }
                case ComboType.TntTnt:
                    return BuildRadialShape(center, TntTntComboCells(center), ExplosionVisual.TntTntCombo);

                case ComboType.TntRocket:
                {
                    var hits = new List<CellHit>();
                    var beams = new List<RocketBeam>();
                    int span = _config.TntRocketArmSpan;
                    for (int dy = -span; dy <= span; dy++)
                    {
                        int y = center.Y + dy;
                        if (y < 0 || y >= _board.Height) continue;
                        AddRocketLine(hits, beams, new GridPosition(center.X, y), RocketOrientation.Horizontal);
                    }
                    for (int dx = -span; dx <= span; dx++)
                    {
                        int x = center.X + dx;
                        if (x < 0 || x >= _board.Width) continue;
                        AddRocketLine(hits, beams, new GridPosition(x, center.Y), RocketOrientation.Vertical);
                    }
                    return Dedupe(center, ExplosionVisual.TntRocketCombo, hits, beams);
                }
                default:
                    return BuildRadialShape(center, new HashSet<GridPosition>(), ExplosionVisual.SingleTnt);
            }
        }

        private ExplosionShape BuildRocketShape(GridPosition center, RocketOrientation o, ExplosionVisual v)
        {
            var hits = new List<CellHit>();
            var beams = new List<RocketBeam>();
            AddRocketLine(hits, beams, center, o);
            return Dedupe(center, v, hits, beams);
        }

        /// <summary>
        /// [SPEC] "damaging cells one by one as they pass over them."
        /// Her hücrenin gecikmesi = merkeze uzaklık / AnimationConfig.RocketSpeedCellsPerSecond.
        /// </summary>
        private void AddRocketLine(List<CellHit> hits, List<RocketBeam> beams,
                                   GridPosition origin, RocketOrientation orientation)
        {
            // TEK kaynak: VFX'teki uçan parça ile AYNI hız (Bölüm 20.7.2). İki ayrı hız olsaydı
            // parça, hasarın önünden ya da arkasından giderdi ve `[SPEC]` "damaging cells one by
            // one as they pass over them" görsel olarak tutmazdı.
            float speed = Mathf.Max(0.01f, _anim.RocketSpeedCellsPerSecond);   // hücre/saniye
            beams.Add(new RocketBeam(origin, orientation));

            if (orientation == RocketOrientation.Horizontal)
            {
                for (int x = 0; x < _board.Width; x++)
                    hits.Add(new CellHit(new GridPosition(x, origin.Y), Mathf.Abs(x - origin.X) / speed));
            }
            else
            {
                for (int y = 0; y < _board.Height; y++)
                    hits.Add(new CellHit(new GridPosition(origin.X, y), Mathf.Abs(y - origin.Y) / speed));
            }
        }

        private ExplosionShape BuildRadialShape(GridPosition center, HashSet<GridPosition> cells, ExplosionVisual v)
        {
            var hits = new List<CellHit>(cells.Count);
            foreach (GridPosition p in cells) hits.Add(new CellHit(p, 0f)); // TNT: eşzamanlı
            return new ExplosionShape(center, v, hits, new List<RocketBeam>());
        }

        /// <summary>Aynı hücreye birden çok hat dokunduysa EN KÜÇÜK delay'i tut.</summary>
        private static ExplosionShape Dedupe(GridPosition center, ExplosionVisual v,
                                             List<CellHit> hits, List<RocketBeam> beams)
        {
            var best = new Dictionary<GridPosition, float>(hits.Count);
            for (int i = 0; i < hits.Count; i++)
            {
                CellHit h = hits[i];
                if (!best.TryGetValue(h.Cell, out float cur) || h.Delay < cur)
                    best[h.Cell] = h.Delay;
            }
            var merged = new List<CellHit>(best.Count);
            foreach (var kv in best) merged.Add(new CellHit(kv.Key, kv.Value));
            return new ExplosionShape(center, v, merged, beams);
        }

        // ================================================================ ZİNCİRLİ UYGULAMA

        /// <summary>
        /// [SPEC] "Special items will explode when tapped or get damaged by another special item."
        /// Kök patlamayı uygular; etki alanına giren BAŞKA özel itemleri kuyruğa alır ve tekil
        /// patlamalarını çalıştırır. Aynı item asla iki kez patlamaz.
        /// </summary>
        public IEnumerator Detonate(ExplosionShape root, BlastResolver blast, IReadOnlyList<SpecialItem> consumedRoots)
        {
            var alreadyExploded = new HashSet<int>();
            if (consumedRoots != null)
                for (int i = 0; i < consumedRoots.Count; i++)
                    if (consumedRoots[i] != null) alreadyExploded.Add(consumedRoots[i].ItemId);

            var queue = new Queue<ExplosionShape>();
            queue.Enqueue(root);

            while (queue.Count > 0)
            {
                ExplosionShape shape = queue.Dequeue();
                int sourceId = blast.NextSourceId();          // her halka AYRI blast sayılır (16.3)

                _vfx?.PlayExplosion(shape);                   // ışın/parça/partikül; kural etkilemez

                // Hücreleri "one by one" işle: Hits zaten delay'e göre sıralı.
                float elapsed = 0f;
                int index = 0;
                var nextWave = new List<SpecialItem>();

                while (index < shape.Hits.Count)
                {
                    while (index < shape.Hits.Count && shape.Hits[index].Delay <= elapsed + 1e-4f)
                    {
                        GridPosition cell = shape.Hits[index].Cell;
                        index++;

                        GridItem occupant = _board[cell];
                        if (occupant == null) continue;

                        if (occupant is SpecialItem si)
                        {
                            // Zincir: patlamamışsa kuyruğa al.
                            if (si.IsConsumed || !alreadyExploded.Add(si.ItemId)) continue;
                            si.MarkConsumed();
                            _board.Clear(cell);
                            nextWave.Add(si);
                            continue;
                        }

                        // Küp / engel: hasar uygula (16.2).
                        blast.ApplyExplosionHit(cell, sourceId);
                    }

                    if (index >= shape.Hits.Count) break;
                    elapsed += Time.deltaTime;
                    yield return null;
                }

                if (nextWave.Count > 0 && _anim.ChainStepDelay > 0f)
                    yield return new WaitForSeconds(_anim.ChainStepDelay);

                for (int i = 0; i < nextWave.Count; i++)
                {
                    SpecialItem si = nextWave[i];
                    GridPosition at = si.Position;
                    queue.Enqueue(BuildSingleShape(si, at));   // ZİNCİRDE TEKİL patlama, combo DEĞİL
                    si.PlayDestroyVfx();
                    Object.Destroy(si.gameObject);
                }
            }
        }
    }
}

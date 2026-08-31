// Assets/_Project/Scripts/Gameplay/ComboResolver.cs  (aynı dosya, dosyanın en üstü)

using System.Collections;
using System.Collections.Generic;
using BlastGame.Board;
using BlastGame.Config;
using BlastGame.Items;
using BlastGame.Vfx;
using UnityEngine;

namespace BlastGame.Gameplay
{
    /// <summary>
    /// [SPEC] "If the combo is made up only of rockets, it is a Rocket-Rocket combo."
    /// [SPEC] "If the combo is made up of at least 2 TNTs, it is a TNT-TNT combo, which explodes
    /// in a 7x7 area."
    /// [SPEC] "If the combo includes 1 TNT and 1 or more rockets, it is a TNT-Rocket combo."
    /// `None` = combo yok; tıklanan tek özel item kendi tekil patlamasını yapar.
    /// </summary>
    public enum ComboType
    {
        None = 0,
        RocketRocket = 1,
        TntTnt = 2,
        TntRocket = 3
    }
}

// Assets/_Project/Scripts/Gameplay/ComboResolver.cs

namespace BlastGame.Gameplay
{
    /// <summary>Bir combo çözümünün sonucu: tip + üyeler + merkez.</summary>
    public readonly struct ComboResult
    {
        public readonly ComboType Type;
        public readonly GridPosition Center;
        public readonly IReadOnlyList<SpecialItem> Members;

        public ComboResult(ComboType type, GridPosition center, IReadOnlyList<SpecialItem> members)
        {
            Type = type;
            Center = center;
            Members = members;
        }

        public bool IsCombo => Type != ComboType.None;
        public int MemberCount => Members == null ? 0 : Members.Count;
    }

    /// <summary>
    /// Tıklanan özel item'ın BİTİŞİK özel item grubunu bulur ve combo tipini belirler.
    /// [SPEC] "Adjacent special item groups create a combo explosion when tapped."
    /// </summary>
    public sealed class ComboResolver
    {
        private static readonly GridPosition[] Neighbours =
        {
            new GridPosition( 1,  0),
            new GridPosition(-1,  0),
            new GridPosition( 0,  1),
            new GridPosition( 0, -1)
        };

        private readonly BoardModel _board;
        private readonly BoardCoordinateMapper _mapper;
        private readonly AnimationConfig _anim;
        private readonly GameConfig _config;

        // Tekrar tekrar allocate etmemek için yeniden kullanılan tamponlar.
        private readonly List<SpecialItem> _members = new List<SpecialItem>(32);
        private readonly HashSet<GridPosition> _visited = new HashSet<GridPosition>();
        private readonly Queue<GridPosition> _frontier = new Queue<GridPosition>();

        public ComboResolver(BoardModel board,
                             BoardCoordinateMapper mapper,
                             AnimationConfig anim,
                             GameConfig config)
        {
            _board = board;
            _mapper = mapper;
            _anim = anim;
            _config = config;
        }

        /// <summary>
        /// Tıklanan hücreden başlayarak bitişik özel item grubunu bulur ve tipini tayin eder.
        /// Tıklanan hücrede özel item yoksa Type == None ve MemberCount == 0 döner.
        /// </summary>
        public ComboResult Resolve(GridPosition tapped)
        {
            _members.Clear();
            _visited.Clear();
            _frontier.Clear();

            if (!_board.IsInside(tapped) || !(_board[tapped] is SpecialItem root))
                return new ComboResult(ComboType.None, tapped, System.Array.Empty<SpecialItem>());

            // --- 4-komşuluk flood-fill: tür/renk fark etmez, hepsi "özel item" ---
            _visited.Add(tapped);
            _frontier.Enqueue(tapped);
            while (_frontier.Count > 0)
            {
                GridPosition p = _frontier.Dequeue();
                _members.Add((SpecialItem)_board[p]);

                for (int i = 0; i < Neighbours.Length; i++)
                {
                    var n = new GridPosition(p.X + Neighbours[i].X, p.Y + Neighbours[i].Y);
                    if (!_board.IsInside(n) || _visited.Contains(n)) continue;
                    if (!(_board[n] is SpecialItem)) continue;   // küp/engel/boş grubu keser
                    _visited.Add(n);
                    _frontier.Enqueue(n);
                }
            }

            var snapshot = _members.ToArray();

            // Grup boyutu 1 -> combo yok; çağıran tarafta TEKİL patlama çalışır.
            if (snapshot.Length < 2)
                return new ComboResult(ComboType.None, tapped, snapshot);

            return new ComboResult(Classify(snapshot), tapped, snapshot);
        }

        /// <summary>
        /// Combo tipini dokümandaki üç cümlenin kapsam sırasına göre belirler.
        /// 1) "at least 2 TNTs"            -> TntTnt
        /// 2) "1 TNT and 1 or more rockets"-> TntRocket
        /// 3) "only of rockets"            -> RocketRocket
        /// </summary>
        public static ComboType Classify(IReadOnlyList<SpecialItem> members)
        {
            int tntCount = 0;
            int rocketCount = 0;
            for (int i = 0; i < members.Count; i++)
            {
                if (members[i].Kind == SpecialItemKind.Tnt) tntCount++;
                else if (members[i].Kind == SpecialItemKind.Rocket) rocketCount++;
            }

            if (members.Count < 2) return ComboType.None;
            if (tntCount >= 2) return ComboType.TntTnt;                      // [SPEC] "at least 2 TNTs"
            if (tntCount == 1 && rocketCount >= 1) return ComboType.TntRocket; // [SPEC] "1 TNT and 1 or more rockets"
            return ComboType.RocketRocket;                                   // [SPEC] "only of rockets"
        }

        /// <summary>
        /// [SPEC] "All special items should animate to the tapped cell and explode as a single combo"
        /// Tüm üyeler tıklanan hücreye uçar, board'dan sökülür, görselleri yok edilir.
        /// Merkezdeki üye de dahil (o da sökülür; combo patlaması onun yerine geçer).
        /// </summary>
        public IEnumerator PlayComboGather(ComboResult combo)
        {
            var members = combo.Members;
            int n = members.Count;
            if (n == 0) yield break;

            Vector3 targetWorld = _mapper.CellToWorld(combo.Center);
            float dur = _anim.ComboGatherBaseDuration;    // [IMPL] 0.32 sn
            float stagger = _anim.ComboGatherStagger; // [IMPL] 0.030 sn
            float endScale = _anim.ComboGatherEndScale; // [IMPL] 1.15 (küpler kadar küçülmez)

            var starts = new Vector3[n];
            var delay = new float[n];
            for (int i = 0; i < n; i++)
            {
                SpecialItem m = members[i];
                starts[i] = m.transform.position;
                m.ApplySortingBoost(_config.GatherSortingBoost);
                m.MarkConsumed();          // artık zincirde tekrar patlamaz
                _board.Clear(m.Position);  // board'dan hemen sök: gravity yanlış hesaplamasın

                // Merkezden uzak olan biraz daha erken kalksın.
                float dist = Vector3.Distance(starts[i], targetWorld);
                delay[i] = Mathf.Max(0f, (n - 1) * stagger - dist * stagger);
            }

            float total = dur + stagger * (n - 1);
            float t = 0f;
            while (t < total)
            {
                t += Time.deltaTime;
                for (int i = 0; i < n; i++)
                {
                    SpecialItem m = members[i];
                    if (m == null) continue;
                    float k = Mathf.Clamp01((t - delay[i]) / dur);
                    float e = EaseInCubic(k);
                    m.transform.position = Vector3.LerpUnclamped(starts[i], targetWorld, e);
                    m.transform.localScale = Vector3.one * Mathf.Lerp(1f, endScale, e);
                    m.transform.Rotate(0f, 0f, _anim.ComboGatherSpinDegPerSec * Time.deltaTime);
                }
                yield return null;
            }

            // Toplanma bitti: görselleri kaldır. Patlama TEK ve birleşiktir.
            // [SPEC] "Individual explosions of special items are ignored."
            for (int i = 0; i < n; i++)
            {
                SpecialItem m = members[i];
                if (m == null) continue;
                m.transform.position = targetWorld;
                _board.Clear(m.Position);
                Object.Destroy(m.gameObject);
            }

            VfxService.InstanceOrNull?.PlayComboCharge(targetWorld, combo.Type);
        }

        private static float EaseInCubic(float x) => x * x * x;
    }
}

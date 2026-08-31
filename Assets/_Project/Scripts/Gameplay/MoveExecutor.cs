using System.Collections;
using System.Collections.Generic;
using BlastGame.Board;
using BlastGame.Items;
using UnityEngine;

namespace BlastGame.Gameplay
{
    public enum TapKind { Invalid, CubeGroup, Special }
}


namespace BlastGame.Gameplay
{
    /// <summary>
    /// Bir hamlenin TEK giriş noktası. Girdi kilidini, hamle düşümünü, patlama zincirini,
    /// gravity/refill'i, hint tazelemeyi ve kazanma/kaybetme değerlendirmesini sıraya koyar.
    /// </summary>
    public sealed class MoveExecutor
    {
        private readonly BoardModel     _board;
        private readonly MatchFinder    _matchFinder;
        private readonly HintService    _hintService;
        private readonly BlastResolver  _blastResolver;
        private readonly ComboResolver  _comboResolver;
        private readonly ExplosionResolver _explosionResolver;
        private readonly SpecialItemFactory _specialFactory;
        private readonly GravitySystem  _gravity;
        private readonly CubeSpawner    _spawner;
        private readonly GoalTracker    _goalTracker;
        private readonly LevelSession   _session;

        private readonly List<GridPosition> _groupBuffer = new List<GridPosition>(64);
        private readonly List<CubeItem>     _group       = new List<CubeItem>(64);

        // SourceId sayacı BlastResolver'dadır (Bölüm 16.2); burada ikinci bir sayaç TUTULMAZ.

        public bool IsBusy { get; private set; }

        public MoveExecutor(BoardModel board, MatchFinder matchFinder, HintService hintService,
                            BlastResolver blastResolver, ComboResolver comboResolver,
                            ExplosionResolver explosionResolver, SpecialItemFactory specialFactory,
                            GravitySystem gravity, CubeSpawner spawner, GoalTracker goalTracker,
                            LevelSession session)
        {
            _board = board;
            _matchFinder = matchFinder;
            _hintService = hintService;
            _blastResolver = blastResolver;
            _comboResolver = comboResolver;
            _explosionResolver = explosionResolver;
            _specialFactory = specialFactory;
            _gravity = gravity;
            _spawner = spawner;
            _goalTracker = goalTracker;
            _session = session;
        }

        /// <summary>Tek sayaca yönlendirir (Bölüm 16.2).</summary>
        public int NextSourceId() => _blastResolver.NextSourceId();

        public IEnumerator ResolveTap(GridPosition tapped)
        {
            // --- 1. Girdi kilidi ---
            if (IsBusy) yield break;
            IsBusy = true;

            // --- 2. Sınıflandır ---
            TapKind kind = Classify(tapped);
            if (kind == TapKind.Invalid)
            {
                IsBusy = false;          // hamle HARCANMAZ
                yield break;
            }

            // --- 3. Hamleyi harca + UI ---
            // [SPEC] "A move is spent after a valid tap operation."
            _session.SpendMove();        // MovesChanged event'i MoveCounterView'i günceller

            // --- 4-6. İlk çözüm: blast / özel item üretimi / combo ---
            if (kind == TapKind.CubeGroup)
            {
                // `_groupBuffer` Classify() içinde dolduruldu; hücreleri küp referansına çevir.
                _group.Clear();
                for (int i = 0; i < _groupBuffer.Count; i++)
                    _group.Add((CubeItem)_board[_groupBuffer[i]]);

                SpecialItemKind spawnKind = _specialFactory.DecideKind(_group.Count);

                if (spawnKind == SpecialItemKind.None)
                {
                    // 2-3'lük grup: yerinde patlar, özel item DOĞMAZ.
                    // Komşu engellere AdjacentBlast hasarını da bu çağrı dağıtır (Bölüm 16.5).
                    _blastResolver.ResolveCubeBlast(_group, destroyCubes: true);
                }
                else
                {
                    // [SPEC] "When the blasted cube group count is greater than or equal to 4,
                    //         cubes need to animate to the clicked cell and create a Special Item."
                    // Önce hasar + model temizliği (küpler HÂLÂ sahnede, animasyon için gerekli),
                    // sonra toplanma animasyonu ve TIKLANAN HÜCREDE üretim.
                    _blastResolver.ResolveCubeBlast(_group, destroyCubes: false);
                    yield return _specialFactory.CreateFromBlast(_group, tapped, spawnKind, null);
                    // [SPEC] "Special items will be created at the location of the tapped cube."
                    // [IMPL] Yeni doğan item BU hamlede patlamaz (Bölüm 13.4).
                }
            }
            else
            {
                ComboResult combo = _comboResolver.Resolve(tapped);

                if (combo.IsCombo)
                {
                    // [SPEC] "Adjacent special item groups create a combo explosion when tapped."
                    // [SPEC] "All special items should animate to the tapped cell and explode as a single combo, centered at that cell, according to the type of the combo."
                    yield return _comboResolver.PlayComboGather(combo);
                    yield return _explosionResolver.Detonate(
                        _explosionResolver.BuildComboShape(combo.Type, tapped),
                        _blastResolver, combo.Members);
                }
                else
                {
                    // Tekil özel item: [SPEC] "Special items will explode when tapped or get damaged by another special item."
                    SpecialItem single = (SpecialItem)_board[tapped];
                    single.MarkConsumed();
                    _board.Clear(tapped);
                    ExplosionShape shape = _explosionResolver.BuildSingleShape(single, tapped);
                    single.PlayDestroyVfx();
                    Object.Destroy(single.gameObject);
                    yield return _explosionResolver.Detonate(
                        shape, _blastResolver, new[] { single });
                }
            }

            // --- 7-9. Yerleşme ---
            // [IMPL] Zincir (`[SPEC]` "or get damaged by another special item") `Detonate`'in
            // KENDİ kuyruğunda kapanır (Bölüm 15.8); burada ikinci bir zincir döngüsü YOKTUR.
            // Bu yüzden gravity + refill tek tur çalışır.
            yield return _gravity.ApplyAndAnimate();          // [SPEC] "only in the vertical direction"
            yield return _spawner.RefillAndAnimate();         // [SPEC] "New random cubes ... from atop the grid"

            // --- 10. Hint tazele (board artık oturdu) ---
            _hintService.Refresh();

            // --- 11. Kazanma / kaybetme değerlendirmesi (Bölüm 18) ---
            _session.Evaluate(_goalTracker);   // LevelWon veya LevelFailed event'ini yayınlayabilir

            // --- 12. Kilidi aç ---
            IsBusy = false;
        }

        private TapKind Classify(GridPosition p)
        {
            if (!_board.IsInside(p)) return TapKind.Invalid;

            GridItem item = _board[p];
            if (item == null) return TapKind.Invalid;          // boş hücre
            if (item is ObstacleItem) return TapKind.Invalid;  // engellere tıklanmaz

            if (item is SpecialItem) return TapKind.Special;   // tekil ya da combo: Resolver ayırır

            if (item is CubeItem)
            {
                int size = _matchFinder.FindGroup(p, _groupBuffer);
                return size >= MatchFinder.MinBlastSize ? TapKind.CubeGroup : TapKind.Invalid;
            }

            return TapKind.Invalid;
        }
    }
}

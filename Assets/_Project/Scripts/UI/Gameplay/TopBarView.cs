// Assets/_Project/Scripts/UI/Gameplay/TopBarView.cs
using System.Collections.Generic;
using BlastGame.Config;
using BlastGame.Gameplay;
using BlastGame.Items;
using BlastGame.Vfx;
using UnityEngine;
using UnityEngine.UI;

namespace BlastGame.UI
{
    /// <summary>
    /// [SPEC] "Obstacles are goals of levels. Users should clear all obstacles to win the level
    /// within a given move count."
    /// Üst HUD bandı: solda hedef paneli, sağda hamle sayacı.
    /// </summary>
    public sealed class TopBarView : MonoBehaviour
    {
        [Header("Goal paneli")]
        [SerializeField] private RectTransform _goalPanel;
        [SerializeField] private GoalEntryView _goalEntryPrefab;

        [Header("Move paneli")]
        [SerializeField] private MoveCounterView _moveCounter;

        private readonly Dictionary<GoalKind, GoalEntryView> _entries =
            new Dictionary<GoalKind, GoalEntryView>(3);

        private LevelSession _session;
        private GoalTracker _goals;

        /// <summary>
        /// Board kurulduktan ve `GoalTracker` saydıktan SONRA çağrılır (Bölüm 7.11 adım 6).
        /// </summary>
        public void Initialize(LevelSession session, GoalTracker goals,
                               ItemSpriteLibrary sprites, ITweenRunner tween, AnimationConfig config)
        {
            _session = session;
            _goals   = goals;

            _moveCounter.Initialize(tween, config);
            _moveCounter.SetMoves(session.MovesLeft, animate: false);

            BuildGoalEntries(goals, sprites, tween, config);

            _session.MovesChanged += HandleMovesChanged;
            _goals.GoalChanged    += HandleGoalChanged;
        }

        private void OnDestroy()
        {
            if (_session != null) _session.MovesChanged -= HandleMovesChanged;
            if (_goals   != null) _goals.GoalChanged    -= HandleGoalChanged;
        }

        /// <summary>
        /// [IMPL] Yalnız seviyede FİİLEN bulunan engel türleri için satır üretilir
        /// (Bölüm 19.4.2). Sıra deterministiktir: GoalTracker.Entries sırası.
        /// </summary>
        private void BuildGoalEntries(GoalTracker goals, ItemSpriteLibrary sprites,
                                      ITweenRunner tween, AnimationConfig config)
        {
            IReadOnlyList<GoalEntry> ordered = goals.Entries;
            List<RectTransform> rects = new List<RectTransform>(ordered.Count);

            for (int i = 0; i < ordered.Count; i++)
            {
                GoalEntry entry = ordered[i];
                // worldPositionStays: FALSE — UI'da true olursa ölçek/konum bozulur.
                GoalEntryView view = Instantiate(_goalEntryPrefab, _goalPanel, false);
                view.Initialize(tween, config, IconFor(entry.Kind, sprites));
                view.SetRemaining(entry.Remaining, animate: false);
                _entries[entry.Kind] = view;
                rects.Add((RectTransform)view.transform);
            }

            LayoutEntries(rects);
        }

        /// <summary>
        /// [IMG] p3_board_with_all_items.png: 3 hedefte üst satırda 2 ikon, alt satırda 3.'sü
        /// **ORTALANMIŞ** durur (L şeklinde sola yaslı DEĞİL).
        /// `GridLayoutGroup` eksik son satırı ortalayamaz — bu yüzden yerleşim elle hesaplanır.
        /// Ayrıca hücre boyu panele SIĞACAK şekilde seçilir (200x193 panel, 2 satır).
        /// </summary>
        private static void LayoutEntries(List<RectTransform> items)
        {
            int n = items.Count;
            if (n == 0) return;

            int[] rows = n <= 2 ? new[] { n } : new[] { 2, n - 2 };
            // Krem panel 241x152 (Bölüm 19.4.1). 3 hedefte 2 satır: 2*72 + 6 = 150 <= 152.
            float cell = n == 1 ? 132f : 72f;
            const float sx = 8f, sy = 6f;

            float totalH = rows.Length * cell + (rows.Length - 1) * sy;
            float y = totalH * 0.5f - cell * 0.5f;

            int idx = 0;
            foreach (int count in rows)
            {
                float totalW = count * cell + (count - 1) * sx;
                float x = -totalW * 0.5f + cell * 0.5f;
                for (int i = 0; i < count && idx < items.Count; i++)
                {
                    RectTransform rt = items[idx++];
                    rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
                    rt.sizeDelta = new Vector2(cell, cell);
                    rt.anchoredPosition = new Vector2(x, y);
                    rt.localScale = Vector3.one;
                    // Bölüm 19.4.3: punto hücre boyutundan TÜRETİLİR, prefab'da sabit değildir.
                    GoalEntryView v = rt.GetComponent<GoalEntryView>();
                    if (v != null) v.ApplyCellSize(cell);
                    x += cell + sx;
                }
                y -= cell + sy;
            }
        }

        /// <summary>Goal ikonları engelin kendi sprite'ıdır (Bölüm 3.8).</summary>
        private static Sprite IconFor(GoalKind kind, ItemSpriteLibrary sprites)
        {
            switch (kind)
            {
                case GoalKind.Vase:    return sprites.VaseIntact;   // vase_01.png
                case GoalKind.Stone:   return sprites.Stone;        // stone.png
                default:               return sprites.Chalice;      // Chalice.png
            }
        }

        private void HandleMovesChanged(int movesLeft)
            => _moveCounter.SetMoves(movesLeft, animate: true);

        private void HandleGoalChanged(GoalKind kind, int remaining)
        {
            if (_entries.TryGetValue(kind, out GoalEntryView view))
                view.SetRemaining(remaining, animate: true);
        }
    }
}

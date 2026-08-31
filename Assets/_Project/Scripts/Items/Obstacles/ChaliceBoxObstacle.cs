// Assets/_Project/Scripts/Items/Obstacles/ChaliceBoxObstacle.cs

using System.Collections;
using System.Collections.Generic;
using BlastGame.Board;
using BlastGame.Config;
using BlastGame.Vfx;
using UnityEngine;

namespace BlastGame.Items
{
    public enum ChaliceBoxPhase { Door, Chalice }

    /// <summary>
    /// 2x2 engel. İki fazlı.
    /// [SPEC] "It is a 2x2 item and it does not fall down to empty cells."
    /// </summary>
    public sealed class ChaliceBoxObstacle : ObstacleItem
    {
        [SerializeField] private ChaliceBoxView _view;

        private readonly GridPosition[] _cells = new GridPosition[4];
        private GameConfig _config;

        public ChaliceBoxPhase Phase { get; private set; } = ChaliceBoxPhase.Door;

        /// <summary>[SPEC] "Goal: Collect 10 chalices." -> kalan kadeh.</summary>
        public int ChalicesRemaining { get; private set; }

        /// <summary>
        /// Son `TryTakeDamage` çağrısında GERÇEKTEN toplanan kadeh sayısı.
        /// `GoalTracker` bunu okur — fazı kendisi tahmin ETMEZ (Bölüm 18.3).
        /// Kapıyı kıran hasarda **0**'dır: `[SPEC]` "Destroying the door moves it to the next
        /// phase" — geçiş hasarın sonucudur, artan hasarın taştığına dair bir cümle yoktur.
        /// </summary>
        public int LastCollectedChalices { get; private set; }
        public int ChalicesCollected => _config.ChaliceBoxGoal - ChalicesRemaining;

        /// <summary>Sol-alt hücre (cbBL). 2x2 blok buradan yukarı-sağa uzanır.</summary>
        public GridPosition Origin => _cells[0];

        public override bool CanFall => false;                  // [SPEC] "does not fall down"
        public override GoalKind GoalKind => GoalKind.Chalice;
        /// <summary>[SPEC] "It is a 2x2 item" — `GridItem.OccupiedCells` bunu kullanarak
        /// 4 hücreyi kendisi üretir; `OccupiedCells` override EDİLMEZ.</summary>
        public override Vector2Int Footprint => new Vector2Int(2, 2);
        public override float DestroyVfxDelay => 0.45f;

        public void Initialize(GameConfig config, ItemSpriteLibrary sprites)
        {
            _config = config;
            Phase = ChaliceBoxPhase.Door;
            _health = config.ChaliceBoxDoorHealth;              // [IMPL] 1
            ChalicesRemaining = config.ChaliceBoxGoal;          // [SPEC] 10
            _view.Initialize(sprites);
            _view.ShowDoor();
            _view.SetChaliceCount(ChalicesRemaining);
        }

        /// <summary>Sol-alt hücre verilir; 2x2 blok (bl, br, tl, tr) doldurulur.</summary>
        public void SetOrigin(GridPosition bottomLeft)
        {
            _cells[0] = bottomLeft;
            _cells[1] = new GridPosition(bottomLeft.X + 1, bottomLeft.Y);
            _cells[2] = new GridPosition(bottomLeft.X,     bottomLeft.Y + 1);
            _cells[3] = new GridPosition(bottomLeft.X + 1, bottomLeft.Y + 1);
        }

        public override void OnPlaced(BoardModel board, GridPosition p)
        {
            Position = _cells[0];                                // anchor = sol-alt (cbBL)
            // 2x2 kutu ALT satırını kullanır (Bölüm 7.6).
            SetSortingOrder(SortingOffsets.ForRow(board.Height, Position.Y, SortingOffsets.Obstacle));
            // Kapı/kadeh katmanı gövdenin ÜSTÜNDE kalmalı (Bölüm 7.6).
            if (_view != null) _view.RefreshOverlaySorting();
        }

        /// <summary>
        /// Door phase:    [SPEC] "Each damage source deals exactly 1 damage, regardless of how many
        ///                cells are hit."  -> Amount YOK SAYILIR, sabit 1; SourceId koruması şart.
        /// Chalice phase: [SPEC] "Special item explosions deal damage equal to the number of affected
        ///                cells. Adjacent blasts deal damage equal to the number of adjacent cubes."
        ///                -> Amount KULLANILIR. "Each point of damage collects 1 chalice."
        /// </summary>
        public override bool TryTakeDamage(in DamageInfo info)
        {
            if (IsDestroyed) return false;

            if (Phase == ChaliceBoxPhase.Door)
            {
                // Aynı patlamanın 2..4 hücresi dolaba düşse bile TEK hasar.
                if (!ConsumeSource(info.SourceId)) return false;

                LastCollectedChalices = 0;   // kapıyı kıran hasar KADEH TOPLAMAZ
                _health--;
                if (_health <= 0) EnterChalicePhase();
                return true;
            }

            // Chalice phase: Amount kadar kadeh toplanır. Aynı SourceId birden çok kez gelebilir
            // (SpecialExplosion hücre hücre gelir) -> BURADA SourceId engeli UYGULANMAZ, çünkü
            // kural açıkça "number of affected cells" der; her hücre 1 puandır.
            int points = Mathf.Max(1, info.Amount);
            int applied = Mathf.Min(points, ChalicesRemaining);
            if (applied <= 0) { LastCollectedChalices = 0; return false; }

            ChalicesRemaining -= applied;
            LastCollectedChalices = applied;   // GoalTracker'ın TEK doğruluk kaynağı
            _view.CollectChalices(applied, ChalicesRemaining);

            if (ChalicesRemaining <= 0)
            {
                _health = 0;                                    // kutu tamamen temizlendi
                ChalicesRemaining = 0;
            }
            return true;
        }

        private void EnterChalicePhase()
        {
            Phase = ChaliceBoxPhase.Chalice;
            _health = 1;                                        // kadeh fazında "canlı" kalır
            _view.PlayDoorBreak();                              // DoorParticles/chalice_box_door_particle_01..10
            _view.SetChaliceCount(ChalicesRemaining);
        }

        public override void PlayDestroyVfx() => _view.PlayBoxBreak(); // ChaliceBoxBodyParticles -> BaseParticles/chalice_box_particle_01..05
    }
}

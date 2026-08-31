// Assets/_Project/Scripts/Items/Obstacles/VaseObstacle.cs
using System.Collections.Generic;
using BlastGame.Board;
using BlastGame.Config;
using UnityEngine;
using BlastGame.Vfx;

namespace BlastGame.Items
{
    public sealed class VaseObstacle : ObstacleItem
    {
        [SerializeField] private Sprite _intactSprite;   // vase_01.png
        [SerializeField] private Sprite _crackedSprite;  // vase_02.png

        public override bool CanFall => true;                   // [SPEC] "Falls down to empty cells."
        public override GoalKind GoalKind => GoalKind.Vase;

        public void Initialize(GameConfig config, ItemSpriteLibrary sprites)
        {
            _health = config.VaseHealth;                        // 2  [SPEC]
            _intactSprite = sprites.VaseIntact;
            _crackedSprite = sprites.VaseCracked;
            RefreshSprite();
        }

        public override void OnPlaced(BoardModel board, GridPosition p)
        {
            Position = p;
            SetSortingOrder(SortingOffsets.ForRow(board.Height, p.Y, SortingLayerOffset));
        }

        /// <summary>
        /// [SPEC] "Takes damage from an adjacent blast, or from a special item explosion."
        /// [SPEC] "It takes no more than one damage from a single blast." -> SourceId koruması.
        /// Amount YOK SAYILIR: her kabul edilen hasar olayı tam olarak 1 sağlık düşürür.
        /// </summary>
        public override bool TryTakeDamage(in DamageInfo info)
        {
            if (IsDestroyed) return false;
            if (!ConsumeSource(info.SourceId)) return false;    // aynı blast ikinci kez -> RED

            _health--;
            RefreshSprite();
            VfxService.InstanceOrNull?.PlayVaseHit(transform.position, _health);
            return true;
        }

        private void RefreshSprite()
        {
            if (Renderer == null) return;
            Renderer.sprite = _health >= 2 ? _intactSprite : _crackedSprite;
        }

        public override void PlayDestroyVfx()
            => VfxService.InstanceOrNull?.PlayVaseBreak(transform.position);
    }
}

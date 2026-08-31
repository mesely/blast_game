// Assets/_Project/Scripts/Items/Obstacles/StoneObstacle.cs
using System.Collections.Generic;
using BlastGame.Board;
using BlastGame.Config;
using UnityEngine;
using BlastGame.Vfx;

namespace BlastGame.Items
{
    public sealed class StoneObstacle : ObstacleItem
    {
        public override bool CanFall => false;                 // [SPEC] "Does not fall down"
        public override GoalKind GoalKind => GoalKind.Stone;

        public void Initialize(GameConfig config, ItemSpriteLibrary sprites)
        {
            _health = config.StoneHealth;                      // 1  [SPEC]
            if (Renderer != null) Renderer.sprite = sprites.Stone;
        }

        public override void OnPlaced(BoardModel board, GridPosition p)
        {
            Position = p;
            SetSortingOrder(SortingOffsets.ForRow(board.Height, p.Y, SortingLayerOffset));
        }

        /// <summary>[SPEC] "Takes damage only from a special item explosion."</summary>
        public override bool TryTakeDamage(in DamageInfo info)
        {
            if (IsDestroyed) return false;
            if (info.SourceType != DamageSourceType.SpecialExplosion) return false;  // komşu blast -> RED
            if (!ConsumeSource(info.SourceId)) return false;

            _health--;                                          // 1 -> 0, tek hasarda ölür
            return true;
        }

        public override void PlayDestroyVfx()
            => VfxService.InstanceOrNull?.PlayStoneBreak(transform.position);
    }
}

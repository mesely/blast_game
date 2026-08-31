// Assets/_Project/Scripts/Items/Obstacles/ObstacleItem.cs
using System.Collections.Generic;
using BlastGame.Board;
using UnityEngine;

namespace BlastGame.Items
{
    public abstract class ObstacleItem : GridItem, IDamageable
    {
        // NOT: Ayrı bir `_renderer` alanı TANIMLANMAZ — `GridItem` zaten bir `SpriteRenderer`
        // tutar ve `Renderer` ile açar (Bölüm 8.3). İkinci alan, taban sınıfın alanını gölgeler
        // (CS0108) ve Inspector'da biri boş kalırsa sprite ya da sıralama uygulanmaz.
        protected int _health;
        protected int _lastSourceId = int.MinValue;

        public int Health => _health;
        public bool IsDestroyed => _health <= 0;
        public override bool IsObstacleGoal => true;
        public override bool BlocksFall => true;
        public override int  SortingLayerOffset => SortingOffsets.Obstacle;

        // NOT: `OccupiedCells` BURADA YENİDEN TANIMLANMAZ. `GridItem` onu `Footprint`'ten
        // türetir (Bölüm 8.3): 1x1 engeller için 1, ChaliceBox için 4 hücre döner.

        /// <summary>Goal panelinde hangi sayaca yazıldığı.</summary>
        public abstract GoalKind GoalKind { get; }

        /// <summary>Yok olma VFX'i bittikten sonra GameObject silinir.</summary>
        public virtual float DestroyVfxDelay => 0.30f;

        public abstract bool TryTakeDamage(in DamageInfo info);

        /// <summary>
        /// [SPEC] Vase: "It takes no more than one damage from a single blast."
        /// Aynı SourceId ikinci kez gelirse reddedilir.
        /// </summary>
        protected bool ConsumeSource(int sourceId)
        {
            if (_lastSourceId == sourceId) return false;
            _lastSourceId = sourceId;
            return true;
        }
    }

    /// <summary>Goal panelinde gruplanan hedef türü.</summary>
    public enum GoalKind { Vase, Stone, Chalice }
}

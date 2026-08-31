// Assets/_Project/Scripts/Items/Specials/SpecialItem.cs
using BlastGame.Board;
using BlastGame.Config;     // AnimationConfig
using BlastGame.Vfx;      // FallAnimator (Bölüm 12.4)
using UnityEngine;

namespace BlastGame.Items
{
    /// <summary>
    /// Roket ve TNT'nin ortak tabanı — TEK DOĞRU TANIM.
    /// [SPEC] "Special items will fall down to empty cells only in the vertical direction."
    /// [SPEC] "Special items will explode when tapped or get damaged by another special item."
    ///
    /// DİKKAT: `SpecialItem` `IDamageable` **DEĞİLDİR**. Özel item hasar almaz; hasar aldığında
    /// PATLAR. Patlama zinciri `ExplosionResolver` içinde `IsConsumed` bayrağıyla yönetilir
    /// (Bölüm 15.7) — `TryTakeDamage` yoluyla değil. Bu yüzden `BlastResolver`, bir hücrede
    /// özel item bulduğunda `IDamageable` aramaz, doğrudan zincir kuyruğuna alır.
    /// </summary>
    public abstract class SpecialItem : GridItem, IFallable
    {
        /// <summary>Roket mi TNT mi? Combo tespiti ve fabrika bunu okur (enum: Bölüm 13.5).</summary>
        public abstract SpecialItemKind Kind { get; }

        public override bool CanFall    => true;   // [SPEC] "will fall down to empty cells"
        public override bool BlocksFall => true;   // [SPEC] "Cubes cannot fall through ... special items"
        public override int  SortingLayerOffset => SortingOffsets.SpecialItem;

        /// <summary>Zincir/combo çift-tetikleme korumasında kimlik (Bölüm 15.7).</summary>
        public int ItemId => GetInstanceID();

        /// <summary>Bu item bu hamlede zaten patladı/tüketildi mi?</summary>
        public bool IsConsumed { get; private set; }

        public override void OnPlaced(BoardModel board, GridPosition p)
        {
            Position = p;
            IsConsumed = false;
            SetSortingOrder(SortingOffsets.ForRow(board.Height, p.Y, SortingOffsets.SpecialItem));
        }

        /// <summary>Patlama sırasında board'dan sökülürken çağrılır; bir daha zincire girmez.</summary>
        public void MarkConsumed() => IsConsumed = true;

        // --- IFallable ---
        public void OnFallLanded(GridPosition finalPosition, AnimationConfig config)
            => StartCoroutine(FallAnimator.LandingSquash(transform, config));
    }
}

// Assets/_Project/Scripts/Items/Specials/SpecialItem.cs  (ilgili kısım)
namespace BlastGame.Items
{
    /// <summary>Bir küp grubunun üretebileceği özel item türü.</summary>
    public enum SpecialItemKind
    {
        None = 0,
        Rocket = 1,
        Tnt = 2
    }
}

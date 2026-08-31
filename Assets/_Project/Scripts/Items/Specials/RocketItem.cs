// Assets/_Project/Scripts/Items/Specials/RocketItem.cs
using BlastGame.Board;
using BlastGame.Config;
using UnityEngine;

namespace BlastGame.Items
{
    /// <summary>
    /// [SPEC] "Rockets split into 2 parts which move in opposite directions, damaging cells
    /// one by one as they pass over them."
    /// Yönü yalnızca GÖRSELİ ve patlama hattını belirler; düşme davranışı yönden bağımsızdır.
    /// </summary>
    public sealed class RocketItem : SpecialItem
    {
        [SerializeField] private RocketOrientation _orientation = RocketOrientation.Horizontal;

        public override SpecialItemKind Kind => SpecialItemKind.Rocket;

        public RocketOrientation Orientation => _orientation;

        /// <summary>
        /// [SPEC] "If the count is equal to 4 or 5 a random (Horizontal/Vertical) Rocket will be
        /// created" — yön üretim anında `SpecialItemFactory` tarafından verilir.
        /// [SPEC] Level JSON'unda `vro` -> Vertical, `hro` -> Horizontal.
        /// </summary>
        public void SetOrientation(RocketOrientation orientation)
        {
            _orientation = orientation;
            ApplySprite();
        }

        public void Initialize(ItemSpriteLibrary sprites, RocketOrientation orientation)
        {
            _sprites = sprites;
            SetOrientation(orientation);
        }

        private ItemSpriteLibrary _sprites;

        private void ApplySprite()
        {
            if (_sprites == null || Renderer == null) return;
            Renderer.sprite = _orientation == RocketOrientation.Horizontal
                ? _sprites.HorizontalRocket      // horizontal_rocket.png
                : _sprites.VerticalRocket;       // vertical_rocket.png
        }

        public override void PlayDestroyVfx()
        {
            // Roketin kendi "yok olma" efekti yoktur: patlama görselini ExplosionResolver
            // (parçalara ayrılma + iz) üretir. Burada yalnızca gövde gizlenir.
            if (Renderer != null) Renderer.enabled = false;
        }
    }
}

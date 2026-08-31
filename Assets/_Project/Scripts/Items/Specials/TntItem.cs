// Assets/_Project/Scripts/Items/Specials/TntItem.cs
using BlastGame.Config;
using UnityEngine;
using BlastGame.Vfx;

namespace BlastGame.Items
{
    /// <summary>[SPEC] "TNTs explode in a 5x5 area." — alan hesabı ExplosionResolver'dadır.</summary>
    public sealed class TntItem : SpecialItem
    {
        private ItemSpriteLibrary _sprites;

        public override SpecialItemKind Kind => SpecialItemKind.Tnt;

        public void Initialize(ItemSpriteLibrary sprites)
        {
            _sprites = sprites;
            if (Renderer != null) Renderer.sprite = _sprites.Tnt;   // TNT.png
        }

        public override void PlayDestroyVfx()
        {
            if (Renderer != null) Renderer.enabled = false;
            VfxService.InstanceOrNull?.PlayTntFlash(transform.position);
        }
    }
}

using UnityEngine;
using BlastGame.Board;
using BlastGame.Config;
using BlastGame.Vfx;      // FallAnimator (Bölüm 12.4)

namespace BlastGame.Items
{
    /// <summary>Küpün görsel durumu; SADECE ikon değişir, renk sabit kalır.</summary>
    public enum CubeVisualState
    {
        Default,     // Cubes/DefaultState/{color}.png
        RocketHint,  // Cubes/RocketState/{color}_rocket.png
        TntHint      // Cubes/TntState/{color}_tnt.png
    }

    public sealed class CubeItem : GridItem, IFallable
    {
        [SerializeField] private CubeColor _color;

        private ItemSpriteLibrary _sprites;
        private CubeVisualState _visualState = CubeVisualState.Default;

        public CubeColor Color => _color;
        public CubeVisualState VisualState => _visualState;

        public override bool CanFall => true;      // [SPEC] "New random cubes should fall from atop the grid."
        public override bool BlocksFall => true;   // [SPEC] "Cubes cannot fall through other cubes..."

        /// <summary>BoardBuilder tarafından instantiate sonrası çağrılır.</summary>
        public void Initialize(CubeColor color, ItemSpriteLibrary sprites)
        {
            _color   = color;
            _sprites = sprites;
            _visualState = CubeVisualState.Default;
            ApplySprite();
        }

        public override int SortingLayerOffset => SortingOffsets.Cube;

        public override void OnPlaced(BoardModel board, GridPosition p)
        {
            SetSortingOrder(SortingOffsets.ForRow(board.Height, p.Y, SortingLayerOffset));
        }

        /// <summary>
        /// Hint görselini değiştirir. Aynı duruma tekrar geçiş no-op'tur (gereksiz sprite atama yok).
        /// </summary>
        public void SetVisualState(CubeVisualState state)
        {
            if (_visualState == state) return;
            _visualState = state;
            ApplySprite();
            PlayHintTransition();   // [FREE]
        }

        private void ApplySprite()
        {
            if (_sprites == null || Renderer == null) return;
            Renderer.sprite = _sprites.GetCubeSprite(_color, _visualState);
        }

        /// <summary>[FREE] "Try to make nice animations as best as you can."</summary>
        private void PlayHintTransition()
        {
            // Kısa bir "pop": scale 1 -> 1.12 -> 1, kodla, ~0.12 sn.
            StopCoroutine(nameof(HintPopRoutine));
            StartCoroutine(nameof(HintPopRoutine));
        }

        private System.Collections.IEnumerator HintPopRoutine()
        {
            const float half = 0.06f;
            Vector3 baseScale = Vector3.one;
            Vector3 peak = baseScale * 1.12f;

            for (float t = 0f; t < half; t += Time.deltaTime)
            {
                transform.localScale = Vector3.Lerp(baseScale, peak, t / half);
                yield return null;
            }
            for (float t = 0f; t < half; t += Time.deltaTime)
            {
                transform.localScale = Vector3.Lerp(peak, baseScale, t / half);
                yield return null;
            }
            transform.localScale = baseScale;
        }

        public override void PlayDestroyVfx()
        {
            VfxService.InstanceOrNull?.SpawnCubeBurst(_color, transform.position);
        }

        /// <summary>
        /// Partikül OYNATMADAN yok eder. [SPEC] "cubes need to animate to the clicked cell and
        /// create a Special Item" — bu küpler kırılmaz, özel item'e **emilir**; kırılma partikülü
        /// oynatmak görsel olarak yanlış olurdu (Bölüm 13.4 `PlayGatherAnimation` sonu).
        /// </summary>
        public void DespawnSilently()
        {
            Destroy(gameObject);
        }

        // --- IFallable ---
        public void OnFallLanded(GridPosition finalPosition, AnimationConfig config)
        {
            StartCoroutine(FallAnimator.LandingSquash(transform, config));  // bkz. Bölüm 12.4
        }
    }
}

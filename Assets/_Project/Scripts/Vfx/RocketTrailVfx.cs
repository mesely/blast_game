// Assets/_Project/Scripts/Vfx/RocketTrailVfx.cs
using System.Collections;
using BlastGame.Config;
using UnityEngine;
using BlastGame.Core;

namespace BlastGame.Vfx
{
    /// <summary>Tek bir roket YARISI: sabit hızla uçar, iz bırakır, board'u terk edince kaybolur.</summary>
    public sealed class RocketTrailVfx : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer _renderer;
        [SerializeField] private ParticleSystem _smoke;   // particle_smoke.png
        [SerializeField] private ParticleSystem _stars;   // particle_star.png (additive)

        private ObjectPool<RocketTrailVfx> _pool;

        public void Bind(ObjectPool<RocketTrailVfx> pool) => _pool = pool;

        /// <summary>`direction` birim vektördür: (±1,0) veya (0,±1). Çapraz YOKTUR.</summary>
        public IEnumerator Fly(Sprite partSprite, Vector3 from, Vector3 direction,
                               float distanceInUnits, int sortingOrder, AnimationConfig config)
        {
            _renderer.sprite = partSprite;
            _renderer.sortingOrder = sortingOrder;
            _renderer.color = Color.white;
            transform.position = from;
            transform.right = direction;              // parça uçuş yönüne bakar

            _smoke.Play();
            _stars.Play();

            float speed = config.RocketSpeedCellsPerSecond * BoardCoordinateMapperCellSize;
            float travelled = 0f;

            // [SPEC] "move in opposite directions" — yön sabittir, hız sabittir.
            while (travelled < distanceInUnits)
            {
                float step = speed * Time.deltaTime;
                travelled += step;
                transform.position += direction * step;
                yield return null;
            }

            _smoke.Stop();
            _stars.Stop();

            // A10: board kenarını geçtikten sonra sönerek kaybolur.
            float fade = config.RocketPartFadeOutDuration;
            for (float e = 0f; e < fade; e += Time.deltaTime)
            {
                Color c = _renderer.color;
                c.a = 1f - Mathf.Clamp01(e / fade);
                _renderer.color = c;
                yield return null;
            }

            _pool?.Return(this);
        }

        /// <summary>Hücre adımı 1 dünya birimidir (Bölüm 7.3).</summary>
        private const float BoardCoordinateMapperCellSize = 1f;
    }
}

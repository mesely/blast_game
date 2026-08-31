// Assets/_Project/Scripts/Vfx/VfxService.cs
using System.Collections;
using System.Collections.Generic;
using BlastGame.Board;
using BlastGame.Config;
using BlastGame.Core;
using BlastGame.Gameplay;
using BlastGame.Items;
using UnityEngine;

namespace BlastGame.Vfx
{
    /// <summary>
    /// TÜM görsel efekt taleplerinin tek giriş noktası. Oyun kuralları bu sınıfa bağımlı DEĞİLDİR:
    /// her çağrı `InstanceOrNull?.` ile yapılır, servis yoksa kural aynen işler.
    /// </summary>
    public sealed class VfxService : MonoSingleton<VfxService>
    {
        [Header("Havuz prefabları")]
        [SerializeField] private ParticleBurst  _burstPrefab;
        [SerializeField] private RocketTrailVfx _rocketPartPrefab;
        [SerializeField] private ScreenShake    _screenShake;

        [Header("Config")]
        [SerializeField] private ItemSpriteLibrary _sprites;
        [SerializeField] private AnimationConfig   _config;

        private ObjectPool<ParticleBurst>  _burstPool;
        private ObjectPool<RocketTrailVfx> _rocketPartPool;
        private BoardCoordinateMapper _mapper;

        protected override bool Persistent => false;

        /// <summary>
        /// `Instance` ile aynı değeri döner; adı, çağıranın servisin YOKLUĞUNU tolere ettiğini
        /// belgeler. Kural katmanı her zaman bunu kullanır: `VfxService.InstanceOrNull?.X()`.
        /// </summary>
        public static VfxService InstanceOrNull => Instance;

        public void Initialize(BoardCoordinateMapper mapper)
        {
            _mapper = mapper;
            _burstPool      = new ObjectPool<ParticleBurst>(_burstPrefab, transform, 40);
            _rocketPartPool = new ObjectPool<RocketTrailVfx>(_rocketPartPrefab, transform, 24);
        }

        // ------------------------------------------------------------------ KÜP
        /// <summary>[SPEC] küp grubu patlaması — renk başına partikül seti.</summary>
        public void SpawnCubeBurst(CubeColor color, Vector3 world)
            => PlayBurst(new[] { _sprites.CubeParticle(color) }, world, _config.CubeBlastParticleCount);

        // ------------------------------------------------------------------ ENGELLER
        /// <summary>[SPEC] Vase: "Can be cleared with two damages." — 1. hasarda yalnız sarsıntı.</summary>
        public void PlayVaseHit(Vector3 world, int remainingHealth)
            => StartCoroutine(ShakeAt(world, _config.VaseDamageShakeAmplitudeInCells,
                                            _config.VaseDamageShakeDuration));

        public void PlayVaseBreak(Vector3 world)
            => PlayBurst(_sprites.VaseParticles, world, _config.VaseBreakParticleCount);

        public void PlayStoneBreak(Vector3 world)
            => PlayBurst(_sprites.StoneParticles, world, _config.StoneBreakParticleCount);

        /// <summary>[SPEC] "Each point of damage collects 1 chalice." — rafa düşen kadeh parıltısı.</summary>
        public void PlayChaliceCollect(Vector3 world)
            => PlayBurst(new[] { _sprites.RocketStarParticle }, world, 4);

        // ------------------------------------------------------------------ ÖZEL ITEM
        public void PlaySpecialSpawnFlash(Vector3 world)
            => PlayBurst(new[] { _sprites.CelebrationStarParticle }, world, 8);

        public void PlayTntFlash(Vector3 world)
            => PlayBurst(_sprites.TntParticles, world, _config.TntParticleCount);

        public void PlayComboCharge(Vector3 world, ComboType type)
        {
            int count = type == ComboType.TntTnt ? 24 : 16;
            PlayBurst(new[] { _sprites.CelebrationStarParticle }, world, count);
        }

        // ------------------------------------------------------------------ PATLAMA
        /// <summary>
        /// Bir `ExplosionShape`'in TÜM görselini üretir: roket hatları için uçan parçalar,
        /// TNT alanları için partikül + şok dalgası, ve tipe göre kamera sarsıntısı.
        /// Hasar VERMEZ — hasar `ExplosionResolver`/`BlastResolver` işidir (Bölüm 15-16).
        /// </summary>
        public void PlayExplosion(ExplosionShape shape)
        {
            if (_mapper == null) return;

            // 1) Roket hatları -> uçan parçalar (A7-A10, A17, A19)
            for (int i = 0; i < shape.Beams.Count; i++)
                SpawnBeamParts(shape.Beams[i]);

            // 2) TNT alanları -> merkez partikülü (A11)
            if (shape.Visual == ExplosionVisual.SingleTnt ||
                shape.Visual == ExplosionVisual.TntTntCombo ||
                shape.Visual == ExplosionVisual.TntRocketCombo)
            {
                PlayBurst(_sprites.TntParticles, _mapper.CellToWorld(shape.Center),
                          _config.TntParticleCount);
            }

            // 3) Kamera sarsıntısı: tekil patlama küçük, combo büyük (A13/A14)
            bool large = shape.Visual != ExplosionVisual.SingleRocket
                      && shape.Visual != ExplosionVisual.SingleTnt;
            _screenShake?.Play(
                large ? _config.ScreenShakeLargeAmplitude : _config.ScreenShakeSmallAmplitude,
                large ? _config.ScreenShakeLargeDuration  : _config.ScreenShakeSmallDuration);
        }

        /// <summary>Bir roket hattı = zıt yönlere giden 2 parça. [SPEC] "split into 2 parts".</summary>
        private void SpawnBeamParts(RocketBeam beam)
        {
            Vector3 origin = _mapper.CellToWorld(beam.Origin);
            int order = SortingOffsets.Vfx;

            if (beam.Orientation == RocketOrientation.Horizontal)
            {
                StartCoroutine(FlyPart(_sprites.RocketPartLeft,  origin, Vector3.left,  order));
                StartCoroutine(FlyPart(_sprites.RocketPartRight, origin, Vector3.right, order));
            }
            else
            {
                StartCoroutine(FlyPart(_sprites.RocketPartBottom, origin, Vector3.down, order));
                StartCoroutine(FlyPart(_sprites.RocketPartTop,    origin, Vector3.up,   order));
            }
        }

        private IEnumerator FlyPart(Sprite sprite, Vector3 origin, Vector3 dir, int order)
        {
            RocketTrailVfx part = _rocketPartPool.Rent();
            part.Bind(_rocketPartPool);
            // Parça board'u tamamen geçer + [IMPL] 1 hücre taşar (RocketOvertravelInCells).
            float distance = _mapper.MaxSpanInUnits + _config.RocketOvertravelInCells;
            yield return part.Fly(sprite, origin, dir, distance, order, _config);
        }

        // ------------------------------------------------------------------ ORTAK
        /// <summary>
        /// Bir partikül setini yayınlar. `count` partikül, setteki **TÜM** sprite'lara
        /// olabildiğince eşit dağıtılır ve her sprite için havuzdan ayrı bir `ParticleBurst`
        /// alınır; ömrü bitince her biri kendi havuzuna döner.
        ///
        /// `[IMPL]` Bölüm 20.5 çok sprite'lı setler için "Texture Sheet (Sprites, N kare,
        /// Start Frame Random)" öngörür — yani her partikül setten rastgele bir kare göstermeli.
        /// Setin yalnız ilk sprite'ını kullanmak (eski davranış) TNT patlamasını 24 adet aynı
        /// **şok dalgası halkasına** indirger; patlama flaşı (`particle_tnt_02.png`) hiç görünmez.
        /// Aynı kayıp vazoda (3 parçadan 1), taşta (3'ten 1) ve kadeh kutusu kapısında (10'dan 1)
        /// da yaşanır.
        ///
        /// Ayrı PNG'ler farklı boyutlarda olduğu için gerçek bir Texture Sheet atlası
        /// üretmek gerekirdi; sprite başına bir burst açmak aynı görsel sonucu **atlas olmadan**
        /// verir ve havuz zaten bu yükü karşılar.
        /// </summary>
        public void PlayBurst(Sprite[] sprites, Vector3 world, int count)
        {
            if (sprites == null || sprites.Length == 0 || count <= 0) return;

            int n = sprites.Length;
            for (int i = 0; i < n; i++)
            {
                if (sprites[i] == null) continue;

                // Kalanı ilk sprite'lara dağıt -> toplam TAM OLARAK `count` olur.
                int share = count / n + (i < count % n ? 1 : 0);
                if (share <= 0) continue;                 // count < n ise fazla sprite atlanır

                ParticleBurst burst = _burstPool.Rent();
                burst.Bind(_burstPool);
                burst.Play(sprites[i], world, share, SortingOffsets.Vfx);
            }
        }

        private IEnumerator ShakeAt(Vector3 world, float amplitude, float duration)
        {
            _screenShake?.Play(amplitude, duration);
            yield break;
        }
    }
}

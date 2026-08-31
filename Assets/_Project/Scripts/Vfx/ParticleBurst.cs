// Assets/_Project/Scripts/Vfx/ParticleBurst.cs
using System.Collections;
using UnityEngine;
using BlastGame.Core;

namespace BlastGame.Vfx
{
    /// <summary>
    /// Tek atımlık partikül patlaması. Havuzdan alınır, oynatılır, ömrü bitince havuza döner.
    /// Ayarlar Bölüm 20.5 tablosundan gelir; burada yalnızca sprite ve burst sayısı değişir.
    /// </summary>
    [RequireComponent(typeof(ParticleSystem))]
    public sealed class ParticleBurst : MonoBehaviour
    {
        [SerializeField] private ParticleSystem _system;
        [SerializeField] private ParticleSystemRenderer _renderer;

        private ObjectPool<ParticleBurst> _pool;

        private void Reset()
        {
            _system = GetComponent<ParticleSystem>();
            _renderer = GetComponent<ParticleSystemRenderer>();
        }

        public void Bind(ObjectPool<ParticleBurst> pool) => _pool = pool;

        /// <summary>
        /// TEK bir sprite ile `count` partikül yayınlar. Çok sprite'lı setler
        /// (TNT 2, vazo 3, taş 3, kadeh kapısı 10 ...) `VfxService.PlayBurst` tarafından
        /// sprite başına bir `ParticleBurst`'e bölünür — böylece setin her karesi görünür
        /// (Bölüm 20.5). Bu metot bilinçli olarak tek sprite alır: dizi alsaydı yalnızca
        /// ilkini kullanma hatasına geri dönmek kolay olurdu.
        /// </summary>
        public void Play(Sprite sprite, Vector3 worldPosition, int count, int sortingOrder)
        {
            transform.position = worldPosition;

            if (sprite != null)
                _renderer.material.mainTexture = sprite.texture;

            _renderer.sortingLayerName = "Default";
            _renderer.sortingOrder = sortingOrder;

            // Havuzdan gelen sistemi TEMİZLE, sonra oynat (Bölüm 20.6).
            _system.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            // [IMPL] `SetBurst(0, ...)` KULLANILMAZ: prefab'ın emission modülünde hiç burst
            // tanımlı değilse (`burstCount == 0`) bu çağrı IndexOutOfRangeException atar ve
            // partikül HİÇ oynatılmaz. `SetBursts(...)` diziyi baştan yazdığı için prefab'ın
            // başlangıç burst sayısından bağımsız olarak her zaman çalışır.
            ParticleSystem.EmissionModule emission = _system.emission;
            emission.enabled = true;
            emission.rateOverTime = 0f;                 // yalnız burst ile yayınla
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)count) });

            _system.Play();
            StartCoroutine(ReturnWhenDone());
        }

        private IEnumerator ReturnWhenDone()
        {
            ParticleSystem.MainModule main = _system.main;
            float life = main.duration + main.startLifetime.constantMax;
            yield return new WaitForSeconds(life);
            _pool?.Return(this);
        }
    }
}

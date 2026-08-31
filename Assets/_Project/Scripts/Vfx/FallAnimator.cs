using System.Collections;
using UnityEngine;
using BlastGame.Config;

namespace BlastGame.Vfx
{
    /// <summary>
    /// Yerçekimini KODLA entegre eder. Rigidbody/Animator KULLANMAZ.
    /// [IMPL] `Vfx` katmanındadır: içinde hiçbir oyun kuralı yoktur, yalnızca konum/ölçek
    /// interpolasyonu yapar. `Gameplay`'de kalsaydı `Items` -> `Gameplay` ters bağımlılığı
    /// oluşurdu (Bölüm 4.1 ok yönü kuralı).
    /// v += g * dt;  v = min(v, vMax);  y -= v * dt;
    /// </summary>
    public static class FallAnimator
    {
        /// <summary>Hedefe ulaşana kadar ivmelenerek düşürür, sonra iniş squash'ı oynatır.</summary>
        public static IEnumerator Fall(Transform t, Vector3 target, AnimationConfig config)
        {
            Vector3 pos = t.position;

            // Yatay bileşen anında hizalanır: düşüş SADECE dikeydir, x zaten aynı olmalıdır.
            pos.x = target.x;
            t.position = pos;

            float velocity = config.FallInitialSpeed;

            while (pos.y > target.y + 0.0001f)
            {
                velocity += config.FallGravity * Time.deltaTime;
                if (velocity > config.FallMaxSpeed) velocity = config.FallMaxSpeed;

                pos.y -= velocity * Time.deltaTime;
                if (pos.y < target.y) pos.y = target.y;

                t.position = pos;
                yield return null;
            }

            t.position = target;
            // NOT: iniş squash'ı BURADA çağrılmaz. Onu `IFallable.OnFallLanded(...)` yapar
            // (polimorfik: her tip kendi iniş tepkisini verebilir). İki kez oynatılırsa
            // ölçek animasyonları üst üste biner.
        }

        /// <summary>
        /// [FREE] İniş "squash & stretch": yatayda genişle/dikeyde ez, sonra geri dön.
        /// Doküman animasyon stilini serbest bırakır: "Try to make nice animations as best as you can."
        /// </summary>
        public static IEnumerator LandingSquash(Transform t, AnimationConfig config)
        {
            float squashTime  = config.LandSquashDuration;          // 0.05
            float recoverTime = config.LandSquashRecoverDuration;   // 0.09

            Vector3 normal  = Vector3.one;
            Vector3 squashed = new Vector3(config.LandSquashX, config.LandSquashY, 1f);

            for (float e = 0f; e < squashTime; e += Time.deltaTime)
            {
                t.localScale = Vector3.Lerp(normal, squashed, e / squashTime);
                yield return null;
            }
            for (float e = 0f; e < recoverTime; e += Time.deltaTime)
            {
                // Hafif geri sekme hissi için EaseOutBack benzeri bir eğri.
                float k = e / recoverTime;
                float back = 1f + 2.2f * k * (k - 1f) * (k - 1f);
                t.localScale = Vector3.LerpUnclamped(squashed, normal, back);
                yield return null;
            }

            t.localScale = normal;
        }
    }
}

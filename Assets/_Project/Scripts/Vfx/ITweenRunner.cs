using System;
using System.Collections;
using UnityEngine;

namespace BlastGame.Vfx
{
    public enum Ease
    {
        Linear,
        InQuad, OutQuad, InOutQuad,
        InCubic, OutCubic,
        InBack, OutBack,
        OutBounce
    }

    /// <summary>Tek bir tween'in yaşam döngüsü tutamağı.</summary>
    public interface ITweenHandle
    {
        bool IsDone { get; }
        ITweenHandle OnComplete(Action callback);
        void Kill(bool complete);
    }

    /// <summary>
    /// Tween motoru soyutlaması (DIP). Uygulama: CoroutineTweenRunner (varsayılan)
    /// veya DotweenRunner (BLASTGAME_DOTWEEN tanımlıysa).
    /// Oyun kodu ASLA DG.Tweening'e doğrudan referans vermez.
    /// </summary>
    public interface ITweenRunner
    {
        ITweenHandle MoveLocal(Transform target, Vector3 to, float duration, Ease ease);
        ITweenHandle MoveWorld(Transform target, Vector3 to, float duration, Ease ease);
        ITweenHandle Scale(Transform target, Vector3 to, float duration, Ease ease);
        ITweenHandle PunchScale(Transform target, float amount, float duration);
        ITweenHandle ShakePosition(Transform target, float amplitude, float duration, int oscillations);
        ITweenHandle FadeCanvas(CanvasGroup target, float to, float duration, Ease ease);
        ITweenHandle FadeSprite(SpriteRenderer target, float to, float duration, Ease ease);
        ITweenHandle Value(float from, float to, float duration, Ease ease, Action<float> onUpdate);
        ITweenHandle Delay(float duration);

        IEnumerator WaitFor(ITweenHandle handle);
        void KillAll();
    }

    /// <summary>Easing fonksiyonları — her iki runner da bunu kullanır.</summary>
    public static class EaseEvaluator
    {
        private const float BackC1 = 1.70158f;
        private const float BackC3 = BackC1 + 1f;

        public static float Evaluate(Ease ease, float t)
        {
            t = Mathf.Clamp01(t);
            switch (ease)
            {
                case Ease.InQuad:    return t * t;
                case Ease.OutQuad:   return 1f - (1f - t) * (1f - t);
                case Ease.InOutQuad: return t < 0.5f
                                            ? 2f * t * t
                                            : 1f - Mathf.Pow(-2f * t + 2f, 2f) * 0.5f;
                case Ease.InCubic:   return t * t * t;
                case Ease.OutCubic:  return 1f - Mathf.Pow(1f - t, 3f);
                case Ease.InBack:    return BackC3 * t * t * t - BackC1 * t * t;
                case Ease.OutBack:
                {
                    float p = t - 1f;
                    return 1f + BackC3 * p * p * p + BackC1 * p * p;
                }
                case Ease.OutBounce: return OutBounce(t);
                default:             return t;
            }
        }

        private static float OutBounce(float t)
        {
            const float n1 = 7.5625f;
            const float d1 = 2.75f;
            if (t < 1f / d1) return n1 * t * t;
            if (t < 2f / d1) { t -= 1.5f / d1;   return n1 * t * t + 0.75f; }
            if (t < 2.5f / d1) { t -= 2.25f / d1; return n1 * t * t + 0.9375f; }
            t -= 2.625f / d1;
            return n1 * t * t + 0.984375f;
        }
    }
}

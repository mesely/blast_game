using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BlastGame.Vfx
{
    /// <summary>
    /// Saf coroutine tabanlı tween motoru. Hiçbir üçüncü parti bağımlılığı yoktur;
    /// DOTween kurulu olmasa da proje derlenir ve tüm animasyonlar çalışır.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class CoroutineTweenRunner : MonoBehaviour, ITweenRunner
    {
        private sealed class Handle : ITweenHandle
        {
            private Action _onComplete;

            public bool IsDone { get; private set; }
            public bool IsKilled { get; private set; }

            public ITweenHandle OnComplete(Action callback)
            {
                if (callback == null) return this;
                if (IsDone) callback.Invoke();
                else _onComplete += callback;
                return this;
            }

            public void Kill(bool complete)
            {
                if (IsDone) return;
                IsKilled = true;
                if (complete) Finish();
                else IsDone = true;
            }

            public void Finish()
            {
                if (IsDone) return;
                IsDone = true;
                Action callback = _onComplete;
                _onComplete = null;
                callback?.Invoke();
            }
        }

        [SerializeField] private float _globalSpeedMultiplier = 1f;

        private readonly List<Handle> _active = new List<Handle>(128);

        /// <summary>Üst üste binen punch/shake'lerin tabanını korumak için (bkz. PunchScale).</summary>
        private struct PunchState { public ITweenHandle Handle; public Vector3 BaseScale; }
        private readonly Dictionary<Transform, PunchState> _punchBase = new Dictionary<Transform, PunchState>();
        private readonly Dictionary<Transform, PunchState> _shakeBase = new Dictionary<Transform, PunchState>();

        public float GlobalSpeedMultiplier
        {
            get => _globalSpeedMultiplier;
            set => _globalSpeedMultiplier = Mathf.Max(0.05f, value);
        }

        public ITweenHandle MoveLocal(Transform target, Vector3 to, float duration, Ease ease)
        {
            if (target == null) return CompletedHandle();
            Vector3 from = target.localPosition;
            return Run(duration, ease, t =>
            {
                if (target == null) return;
                target.localPosition = Vector3.LerpUnclamped(from, to, t);
            });
        }

        public ITweenHandle MoveWorld(Transform target, Vector3 to, float duration, Ease ease)
        {
            if (target == null) return CompletedHandle();
            Vector3 from = target.position;
            return Run(duration, ease, t =>
            {
                if (target == null) return;
                target.position = Vector3.LerpUnclamped(from, to, t);
            });
        }

        public ITweenHandle Scale(Transform target, Vector3 to, float duration, Ease ease)
        {
            if (target == null) return CompletedHandle();
            Vector3 from = target.localScale;
            return Run(duration, ease, t =>
            {
                if (target == null) return;
                target.localScale = Vector3.LerpUnclamped(from, to, t);
            });
        }

        public ITweenHandle PunchScale(Transform target, float amount, float duration)
        {
            if (target == null) return CompletedHandle();

            // KRİTİK: Önceki punch hâlâ sürerken yenisi başlarsa, `baseScale` olarak ZATEN
            // büyütülmüş ölçek yakalanır ve her çağrıda ölçek KATLANARAK büyür. Kadeh sayacı
            // gibi hızlı değişen hedeflerde ikon ekranı kaplayacak kadar şişer (gerçekten oldu).
            // Çözüm: hedef başına ÖZGÜN taban ölçek tutulur; yeni punch öncekini iptal edip
            // aynı tabanı yeniden kullanır.
            if (_punchBase.TryGetValue(target, out PunchState prev))
            {
                prev.Handle?.Kill(false);
                target.localScale = prev.BaseScale;
            }
            Vector3 baseScale = target.localScale;

            // Öldürülen tween'in temizliği BİR SONRAKİ karede çalışır. O sırada sözlükte artık
            // YENİ tween kayıtlıdır; sahipliği kontrol etmezsek eski temizlik yeni kaydı siler
            // ve bir sonraki punch yine şişmiş ölçeği taban alır (ölçek 1.88'e kadar tırmandı).
            ITweenHandle[] self = new ITweenHandle[1];
            ITweenHandle handle = Run(duration, Ease.Linear, t =>
            {
                if (target == null) return;
                float k = Mathf.Sin(t * Mathf.PI) * (1f - t) * amount;
                target.localScale = baseScale * (1f + k);
            }, () =>
            {
                if (target == null) { return; }
                if (_punchBase.TryGetValue(target, out PunchState cur)
                    && ReferenceEquals(cur.Handle, self[0]))
                {
                    target.localScale = cur.BaseScale;
                    _punchBase.Remove(target);
                }
            });
            self[0] = handle;
            _punchBase[target] = new PunchState { Handle = handle, BaseScale = baseScale };
            return handle;
        }

        public ITweenHandle ShakePosition(Transform target, float amplitude,
                                          float duration, int oscillations)
        {
            if (target == null) return CompletedHandle();
            // PunchScale ile aynı gerekçe: üst üste binen shake'ler konumu kaydırır.
            if (_shakeBase.TryGetValue(target, out PunchState prevS))
            {
                prevS.Handle?.Kill(false);
                target.localPosition = prevS.BaseScale;      // BaseScale burada taban KONUMDUR
            }
            Vector3 basePosition = target.localPosition;
            float waves = Mathf.Max(1, oscillations) * Mathf.PI * 2f;
            ITweenHandle[] selfS = new ITweenHandle[1];
            ITweenHandle shake = Run(duration, Ease.Linear, t =>
            {
                if (target == null) return;
                float damping = 1f - t;
                float offset = Mathf.Sin(t * waves) * amplitude * damping;
                target.localPosition = basePosition + new Vector3(offset, 0f, 0f);
            }, () =>
            {
                if (target == null) return;
                if (_shakeBase.TryGetValue(target, out PunchState cur)
                    && ReferenceEquals(cur.Handle, selfS[0]))
                {
                    target.localPosition = cur.BaseScale;
                    _shakeBase.Remove(target);
                }
            });
            selfS[0] = shake;
            _shakeBase[target] = new PunchState { Handle = shake, BaseScale = basePosition };
            return shake;
        }

        public ITweenHandle FadeCanvas(CanvasGroup target, float to, float duration, Ease ease)
        {
            if (target == null) return CompletedHandle();
            float from = target.alpha;
            return Run(duration, ease, t =>
            {
                if (target == null) return;
                target.alpha = Mathf.LerpUnclamped(from, to, t);
            });
        }

        public ITweenHandle FadeSprite(SpriteRenderer target, float to, float duration, Ease ease)
        {
            if (target == null) return CompletedHandle();
            Color from = target.color;
            return Run(duration, ease, t =>
            {
                if (target == null) return;
                Color c = from;
                c.a = Mathf.LerpUnclamped(from.a, to, t);
                target.color = c;
            });
        }

        public ITweenHandle Value(float from, float to, float duration, Ease ease,
                                  Action<float> onUpdate)
        {
            if (onUpdate == null) return CompletedHandle();
            return Run(duration, ease, t => onUpdate(Mathf.LerpUnclamped(from, to, t)));
        }

        public ITweenHandle Delay(float duration)
        {
            return Run(duration, Ease.Linear, null);
        }

        public IEnumerator WaitFor(ITweenHandle handle)
        {
            if (handle == null) yield break;
            while (!handle.IsDone) yield return null;
        }

        public void KillAll()
        {
            for (int i = _active.Count - 1; i >= 0; i--)
            {
                _active[i].Kill(false);
            }
            _active.Clear();
            StopAllCoroutines();
        }

        private void OnDisable()
        {
            KillAll();
        }

        private ITweenHandle CompletedHandle()
        {
            var handle = new Handle();
            handle.Finish();
            return handle;
        }

        private ITweenHandle Run(float duration, Ease ease, Action<float> apply,
                                 Action onFinally = null)
        {
            var handle = new Handle();
            float scaled = duration / Mathf.Max(0.05f, _globalSpeedMultiplier);

            if (scaled <= 0f || !isActiveAndEnabled)
            {
                apply?.Invoke(1f);
                onFinally?.Invoke();
                handle.Finish();
                return handle;
            }

            _active.Add(handle);
            StartCoroutine(RunRoutine(handle, scaled, ease, apply, onFinally));
            return handle;
        }

        private IEnumerator RunRoutine(Handle handle, float duration, Ease ease,
                                       Action<float> apply, Action onFinally)
        {
            float elapsed = 0f;
            while (elapsed < duration && !handle.IsKilled)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                apply?.Invoke(EaseEvaluator.Evaluate(ease, t));
                yield return null;
            }

            if (!handle.IsKilled) apply?.Invoke(1f);
            onFinally?.Invoke();
            _active.Remove(handle);
            handle.Finish();
        }
    }
}

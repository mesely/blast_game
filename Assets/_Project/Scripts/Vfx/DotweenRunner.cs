#if BLASTGAME_DOTWEEN
using System;
using System.Collections;
using DG.Tweening;
using UnityEngine;

namespace BlastGame.Vfx
{
    /// <summary>DOTween tabanlı ITweenRunner uygulaması.
    /// Yalnızca BLASTGAME_DOTWEEN scripting define symbol'ü tanımlıysa derlenir.</summary>
    [DisallowMultipleComponent]
    public sealed class DotweenRunner : MonoBehaviour, ITweenRunner
    {
        private sealed class Handle : ITweenHandle
        {
            private readonly Tween _tween;
            private Action _onComplete;

            public Handle(Tween tween)
            {
                _tween = tween;
                if (_tween == null) { IsDone = true; return; }
                _tween.OnComplete(Finish);
                _tween.OnKill(Finish);
            }

            public bool IsDone { get; private set; }

            public ITweenHandle OnComplete(Action callback)
            {
                if (callback == null) return this;
                if (IsDone) callback.Invoke();
                else _onComplete += callback;
                return this;
            }

            public void Kill(bool complete)
            {
                if (IsDone || _tween == null) return;
                _tween.Kill(complete);
            }

            private void Finish()
            {
                if (IsDone) return;
                IsDone = true;
                Action callback = _onComplete;
                _onComplete = null;
                callback?.Invoke();
            }
        }

        [SerializeField] private float _globalSpeedMultiplier = 1f;

        private void Awake()
        {
            DOTween.Init(recycleAllByDefault: true, useSafeMode: true, LogBehaviour.ErrorsOnly);
            DOTween.SetTweensCapacity(2000, 100);
        }

        public ITweenHandle MoveLocal(Transform target, Vector3 to, float duration, Ease ease)
            => Wrap(target == null ? null
                : target.DOLocalMove(to, Scale(duration)).SetEase(Map(ease)));

        public ITweenHandle MoveWorld(Transform target, Vector3 to, float duration, Ease ease)
            => Wrap(target == null ? null
                : target.DOMove(to, Scale(duration)).SetEase(Map(ease)));

        public ITweenHandle Scale(Transform target, Vector3 to, float duration, Ease ease)
            => Wrap(target == null ? null
                : target.DOScale(to, Scale(duration)).SetEase(Map(ease)));

        public ITweenHandle PunchScale(Transform target, float amount, float duration)
            => Wrap(target == null ? null
                : target.DOPunchScale(Vector3.one * amount, Scale(duration), vibrato: 6, elasticity: 0.6f));

        public ITweenHandle ShakePosition(Transform target, float amplitude,
                                          float duration, int oscillations)
            => Wrap(target == null ? null
                : target.DOShakePosition(Scale(duration), new Vector3(amplitude, 0f, 0f),
                                         vibrato: Mathf.Max(1, oscillations) * 2, randomness: 0f));

        public ITweenHandle FadeCanvas(CanvasGroup target, float to, float duration, Ease ease)
            => Wrap(target == null ? null
                : target.DOFade(to, Scale(duration)).SetEase(Map(ease)));

        public ITweenHandle FadeSprite(SpriteRenderer target, float to, float duration, Ease ease)
            => Wrap(target == null ? null
                : target.DOFade(to, Scale(duration)).SetEase(Map(ease)));

        public ITweenHandle Value(float from, float to, float duration, Ease ease,
                                  Action<float> onUpdate)
            => Wrap(onUpdate == null ? null
                : DOVirtual.Float(from, to, Scale(duration), v => onUpdate(v)).SetEase(Map(ease)));

        public ITweenHandle Delay(float duration)
            => Wrap(DOVirtual.DelayedCall(Scale(duration), null));

        public IEnumerator WaitFor(ITweenHandle handle)
        {
            if (handle == null) yield break;
            while (!handle.IsDone) yield return null;
        }

        public void KillAll() => DOTween.KillAll();

        private float Scale(float duration) => duration / Mathf.Max(0.05f, _globalSpeedMultiplier);

        private static ITweenHandle Wrap(Tween tween) => new Handle(tween);

        private static DG.Tweening.Ease Map(Ease ease)
        {
            switch (ease)
            {
                case BlastGame.Vfx.Ease.InQuad:    return DG.Tweening.Ease.InQuad;
                case BlastGame.Vfx.Ease.OutQuad:   return DG.Tweening.Ease.OutQuad;
                case BlastGame.Vfx.Ease.InOutQuad: return DG.Tweening.Ease.InOutQuad;
                case BlastGame.Vfx.Ease.InCubic:   return DG.Tweening.Ease.InCubic;
                case BlastGame.Vfx.Ease.OutCubic:  return DG.Tweening.Ease.OutCubic;
                case BlastGame.Vfx.Ease.InBack:    return DG.Tweening.Ease.InBack;
                case BlastGame.Vfx.Ease.OutBack:   return DG.Tweening.Ease.OutBack;
                case BlastGame.Vfx.Ease.OutBounce: return DG.Tweening.Ease.OutBounce;
                default:                           return DG.Tweening.Ease.Linear;
            }
        }
    }
}
#endif

using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using BlastGame.Config;
using BlastGame.Vfx;

namespace BlastGame.UI
{
    /// <summary>
    /// [SPEC] "Celebration particles and animation should be shown to the user" + "MainScene
    /// should be loaded". [IMG] p1_win_celebration.png: karartma + büyük altın yıldız +
    /// yıldız partikülleri + "Perfect!" + "Tap To Continue"; board ve HUD arkada görünür kalır.
    /// Singleton DEĞİLDİR.
    /// </summary>
    public sealed class WinCelebrationView : MonoBehaviour, IPointerClickHandler
    {
        [Header("Root")]
        [SerializeField] private CanvasGroup _canvasGroup;
        [SerializeField] private Image _dimmer;

        [Header("Star")]
        [SerializeField] private RectTransform _starRoot;
        [SerializeField] private ParticleSystem _starBurst;

        [Header("Labels")]
        [SerializeField] private RectTransform _perfectRect;
        [SerializeField] private TextMeshProUGUI _perfectLabel;
        [SerializeField] private CanvasGroup _tapToContinueGroup;
        [SerializeField] private TextMeshProUGUI _tapToContinueLabel;

        private ITweenRunner _tween;
        private AnimationConfig _config;
        private Action _onContinue;
        private bool _acceptsInput;
        private bool _consumed;
        private bool _isInitialized;

        public void Initialize(ITweenRunner tween, AnimationConfig config, Action onContinue)
        {
            if (tween == null) throw new ArgumentNullException(nameof(tween));
            if (config == null) throw new ArgumentNullException(nameof(config));

            _tween = tween;
            _config = config;
            _onContinue = onContinue;

            _perfectLabel.text = "Perfect!";
            _tapToContinueLabel.text = "Tap To Continue";

            _canvasGroup.alpha = 0f;
            _canvasGroup.blocksRaycasts = false;
            _dimmer.color = new Color(0f, 0f, 0f, 0f);
            gameObject.SetActive(false);
            _isInitialized = true;
        }

        public void Play()
        {
            if (!_isInitialized) throw new InvalidOperationException("Initialize() çağrılmadı.");
            gameObject.SetActive(true);
            StartCoroutine(PlayRoutine());
        }

        private IEnumerator PlayRoutine()
        {
            _acceptsInput = false;
            _consumed = false;
            _canvasGroup.alpha = 1f;
            _canvasGroup.blocksRaycasts = true;

            _starRoot.localScale = Vector3.zero;
            _perfectRect.localScale = Vector3.zero;
            _tapToContinueGroup.alpha = 0f;

            // 1) Karartma
            float targetDim = _config.CelebrationDimAlpha;
            ITweenHandle dim = _tween.Value(0f, targetDim, _config.CelebrationDimDuration,
                Ease.OutQuad, v => _dimmer.color = new Color(0f, 0f, 0f, v));
            yield return _tween.WaitFor(dim);

            // 2) Yıldız büyümesi + partikül patlaması
            ITweenHandle grow = _tween.Scale(_starRoot, Vector3.one,
                                             _config.CelebrationStarGrowDuration, Ease.OutBack);
            _starBurst.Play(true);
            yield return _tween.WaitFor(grow);

            // 3) Hafif nefes alma (idle)
            _tween.Value(0f, 1f, _config.CelebrationStarSettleDuration, Ease.OutQuad,
                t => _starRoot.localScale =
                     Vector3.one * (1f + Mathf.Sin(t * Mathf.PI) * _config.CelebrationStarSettleAmount));

            // 4) "Perfect!" girişi
            ITweenHandle title = _tween.Scale(_perfectRect, Vector3.one,
                                              _config.CelebrationTitleDuration, Ease.OutBack);
            yield return _tween.WaitFor(title);

            // 5) "Tap To Continue" belirir
            yield return _tween.WaitFor(
                _tween.FadeCanvas(_tapToContinueGroup, 1f,
                                  _config.CelebrationTapHintFadeDuration, Ease.OutQuad));

            _acceptsInput = true;
            StartCoroutine(PulseTapHintRoutine());
        }

        private IEnumerator PulseTapHintRoutine()
        {
            while (_acceptsInput && !_consumed)
            {
                yield return _tween.WaitFor(
                    _tween.FadeCanvas(_tapToContinueGroup, 0.45f,
                                      _config.CelebrationTapHintPulseDuration, Ease.InOutQuad));
                if (_consumed) yield break;
                yield return _tween.WaitFor(
                    _tween.FadeCanvas(_tapToContinueGroup, 1f,
                                      _config.CelebrationTapHintPulseDuration, Ease.InOutQuad));
            }
        }

        /// <summary>[IMG] "Tap To Continue" — ekranın herhangi bir yerine dokunmak yeterlidir.</summary>
        public void OnPointerClick(PointerEventData eventData)
        {
            if (!_acceptsInput || _consumed) return;
            _consumed = true;
            _acceptsInput = false;
            StartCoroutine(ContinueRoutine());
        }

        private IEnumerator ContinueRoutine()
        {
            yield return _tween.WaitFor(
                _tween.FadeCanvas(_canvasGroup, 0f,
                                  _config.CelebrationExitFadeDuration, Ease.InQuad));
            _canvasGroup.blocksRaycasts = false;
            gameObject.SetActive(false);
            _onContinue?.Invoke();   // [SPEC] "MainScene should be loaded"
        }
    }
}

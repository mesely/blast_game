using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using BlastGame.Config;
using BlastGame.Vfx;

namespace BlastGame.UI
{
    /// <summary>
    /// [SPEC] "A fail popup should be shown to the user, which has options to return to MainScene
    /// with a close button and replay the level with a try again button."
    /// Singleton DEĞİLDİR: sahibi olan controller Initialize() ile bağımlılık ve callback verir.
    /// </summary>
    public sealed class FailPopupView : MonoBehaviour
    {
        [Header("Root")]
        [SerializeField] private CanvasGroup _canvasGroup;
        [SerializeField] private RectTransform _popupRoot;
        [SerializeField] private Image _dimmer;

        [Header("Content")]
        [SerializeField] private TextMeshProUGUI _titleLabel;
        [SerializeField] private TextMeshProUGUI _bodyLabel;

        [Header("Actions")]
        [SerializeField] private Button _closeButton;
        [SerializeField] private Button _tryAgainButton;

        private ITweenRunner _tween;
        private AnimationConfig _config;
        private Action _onClose;
        private Action _onTryAgain;
        private bool _isClosing;
        private bool _isInitialized;

        public bool IsVisible { get; private set; }

        /// <param name="onClose">[SPEC] "return to MainScene with a close button"</param>
        /// <param name="onTryAgain">[SPEC] "replay the level with a try again button"</param>
        public void Initialize(ITweenRunner tween, AnimationConfig config,
                               Action onClose, Action onTryAgain)
        {
            if (tween == null) throw new ArgumentNullException(nameof(tween));
            if (config == null) throw new ArgumentNullException(nameof(config));

            _tween = tween;
            _config = config;
            _onClose = onClose;
            _onTryAgain = onTryAgain;

            _closeButton.onClick.AddListener(HandleClose);
            _tryAgainButton.onClick.AddListener(HandleTryAgain);

            _titleLabel.text = "Level Failed";
            _bodyLabel.text = "Out of moves!";

            _canvasGroup.alpha = 0f;
            _canvasGroup.interactable = false;
            _canvasGroup.blocksRaycasts = false;
            gameObject.SetActive(false);
            _isInitialized = true;
        }

        private void OnDestroy()
        {
            if (!_isInitialized) return;
            _closeButton.onClick.RemoveListener(HandleClose);
            _tryAgainButton.onClick.RemoveListener(HandleTryAgain);
        }

        public void Show()
        {
            if (!_isInitialized) throw new InvalidOperationException("Initialize() çağrılmadı.");
            if (IsVisible) return;

            IsVisible = true;
            _isClosing = false;
            gameObject.SetActive(true);
            StartCoroutine(ShowRoutine());
        }

        private IEnumerator ShowRoutine()
        {
            _canvasGroup.alpha = 0f;
            _canvasGroup.blocksRaycasts = true;
            _popupRoot.localScale = Vector3.one * _config.PopupOpenStartScale;

            ITweenHandle fade = _tween.FadeCanvas(_canvasGroup, 1f,
                                                  _config.PopupFadeDuration, Ease.OutQuad);
            ITweenHandle pop = _tween.Scale(_popupRoot, Vector3.one,
                                            _config.PopupOpenDuration, Ease.OutBack);

            yield return _tween.WaitFor(fade);
            yield return _tween.WaitFor(pop);

            _canvasGroup.interactable = true;
        }

        private void HandleClose()
        {
            if (_isClosing) return;
            StartCoroutine(CloseRoutine(_onClose));
        }

        private void HandleTryAgain()
        {
            if (_isClosing) return;
            StartCoroutine(CloseRoutine(_onTryAgain));
        }

        private IEnumerator CloseRoutine(Action callback)
        {
            _isClosing = true;
            _canvasGroup.interactable = false;

            ITweenHandle shrink = _tween.Scale(_popupRoot,
                                               Vector3.one * _config.PopupCloseEndScale,
                                               _config.PopupCloseDuration, Ease.InBack);
            ITweenHandle fade = _tween.FadeCanvas(_canvasGroup, 0f,
                                                  _config.PopupCloseDuration, Ease.InQuad);

            yield return _tween.WaitFor(shrink);
            yield return _tween.WaitFor(fade);

            _canvasGroup.blocksRaycasts = false;
            IsVisible = false;
            gameObject.SetActive(false);
            callback?.Invoke();
        }
    }
}

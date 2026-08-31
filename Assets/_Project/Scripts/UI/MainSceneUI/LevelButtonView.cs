using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using BlastGame.Core;
using BlastGame.Data;
using BlastGame.Vfx;

namespace BlastGame.UI.MainSceneUI
{
    [RequireComponent(typeof(Button))]
    public sealed class LevelButtonView : MonoBehaviour
    {
        public const string FinishedLabel = "Finished";
        public const string LevelLabelFormat = "Level {0}";

        [SerializeField] private Button _button;
        [SerializeField] private TextMeshProUGUI _label;
        [SerializeField] private RectTransform _pressRoot;
        [SerializeField] private float _pressedScale = 0.94f;
        [SerializeField] private float _pressDownDuration = 0.07f;
        [SerializeField] private float _pressUpDuration = 0.11f;

        private ProgressService _progress;
        private Action _onActivated;
        private ITweenRunner _tween;
        private bool _isAnimating;

        /// <summary>`ITweenRunner` DIŞARIDAN verilir — bu sınıf kendi runner'ını ÜRETMEZ
        /// (tek üretim noktası `GameManager.Awake()`, bkz. Bölüm 20.2.4).</summary>
        public void Initialize(ProgressService progress, ITweenRunner tween, Action onActivated)
        {
            _progress = progress ?? throw new ArgumentNullException(nameof(progress));
            _tween = tween ?? throw new ArgumentNullException(nameof(tween));
            _onActivated = onActivated;

            _button.onClick.RemoveListener(HandleClick);
            _button.onClick.AddListener(HandleClick);

            Refresh();
        }

        /// <summary>PlayerPrefs'ten okunan güncel değere göre metni ve tıklanabilirliği tazeler.</summary>
        public void Refresh()
        {
            bool finished = _progress.AllLevelsFinished;
            _label.text = finished
                ? FinishedLabel
                : string.Format(LevelLabelFormat, _progress.CurrentLevel);
            _button.interactable = !finished;
        }

        private void HandleClick()
        {
            if (_isAnimating) return;
            if (_progress.AllLevelsFinished) return;
            StartCoroutine(PressRoutine());
        }

        private IEnumerator PressRoutine()
        {
            _isAnimating = true;
            _button.interactable = false;

            yield return _tween.WaitFor(
                _tween.Scale(_pressRoot, Vector3.one * _pressedScale, _pressDownDuration, Ease.OutQuad));
            yield return _tween.WaitFor(
                _tween.Scale(_pressRoot, Vector3.one, _pressUpDuration, Ease.OutBack));

            _isAnimating = false;
            _onActivated?.Invoke();
        }

        private void OnDestroy()
        {
            if (_button != null) _button.onClick.RemoveListener(HandleClick);
        }
    }
}

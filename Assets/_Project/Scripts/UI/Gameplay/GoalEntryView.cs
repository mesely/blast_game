using TMPro;
using UnityEngine;
using UnityEngine.UI;
using BlastGame.Vfx;
using BlastGame.Config;

namespace BlastGame.UI
{
    /// <summary>Goal panelindeki tek bir hedef satırı: engel ikonu + kalan sayı,
    /// tamamlanınca sayı yerine yeşil tik.</summary>
    public sealed class GoalEntryView : MonoBehaviour
    {
        [SerializeField] private Image _icon;
        [SerializeField] private TextMeshProUGUI _countLabel;
        [SerializeField] private Image _checkIcon;
        [SerializeField] private RectTransform _iconRect;

        private ITweenRunner _tween;
        private AnimationConfig _config;
        private int _lastShownCount = -1;

        /// <summary>
        /// [IMPL] Bölüm 19.4.3: `fontSize = S * 0.30` (S = hücre boyutu). Yazı boyutu prefab'da
        /// SABİT olamaz — `TopBarView` hedef sayısına göre iki farklı hücre boyutu kullanır
        /// (n=1 -> büyük tek ikon, n>=2 -> küçük ızgara) ve sabit punto birinde okunmaz kalır.
        /// [IMG] p3_board_with_all_items.png ölçümü: sayı yüksekliği / ikon yüksekliği ~= 0.32.
        /// </summary>
        public void ApplyCellSize(float cellSize)
        {
            _countLabel.enableAutoSizing = false;
            _countLabel.fontSize = Mathf.Round(cellSize * CountFontRatio);
        }

        /// <summary>[IMG] p3_board_with_all_items.png: sayı/ikon yükseklik oranı.</summary>
        public const float CountFontRatio = 0.32f;

        public void Initialize(ITweenRunner tween, AnimationConfig config, Sprite iconSprite)
        {
            _tween = tween;
            _config = config;
            _icon.sprite = iconSprite;
            _checkIcon.gameObject.SetActive(false);
            _countLabel.gameObject.SetActive(true);
        }

        /// <summary>Kalan adedi yazar. Azalma olduysa punch-scale oynatır,
        /// sıfıra düştüyse tik animasyonunu tetikler.</summary>
        public void SetRemaining(int remaining, bool animate)
        {
            remaining = Mathf.Max(0, remaining);
            bool decreased = _lastShownCount >= 0 && remaining < _lastShownCount;
            _lastShownCount = remaining;

            if (remaining > 0)
            {
                _countLabel.gameObject.SetActive(true);
                _checkIcon.gameObject.SetActive(false);
                _countLabel.text = remaining.ToString();
                if (animate && decreased)
                {
                    _tween.PunchScale(_iconRect, _config.GoalPunchAmount, _config.GoalPunchDuration);
                }
                return;
            }

            _countLabel.gameObject.SetActive(false);
            if (_checkIcon.gameObject.activeSelf) return;

            _checkIcon.gameObject.SetActive(true);
            if (!animate)
            {
                _checkIcon.rectTransform.localScale = Vector3.one;
                return;
            }

            _checkIcon.rectTransform.localScale = Vector3.zero;
            _tween.Scale(_checkIcon.rectTransform, Vector3.one,
                         _config.GoalCheckDuration, Ease.OutBack);
        }
    }
}

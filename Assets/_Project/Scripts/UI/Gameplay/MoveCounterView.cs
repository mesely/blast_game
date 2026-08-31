using TMPro;
using UnityEngine;
using BlastGame.Vfx;
using BlastGame.Config;

namespace BlastGame.UI
{
    /// <summary>HUD sağ panelindeki kalan hamle sayacı.</summary>
    public sealed class MoveCounterView : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _label;
        [SerializeField] private RectTransform _labelRect;

        private ITweenRunner _tween;
        private AnimationConfig _config;
        private int _shownValue = -1;

        public void Initialize(ITweenRunner tween, AnimationConfig config)
        {
            _tween = tween;
            _config = config;
        }

        public void SetMoves(int movesLeft, bool animate)
        {
            bool decreased = _shownValue >= 0 && movesLeft < _shownValue;
            _shownValue = movesLeft;
            _label.text = movesLeft.ToString();
            if (animate && decreased)
            {
                _tween.PunchScale(_labelRect, _config.MovePunchAmount, _config.MovePunchDuration);
            }
        }
    }
}

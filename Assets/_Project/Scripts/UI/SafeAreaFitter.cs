using UnityEngine;

namespace BlastGame.UI
{
    /// <summary>Screen.safeArea'yı RectTransform anchor'larına uygular.
    /// Yalnızca seçilen kenarlarda etkilidir; board yerleşimi safe area'dan etkilenmez.</summary>
    [RequireComponent(typeof(RectTransform))]
    [DisallowMultipleComponent]
    public sealed class SafeAreaFitter : MonoBehaviour
    {
        [SerializeField] private bool _applyTop = true;
        [SerializeField] private bool _applyBottom = true;
        [SerializeField] private bool _applyLeft;
        [SerializeField] private bool _applyRight;

        private RectTransform _rect;
        private Rect _lastSafeArea;
        private Vector2Int _lastResolution;

        private void Awake()
        {
            _rect = (RectTransform)transform;
            Apply();
        }

        private void Update()
        {
            var resolution = new Vector2Int(Screen.width, Screen.height);
            if (Screen.safeArea == _lastSafeArea && resolution == _lastResolution) return;
            Apply();
        }

        private void Apply()
        {
            _lastSafeArea = Screen.safeArea;
            _lastResolution = new Vector2Int(Screen.width, Screen.height);
            if (_lastResolution.x <= 0 || _lastResolution.y <= 0) return;

            Vector2 min = _lastSafeArea.position;
            Vector2 max = _lastSafeArea.position + _lastSafeArea.size;
            min.x /= _lastResolution.x;
            min.y /= _lastResolution.y;
            max.x /= _lastResolution.x;
            max.y /= _lastResolution.y;

            _rect.anchorMin = new Vector2(_applyLeft ? min.x : 0f, _applyBottom ? min.y : 0f);
            _rect.anchorMax = new Vector2(_applyRight ? max.x : 1f, _applyTop ? max.y : 1f);
            _rect.offsetMin = Vector2.zero;
            _rect.offsetMax = Vector2.zero;
        }
    }
}

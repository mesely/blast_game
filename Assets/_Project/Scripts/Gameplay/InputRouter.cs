using UnityEngine;
using BlastGame.Board;

namespace BlastGame.Gameplay
{
    /// <summary>
    /// Ekran dokunuşunu GridPosition'a çevirir ve MoveExecutor'a iletir.
    /// Board dışına yapılan dokunuşlar sessizce yok sayılır.
    /// </summary>
    public sealed class InputRouter : MonoBehaviour
    {
        [SerializeField] private Camera _camera;

        private BoardModel _board;
        private BoardCoordinateMapper _mapper;
        private MoveExecutor _moveExecutor;
        private bool _enabled;

        public void Initialize(BoardModel board, BoardCoordinateMapper mapper, MoveExecutor moveExecutor)
        {
            _board = board;
            _mapper = mapper;
            _moveExecutor = moveExecutor;
            if (_camera == null) _camera = Camera.main;
        }

        /// <summary>
        /// Kazanma/kaybetme sonrası KALICI kilit (Bölüm 18.7 / 18.8) ve board kurulum
        /// animasyonu boyunca geçici kilit (Bölüm 9.5) için tek anahtar.
        /// </summary>
        public void SetEnabled(bool value) => _enabled = value;

        private void Update()
        {
            if (!_enabled) return;                 // kutlama/popup sırasında board'a dokunulamaz
            if (_moveExecutor == null) return;

            // Girdi kilidi: bir hamle çözülürken yeni dokunuş kabul edilmez.
            if (_moveExecutor.IsBusy) return;
            if (LevelSession.Instance != null && LevelSession.Instance.IsFinished) return;

            if (!TryGetPointerDown(out Vector3 screenPoint)) return;

            Vector3 world = _camera.ScreenToWorldPoint(screenPoint);
            world.z = 0f;

            GridPosition p = _mapper.WorldToGrid(world);
            if (!_board.IsInside(p)) return;    // board dışı -> yok say

            StartCoroutine(_moveExecutor.ResolveTap(p));
        }

        private static bool TryGetPointerDown(out Vector3 screenPoint)
        {
            if (Input.touchCount > 0)
            {
                Touch t = Input.GetTouch(0);
                if (t.phase == TouchPhase.Began)
                {
                    screenPoint = t.position;
                    return true;
                }
                screenPoint = default;
                return false;
            }

            if (Input.GetMouseButtonDown(0))    // Unity Editor'da oynanabilirlik
            {
                screenPoint = Input.mousePosition;
                return true;
            }

            screenPoint = default;
            return false;
        }
    }
}

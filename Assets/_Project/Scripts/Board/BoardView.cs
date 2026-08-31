using UnityEngine;

namespace BlastGame.Board
{
    /// <summary>
    /// Board zeminini (grid_background, 9-slice) çizer ve kamerayı grid boyutuna göre çerçeveler.
    /// Board asla ölçeklenmez; yalnızca orthographicSize değişir.
    /// </summary>
    public sealed class BoardView : MonoBehaviour
    {
        /// <summary>Board'un her yanında bırakılan en küçük dünya boşluğu (birim).</summary>
        public const float HorizontalMargin = 0.90f;
        public const float VerticalMargin = 0.50f;

        /// <summary>HUD'ın kapladığı ekran yüksekliği oranı (410 / 1920).</summary>
        public const float TopUiScreenFraction = 0.2135f;

        /// <summary>grid_background'ın board'un dışına taştığı miktar (birim).</summary>
        public const float FramePadding = 0.15f;

        [SerializeField] private SpriteRenderer _background;
        [SerializeField] private Camera _camera;

        private BoardCoordinateMapper _mapper;

        public BoardCoordinateMapper Mapper => _mapper;

        public BoardCoordinateMapper Build(int width, int height, Sprite gridBackground)
        {
            float aspect = (float)Screen.width / Screen.height;
            float size = ComputeOrthographicSize(width, height, aspect);

            _camera.orthographic = true;
            _camera.orthographicSize = size;
            _camera.transform.position = new Vector3(0f, 0f, -10f);

            Vector2 center = new Vector2(0f, -TopUiScreenFraction * size);
            _mapper = new BoardCoordinateMapper(width, height, center);

            _background.sprite = gridBackground;
            _background.drawMode = SpriteDrawMode.Sliced;
            _background.size = new Vector2(
                width  * BoardCoordinateMapper.CellSize + 2f * FramePadding,
                height * BoardCoordinateMapper.CellSize + 2f * FramePadding);
            _background.sortingOrder = SortingOffsets.BoardBackground;
            _background.transform.position = new Vector3(center.x, center.y, 0f);

            return _mapper;
        }

        /// <summary>Board'un ekrana sığması için gereken ortografik yarı-yükseklik.</summary>
        public static float ComputeOrthographicSize(int width, int height, float aspect)
        {
            float byWidth  = (width  + 2f * HorizontalMargin) / (2f * aspect);
            float byHeight = (height + 2f * VerticalMargin) / (2f * (1f - TopUiScreenFraction));
            return Mathf.Max(byWidth, byHeight);
        }
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BlastGame.Board;

namespace BlastGame.Items
{
    /// <summary>Board'a konabilen her şeyin soyut kökü.</summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public abstract class GridItem : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer _renderer;

        /// <summary>Anchor hücre (çok hücreli itemlerde SOL-ALT hücre).</summary>
        public GridPosition Position { get; internal set; }

        /// <summary>Kapladığı hücre sayısı (genişlik, yükseklik). Varsayılan 1x1.</summary>
        public virtual Vector2Int Footprint => Vector2Int.one;

        /// <summary>Anchor'un okunabilir adı; Position ile aynı değer.</summary>
        public GridPosition AnchorPosition => Position;

        /// <summary>Gravity bu item'i aşağı taşıyabilir mi?</summary>
        public abstract bool CanFall { get; }

        /// <summary>Üstündeki itemlerin içinden geçmesini engeller mi?</summary>
        public abstract bool BlocksFall { get; }

        /// <summary>Level hedefi sayılan bir engel mi? (GoalTracker bunu sayar)</summary>
        public virtual bool IsObstacleGoal => false;

        /// <summary>
        /// Bu item'ın çizim katmanı ofseti (Bölüm 7.6 `SortingOffsets`).
        /// Türler override eder: `ObstacleItem` → `Obstacle`, `CubeItem` → `Cube`,
        /// `SpecialItem` → `SpecialItem`. Böylece sıralama da polimorfiktir.
        /// </summary>
        public abstract int SortingLayerOffset { get; }

        public SpriteRenderer Renderer => _renderer;

        protected virtual void Reset()
        {
            _renderer = GetComponent<SpriteRenderer>();
        }

        protected virtual void Awake()
        {
            if (_renderer == null) _renderer = GetComponent<SpriteRenderer>();
        }

        /// <summary>Board'a yerleştirildiğinde çağrılır (ilk kurulum + her gravity hareketi sonrası).</summary>
        public abstract void OnPlaced(BoardModel board, GridPosition p);

        /// <summary>Yok edilirken oynatılacak parçacık/efekt. Sahne nesnesini yok ETMEZ.</summary>
        public abstract void PlayDestroyVfx();

        /// <summary>
        /// Alt satırlar üstteki satırların önünde çizilir.
        /// [IMG] p3_board_with_all_items.png: alt satır küpleri üsttekilerin alt kenarını örtüyor.
        /// </summary>
        public virtual void SetSortingOrder(int order)
        {
            if (_renderer != null) _renderer.sortingOrder = order;
        }

        /// <summary>
        /// Toplanma/patlama sırasında item'ı geçici olarak diğerlerinin ÜSTÜNE çıkarır
        /// (`GameConfig.GatherSortingBoost`). Item board'dan sökülmeden önce kullanılır;
        /// [SPEC] "cubes need to animate to the clicked cell" sırasında uçan küpler
        /// komşularının altında kaybolmasın diye gereklidir.
        /// </summary>
        public void ApplySortingBoost(int boost)
        {
            if (_renderer != null) _renderer.sortingOrder += boost;
        }

        /// <summary>Anında konumlandırma (board kurulumu, snap).</summary>
        public void SnapTo(Vector3 world)
        {
            transform.position = world;
        }

        /// <summary>
        /// Kodla yazılmış lineer/eğrili hareket. Physics veya Animator KULLANILMAZ.
        /// Çağıran coroutine ile sürer: yield return item.MoveTo(...)
        /// </summary>
        public IEnumerator MoveTo(Vector3 worldTarget, float duration, AnimationCurve ease)
        {
            if (duration <= 0f)
            {
                transform.position = worldTarget;
                yield break;
            }

            Vector3 start = transform.position;
            float t = 0f;
            while (t < duration)
            {
                t += Time.deltaTime;
                float k = Mathf.Clamp01(t / duration);
                if (ease != null) k = ease.Evaluate(k);
                transform.position = Vector3.LerpUnclamped(start, worldTarget, k);
                yield return null;
            }
            transform.position = worldTarget;
        }

        /// <summary>Kapladığı tüm hücreler. 1x1 itemlerde tek eleman döner.</summary>
        public IEnumerable<GridPosition> OccupiedCells
        {
            get
            {
                Vector2Int fp = Footprint;
                for (int dx = 0; dx < fp.x; dx++)
                for (int dy = 0; dy < fp.y; dy++)
                    yield return new GridPosition(Position.X + dx, Position.Y + dy);
            }
        }
    }
}

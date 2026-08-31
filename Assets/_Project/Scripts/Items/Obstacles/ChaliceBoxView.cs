// Assets/_Project/Scripts/Items/Obstacles/ChaliceBoxView.cs
// [IMPL] Unity, her MonoBehaviour'ı DOSYA ADIYLA EŞLEŞEN kendi dosyasında ister;
// aksi halde bileşenin script referansı boş kalır ve prefab bağlantısı kopar.
using System.Collections;
using System.Collections.Generic;
using BlastGame.Board;
using BlastGame.Config;
using BlastGame.Vfx;
using UnityEngine;

namespace BlastGame.Items
{
    /// <summary>2x2 dolabın görsel katmanı: arka plan + kapı + N kadeh.</summary>
    public sealed class ChaliceBoxView : MonoBehaviour
    {
        // [IMG] p3_board_with_all_items.png ölçümleri (kaynak sanat pikseli, 300x300 dolap içinde)
        private const float UpperShelfY =  55f;
        private const float LowerShelfY = -62f;
        private const float ChaliceStepX = 48f;
        private const int   MaxPerShelf  = 5;

        [SerializeField] private SpriteRenderer _background;   // ChaliceBoxBg.png
        [SerializeField] private SpriteRenderer _doors;        // ChaliceBoxDoors.png
        [SerializeField] private Transform _chaliceRoot;
        [SerializeField] private SpriteRenderer _chalicePrefab; // Chalice.png (77x90)

        private readonly List<SpriteRenderer> _chalices = new List<SpriteRenderer>(10);
        private ItemSpriteLibrary _sprites;
        private float _ppu = 100f;

        public void Initialize(ItemSpriteLibrary sprites)
        {
            _sprites = sprites;
            _ppu = sprites.PixelsPerUnit;
            _background.sprite = sprites.ChaliceBoxBackground;
            _doors.sprite = sprites.ChaliceBoxDoors;
        }

        public void ShowDoor() => _doors.enabled = true;

        /// <summary>
        /// Kapı ve kadeh katmanlarını GÖVDENİN sıralamasına göre yeniden konumlandırır.
        /// [SPEC]/[IMG] Bölüm 7.6: ChaliceBox kapısı ve kadehler gövdenin ÜSTÜNE çizilir
        /// (`SortingOffsets.ObstacleOverlay` = 2). `OnPlaced` gövdenin satır sırasını
        /// belirledikten SONRA çağrılmalıdır; aksi halde kapı gövdenin arkasında kalır.
        /// </summary>
        public void RefreshOverlaySorting()
        {
            if (_background == null) return;
            int overlay = _background.sortingOrder
                        + (SortingOffsets.ObstacleOverlay - SortingOffsets.Obstacle);
            if (_doors != null) _doors.sortingOrder = overlay;
            for (int i = 0; i < _chalices.Count; i++)
                if (_chalices[i] != null) _chalices[i].sortingOrder = overlay + 1 + i;
        }

        /// <summary>
        /// [IMG] Her raf en fazla 5 kadeh. N için: alt raf ceil(N/2), üst raf floor(N/2).
        /// Kadehler yatayda ortalanır ve 48 px adımla dizilir (hafif bindirme).
        /// </summary>
        public void SetChaliceCount(int n)
        {
            n = Mathf.Clamp(n, 0, MaxPerShelf * 2);
            int lower = Mathf.CeilToInt(n / 2f);
            int upper = n - lower;

            EnsurePool(n);

            int index = 0;
            PlaceShelf(ref index, lower, LowerShelfY);
            PlaceShelf(ref index, upper, UpperShelfY);

            for (int i = n; i < _chalices.Count; i++) _chalices[i].enabled = false;
        }

        /// <summary>Toplanan kadehleri uçur, sonra kalan sayıya göre rafları yeniden diz.</summary>
        public void CollectChalices(int amount, int remaining)
        {
            StartCoroutine(CollectRoutine(amount, remaining));
        }

        private IEnumerator CollectRoutine(int amount, int remaining)
        {
            int alive = Mathf.Min(amount, _chalices.Count);
            for (int i = 0; i < alive; i++)
            {
                SpriteRenderer sr = _chalices[i];
                if (sr == null || !sr.enabled) continue;
                VfxService.InstanceOrNull?.PlayChaliceCollect(sr.transform.position);
                sr.enabled = false;
            }
            yield return null;
            SetChaliceCount(remaining);
        }

        private void PlaceShelf(ref int index, int count, float shelfY)
        {
            for (int i = 0; i < count; i++)
            {
                float x = (i - (count - 1) * 0.5f) * ChaliceStepX;
                SpriteRenderer sr = _chalices[index++];
                sr.enabled = true;
                sr.transform.localPosition = new Vector3(x / _ppu, shelfY / _ppu, 0f);
                // Sağdaki kadeh soldakinin üstüne binsin (görseldeki bindirme yönü).
                sr.sortingOrder = _background.sortingOrder
                               + (SortingOffsets.ObstacleOverlay - SortingOffsets.Obstacle) + 1 + i;
            }
        }

        private void EnsurePool(int n)
        {
            while (_chalices.Count < n)
            {
                SpriteRenderer sr = Instantiate(_chalicePrefab, _chaliceRoot);
                sr.sprite = _sprites.Chalice;
                _chalices.Add(sr);
            }
        }

        /// <summary>[SPEC] "Destroying the door moves it to the next phase."</summary>
        public void PlayDoorBreak()
        {
            _doors.enabled = false;
            VfxService.InstanceOrNull?.PlayBurst(_sprites.ChaliceBoxDoorParticles, transform.position, 10);
        }

        /// <summary>Kutu tamamen temizlendiğinde dolabın kendisi parçalanır.</summary>
        public void PlayBoxBreak()
        {
            VfxService.InstanceOrNull?.PlayBurst(_sprites.ChaliceBoxBodyParticles, transform.position, 5);
            _background.enabled = false;
            for (int i = 0; i < _chalices.Count; i++) _chalices[i].enabled = false;
        }
    }
}

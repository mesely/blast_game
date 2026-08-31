using System;
using UnityEngine;
using BlastGame.Data;
using BlastGame.Items;
using BlastGame.Config;

namespace BlastGame.Board
{
    public sealed class BoardBuilder : MonoBehaviour
    {
        [Header("Item Prefabs")]
        [SerializeField] private CubeItem            _cubePrefab;
        [SerializeField] private RocketItem          _rocketPrefab;
        [SerializeField] private TntItem             _tntPrefab;
        [SerializeField] private StoneObstacle       _stonePrefab;
        [SerializeField] private VaseObstacle        _vasePrefab;
        [SerializeField] private ChaliceBoxObstacle  _chaliceBoxPrefab;

        [Header("Config")]
        [SerializeField] private ItemSpriteLibrary _sprites;
        [SerializeField] private GameConfig        _config;   // engel canları (Bölüm 18.10)

        /// <summary>`CubeSpawner` yeni küpleri bu prefabtan üretir (Bölüm 12.6).
        /// Prefab sahipliği tek yerdedir: BoardBuilder.</summary>
        public CubeItem CubePrefab => _cubePrefab;

        private BoardCoordinateMapper _mapper;
        private Transform _itemRoot;

        /// <summary>
        /// LevelData'dan dolu bir BoardModel üretir ve sahne nesnelerini itemRoot altına kurar.
        /// </summary>
        public BoardModel Build(LevelData data, Transform itemRoot, BoardCoordinateMapper mapper)
        {
            _itemRoot = itemRoot;
            _mapper   = mapper;

            int w = data.grid_width;
            int h = data.grid_height;

            // --- 1. GEÇİŞ: kodları çöz ---
            var codes = new LevelItemCode[w, h];
            for (int i = 0; i < data.grid.Length; i++)
            {
                int x = i % w;
                int y = i / w;                       // [SPEC] "starts from the bottom left ... ends at the top right"
                if (!LevelItemCodeParser.TryParse(data.grid[i], out LevelItemCode code))
                {
                    Debug.LogError($"[BoardBuilder] level {data.level_number}: bilinmeyen kod '{data.grid[i]}' @ index {i}. 'rand' varsayildi.");
                    code = LevelItemCode.Random;
                }
                codes[x, y] = code;
            }

            // --- 2. GEÇİŞ: nesneleri kur ---
            var board = new BoardModel(w, h);
            var consumed = new bool[w, h];           // chalice box'ın 4 hücresi tek kez işlensin

            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                if (consumed[x, y]) continue;

                var pos  = new GridPosition(x, y);
                var code = codes[x, y];

                if (LevelItemCodeParser.IsChaliceBoxPart(code))
                {
                    BuildChaliceBox(board, codes, consumed, pos, data.level_number);
                    continue;
                }

                GridItem item = CreateSingleCellItem(code);
                if (item == null) continue;

                board.Place(item, pos);
                item.SnapTo(_mapper.CellToWorld(pos, item.Footprint));
                consumed[x, y] = true;
            }

            return board;
        }

        // ---------------------------------------------------------------- ÇALIŞMA ZAMANI ÜRETİMİ
        // Prefablar YALNIZCA bu sınıfta tutulur (tek sahiplik). `SpecialItemFactory` hamle
        // sırasında özel item doğururken bu iki metodu çağırır.

        /// <summary>Yeni bir roket üretir (yönü çağıran verir).</summary>
        public RocketItem SpawnRocket(GridPosition at)
        {
            RocketItem rocket = Instantiate(_rocketPrefab, _itemRoot);
            rocket.Initialize(_sprites, RocketOrientation.Horizontal);
            rocket.SnapTo(_mapper.CellToWorld(at, rocket.Footprint));
            return rocket;
        }

        /// <summary>Yeni bir TNT üretir.</summary>
        public TntItem SpawnTnt(GridPosition at)
        {
            TntItem tnt = Instantiate(_tntPrefab, _itemRoot);
            tnt.Initialize(_sprites);
            tnt.SnapTo(_mapper.CellToWorld(at, tnt.Footprint));
            return tnt;
        }

        private GridItem CreateSingleCellItem(LevelItemCode code)
        {
            switch (code)
            {
                case LevelItemCode.Red:    return NewCube(CubeColor.Red);
                case LevelItemCode.Green:  return NewCube(CubeColor.Green);
                case LevelItemCode.Blue:   return NewCube(CubeColor.Blue);
                case LevelItemCode.Yellow: return NewCube(CubeColor.Yellow);
                case LevelItemCode.Random: return NewCube(RandomCubeColor());

                case LevelItemCode.VerticalRocket:
                {
                    var r = Instantiate(_rocketPrefab, _itemRoot);
                    r.Initialize(_sprites, RocketOrientation.Vertical);   // [SPEC] "vro: Vertical Rocket"
                    return r;
                }
                case LevelItemCode.HorizontalRocket:
                {
                    var r = Instantiate(_rocketPrefab, _itemRoot);
                    r.Initialize(_sprites, RocketOrientation.Horizontal); // [SPEC] "hro: Horizontal Rocket"
                    return r;
                }

                // DİKKAT: Her engel/özel item `Initialize` ile KURULUR. Atlanırsa `_health == 0`
                // kalır ve engel daha başlangıçta "yok edilmiş" sayılır (`IsDestroyed == true`),
                // hiçbir hasarı kabul etmez; ayrıca sprite'ı atanmaz.
                case LevelItemCode.Tnt:
                {
                    var tnt = Instantiate(_tntPrefab, _itemRoot);
                    tnt.Initialize(_sprites);
                    return tnt;
                }
                case LevelItemCode.Stone:
                {
                    var s = Instantiate(_stonePrefab, _itemRoot);
                    s.Initialize(_config, _sprites);   // [SPEC] "Can be cleared with one damage."
                    return s;
                }
                case LevelItemCode.Vase:
                {
                    var v = Instantiate(_vasePrefab, _itemRoot);
                    v.Initialize(_config, _sprites);   // [SPEC] "Can be cleared with two damages."
                    return v;
                }

                default:
                    Debug.LogError($"[BoardBuilder] islenemeyen kod {code}");
                    return null;
            }
        }

        private CubeItem NewCube(CubeColor color)
        {
            var cube = Instantiate(_cubePrefab, _itemRoot);
            cube.Initialize(color, _sprites);
            return cube;
        }

        /// <summary>
        /// [SPEC] "rand: One of random colors(r, g, b, y)"
        /// [IMPL] Doküman "başlangıçta eşleşme olmasın" gibi HİÇBİR kısıt koymuyor
        ///        -> düz uniform rastgele. Kısıt EKLENMEZ.
        /// </summary>
        public static CubeColor RandomCubeColor()
            => (CubeColor)UnityEngine.Random.Range(0, CubeColorExtensions.Count);

        private void BuildChaliceBox(BoardModel board, LevelItemCode[,] codes, bool[,] consumed,
                                     GridPosition p, int levelNumber)
        {
            if (codes[p.X, p.Y] != LevelItemCode.ChaliceBoxBL)
            {
                // Buraya düşmek = eşleşmemiş bir köşe kodu. Level datası bozuk.
                Debug.LogError($"[BoardBuilder] level {levelNumber}: eslesmemis chalice box parcasi " +
                               $"{codes[p.X, p.Y]} @ {p}. Hucre BOS birakildi.");
                consumed[p.X, p.Y] = true;
                return;
            }

            int w = board.Width, h = board.Height;
            bool fits = p.X + 1 < w && p.Y + 1 < h;
            bool cornersOk = fits
                && codes[p.X + 1, p.Y]     == LevelItemCode.ChaliceBoxBR
                && codes[p.X,     p.Y + 1] == LevelItemCode.ChaliceBoxTL
                && codes[p.X + 1, p.Y + 1] == LevelItemCode.ChaliceBoxTR;

            if (!cornersOk)
            {
                Debug.LogError($"[BoardBuilder] level {levelNumber}: cbBL @ {p} icin eksik/yanlis kose " +
                               $"(beklenen cbBR/cbTL/cbTR). Kutu OLUSTURULMADI, 4 hucre bos birakildi.");
                consumed[p.X, p.Y] = true;
                if (p.X + 1 < w) consumed[p.X + 1, p.Y] = true;
                if (p.Y + 1 < h) consumed[p.X, p.Y + 1] = true;
                if (fits)        consumed[p.X + 1, p.Y + 1] = true;
                return;
            }

            var box = Instantiate(_chaliceBoxPrefab, _itemRoot);
            box.Initialize(_config, _sprites);   // [SPEC] "Goal: Collect 10 chalices." + door fazı canı
            box.SetOrigin(p);                    // anchor = cbBL (sol-alt hücre)

            // Tek referans, 4 hücre: BoardModel.Place bunu Footprint(2,2) sayesinde kendisi yapar.
            board.Place(box, p);
            box.SnapTo(_mapper.CellToWorld(p, box.Footprint));

            consumed[p.X,     p.Y]     = true;
            consumed[p.X + 1, p.Y]     = true;
            consumed[p.X,     p.Y + 1] = true;
            consumed[p.X + 1, p.Y + 1] = true;
        }
    }
}

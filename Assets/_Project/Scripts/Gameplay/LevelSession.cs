// Assets/_Project/Scripts/Gameplay/LevelSession.cs
using System;
using BlastGame.Board;
using BlastGame.Config;
using BlastGame.Core;
using BlastGame.Data;
using BlastGame.Items;
using BlastGame.UI;
using BlastGame.Vfx;
using UnityEngine;

namespace BlastGame.Gameplay
{
    public enum LevelOutcome { InProgress, Won, Failed }

    /// <summary>
    /// Bir level oturumunun durumu: veri, kalan hamle, sonuç.
    /// [SPEC] "A move is spent after a valid tap operation."
    /// [SPEC] "The level will be won if all obstacles are cleared within a given move count."
    /// </summary>
    public sealed class LevelSession : MonoSingleton<LevelSession>
    {
        public LevelData Data { get; private set; }
        public int MovesLeft { get; private set; }
        public LevelOutcome Outcome { get; private set; } = LevelOutcome.InProgress;
        public bool IsFinished => Outcome != LevelOutcome.InProgress;

        /// <summary>Kalan hamle değişti (MoveCounterView dinler).</summary>
        public event Action<int> MovesChanged;
        public event Action LevelWon;
        public event Action LevelFailed;

        // ---------------------------------------------------------------- sahne referansları
        [Header("Board")]
        [SerializeField] private BoardView    _boardView;
        [SerializeField] private BoardBuilder _boardBuilder;
        [SerializeField] private Transform    _itemsRoot;

        [Header("Girdi & VFX")]
        [SerializeField] private InputRouter _inputRouter;
        [SerializeField] private VfxService  _vfxService;

        [Header("UI")]
        [SerializeField] private TopBarView          _topBarView;
        [SerializeField] private FailPopupView       _failPopup;
        [SerializeField] private WinCelebrationView  _winCelebration;

        private GoalTracker  _goalTracker;
        private MoveExecutor _moveExecutor;

        /// <summary>
        /// LevelScene'in KOMPOZİSYON KÖKÜ (Bölüm 4.6 / 7.11). Ayrı bir `LevelSceneController`
        /// sınıfı YOKTUR. Adım sırası kritiktir: her adım bir öncekinin çıktısına bağlıdır.
        /// </summary>
        private void Start()
        {
            GameManager game = GameManager.Instance;
            GameConfig        gameConfig = game.Config;
            AnimationConfig   anim       = game.Animation;
            ItemSpriteLibrary sprites    = game.Sprites;
            ITweenRunner      tween      = game.Tween;

            // 1. Seviye verisi
            LevelData data = game.Levels.Load(game.Progress.CurrentLevel);

            // 2. [SPEC] "move_count: given move count for the level"
            Initialize(data);

            // 3. Kamera + board zemini; hücre <-> dünya dönüşümü
            BoardCoordinateMapper mapper =
                _boardView.Build(data.grid_width, data.grid_height, sprites.GridBackground);

            // 4. [SPEC] grid "starts from the bottom left ... ends at the top right"
            BoardModel model = _boardBuilder.Build(data, _itemsRoot, mapper);

            // 5. VFX havuzları (servis yoksa oyun kuralları aynen işler — Bölüm 4.5)
            if (_vfxService != null) _vfxService.Initialize(mapper);

            // 6. [SPEC] "Obstacles are goals of levels."
            _goalTracker = new GoalTracker();
            _goalTracker.BuildFrom(model, gameConfig);

            // 7. Gameplay sistemleri — hepsi constructor/Initialize ile bağlanır (DI kütüphanesi YOK)
            MatchFinder       matchFinder       = new MatchFinder(model);
            HintService       hintService       = new HintService(model, matchFinder);
            BlastResolver     blastResolver     = new BlastResolver(model, _goalTracker);
            ComboResolver     comboResolver     = new ComboResolver(model, mapper, anim, gameConfig);
            ExplosionResolver explosionResolver = new ExplosionResolver(model, gameConfig, anim, _vfxService);
            SpecialItemFactory specialFactory   = new SpecialItemFactory(model, _boardBuilder, mapper, gameConfig, anim);
            GravitySystem     gravity           = new GravitySystem(model, mapper, anim, this);
            CubeSpawner       spawner           = new CubeSpawner(model, mapper, anim, sprites,
                                                                  _boardBuilder.CubePrefab, _itemsRoot, this);

            _moveExecutor = new MoveExecutor(model, matchFinder, hintService, blastResolver,
                                             comboResolver, explosionResolver, specialFactory,
                                             gravity, spawner, _goalTracker, this);
            _inputRouter.Initialize(model, mapper, _moveExecutor);

            // 8. HUD ilk değerleriyle çizilir
            _topBarView.Initialize(this, _goalTracker, sprites, tween, anim);

            // 9. Kazanma/kaybetme akışlarının TEK kurulum noktası
            _failPopup.Initialize(tween, anim,
                onClose:    game.GoToMainScene,     // [SPEC] "return to MainScene with a close button"
                onTryAgain: game.RestartLevel);     // [SPEC] "replay the level with a try again button"

            _winCelebration.Initialize(tween, anim, onContinue: () =>
            {
                game.Progress.AdvanceLevel();       // [SPEC] son oynanan level yerelde kalıcı
                game.GoToMainScene();               // [SPEC] "MainScene should be loaded"
            });

            LevelWon    += OnLevelWon;
            LevelFailed += OnLevelFailed;

            // 10. [SPEC] "Cube groups should display a special item logo as a hint..."
            hintService.Refresh();

            // 11. Girdi açılır
            _inputRouter.SetEnabled(true);
        }

        protected override void OnDestroy()
        {
            LevelWon    -= OnLevelWon;
            LevelFailed -= OnLevelFailed;
            base.OnDestroy();
        }

        public void Initialize(LevelData data)
        {
            Data = data;
            MovesLeft = data.move_count;
            Outcome = LevelOutcome.InProgress;
            MovesChanged?.Invoke(MovesLeft);
        }

        /// <summary>
        /// [SPEC] "A move is spent after a valid tap operation."
        /// Geçersiz tap (boş hücre, tek küp, engel) hamle HARCAMAZ -> MoveExecutor çağırmaz.
        /// </summary>
        public void SpendMove()
        {
            if (IsFinished) return;
            MovesLeft = Mathf.Max(0, MovesLeft - 1);
            MovesChanged?.Invoke(MovesLeft);
        }

        /// <summary>
        /// Hamle TAMAMEN oturduktan sonra (gravity + refill + zincirler bitince) çağrılır.
        /// Sıra kritiktir: ÖNCE kazanma, SONRA kaybetme.
        /// </summary>
        public LevelOutcome Evaluate(GoalTracker goals)
        {
            if (IsFinished) return Outcome;

            if (goals.AllCleared)                 // [SPEC] "all obstacles are cleared"
            {
                Outcome = LevelOutcome.Won;
                LevelWon?.Invoke();
                return Outcome;
            }

            if (MovesLeft <= 0)                   // [SPEC] "within a given move count"
            {
                Outcome = LevelOutcome.Failed;
                LevelFailed?.Invoke();
                return Outcome;
            }

            return LevelOutcome.InProgress;
        }

        // LevelSession (Bölüm 7.11 adım 9'da bağlanır) — kazanma dinleyicisi
        private void OnLevelWon()
        {
            _inputRouter.SetEnabled(false);   // girdi KİLİTLİ kalır
            // [SPEC] "Celebration particles and animation should be shown to the user"
            _winCelebration.Play();           // star.png + additive_particle_star.png,
                                              // "Perfect!" + "Tap To Continue" ([IMG] p1_win_celebration)
        }

        private void OnLevelFailed()
        {
            _inputRouter.SetEnabled(false);                 // girdi KİLİTLİ
            // [SPEC] "A fail popup should be shown to the user, which has options to return to MainScene
            //         with a close button and replay the level with a try again button."
            _failPopup.Show();   // callback'ler Initialize(...) ile verildi (Bölüm 7.11 adım 9 / 19.5.4)
            // İLERLEME ARTMAZ: ProgressService'e HİÇBİR çağrı yapılmaz.
        }
    }
}

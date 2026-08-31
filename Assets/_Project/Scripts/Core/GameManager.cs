using UnityEngine;
using BlastGame.Config;
using BlastGame.Data;
using BlastGame.Vfx;

namespace BlastGame.Core
{
    [DefaultExecutionOrder(-100)]
    public sealed class GameManager : MonoSingleton<GameManager>
    {
        [SerializeField] private SceneLoader _sceneLoader;

        [SerializeField] private GameConfig _gameConfig;
        [SerializeField] private AnimationConfig _animationConfig;
        [SerializeField] private ItemSpriteLibrary _sprites;

        private ProgressService _progress;
        private LevelRepository _levels;
        private ITweenRunner _tween;

        public ProgressService Progress => _progress;
        public LevelRepository Levels => _levels;

        /// <summary>Projedeki TEK tween motoru örneği (Bölüm 20.2.4).
        /// Hiçbir sınıf kendi runner'ını üretmez; hepsi bunu `Initialize(...)` ile alır.</summary>
        public ITweenRunner Tween => _tween;

        public GameConfig Config => _gameConfig;
        public AnimationConfig Animation => _animationConfig;
        public ItemSpriteLibrary Sprites => _sprites;

        protected override bool Persistent => true;

        protected override void Awake()
        {
            base.Awake();
            if (Instance != this) return;

            _progress = new ProgressService();
            _levels = new LevelRepository();
            _tween = TweenRunnerFactory.Create(gameObject);

            Application.targetFrameRate = 60;
            QualitySettings.vSyncCount = 1;
        }

        public void GoToMainScene() => _sceneLoader.Load(SceneLoader.MainSceneName);

        public void StartCurrentLevel()
        {
            if (_progress.AllLevelsFinished) return;   // "Finished" durumunda etkisiz
            _sceneLoader.Load(SceneLoader.LevelSceneName);
        }

        public void RestartLevel() => _sceneLoader.Load(SceneLoader.LevelSceneName);
    }
}

using UnityEngine;
using BlastGame.Items;

namespace BlastGame.Config
{
    [CreateAssetMenu(menuName = "BlastGame/Item Sprite Library", fileName = "ItemSpriteLibrary")]
    public sealed class ItemSpriteLibrary : ScriptableObject
    {
        [Header("Global")]
        [SerializeField] private float _pixelsPerUnit = 100f;

        [Header("Cubes — DefaultState (index: Red, Green, Blue, Yellow)")]
        [SerializeField] private Sprite[] _cubeDefault = new Sprite[4];
        [Header("Cubes — RocketState (rocket hint)")]
        [SerializeField] private Sprite[] _cubeRocketHint = new Sprite[4];
        [Header("Cubes — TntState (tnt hint)")]
        [SerializeField] private Sprite[] _cubeTntHint = new Sprite[4];
        [Header("Cubes — Particles")]
        [SerializeField] private Sprite[] _cubeParticle = new Sprite[4];

        [Header("Vase")]
        [SerializeField] private Sprite _vaseIntact;                 // vase_01.png  (health 2)
        [SerializeField] private Sprite _vaseCracked;                // vase_02.png  (health 1)
        [SerializeField] private Sprite[] _vaseParticles = new Sprite[3];

        [Header("Stone")]
        [SerializeField] private Sprite _stone;                      // stone.png
        [SerializeField] private Sprite[] _stoneParticles = new Sprite[3];

        [Header("Chalice Box")]
        [SerializeField] private Sprite _chaliceBoxBackground;       // ChaliceBoxBg.png (300x300)
        [SerializeField] private Sprite _chaliceBoxDoors;            // ChaliceBoxDoors.png
        [SerializeField] private Sprite _chalice;                    // Chalice.png
        [SerializeField] private Sprite[] _chaliceBoxBodyParticles = new Sprite[5];
        [SerializeField] private Sprite[] _chaliceBoxDoorParticles = new Sprite[10];

        [Header("Special Items")]
        [SerializeField] private Sprite _tnt;                        // TNT.png
        [SerializeField] private Sprite[] _tntParticles = new Sprite[2];
        [SerializeField] private Sprite _horizontalRocket;           // horizontal_rocket.png
        [SerializeField] private Sprite _verticalRocket;             // vertical_rocket.png
        [SerializeField] private Sprite _rocketPartLeft;             // horizontal_rocket_part_left.png
        [SerializeField] private Sprite _rocketPartRight;            // horizontal_rocket_part_right.png
        [SerializeField] private Sprite _rocketPartTop;              // vertical_rocket_part_top.png
        [SerializeField] private Sprite _rocketPartBottom;           // vertical_rocket_part_bottom.png
        [SerializeField] private Sprite _rocketSmokeParticle;        // particle_smoke.png
        [SerializeField] private Sprite _rocketStarParticle;         // particle_star.png

        [Header("Board & HUD")]
        [SerializeField] private Sprite _gridBackground;             // grid_background.png
        [SerializeField] private Sprite _topUi;                      // top_ui.png
        [SerializeField] private Sprite _goalCheck;                  // goal_check.png

        [Header("Popup")]
        [SerializeField] private Sprite _popupBase;                  // popup_base.png
        [SerializeField] private Sprite _popupRibbon;                // popup_ribbon.png
        [SerializeField] private Sprite _popupCloseButton;           // close_button.png

        [Header("Celebration")]
        [SerializeField] private Sprite _celebrationStar;            // star.png
        [SerializeField] private Sprite _celebrationStarParticle;    // additive_particle_star.png

        [Header("Menu")]
        [SerializeField] private Sprite _menuButtonBody;             // UI/Menu/button.png
        [SerializeField] private Sprite _menuButtonFrame;            // UI/Menu/button_frame.png
        [SerializeField] private Sprite _menuBackground;             // Menu/background.png

        public float PixelsPerUnit => _pixelsPerUnit;

        public Sprite CubeDefault(CubeColor color)    => _cubeDefault[(int)color];
        public Sprite CubeRocketHint(CubeColor color) => _cubeRocketHint[(int)color];
        public Sprite CubeTntHint(CubeColor color)    => _cubeTntHint[(int)color];
        public Sprite CubeParticle(CubeColor color)   => _cubeParticle[(int)color];

        /// <summary>
        /// Küpün görsel durumuna göre doğru sprite'ı verir — `CubeItem.SetVisualState` ve
        /// `HintService` bunu kullanır (Bölüm 8.7 / 10.4).
        /// [SPEC] "Cube groups should display a special item logo as a hint on them if they are
        /// eligible to create one."
        /// </summary>
        public Sprite GetCubeSprite(CubeColor color, CubeVisualState state)
        {
            switch (state)
            {
                case CubeVisualState.RocketHint: return CubeRocketHint(color);
                case CubeVisualState.TntHint:    return CubeTntHint(color);
                default:                         return CubeDefault(color);
            }
        }

        public Sprite VaseIntact => _vaseIntact;
        public Sprite VaseCracked => _vaseCracked;
        public Sprite[] VaseParticles => _vaseParticles;

        public Sprite Stone => _stone;
        public Sprite[] StoneParticles => _stoneParticles;

        public Sprite ChaliceBoxBackground => _chaliceBoxBackground;
        public Sprite ChaliceBoxDoors => _chaliceBoxDoors;
        public Sprite Chalice => _chalice;
        public Sprite[] ChaliceBoxBodyParticles => _chaliceBoxBodyParticles;
        public Sprite[] ChaliceBoxDoorParticles => _chaliceBoxDoorParticles;

        public Sprite Tnt => _tnt;
        public Sprite[] TntParticles => _tntParticles;
        public Sprite HorizontalRocket => _horizontalRocket;
        public Sprite VerticalRocket => _verticalRocket;
        public Sprite RocketPartLeft => _rocketPartLeft;
        public Sprite RocketPartRight => _rocketPartRight;
        public Sprite RocketPartTop => _rocketPartTop;
        public Sprite RocketPartBottom => _rocketPartBottom;
        public Sprite RocketSmokeParticle => _rocketSmokeParticle;
        public Sprite RocketStarParticle => _rocketStarParticle;

        public Sprite GridBackground => _gridBackground;
        public Sprite TopUi => _topUi;
        public Sprite GoalCheck => _goalCheck;

        public Sprite PopupBase => _popupBase;
        public Sprite PopupRibbon => _popupRibbon;
        public Sprite PopupCloseButton => _popupCloseButton;

        public Sprite CelebrationStar => _celebrationStar;
        public Sprite CelebrationStarParticle => _celebrationStarParticle;

        public Sprite MenuButtonBody => _menuButtonBody;
        public Sprite MenuButtonFrame => _menuButtonFrame;
        public Sprite MenuBackground => _menuBackground;
    }
}

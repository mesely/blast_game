using UnityEngine;

namespace BlastGame.Config
{
    /// <summary>Bölüm 20.1 tablosundaki TÜM süre/parametre değerlerinin tek kaynağı.
    /// Kodda hiçbir yerde çıplak süre sabiti (magic number) bulunmaz.</summary>
    [CreateAssetMenu(menuName = "BlastGame/Animation Config", fileName = "AnimationConfig")]
    public sealed class AnimationConfig : ScriptableObject
    {
        [Header("Global")]
        [Range(0.25f, 3f)] public float GlobalSpeedMultiplier = 1f;

        [Header("A1-A2 Level Intro")]
        public float IntroDropDuration = 0.42f;
        public float IntroRowStagger = 0.035f;
        public float IntroDropHeightInCells = 12f;
        public float IntroBoardFadeDuration = 0.25f;

        [Header("A3-A4 Cube Blast")]
        public float CubeBlastShrinkDuration = 0.16f;
        public float CubeBlastParticleLifetime = 0.55f;
        public int   CubeBlastParticleCount = 6;

        [Header("A5 Gather To Tapped Cell")]      // Bölüm 13.4
        public float GatherBaseDuration = 0.30f;
        public float GatherPerCellDelay = 0.010f;
        public float GatherMaxExtraDuration = 0.08f;
        public float GatherEndScale = 0.55f;

        [Header("A6 Special Item Spawn")]         // Bölüm 13.4
        public float SpecialSpawnDuration = 0.28f;
        public float SpecialSpawnOvershoot = 1.35f;

        [Header("A7-A10 Rocket")]
        public float RocketSplitDuration = 0.10f;
        public float RocketSplitOffsetInCells = 0.35f;
        public float RocketSpeedCellsPerSecond = 22f;
        public float RocketTrailParticleLifetime = 0.40f;
        public float RocketTrailEmissionRate = 60f;
        public float RocketPartFadeOutDuration = 0.12f;
        public float RocketOvertravelInCells = 1.0f;

        [Header("A11-A14 TNT & Shake")]
        public float TntExplodeDuration = 0.45f;
        public int   TntParticleCount = 24;
        public float TntShockwaveDuration = 0.30f;
        public float TntShockwaveStartScale = 0.2f;
        public float TntShockwaveEndScaleInCells = 5.2f;
        public float ScreenShakeSmallDuration = 0.18f;
        public float ScreenShakeSmallAmplitude = 0.06f;
        public float ScreenShakeLargeDuration = 0.30f;
        public float ScreenShakeLargeAmplitude = 0.14f;

        [Header("A15-A19 Combo")]                 // Bölüm 14.5
        public float ComboGatherBaseDuration = 0.32f;
        public float ComboGatherMaxExtraDuration = 0.10f;
        public float ComboGatherStagger = 0.030f;
        public float ComboGatherEndScale = 1.15f;
        public float ComboGatherSpinDegPerSec = 540f;
        public float ComboChargeUpDuration = 0.14f;
        public float ComboChargeUpScale = 1.45f;
        public float ComboTntTntDuration = 0.55f;
        public float ComboTntTntScaleMultiplier = 1.4f;
        public float ComboRocketStagger = 0.03f;

        [Header("Zincir (Bölüm 15.7)")]
        public float ChainStepDelay = 0.06f;      // 0 -> tüm zincir aynı karede

        [Header("A20-A23 Gravity & Spawn")]       // Bölüm 12.4 — kodla entegre ivme
        public float FallGravity = 38f;           // birim/sn^2
        public float FallInitialSpeed = 1.5f;     // birim/sn
        public float FallMaxSpeed = 22f;          // birim/sn
        public float FallStaggerPerCell = 0.028f; // sütun içi dalga gecikmesi
        public float SpawnStaggerPerCell = 0.035f;
        public float SpawnHeightInCells = 1.5f;
        public float LandSquashDuration = 0.05f;
        public float LandSquashRecoverDuration = 0.09f;
        public float LandSquashX = 1.10f;
        public float LandSquashY = 0.88f;

        [Header("A24-A26 Vase & Stone")]
        public float VaseDamageShakeDuration = 0.22f;
        public float VaseDamageShakeAmplitudeInCells = 0.08f;
        public int   VaseDamageShakeOscillations = 3;
        public float VaseBreakShrinkDuration = 0.14f;
        public float VaseBreakParticleLifetime = 0.60f;
        public int   VaseBreakParticleCount = 9;
        public float StoneBreakShrinkDuration = 0.12f;
        public float StoneBreakParticleLifetime = 0.55f;
        public int   StoneBreakParticleCount = 8;

        [Header("A27-A30 Chalice Box")]
        public float ChaliceDoorHitShakeDuration = 0.18f;
        public float ChaliceDoorHitAmplitudeInCells = 0.06f;
        public float ChaliceDoorBreakFadeDuration = 0.20f;
        public float ChaliceDoorParticleLifetime = 0.70f;
        public int   ChaliceDoorParticleCount = 10;
        public float ChalicePopDuration = 0.22f;
        public float ChalicePopStagger = 0.05f;
        public float ChalicePopRiseInCells = 0.15f;
        public float ChaliceBoxCompleteShrinkDuration = 0.16f;
        public float ChaliceBoxCompleteParticleLifetime = 0.80f;
        public int   ChaliceBoxCompleteParticleCount = 12;

        [Header("A31-A35 HUD & Hint")]
        public float GoalPunchDuration = 0.22f;
        public float GoalPunchAmount = 0.28f;
        public float GoalCheckDuration = 0.30f;
        public float MovePunchDuration = 0.20f;
        public float MovePunchAmount = 0.22f;
        public float HintSwapDuration = 0.14f;
        public float HintSwapOvershoot = 1.08f;
        public float InvalidTapShakeDuration = 0.18f;
        public float InvalidTapShakeAngle = 6f;
        public int   InvalidTapShakeOscillations = 2;

        [Header("A36-A42 Win Celebration")]
        public float CelebrationDimDuration = 0.30f;
        [Range(0f, 1f)] public float CelebrationDimAlpha = 0.78f;
        public float CelebrationStarGrowDuration = 0.55f;
        public float CelebrationStarSettleDuration = 0.35f;
        public float CelebrationStarSettleAmount = 0.06f;
        public int   CelebrationStarParticleCount = 60;
        public float CelebrationStarParticleLifetime = 1.60f;
        public float CelebrationTitleDuration = 0.35f;
        public float CelebrationTapHintFadeDuration = 0.25f;
        public float CelebrationTapHintPulseDuration = 0.70f;
        public float CelebrationExitFadeDuration = 0.28f;

        [Header("A43-A46 Popup & Buttons")]
        public float PopupFadeDuration = 0.22f;
        public float PopupOpenDuration = 0.30f;
        public float PopupOpenStartScale = 0.72f;
        public float PopupCloseDuration = 0.20f;
        public float PopupCloseEndScale = 0.80f;
        public float ButtonPressDownDuration = 0.06f;
        public float ButtonPressUpDuration = 0.10f;
        public float ButtonPressScale = 0.94f;
        public float LevelButtonIdleDuration = 2.40f;
        public float LevelButtonIdleScale = 1.035f;
    }
}

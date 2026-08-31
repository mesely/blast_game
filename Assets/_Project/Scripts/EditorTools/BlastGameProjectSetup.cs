using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

namespace BlastGame.EditorTools
{
    /// <summary>Player/Quality/Build ayarları (CLAUDE.md Bölüm 2.2–2.4) + toplu kurulum girişi.</summary>
    public static class BlastGameProjectSetup
    {
        [MenuItem("BlastGame/Setup/0) Proje Ayarları", false, 199)]
        public static void ApplyProjectSettings()
        {
            // --- Bölüm 2.2 [SPEC] "The game should support portrait (9:16) orientation."
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            PlayerSettings.allowedAutorotateToPortrait = true;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = false;
            PlayerSettings.allowedAutorotateToLandscapeRight = false;

            PlayerSettings.companyName = "DreamGamesStudy";
            PlayerSettings.productName = "BlastGame";

            PlayerSettings.defaultScreenWidth = 1080;
            PlayerSettings.defaultScreenHeight = 1920;
            PlayerSettings.resizableWindow = false;
            PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
            PlayerSettings.runInBackground = true;

            // [IMPL] 2D sprite'lar sRGB boyanmış -> Gamma
            PlayerSettings.colorSpace = ColorSpace.Gamma;
            PlayerSettings.SplashScreen.show = false;

            NamedBuildTarget nbt = NamedBuildTarget.Standalone;
            PlayerSettings.SetApiCompatibilityLevel(nbt, ApiCompatibilityLevel.NET_Standard);
            PlayerSettings.SetScriptingBackend(nbt, ScriptingImplementation.Mono2x);

            // --- Bölüm 2.3
            QualitySettings.vSyncCount = 1;
            QualitySettings.antiAliasing = 0;
            QualitySettings.anisotropicFiltering = AnisotropicFiltering.Disable;
            QualitySettings.shadows = ShadowQuality.Disable;
            QualitySettings.realtimeReflectionProbes = false;

            // --- Bölüm 6.8: MainScene 0, LevelScene 1
            List<EditorBuildSettingsScene> scenes = new List<EditorBuildSettingsScene>();
            string main = "Assets/_Project/Scenes/MainScene.unity";
            string level = "Assets/_Project/Scenes/LevelScene.unity";
            if (File.Exists(main))  scenes.Add(new EditorBuildSettingsScene(main, true));
            if (File.Exists(level)) scenes.Add(new EditorBuildSettingsScene(level, true));
            if (scenes.Count > 0) EditorBuildSettings.scenes = scenes.ToArray();

            AssetDatabase.SaveAssets();
            Debug.Log("[Setup] Proje ayarları uygulandı (portre 9:16, Gamma, 1080x1920).");
        }

        /// <summary>TMP Essential Resources — TextMeshPro'nun font/shader varlıkları.</summary>
        [MenuItem("BlastGame/Setup/TMP Kaynaklarını İçe Aktar", false, 205)]
        public static void ImportTmpEssentials()
        {
            if (Directory.Exists("Assets/TextMesh Pro")) { Debug.Log("[Setup] TMP kaynakları zaten var."); return; }
            string[] candidates =
            {
                "Packages/com.unity.ugui/Package Resources/TMP Essential Resources.unitypackage",
                "Packages/com.unity.textmeshpro/Package Resources/TMP Essential Resources.unitypackage",
            };
            foreach (string p in candidates)
            {
                if (!File.Exists(p)) continue;
                // ImportPackage ASENKRONDUR; batchmode'da tamamlanmadan Unity kapanır.
                // Senkron dahili API'yi yansıma ile çağırıyoruz (CI'da yaygın çözüm).
                System.Reflection.MethodInfo mi = typeof(AssetDatabase).GetMethod(
                    "ImportPackageImmediately",
                    System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic);
                if (mi != null) mi.Invoke(null, new object[] { p });
                else            AssetDatabase.ImportPackage(p, false);
                AssetDatabase.Refresh();
                Debug.Log($"[Setup] TMP kaynakları içe aktarıldı: {p} (senkron: {mi != null})");
                return;
            }
            Debug.LogWarning("[Setup] TMP Essential Resources paketi bulunamadı — " +
                             "Window > TextMeshPro > Import TMP Essential Resources ile elle aktarın.");
        }

        /// <summary>Batchmode girişi: -executeMethod BlastGame.EditorTools.BlastGameProjectSetup.FullSetup</summary>
        public static void FullSetup()
        {
            ImportTmpEssentials();
            AssetDatabase.Refresh();

            // Import ayarları (Bölüm 3.2–3.7) AssetPostprocessor ile uygulanır; ilk açılışta
            // script derlemesi asset import'undan sonra bittiyse kaçabilir -> zorla yeniden import.
            AssetDatabase.ImportAsset("Assets/_Project/Art", ImportAssetOptions.ImportRecursive);
            AssetDatabase.Refresh();
            BlastGameSetup.CreateAssets();
            BlastGameSceneBuilder.BuildScenes();
            ApplyProjectSettings();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[Setup] TAM KURULUM BİTTİ.");
        }
    }
}

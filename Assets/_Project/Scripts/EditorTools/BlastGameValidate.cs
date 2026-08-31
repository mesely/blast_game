using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using BlastGame.Config;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace BlastGame.EditorTools
{
    /// <summary>Kurulum sonrası statik doğrulama: import ayarları + sahne bağlantıları.</summary>
    public static class BlastGameValidate
    {
        private static int _fail;
        private static void Fail(string m) { _fail++; Debug.LogError("[DOĞRULAMA] " + m); }
        private static void Ok(string m)   { Debug.Log("[DOĞRULAMA] OK  " + m); }

        public static void Run()
        {
            _fail = 0;
            CheckImports();
            CheckSpriteLibrary();
            CheckScene("Assets/_Project/Scenes/MainScene.unity");
            CheckScene("Assets/_Project/Scenes/LevelScene.unity");
            CheckBuildSettings();
            CheckPrefabs();
            CheckOneMonoBehaviourPerFile();
            if (_fail == 0) Debug.Log("[DOĞRULAMA] === TÜMÜ GEÇTİ ===");
            else            Debug.LogError($"[DOĞRULAMA] === {_fail} SORUN ===");
        }

        private static void CheckImports()
        {
            var expect = new Dictionary<string, float>
            {
                { "Assets/_Project/Art/Cubes/DefaultState/red.png", 142f },
                { "Assets/_Project/Art/Cubes/RocketState/red_rocket.png", 140f },
                { "Assets/_Project/Art/Obstacles/ChaliceBox/ChaliceBoxBg.png", 150f },
                { "Assets/_Project/Art/SpecialItems/TNT/TNT.png", 142f },
                { "Assets/_Project/Art/UI/Menu/button.png", 100f },
                { "Assets/_Project/Art/Menu/background.png", 100f },
            };
            foreach (KeyValuePair<string, float> kv in expect)
            {
                TextureImporter ti = AssetImporter.GetAtPath(kv.Key) as TextureImporter;
                if (ti == null) { Fail($"importer yok: {kv.Key}"); continue; }
                if (!Mathf.Approximately(ti.spritePixelsPerUnit, kv.Value))
                    Fail($"PPU {kv.Key}: {ti.spritePixelsPerUnit} (beklenen {kv.Value})");
                if (ti.textureType != TextureImporterType.Sprite) Fail($"Sprite değil: {kv.Key}");
            }
            // 9-slice border
            var borders = new Dictionary<string, Vector4>
            {
                { "Assets/_Project/Art/UI/Gameplay/grid_background.png", new Vector4(16,16,16,16) },
                { "Assets/_Project/Art/UI/Gameplay/Top/top_ui.png",      new Vector4(360,0,360,0) },
                { "Assets/_Project/Art/UI/Menu/button.png",              new Vector4(50,60,0,60) },
            };
            foreach (KeyValuePair<string, Vector4> kv in borders)
            {
                TextureImporter ti = AssetImporter.GetAtPath(kv.Key) as TextureImporter;
                if (ti == null) continue;
                TextureImporterSettings s = new TextureImporterSettings();
                ti.ReadTextureSettings(s);
                if (s.spriteBorder != kv.Value) Fail($"border {kv.Key}: {s.spriteBorder} (beklenen {kv.Value})");
            }
            // Chalice pivot = Bottom
            TextureImporter ch = AssetImporter.GetAtPath("Assets/_Project/Art/Obstacles/ChaliceBox/Chalice.png") as TextureImporter;
            if (ch != null)
            {
                TextureImporterSettings s = new TextureImporterSettings(); ch.ReadTextureSettings(s);
                if (s.spriteAlignment != (int)SpriteAlignment.BottomCenter) Fail("Chalice.png pivot Bottom değil");
            }
            Ok("import ayarları");
        }

        private static void CheckSpriteLibrary()
        {
            ItemSpriteLibrary lib = AssetDatabase.LoadAssetAtPath<ItemSpriteLibrary>(
                "Assets/_Project/Settings/ItemSpriteLibrary.asset");
            if (lib == null) { Fail("ItemSpriteLibrary.asset yok"); return; }
            SerializedObject so = new SerializedObject(lib);
            SerializedProperty it = so.GetIterator(); int empty = 0, total = 0;
            while (it.NextVisible(true))
            {
                if (it.propertyType != SerializedPropertyType.ObjectReference) continue;
                total++;
                if (it.objectReferenceValue == null) { empty++; Fail($"ItemSpriteLibrary boş alan: {it.propertyPath}"); }
            }
            if (empty == 0) Ok($"ItemSpriteLibrary — {total} sprite referansının hepsi dolu");
        }

        /// <summary>Sahnedeki TÜM MonoBehaviour'ların [SerializeField] referansları dolu mu?</summary>
        private static void CheckScene(string path)
        {
            Scene sc = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
            int nullRefs = 0, checkedC = 0;
            foreach (GameObject root in sc.GetRootGameObjects())
            {
                foreach (MonoBehaviour mb in root.GetComponentsInChildren<MonoBehaviour>(true))
                {
                    if (mb == null) continue;
                    if (mb.GetType().Namespace == null || !mb.GetType().Namespace.StartsWith("BlastGame")) continue;
                    checkedC++;
                    SerializedObject so = new SerializedObject(mb);
                    SerializedProperty it = so.GetIterator();
                    while (it.NextVisible(true))
                    {
                        if (it.propertyType != SerializedPropertyType.ObjectReference) continue;
                        if (it.propertyPath == "m_Script") continue;
                        if (it.objectReferenceValue == null)
                        { nullRefs++; Fail($"{sc.name}/{mb.GetType().Name}.{it.propertyPath} BOŞ"); }
                    }
                }
            }
            if (nullRefs == 0) Ok($"{sc.name} — {checkedC} bileşenin referansları dolu");
        }

        /// <summary>Prefab'lardaki kopuk script referansı + boş [SerializeField] taraması.</summary>
        private static void CheckPrefabs()
        {
            string[] guids = AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/_Project/Prefabs" });
            int checkedC = 0, nulls = 0, missing = 0;
            foreach (string g in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(g);
                GameObject go = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                if (go == null) { Fail($"prefab yüklenemedi: {path}"); continue; }
                foreach (Component c in go.GetComponentsInChildren<Component>(true))
                {
                    if (c == null)
                    { missing++; Fail($"{path}: KOPUK script referansı (MonoBehaviour kendi dosyasında mı?)"); continue; }
                    MonoBehaviour mb = c as MonoBehaviour;
                    if (mb == null) continue;
                    if (mb.GetType().Namespace == null || !mb.GetType().Namespace.StartsWith("BlastGame")) continue;
                    checkedC++;
                    SerializedObject so = new SerializedObject(mb);
                    SerializedProperty it = so.GetIterator();
                    while (it.NextVisible(true))
                    {
                        if (it.propertyType != SerializedPropertyType.ObjectReference) continue;
                        if (it.propertyPath == "m_Script") continue;
                        if (it.objectReferenceValue == null)
                        { nulls++; Fail($"{path}: {mb.GetType().Name}.{it.propertyPath} BOŞ"); }
                    }
                }
            }
            if (nulls == 0 && missing == 0) Ok($"prefablar — {guids.Length} prefab, {checkedC} bileşen, boş referans yok");
        }

        /// <summary>
        /// Unity kuralı: her MonoBehaviour dosya adıyla eşleşen KENDİ dosyasında olmalı.
        /// Aksi halde bileşenin script referansı sessizce boş kalır (prefab bağlantısı kopar).
        /// </summary>
        private static void CheckOneMonoBehaviourPerFile()
        {
            string[] files = System.IO.Directory.GetFiles("Assets/_Project/Scripts", "*.cs",
                                                          System.IO.SearchOption.AllDirectories);
            int bad = 0;
            System.Text.RegularExpressions.Regex rx = new System.Text.RegularExpressions.Regex(
                @"^\s*public\s+(?:sealed\s+|abstract\s+)*class\s+([A-Za-z_0-9]+)\s*:\s*([^\r\n{]+)",
                System.Text.RegularExpressions.RegexOptions.Multiline);
            foreach (string f in files)
            {
                string src = System.IO.File.ReadAllText(f);
                string fileName = System.IO.Path.GetFileNameWithoutExtension(f);
                foreach (System.Text.RegularExpressions.Match m in rx.Matches(src))
                {
                    string cls = m.Groups[1].Value;
                    string bases = m.Groups[2].Value;
                    bool isMb = bases.Contains("MonoBehaviour") || bases.Contains("GridItem")
                             || bases.Contains("ObstacleItem") || bases.Contains("SpecialItem")
                             || bases.Contains("MonoSingleton") || bases.Contains("ScriptableObject")
                             || bases.Contains("EditorWindow") || bases.Contains("AssetPostprocessor");
                    if (isMb && cls != fileName)
                    { bad++; Fail($"{f}: '{cls}' dosya adıyla eşleşmiyor — kendi dosyasına taşınmalı"); }
                }
            }
            if (bad == 0) Ok($"her MonoBehaviour kendi dosyasında ({files.Length} dosya tarandı)");
        }

        private static void CheckBuildSettings()
        {
            EditorBuildSettingsScene[] s = EditorBuildSettings.scenes;
            if (s.Length != 2) { Fail($"Build Settings sahne sayısı {s.Length} (beklenen 2)"); return; }
            if (!s[0].path.EndsWith("MainScene.unity")) Fail("MainScene 0. sırada değil");
            if (!s[1].path.EndsWith("LevelScene.unity")) Fail("LevelScene 1. sırada değil");
            if (PlayerSettings.defaultInterfaceOrientation != UIOrientation.Portrait) Fail("Portrait değil");
            if (PlayerSettings.colorSpace != ColorSpace.Gamma) Fail("Color Space Gamma değil");
            if (GraphicsSettings.defaultRenderPipeline != null) Fail("Render pipeline None değil (built-in olmalı)");
            Ok("build settings + player settings");
        }
    }
}

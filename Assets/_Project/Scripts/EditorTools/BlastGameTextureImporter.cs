using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace BlastGame.EditorTools
{
    /// <summary>
    /// CLAUDE.md Bölüm 3.2–3.7'deki import ayarlarını Art/ altındaki HER PNG'ye otomatik uygular.
    /// Elle Inspector ayarı gerekmez; asset yeniden import edildiğinde kurallar tekrar uygulanır.
    /// </summary>
    public sealed class BlastGameTextureImporter : AssetPostprocessor
    {
        private const string ArtRoot = "Assets/_Project/Art/";

        // --- Bölüm 3.3: hücre adımı 1 dünya birimi olacak şekilde PPU ---
        private static float PixelsPerUnitFor(string path)
        {
            if (path.Contains("/Art/UI/") || path.Contains("/Art/Menu/")) return 100f;   // Canvas ile 1:1
            if (path.Contains("/ChaliceBox/ChaliceBoxBg") ||
                path.Contains("/ChaliceBox/ChaliceBoxDoors")) return 150f;               // 300px -> 2x2 hücre
            if (path.Contains("/Cubes/RocketState/") || path.Contains("/Cubes/TntState/")) return 140f;
            if (path.Contains("/SpecialItems/Rocket/") && !path.Contains("/Particles/")) return 140f;
            return 142f;                                                                  // küp/vazo/taş/TNT/partikül
        }

        // --- Bölüm 3.4: pivot ---
        private static bool IsBottomPivot(string path) => path.EndsWith("/Chalice.png");

        // --- Bölüm 3.5: 9-slice border (L, B, R, T) ---
        private static readonly Dictionary<string, Vector4> Borders = new Dictionary<string, Vector4>
        {
            { "UI/Gameplay/grid_background.png",   new Vector4( 16, 16,  16, 16) },
            { "UI/Menu/button.png",                new Vector4( 50, 60,   0, 60) },
            { "UI/Menu/button_frame.png",          new Vector4( 64, 64,   0, 64) },
            { "UI/Gameplay/Popup/popup_base.png",  new Vector4(120,120, 120,120) },
            { "UI/Gameplay/Popup/popup_ribbon.png",new Vector4(150,  0, 150,  0) },
            { "UI/Gameplay/Top/top_ui.png",        new Vector4(360,  0, 360,  0) },
        };

        // --- Bölüm 3.7: Max Size / sıkıştırma ---
        private static void SizeAndCompression(string path, out int maxSize, out TextureImporterCompression comp)
        {
            comp = TextureImporterCompression.Compressed;
            maxSize = 256;

            if (path.EndsWith("/background.png"))                 { maxSize = 4096; return; }
            if (path.EndsWith("/top_ui.png"))                     { maxSize = 2048; comp = TextureImporterCompression.Uncompressed; return; }
            if (path.EndsWith("/popup_base.png"))                 { maxSize = 2048; comp = TextureImporterCompression.Uncompressed; return; }
            if (path.EndsWith("/popup_ribbon.png"))               { maxSize = 1024; comp = TextureImporterCompression.Uncompressed; return; }
            if (path.EndsWith("/grid_background.png"))            { maxSize =  128; comp = TextureImporterCompression.Uncompressed; return; }
            if (path.EndsWith("/button.png") ||
                path.EndsWith("/button_frame.png"))               { maxSize =  512; comp = TextureImporterCompression.Uncompressed; return; }
            if (path.EndsWith("/Chalice.png") ||
                path.EndsWith("/particle_star.png") ||
                path.EndsWith("/additive_particle_star.png"))     { maxSize =  128; return; }
            if (path.Contains("/ChaliceBox/") && !path.Contains("/Particles/")) { maxSize = 512; return; }
            if (path.Contains("/Particles/"))
            {
                bool big = path.Contains("/Cubes/Particles/") || path.Contains("/Vase/Particles/")
                        || path.Contains("/TNT/Particles/");
                maxSize = big ? 512 : 256;
                return;
            }
            maxSize = 256;
        }

        private void OnPreprocessTexture()
        {
            string path = assetPath.Replace('\\', '/');
            if (!path.StartsWith(ArtRoot) || !path.EndsWith(".png")) return;

            TextureImporter ti = (TextureImporter)assetImporter;
            ti.textureType = TextureImporterType.Sprite;
            ti.spriteImportMode = SpriteImportMode.Single;
            ti.spritePixelsPerUnit = PixelsPerUnitFor(path);
            ti.mipmapEnabled = false;
            ti.filterMode = FilterMode.Bilinear;
            ti.wrapMode = TextureWrapMode.Clamp;
            ti.anisoLevel = 0;
            ti.sRGBTexture = true;
            ti.alphaSource = TextureImporterAlphaSource.FromInput;
            ti.alphaIsTransparency = !path.EndsWith("/background.png");
            ti.isReadable = false;
            ti.crunchedCompression = false;

            SizeAndCompression(path, out int maxSize, out TextureImporterCompression comp);
            ti.maxTextureSize = maxSize;
            ti.textureCompression = comp;

            // [SPEC] "not Physics" — sprite fizik şekli ÜRETİLMEZ
            TextureImporterSettings s = new TextureImporterSettings();
            ti.ReadTextureSettings(s);
            s.spriteGenerateFallbackPhysicsShape = false;
            s.spriteMeshType = SpriteMeshType.FullRect;   // 9-slice için zorunlu
            s.spriteExtrude = 1;
            s.spriteAlignment = IsBottomPivot(path)
                ? (int)SpriteAlignment.BottomCenter
                : (int)SpriteAlignment.Center;

            string rel = path.Substring(ArtRoot.Length);
            if (Borders.TryGetValue(rel, out Vector4 border)) s.spriteBorder = border;

            ti.SetTextureSettings(s);
        }
    }
}

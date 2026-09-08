using System.Collections.Generic;
using BlastGame.Board;
using BlastGame.Config;
using BlastGame.Gameplay;
using BlastGame.Items;
using UnityEditor;
using UnityEngine;

namespace BlastGame.EditorTools
{
    /// <summary>
    /// Kural katmanının SAF fonksiyonlarını sahne olmadan doğrular:
    /// patlama geometrileri (Bölüm 15) ve combo sınıflandırması (Bölüm 14).
    /// </summary>
    public static class BlastGameRulesTest
    {
        private static int _err;
        private static void Ok(string m)  { Debug.Log("[RULES] OK " + m); }
        private static void E(string m)   { _err++; Debug.LogError("[RULES] FAIL " + m); }
        private static void Eq(int a, int b, string m)
        { if (a == b) Ok($"{m} = {a}"); else E($"{m}: {a} beklenen {b}"); }

        public static void Run()
        {
            _err = 0;
            GameConfig cfg = AssetDatabase.LoadAssetAtPath<GameConfig>(
                "Assets/_Project/Settings/GameConfig.asset");
            AnimationConfig anim = AssetDatabase.LoadAssetAtPath<AnimationConfig>(
                "Assets/_Project/Settings/AnimationConfig.asset");
            if (cfg == null || anim == null) { E("config asset yok"); Fin(); return; }

            const int W = 10, H = 10;
            BoardModel b = new BoardModel(W, H);
            ExplosionResolver ex = new ExplosionResolver(b, cfg, anim, null);
            GridPosition c = new GridPosition(4, 5);

            // Geometri, oyunun ÇALIŞTIRDIĞI yoldan doğrulanır: BuildSingleShape / BuildComboShape.
            // Ayrı bir "saf küme" kopyasını test etmek, sevk edilen kodu test etmemek demekti.
            GridPosition corner = new GridPosition(0, 0);
            int Cells(ExplosionShape s) => s.Cells.Count;

            // [SPEC] "Rockets split into 2 parts ... damaging cells one by one"
            Eq(Cells(ex.BuildSingleShape(SpecialItemKind.Rocket, RocketOrientation.Horizontal, c)), W,
               "yatay roket = satırın tamamı");
            Eq(Cells(ex.BuildSingleShape(SpecialItemKind.Rocket, RocketOrientation.Vertical, c)), H,
               "dikey roket = sütunun tamamı");

            // [SPEC] "TNTs explode in a 5x5 area."
            Eq(Cells(ex.BuildSingleShape(SpecialItemKind.Tnt, RocketOrientation.Horizontal, c)), 25,
               "TNT 5x5");
            // kenarda kırpma
            Eq(Cells(ex.BuildSingleShape(SpecialItemKind.Tnt, RocketOrientation.Horizontal, corner)), 9,
               "TNT köşede kırpılır (3x3)");

            // [SPEC] "2 perpendicular rockets in a + shape"
            Eq(Cells(ex.BuildComboShape(ComboType.RocketRocket, c)), W + H - 1, "Rocket-Rocket + şekli");

            // [SPEC] "TNT-TNT combo, which explodes in a 7x7 area"
            Eq(Cells(ex.BuildComboShape(ComboType.TntTnt, c)), 49, "TNT-TNT 7x7");

            // [SPEC] "3x3 array of exploding rockets in a + shape"  -> 3 satır + 3 sütun
            Eq(Cells(ex.BuildComboShape(ComboType.TntRocket, c)), 3 * W + 3 * H - 9,
               "TNT-Rocket 3 satır + 3 sütun");
            // köşede: 2 satır + 2 sütun
            Eq(Cells(ex.BuildComboShape(ComboType.TntRocket, corner)), 2 * W + 2 * H - 4,
               "TNT-Rocket köşede kırpılır");

            // ---- Combo sınıflandırma (Bölüm 14.3 öncelik sırası)
            Cls("2 roket -> RocketRocket",      ComboType.RocketRocket, R, R);
            Cls("3 roket -> RocketRocket",      ComboType.RocketRocket, R, R, R);
            Cls("2 TNT -> TntTnt",              ComboType.TntTnt,       T, T);
            Cls("2 TNT + 2 roket -> TntTnt",    ComboType.TntTnt,       T, T, R, R);
            Cls("1 TNT + 1 roket -> TntRocket", ComboType.TntRocket,    T, R);
            Cls("1 TNT + 3 roket -> TntRocket", ComboType.TntRocket,    T, R, R, R);
            Cls("tek roket -> None",            ComboType.None,         R);
            Cls("tek TNT -> None",              ComboType.None,         T);

            // ---- Eşikler (Bölüm 10.1) tek kaynak
            Eq(MatchFinder.MinBlastSize,   2, "[SPEC] en az 2 komşu küp");
            Eq(MatchFinder.RocketThreshold, 4, "[SPEC] 4-5 -> Rocket");
            Eq(MatchFinder.TntThreshold,    6, "[SPEC] >=6 -> TNT");
            Eq(GridPosition.NeighbourCount, 4, "[SPEC] komşuluk 4 yön (çapraz yok)");

            // ---- Engel canları
            Eq(cfg.VaseHealth,  2, "[SPEC] vazo 2 hasar");
            Eq(cfg.StoneHealth, 1, "[SPEC] taş 1 hasar");
            Eq(cfg.ChaliceBoxGoal, 10, "[SPEC] 10 kadeh");
            Eq(cfg.TntExplosionRadius, 2, "TNT yarıçap 2 (5x5)");
            Eq(cfg.TntComboExplosionRadius, 3, "TNT-TNT yarıçap 3 (7x7)");
            Eq(cfg.TntRocketArmSpan, 1, "TNT-Rocket ±1 (3 hat)");

            Fin();
        }

        private const int R = 0, T = 1;   // sadece okunabilirlik için

        private static void Cls(string name, ComboType expected, params int[] kinds)
        {
            List<SpecialItem> members = new List<SpecialItem>();
            List<GameObject> temp = new List<GameObject>();
            foreach (int k in kinds)
            {
                GameObject go = new GameObject("tmp", typeof(SpriteRenderer));
                temp.Add(go);
                members.Add(k == T ? (SpecialItem)go.AddComponent<TntItem>()
                                   : (SpecialItem)go.AddComponent<RocketItem>());
            }
            ComboType got = ComboResolver.Classify(members);
            if (got == expected) Ok($"{name}");
            else E($"{name}: {got} beklenen {expected}");
            foreach (GameObject g in temp) Object.DestroyImmediate(g);
        }

        private static void Fin()
        {
            Debug.Log(_err == 0 ? "[RULES] ===== TUMU GECTI =====" : $"[RULES] ===== {_err} HATA =====");
            if (System.Environment.GetEnvironmentVariable("BLAST_EXIT") == "1")
                EditorApplication.Exit(_err == 0 ? 0 : 1);
        }
    }
}

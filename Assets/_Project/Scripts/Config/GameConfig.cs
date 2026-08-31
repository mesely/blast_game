// Assets/_Project/Scripts/Config/GameConfig.cs  (13-18 numaralı bölümlerin kullandığı alanlar)
using UnityEngine;

namespace BlastGame.Config
{
    [CreateAssetMenu(menuName = "BlastGame/Game Config")]
    public sealed class GameConfig : ScriptableObject
    {
        // [IMPL] Grup eşikleri (2 / 4 / 6) BURADA DEĞİL, `MatchFinder` üzerinde `const`'tur
        // (Bölüm 10.1). İki ayrı kaynak olsaydı `GameConfig.asset` düzenlendiğinde ipucu ile
        // üretim ayrışırdı: 4'lü grup roket ikonu gösterip roket üretmeyebilirdi.

        [Header("Special Item")]
        [Range(0f, 1f)] public float HorizontalRocketProbability = 0.5f;   // [IMPL] yatay/dikey dağılımı

        [Header("Explosion Geometry")]
        public int TntExplosionRadius = 2;       // [SPEC] 5x5
        public int TntComboExplosionRadius = 3;  // [SPEC] 7x7
        public int TntRocketArmSpan = 1;         // [SPEC]+[IMG] 3 satır + 3 sütun
        public int RocketPartExitCells = 1;      // [IMPL] parçanın board'u terk mesafesi (hasarsız)

        [Header("Obstacles")]
        public int VaseHealth = 2;               // [SPEC] "cleared with two damages"
        public int StoneHealth = 1;              // [SPEC] "cleared with one damage"
        public int ChaliceBoxDoorHealth = 1;     // [IMPL] doküman sessiz; gerekçe 17.3.1
        public int ChaliceBoxGoal = 10;          // [SPEC] "Collect 10 chalices"

        [Header("Rendering")]
        public int GatherSortingBoost = 200;     // [IMPL] uçan itemler üstte çizilsin
    }
}

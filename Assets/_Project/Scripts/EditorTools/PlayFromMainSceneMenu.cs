// Assets/_Project/Scripts/EditorTools/PlayFromMainSceneMenu.cs
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace BlastGame.EditorTools
{
    /// <summary>
    /// [SPEC] "When the user launches the game, s/he will see a LevelButton in the MainScene."
    ///
    /// Unity Editor'de Play tuşu, Build Settings'teki 0. sahneyi değil **o an açık olan
    /// sahneyi** oynatır. LevelScene açıkken Play'e basılırsa oyun doğrudan level'a girer ve
    /// LevelButton hiç görülmez. `EditorSceneManager.playModeStartScene` ayarlanarak Play
    /// daima MainScene'den başlatılır; böylece Editör'deki akış şartnamedeki akışla birebir olur.
    ///
    /// [IMPL] Kapatılabilir: `BlastGame/Play From MainScene` menüsü bir aç/kapa anahtarıdır.
    /// Kapatıldığında Unity'nin varsayılan davranışı geri gelir (açık sahne oynatılır) —
    /// LevelScene'i tek başına test etmek isteyen geliştirici bunu kullanır. Tercih
    /// `EditorPrefs`'te proje yoluna göre saklanır; oyunun çalışma zamanı kodunu etkilemez
    /// ve build'e girmez.
    /// </summary>
    [InitializeOnLoad]
    public static class PlayFromMainSceneMenu
    {
        private const string MenuPath = "BlastGame/Play From MainScene";
        private const string MainScenePath = "Assets/_Project/Scenes/MainScene.unity";

        private static string PrefsKey => "BlastGame.PlayFromMainScene." + Application.dataPath;

        private static bool Enabled
        {
            get => EditorPrefs.GetBool(PrefsKey, true);   // varsayılan: AÇIK
            set => EditorPrefs.SetBool(PrefsKey, value);
        }

        static PlayFromMainSceneMenu()
        {
            // Domain reload sonrası ayarı yeniden uygula.
            EditorApplication.delayCall += Apply;
        }

        [MenuItem(MenuPath, false, 60)]
        private static void Toggle()
        {
            Enabled = !Enabled;
            Apply();
            Debug.Log($"[BlastGame] Play From MainScene: {(Enabled ? "AÇIK" : "KAPALI")}");
        }

        [MenuItem(MenuPath, true)]
        private static bool ToggleValidate()
        {
            Menu.SetChecked(MenuPath, Enabled);
            return true;
        }

        private static void Apply()
        {
            if (!Enabled)
            {
                EditorSceneManager.playModeStartScene = null;
                return;
            }

            SceneAsset main = AssetDatabase.LoadAssetAtPath<SceneAsset>(MainScenePath);
            if (main == null)
            {
                Debug.LogWarning($"[BlastGame] {MainScenePath} bulunamadı; Play açık sahneden başlayacak.");
                EditorSceneManager.playModeStartScene = null;
                return;
            }

            EditorSceneManager.playModeStartScene = main;
        }
    }
}

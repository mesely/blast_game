using UnityEditor;
using UnityEngine;
using BlastGame.Data;

namespace BlastGame.EditorTools
{
    /// <summary>
    /// "A Unity editor menu item should be implemented to set the last played level number."
    /// PlayerPrefs anahtarı: ProgressService.PrefsKey ("BlastGame.CurrentLevel").
    /// </summary>
    public static class LevelProgressMenu
    {
        private const string SetLevelRoot = "BlastGame/Set Level/";
        private const string RootMenu = "BlastGame/";

        [MenuItem(SetLevelRoot + "Level 1",  false, 1)]  private static void SetLevel1()  => Apply(1);
        [MenuItem(SetLevelRoot + "Level 2",  false, 2)]  private static void SetLevel2()  => Apply(2);
        [MenuItem(SetLevelRoot + "Level 3",  false, 3)]  private static void SetLevel3()  => Apply(3);
        [MenuItem(SetLevelRoot + "Level 4",  false, 4)]  private static void SetLevel4()  => Apply(4);
        [MenuItem(SetLevelRoot + "Level 5",  false, 5)]  private static void SetLevel5()  => Apply(5);
        [MenuItem(SetLevelRoot + "Level 6",  false, 6)]  private static void SetLevel6()  => Apply(6);
        [MenuItem(SetLevelRoot + "Level 7",  false, 7)]  private static void SetLevel7()  => Apply(7);
        [MenuItem(SetLevelRoot + "Level 8",  false, 8)]  private static void SetLevel8()  => Apply(8);
        [MenuItem(SetLevelRoot + "Level 9",  false, 9)]  private static void SetLevel9()  => Apply(9);
        [MenuItem(SetLevelRoot + "Level 10", false, 10)] private static void SetLevel10() => Apply(10);

        [MenuItem(SetLevelRoot + "Custom...", false, 40)]
        private static void OpenCustomWindow() => LevelProgressWindow.Open();

        [MenuItem(RootMenu + "Mark All Levels Finished", false, 100)]
        private static void MarkAllFinished() => Apply(ProgressService.FinishedValue);

        [MenuItem(RootMenu + "Reset Progress", false, 101)]
        private static void ResetProgress() => Apply(ProgressService.FirstLevel);

        [MenuItem(RootMenu + "Log Current Progress", false, 120)]
        private static void LogCurrent()
        {
            ProgressService progress = new ProgressService();
            Debug.Log($"[BlastGame] {ProgressService.PrefsKey} = {progress.CurrentLevel}" +
                      (progress.AllLevelsFinished ? "  (all levels finished)" : string.Empty));
        }

        /// <summary>Değeri PlayerPrefs'e yazar ve diske kaydeder.</summary>
        internal static void Apply(int levelNumber)
        {
            ProgressService progress = new ProgressService();
            progress.SetCurrentLevel(levelNumber);

            Debug.Log($"[BlastGame] {ProgressService.PrefsKey} set to {progress.CurrentLevel}" +
                      (progress.AllLevelsFinished ? "  (LevelButton will display \"Finished\")" : string.Empty));

            EditorApplication.RepaintHierarchyWindow();
        }
    }
}

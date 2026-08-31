using UnityEditor;
using UnityEngine;
using BlastGame.Data;

namespace BlastGame.EditorTools
{
    /// <summary>Serbest sayı girilebilen pencere: BlastGame > Set Level > Custom...</summary>
    public sealed class LevelProgressWindow : EditorWindow
    {
        private int _level = ProgressService.FirstLevel;

        public static void Open()
        {
            LevelProgressWindow window = GetWindow<LevelProgressWindow>(true, "Set Last Played Level", true);
            window.minSize = new Vector2(360f, 156f);
            window.maxSize = new Vector2(360f, 156f);
            window._level = new ProgressService().CurrentLevel;
            window.ShowUtility();
        }

        private void OnGUI()
        {
            ProgressService progress = new ProgressService();

            EditorGUILayout.LabelField("PlayerPrefs key", ProgressService.PrefsKey);
            EditorGUILayout.LabelField(
                "Stored value",
                progress.AllLevelsFinished
                    ? $"{progress.CurrentLevel}  (Finished)"
                    : progress.CurrentLevel.ToString());

            EditorGUILayout.Space(6f);

            _level = EditorGUILayout.IntSlider(
                "Level", _level, ProgressService.FirstLevel, ProgressService.FinishedValue);

            EditorGUILayout.HelpBox(
                $"1..{LevelRepository.TotalLevelCount}: playable level number.\n" +
                $"{ProgressService.FinishedValue}: all levels finished — LevelButton shows \"Finished\".",
                MessageType.Info);

            EditorGUILayout.Space(4f);

            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Apply"))
                {
                    LevelProgressMenu.Apply(_level);
                    Repaint();
                }

                if (GUILayout.Button("Reset To 1"))
                {
                    _level = ProgressService.FirstLevel;
                    LevelProgressMenu.Apply(_level);
                    Repaint();
                }
            }
        }
    }
}

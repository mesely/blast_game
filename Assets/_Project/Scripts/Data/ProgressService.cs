using UnityEngine;

namespace BlastGame.Data
{
    /// <summary>
    /// Son oynanan seviye numarasının yerel kalıcılığı.
    /// Değer aralığı 1..11; 11 "tüm seviyeler bitti" anlamındadır.
    /// </summary>
    public sealed class ProgressService
    {
        public const string PrefsKey = "BlastGame.CurrentLevel";
        public const int FirstLevel = 1;
        public const int FinishedValue = LevelRepository.TotalLevelCount + 1;   // 11

        public int CurrentLevel
        {
            get
            {
                int stored = PlayerPrefs.GetInt(PrefsKey, FirstLevel);
                return Mathf.Clamp(stored, FirstLevel, FinishedValue);
            }
        }

        public bool AllLevelsFinished => CurrentLevel > LevelRepository.TotalLevelCount;

        public void SetCurrentLevel(int value)
        {
            int clamped = Mathf.Clamp(value, FirstLevel, FinishedValue);
            PlayerPrefs.SetInt(PrefsKey, clamped);
            PlayerPrefs.Save();
        }

        public void AdvanceLevel()
        {
            if (AllLevelsFinished) return;
            SetCurrentLevel(CurrentLevel + 1);
        }
    }
}

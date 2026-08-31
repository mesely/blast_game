using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlastGame.Data
{
    public sealed class LevelRepository
    {
        public const int TotalLevelCount = 10;
        public const int MinGridSide = 6;
        public const int MaxGridSide = 10;

        private const string ResourcePathFormat = "Levels/level_{0:00}";

        private readonly Dictionary<int, LevelData> _cache = new Dictionary<int, LevelData>(TotalLevelCount);

        public LevelData Load(int levelNumber)
        {
            if (levelNumber < 1 || levelNumber > TotalLevelCount)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(levelNumber), levelNumber, $"[BlastGame] Level number must be in 1..{TotalLevelCount}.");
            }

            if (_cache.TryGetValue(levelNumber, out LevelData cached)) return cached;

            string path = string.Format(ResourcePathFormat, levelNumber);
            TextAsset asset = Resources.Load<TextAsset>(path);
            if (asset == null)
            {
                throw new InvalidOperationException($"[BlastGame] Missing TextAsset at Resources/{path}.json");
            }

            LevelData data = JsonUtility.FromJson<LevelData>(asset.text);
            Validate(data, levelNumber);
            _cache[levelNumber] = data;
            return data;
        }

        private static void Validate(LevelData data, int expected)
        {
            if (data == null)
                throw new FormatException($"[BlastGame] level_{expected:00}.json could not be parsed.");

            if (data.level_number != expected)
                throw new FormatException(
                    $"[BlastGame] level_{expected:00}.json declares level_number = {data.level_number}.");

            if (data.grid_width < MinGridSide || data.grid_width > MaxGridSide ||
                data.grid_height < MinGridSide || data.grid_height > MaxGridSide)
            {
                throw new FormatException(
                    $"[BlastGame] level_{expected:00}.json grid is {data.grid_width}x{data.grid_height}; " +
                    $"width and height must be {MinGridSide}..{MaxGridSide}.");
            }

            if (data.move_count <= 0)
                throw new FormatException($"[BlastGame] level_{expected:00}.json move_count must be positive.");

            int required = data.grid_width * data.grid_height;
            if (data.grid == null || data.grid.Length != required)
            {
                throw new FormatException(
                    $"[BlastGame] level_{expected:00}.json grid has {(data.grid == null ? 0 : data.grid.Length)} " +
                    $"entries, expected {required}.");
            }

            for (int i = 0; i < data.grid.Length; i++)
            {
                LevelItemCodeParser.Parse(data.grid[i], expected, i);
            }
        }
    }
}

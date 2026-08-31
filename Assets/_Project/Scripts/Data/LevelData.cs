using System;

namespace BlastGame.Data
{
    /// <summary>
    /// level_XX.json'un birebir karşılığı.
    /// Alan adları JsonUtility'nin eşleşebilmesi için JSON anahtarlarıyla AYNI yazılmıştır;
    /// bu yüzden C# adlandırma kuralından bilinçli olarak sapılmıştır.
    /// </summary>
    [Serializable]
    public sealed class LevelData
    {
        public int level_number;
        public int grid_width;
        public int grid_height;
        public int move_count;
        public string[] grid;
    }
}

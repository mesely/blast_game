namespace BlastGame.Items
{
    public enum CubeColor { Red = 0, Green = 1, Blue = 2, Yellow = 3 }

    public static class CubeColorExtensions
    {
        public const int Count = 4;

        /// <summary>Asset dosya adı ön eki: red / green / blue / yellow.</summary>
        public static string ToAssetKey(this CubeColor c)
        {
            switch (c)
            {
                case CubeColor.Red:    return "red";
                case CubeColor.Green:  return "green";
                case CubeColor.Blue:   return "blue";
                default:               return "yellow";
            }
        }
    }
}

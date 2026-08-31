namespace BlastGame.Board
{
    /// <summary>Sıralama katmanı ofsetleri. Satır adımı 10'dur; ofsetler 0..9 aralığında kalmalıdır.</summary>
    public static class SortingOffsets
    {
        public const int RowStep = 10;

        public const int BoardBackground = -100;   // mutlak, satır formülünden bağımsız
        public const int Obstacle        = 0;
        public const int ObstacleOverlay = 2;      // ChaliceBox kapısı / kadehler
        public const int Cube            = 4;
        public const int SpecialItem     = 6;
        public const int Falling         = 8;
        public const int Vfx             = 1000;   // mutlak

        public static int ForRow(int boardHeight, int y, int layerOffset)
            => (boardHeight - y) * RowStep + layerOffset;

        /// <summary>
        /// Item'ın kendi katman ofseti. `GravitySystem` gibi tip-bağımsız sistemler bunu kullanır;
        /// `is CubeItem` benzeri tip kontrolü yapmazlar — her `GridItem` kendi ofsetini bildirir.
        /// </summary>
        public static int LayerOf(Items.GridItem item) => item.SortingLayerOffset;
    }
}

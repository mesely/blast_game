namespace BlastGame.Items
{
    public enum DamageSourceType
    {
        /// <summary>[SPEC] "Takes damage from an adjacent blast" — küp grubu patlamasının komşusu olmak.</summary>
        AdjacentBlast,
        /// <summary>[SPEC] "or from a special item explosion" — roket/TNT/combo patlaması.</summary>
        SpecialExplosion
    }

    /// <summary>Tek bir hasar olayı.</summary>
    public readonly struct DamageInfo
    {
        /// <summary>Hasarın türü. Stone SADECE SpecialExplosion kabul eder.</summary>
        public readonly DamageSourceType SourceType;

        /// <summary>
        /// Hasar miktarı. Chalice Box'ın chalice fazı dışında hemen hemen her yerde 1'dir.
        /// [SPEC] "Special item explosions deal damage equal to the number of affected cells.
        ///         Adjacent blasts deal damage equal to the number of adjacent cubes."
        /// </summary>
        public readonly int Amount;

        /// <summary>
        /// Bu hasarı üreten olayın benzersiz kimliği.
        /// Aynı SourceId aynı hedefe ikinci kez hasar YAZAMAZ (Vase + ChaliceBox door fazı).
        /// </summary>
        public readonly int SourceId;

        public DamageInfo(DamageSourceType sourceType, int amount, int sourceId)
        {
            SourceType = sourceType;
            Amount     = amount;
            SourceId   = sourceId;
        }

        public static DamageInfo Blast(int amount, int sourceId)
            => new DamageInfo(DamageSourceType.AdjacentBlast, amount, sourceId);

        public static DamageInfo Explosion(int amount, int sourceId)
            => new DamageInfo(DamageSourceType.SpecialExplosion, amount, sourceId);
    }
}

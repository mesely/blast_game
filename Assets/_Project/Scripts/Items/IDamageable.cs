namespace BlastGame.Items
{
    /// <summary>Hasar alabilen her şey (engeller + özel itemler).</summary>
    public interface IDamageable
    {
        /// <summary>true = hasar uygulandı; false = bu kaynaktan hasar almadı (bağışık ya da tekrar).</summary>
        bool TryTakeDamage(in DamageInfo info);

        /// <summary>Hasar sonrası yok olmaya hazır mı?</summary>
        bool IsDestroyed { get; }
    }
}

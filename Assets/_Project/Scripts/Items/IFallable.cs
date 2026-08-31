using BlastGame.Board;
using BlastGame.Config;

namespace BlastGame.Items
{
    /// <summary>
    /// GravitySystem'in taşıyabildiği itemler.
    /// [SPEC] "All falling objects can fall down to empty cells only in the vertical direction."
    /// </summary>
    public interface IFallable
    {
        bool CanFall { get; }
        GridPosition Position { get; }

        /// <summary>
        /// Düşüş bittiğinde çağrılır: iniş squash/bounce efekti buradan tetiklenir.
        /// `config` dışarıdan verilir — hiçbir item singleton/statik config aramaz (DI kuralı).
        /// </summary>
        void OnFallLanded(GridPosition finalPosition, AnimationConfig config);
    }
}

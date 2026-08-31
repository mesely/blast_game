using System.Collections.Generic;
using BlastGame.Board;
using BlastGame.Items;

namespace BlastGame.Gameplay
{
    /// <summary>
    /// [SPEC] "Cube groups should display a special item logo as a hint on them if they are
    /// eligible to create one."
    /// Board'daki tüm küp gruplarını tarar ve her küpün görsel durumunu grup boyutuna göre ayarlar.
    /// </summary>
    public sealed class HintService
    {
        private readonly BoardModel _board;
        private readonly MatchFinder _matchFinder;

        public HintService(BoardModel board, MatchFinder matchFinder)
        {
            _board = board;
            _matchFinder = matchFinder;
        }

        /// <summary>
        /// Tüm board'u yeniden tarar ve hint görsellerini günceller.
        /// [IMPL] Kısmi (dirty-region) güncelleme YAPILMAZ: board en fazla 10x10 = 100 hücredir,
        /// tam tarama tek karede ihmal edilebilir maliyettedir ve kısmi güncellemenin
        /// kaçırabileceği uzak grup birleşmelerine karşı bağışıktır.
        /// </summary>
        public void Refresh()
        {
            List<List<GridPosition>> groups = _matchFinder.FindAllGroups();

            for (int gi = 0; gi < groups.Count; gi++)
            {
                List<GridPosition> group = groups[gi];
                CubeVisualState state = StateForGroupSize(group.Count);

                for (int i = 0; i < group.Count; i++)
                {
                    if (_board[group[i]] is CubeItem cube)
                        cube.SetVisualState(state);   // gruptaki HER küp değişir
                }
            }
        }

        public static CubeVisualState StateForGroupSize(int size)
        {
            if (size >= MatchFinder.TntThreshold)    return CubeVisualState.TntHint;      // >= 6
            if (size >= MatchFinder.RocketThreshold) return CubeVisualState.RocketHint;   // 4 veya 5
            return CubeVisualState.Default;                                               // 1..3
        }
    }
}

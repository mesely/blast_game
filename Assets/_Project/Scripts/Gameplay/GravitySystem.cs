using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BlastGame.Vfx;      // FallAnimator
using BlastGame.Board;
using BlastGame.Items;
using BlastGame.Config;

namespace BlastGame.Gameplay
{
    public readonly struct FallMove
    {
        public readonly GridItem Item;
        public readonly GridPosition From;
        public readonly GridPosition To;
        public readonly int IndexInColumn;   // stagger gecikmesi için

        public FallMove(GridItem item, GridPosition from, GridPosition to, int indexInColumn)
        {
            Item = item; From = from; To = to; IndexInColumn = indexInColumn;
        }
    }

    /// <summary>
    /// [SPEC] "All falling objects can fall down to empty cells only in the vertical direction."
    /// Yalnızca DİKEY hareket. Yan kaydırma / diagonal doldurma YOKTUR.
    /// </summary>
    public sealed class GravitySystem
    {
        private readonly BoardModel _board;
        private readonly BoardCoordinateMapper _mapper;
        private readonly AnimationConfig _config;
        private readonly MonoBehaviour _coroutineHost;
        private readonly List<FallMove> _moves = new List<FallMove>(64);

        private int _activeFalls;

        public GravitySystem(BoardModel board, BoardCoordinateMapper mapper,
                             AnimationConfig config, MonoBehaviour coroutineHost)
        {
            _board = board;
            _mapper = mapper;
            _config = config;
            _coroutineHost = coroutineHost;
        }

        /// <summary>Board modelini günceller, düşüş animasyonlarını başlatır ve HEPSİ bitene kadar bekler.</summary>
        public IEnumerator ApplyAndAnimate()
        {
            CollectMovesAndUpdateModel();

            if (_moves.Count == 0)
                yield break;

            _activeFalls = 0;
            for (int i = 0; i < _moves.Count; i++)
            {
                FallMove m = _moves[i];
                _activeFalls++;
                _coroutineHost.StartCoroutine(RunFall(m));
            }

            // Tüm düşüşler bitene kadar bekle (aktif sayaç sıfırlanınca).
            while (_activeFalls > 0)
                yield return null;
        }

        /// <summary>Modeli anında günceller ve taşınacak itemlerin listesini üretir.</summary>
        private void CollectMovesAndUpdateModel()
        {
            _moves.Clear();

            for (int x = 0; x < _board.Width; x++)
            {
                int writeY = 0;
                int indexInColumn = 0;

                for (int y = 0; y < _board.Height; y++)
                {
                    GridItem item = _board.GetAt(x, y);
                    if (item == null) continue;

                    if (!item.CanFall)
                    {
                        // BARİYER: Stone, ChaliceBox. Üstündekiler bunun üzerine yığılır.
                        // Position her zaman anchor -> 2x2 kutunun her iki sütununda doğru sonuç.
                        writeY = item.Position.Y + item.Footprint.y;
                        continue;
                    }

                    // Düşebilen itemler bu oyunda daima 1x1'dir; savunmacı kontrol:
                    if (item.Footprint.x != 1 || item.Footprint.y != 1)
                    {
                        writeY = item.Position.Y + item.Footprint.y;
                        continue;
                    }

                    var from = new GridPosition(x, y);
                    var to   = new GridPosition(x, writeY);

                    if (writeY != y)
                    {
                        _board.Clear(from);
                        _board.Place(item, to);
                        _moves.Add(new FallMove(item, from, to, indexInColumn));
                    }

                    writeY++;
                    indexInColumn++;
                }
            }
        }

        private IEnumerator RunFall(FallMove move)
        {
            float delay = move.IndexInColumn * _config.FallStaggerPerCell;
            if (delay > 0f) yield return new WaitForSeconds(delay);

            Vector3 target = _mapper.CellToWorld(move.To, move.Item.Footprint);
            yield return FallAnimator.Fall(move.Item.transform, target, _config);

            move.Item.SetSortingOrder(
                SortingOffsets.ForRow(_board.Height, move.To.Y, SortingOffsets.LayerOf(move.Item)));

            if (move.Item is IFallable fallable)
                fallable.OnFallLanded(move.To, _config);

            _activeFalls--;
        }
    }
}

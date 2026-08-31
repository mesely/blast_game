using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BlastGame.Vfx;      // FallAnimator
using BlastGame.Board;
using BlastGame.Items;
using BlastGame.Config;

namespace BlastGame.Gameplay
{
    /// <summary>
    /// [SPEC] "New random cubes should fall from atop the grid."
    /// Yalnızca board'un üstünden ERİŞİLEBİLİR boş hücreleri doldurur.
    /// </summary>
    public sealed class CubeSpawner
    {
        private readonly BoardModel _board;
        private readonly BoardCoordinateMapper _mapper;
        private readonly AnimationConfig _config;
        private readonly ItemSpriteLibrary _sprites;
        private readonly CubeItem _cubePrefab;
        private readonly Transform _itemRoot;
        private readonly MonoBehaviour _coroutineHost;

        private readonly List<FallMove> _spawns = new List<FallMove>(64);
        private int _activeFalls;

        public CubeSpawner(BoardModel board, BoardCoordinateMapper mapper, AnimationConfig config,
                           ItemSpriteLibrary sprites, CubeItem cubePrefab, Transform itemRoot,
                           MonoBehaviour coroutineHost)
        {
            _board = board; _mapper = mapper; _config = config; _sprites = sprites;
            _cubePrefab = cubePrefab; _itemRoot = itemRoot; _coroutineHost = coroutineHost;
        }

        public IEnumerator RefillAndAnimate()
        {
            _spawns.Clear();

            for (int x = 0; x < _board.Width; x++)
            {
                int spawnIndex = 0;

                // Üstten aşağı: ilk DOLU hücrede dur.
                for (int y = _board.Height - 1; y >= 0; y--)
                {
                    var cell = new GridPosition(x, y);
                    if (!_board.IsEmpty(cell)) break;   // altına erişilemez -> doldurma

                    CubeItem cube = Object.Instantiate(_cubePrefab, _itemRoot);
                    cube.Initialize(BoardBuilder.RandomCubeColor(), _sprites);

                    _board.Place(cube, cell);

                    // Board'un üstünde, görünmez bölgede başlat.
                    Vector3 spawnWorld = _mapper.CellToWorld(
                        new GridPosition(x, _board.Height), cube.Footprint);
                    spawnWorld.y += BoardCoordinateMapper.CellSize * (_config.SpawnHeightInCells + spawnIndex);
                    cube.SnapTo(spawnWorld);
                    cube.SetSortingOrder(
                        SortingOffsets.ForRow(_board.Height, cell.Y, SortingOffsets.Cube));

                    _spawns.Add(new FallMove(cube, cell, cell, spawnIndex));
                    spawnIndex++;
                }
            }

            if (_spawns.Count == 0)
                yield break;

            _activeFalls = 0;
            for (int i = 0; i < _spawns.Count; i++)
            {
                _activeFalls++;
                _coroutineHost.StartCoroutine(RunSpawnFall(_spawns[i]));
            }

            while (_activeFalls > 0)
                yield return null;
        }

        private IEnumerator RunSpawnFall(FallMove move)
        {
            float delay = move.IndexInColumn * _config.SpawnStaggerPerCell;
            if (delay > 0f) yield return new WaitForSeconds(delay);

            Vector3 target = _mapper.CellToWorld(move.To, move.Item.Footprint);
            yield return FallAnimator.Fall(move.Item.transform, target, _config);

            if (move.Item is IFallable fallable)
                fallable.OnFallLanded(move.To, _config);

            _activeFalls--;
        }
    }
}

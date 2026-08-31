// Assets/_Project/Scripts/Gameplay/SpecialItemFactory.cs
using System.Collections;
using System.Collections.Generic;
using BlastGame.Board;
using BlastGame.Config;
using BlastGame.Items;
using UnityEngine;
using BlastGame.Vfx;

namespace BlastGame.Gameplay
{
    /// <summary>
    /// Küp grubu boyutundan özel item türünü belirler, küplerin tıklanan hücreye
    /// toplanma animasyonunu oynatır ve özel item'i board'a yerleştirir.
    /// Hiçbir hasar/patlama işi yapmaz — sadece ÜRETİM.
    /// [SPEC] "When the blasted cube group count is greater than or equal to 4, cubes need to
    ///         animate to the clicked cell and create a Special Item."
    /// </summary>
    public sealed class SpecialItemFactory
    {
        private readonly BoardModel _board;
        private readonly BoardBuilder _builder;   // prefab sahibi (Bölüm 9.2)
        private readonly BoardCoordinateMapper _mapper;
        private readonly GameConfig _config;
        private readonly AnimationConfig _anim;

        public SpecialItemFactory(BoardModel board,
                                  BoardBuilder builder,
                                  BoardCoordinateMapper mapper,
                                  GameConfig config,
                                  AnimationConfig anim)
        {
            _board = board;
            _builder = builder;
            _mapper = mapper;
            _config = config;
            _anim = anim;
        }

        /// <summary>
        /// [SPEC] "If the count is equal to 4 or 5 a random (Horizontal/Vertical) Rocket will be
        ///         created, if the count is greater than or equal to 6 a TNT will be created."
        /// Eşikler TEK yerde: `MatchFinder.RocketThreshold` (4) ve `MatchFinder.TntThreshold` (6)
        /// — Bölüm 10.1. `HintService` de aynı sabitleri kullanır, böylece ipucu ile üretim
        /// **ayrışamaz** (`[IMG]` p3_rocket_hint.png: 4'lü grup roket ipucu taşır ve roket üretir).
        /// </summary>
        public SpecialItemKind DecideKind(int blastedGroupCount)
        {
            if (blastedGroupCount >= MatchFinder.TntThreshold)    return SpecialItemKind.Tnt;    // >= 6
            if (blastedGroupCount >= MatchFinder.RocketThreshold) return SpecialItemKind.Rocket; // 4 veya 5
            return SpecialItemKind.None;                                                        // 2 veya 3
        }

        /// <summary>[IMPL] Yatay/dikey seçimi düzgün dağılım; oran GameConfig'ten ayarlanabilir.</summary>
        public RocketOrientation PickRandomOrientation()
        {
            return Random.value < _config.HorizontalRocketProbability
                ? RocketOrientation.Horizontal
                : RocketOrientation.Vertical;
        }

        /// <summary>
        /// Küpleri tıklanan hücreye topla, yok et, ardından özel item'i O hücreye doğur.
        /// [SPEC] "Special items will be created at the location of the tapped cube."
        /// Dönüş: doğan özel item (kind == None ise null).
        /// </summary>
        public IEnumerator CreateFromBlast(IReadOnlyList<CubeItem> group,
                                           GridPosition tapped,
                                           SpecialItemKind kind,
                                           System.Action<SpecialItem> onCreated)
        {
            if (kind == SpecialItemKind.None)
            {
                onCreated?.Invoke(null);
                yield break;
            }

            yield return PlayGatherAnimation(group, tapped);

            SpecialItem created = Spawn(kind, tapped);
            yield return PlaySpawnPop(created);

            onCreated?.Invoke(created);
        }

        /// <summary>Özel item'i board'a koyar. Level yüklemede de (vro/hro/t kodları) kullanılır.</summary>
        public SpecialItem Spawn(SpecialItemKind kind, GridPosition at)
        {
            return Spawn(kind, at, kind == SpecialItemKind.Rocket
                                       ? PickRandomOrientation()
                                       : RocketOrientation.Horizontal);
        }

        public SpecialItem Spawn(SpecialItemKind kind, GridPosition at, RocketOrientation orientation)
        {
            SpecialItem item;
            switch (kind)
            {
                case SpecialItemKind.Rocket:
                {
                    RocketItem rocket = _builder.SpawnRocket(at);
                    rocket.SetOrientation(orientation);
                    item = rocket;
                    break;
                }
                case SpecialItemKind.Tnt:
                    item = _builder.SpawnTnt(at);
                    break;
                default:
                    return null;
            }

            _board.Place(item, at);
            item.OnPlaced(_board, at);
            item.transform.position = _mapper.CellToWorld(at);
            return item;
        }

        // ---------------------------------------------------------------- animasyonlar

        /// <summary>
        /// [SPEC] "cubes need to animate to the clicked cell"
        /// Tüm küpler hedefe doğru ease-in ile uçar; her küp indeksine göre küçük bir gecikmeyle
        /// başlar (dalga hissi), hedefte küçülerek kaybolur. Physics/Animator YOK — saf lerp.
        /// </summary>
        public IEnumerator PlayGatherAnimation(IReadOnlyList<CubeItem> cubes, GridPosition target)
        {
            int n = cubes.Count;
            if (n == 0) yield break;

            Vector3 targetWorld = _mapper.CellToWorld(target);
            float dur = _anim.GatherBaseDuration;      // [IMPL] 0.30 sn
            float stagger = _anim.GatherPerCellDelay;   // [IMPL] 0.010 sn / küp
            float endScale = _anim.GatherEndScale; // [IMPL] 0.55

            var starts = new Vector3[n];
            var order = new int[n];
            for (int i = 0; i < n; i++)
            {
                starts[i] = cubes[i].transform.position;
                order[i] = i;
                // Uçan küpler board'un üstünde çizilmeli, aksi halde komşuların altında kaybolurlar.
                cubes[i].ApplySortingBoost(_config.GatherSortingBoost); // [IMPL] +200
            }

            // Tıklanan hücreye UZAK olan küp ÖNCE kalksın -> hepsi yaklaşık aynı anda varır.
            System.Array.Sort(order, (a, b) =>
                (targetWorld - starts[b]).sqrMagnitude.CompareTo((targetWorld - starts[a]).sqrMagnitude));

            var delay = new float[n];
            for (int rank = 0; rank < n; rank++)
                delay[order[rank]] = rank * stagger;

            float total = dur + stagger * (n - 1);
            float t = 0f;
            while (t < total)
            {
                t += Time.deltaTime;
                for (int i = 0; i < n; i++)
                {
                    CubeItem cube = cubes[i];
                    if (cube == null) continue;

                    float k = Mathf.Clamp01((t - delay[i]) / dur);
                    float e = EaseInQuad(k);
                    cube.transform.position = Vector3.LerpUnclamped(starts[i], targetWorld, e);
                    cube.transform.localScale = Vector3.one * Mathf.Lerp(1f, endScale, e);
                }
                yield return null;
            }

            for (int i = 0; i < n; i++)
            {
                CubeItem cube = cubes[i];
                if (cube == null) continue;
                cube.transform.position = targetWorld;
                // Toplanma bitişinde parçacık YOK: küpler "emiliyor", kırılmıyor.
                cube.DespawnSilently();
            }
        }

        /// <summary>Doğan özel item'in pop/scale animasyonu (overshoot + settle).</summary>
        public IEnumerator PlaySpawnPop(SpecialItem item)
        {
            if (item == null) yield break;

            Transform tr = item.transform;
            float dur = _anim.SpecialSpawnDuration;   // [IMPL] 0.28 sn
            float overshoot = _anim.SpecialSpawnOvershoot; // [IMPL] 1.35
            float t = 0f;

            tr.localScale = Vector3.zero;
            VfxService.InstanceOrNull?.PlaySpecialSpawnFlash(tr.position);

            while (t < dur)
            {
                t += Time.deltaTime;
                float k = Mathf.Clamp01(t / dur);
                tr.localScale = Vector3.one * PopCurve(k, overshoot);
                yield return null;
            }
            tr.localScale = Vector3.one;
        }

        private static float EaseInQuad(float x) => x * x;

        /// <summary>0 -> overshoot -> 1 üç noktalı pop eğrisi.</summary>
        private static float PopCurve(float k, float overshoot)
        {
            const float peak = 0.6f;
            return k < peak
                ? Mathf.Lerp(0f, overshoot, k / peak)
                : Mathf.Lerp(overshoot, 1f, (k - peak) / (1f - peak));
        }
    }
}

using System.Collections.Generic;
using System.Reflection;
using BlastGame.Board;
using BlastGame.Config;
using BlastGame.Data;
using BlastGame.Gameplay;
using BlastGame.Items;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace BlastGame.EditorTools
{
    /// <summary>
    /// Play modunda GERÇEK kabul testi (CLAUDE.md Bölüm 22'nin otomatikleştirilebilen kısmı).
    /// batchmode'da `-quit` OLMADAN çalıştırılır; test kendisi Exit çağırır.
    /// Level numarası BLAST_LEVEL ortam değişkeninden alınır.
    /// </summary>
    public static class BlastGamePlayTest
    {
        private const int MaxFrames = 20000;
        private static int _frames, _errors, _phase, _movesAtStart;
        private static double _startTime;
        private static bool _prevOptsEnabled;
        private static EnterPlayModeOptions _prevOpts;
        private static GridPosition _tapped;
        private static int _groupSize;
        private static readonly List<string> _log = new List<string>();

        private static void L(string m) { _log.Add("     " + m); Debug.Log("[PLAYTEST] " + m); }
        private static void Ok(string m) { _log.Add("  OK " + m); Debug.Log("[PLAYTEST] OK " + m); }
        private static void E(string m) { _errors++; _log.Add("FAIL " + m); Debug.LogError("[PLAYTEST] FAIL " + m); }

        public static void Run()
        {
            int level = 1;
            string arg = System.Environment.GetEnvironmentVariable("BLAST_LEVEL");
            if (!string.IsNullOrEmpty(arg)) int.TryParse(arg, out level);
            PlayerPrefs.SetInt(ProgressService.PrefsKey, level);
            PlayerPrefs.Save();
            L($"=== LEVEL {level} ===");

            _prevOptsEnabled = EditorSettings.enterPlayModeOptionsEnabled;
            _prevOpts = EditorSettings.enterPlayModeOptions;
            EditorSettings.enterPlayModeOptionsEnabled = true;
            EditorSettings.enterPlayModeOptions = EnterPlayModeOptions.DisableDomainReload;

            EditorSceneManager.OpenScene("Assets/_Project/Scenes/LevelScene.unity", OpenSceneMode.Single);
            Application.logMessageReceived += OnLog;
            EditorApplication.update += Tick;
            _startTime = EditorApplication.timeSinceStartup;
            EditorApplication.EnterPlaymode();
        }

        /// <summary>Unity'nin QuickSearch başlangıç hatası testle ilgisizdir; sayılmaz.</summary>
        private static bool IsEditorNoise(string c) =>
            c.Contains("SearchDatabase") || c.Contains("QuickSearch") ||
            c.Contains("Index was out of range");

        private static void OnLog(string cond, string stack, LogType type)
        {
            bool bad = type == LogType.Exception || type == LogType.Error;
            if (!bad || cond.StartsWith("[PLAYTEST]") || IsEditorNoise(cond) || IsEditorNoise(stack ?? "")) return;
            _errors++; _log.Add("OYUN-HATASI " + cond);
        }

        private static void Tick()
        {
            if (!EditorApplication.isPlaying) return;
            if (Time.captureFramerate != 60) Time.captureFramerate = 60;   // deterministik adım
            _frames++;
            if (_frames > MaxFrames) { E("kare sınırı"); Finish(); return; }
            if (EditorApplication.timeSinceStartup - _startTime > 300.0) { E("zaman aşımı"); Finish(); return; }

            LevelSession s = LevelSession.Instance;
            if (s == null || s.Data == null) return;

            switch (_phase)
            {
                case 0: if (_frames < 20) return; VerifyBoardBuilt(s); _phase = 1; break;
                case 1: VerifyHints(s);           _phase = 2; break;
                case 2: TestInvalidTap(s);        _phase = 3; break;
                case 3: if (Busy(s)) return; if (!TapGroup(s)) { Finish(); return; } _phase = 4; break;
                case 4: if (Busy(s)) return; VerifyAfterMove(s); Finish(); break;
            }
        }

        private static T Priv<T>(object o, string f) where T : class
        {
            FieldInfo fi = o?.GetType().GetField(f, BindingFlags.Instance | BindingFlags.NonPublic);
            return fi?.GetValue(o) as T;
        }
        private static MoveExecutor Exec(LevelSession s) => Priv<MoveExecutor>(s, "_moveExecutor");
        private static BoardModel Board(LevelSession s) => Priv<BoardModel>(Exec(s), "_board");
        private static bool Busy(LevelSession s) { MoveExecutor m = Exec(s); return m != null && m.IsBusy; }

        private static int CountEmpty(BoardModel b)
        {
            int e = 0;
            for (int y = 0; y < b.Height; y++) for (int x = 0; x < b.Width; x++) if (b.GetAt(x, y) == null) e++;
            return e;
        }

        private static void VerifyBoardBuilt(LevelSession s)
        {
            LevelData d = s.Data;
            L($"level_{d.level_number:00}  {d.grid_width}x{d.grid_height}  move_count={d.move_count}");

            if (s.MovesLeft != d.move_count) E($"MovesLeft={s.MovesLeft} != move_count={d.move_count}");
            else Ok($"[SPEC] move_count uygulandı: {s.MovesLeft}");

            BoardModel b = Board(s);
            if (b == null) { E("BoardModel yok"); return; }
            if (b.Width != d.grid_width || b.Height != d.grid_height)
                E($"board {b.Width}x{b.Height} != {d.grid_width}x{d.grid_height}");
            else Ok($"[SPEC] grid {b.Width}x{b.Height} (6..10)");

            int cube = 0, vase = 0, stone = 0, box = 0, rocket = 0, tnt = 0;
            HashSet<int> boxIds = new HashSet<int>();
            for (int y = 0; y < b.Height; y++)
                for (int x = 0; x < b.Width; x++)
                {
                    GridItem it = b.GetAt(x, y);
                    if (it is CubeItem) cube++;
                    else if (it is VaseObstacle) vase++;
                    else if (it is StoneObstacle) stone++;
                    else if (it is ChaliceBoxObstacle cb) { if (boxIds.Add(cb.GetInstanceID())) box++; }
                    else if (it is RocketItem) rocket++;
                    else if (it is TntItem) tnt++;
                }
            L($"küp={cube} vazo={vase} taş={stone} kadehKutusu={box} roket={rocket} tnt={tnt}");
            int empty = CountEmpty(b);
            if (empty != 0) E($"başlangıçta {empty} boş hücre"); else Ok("başlangıçta boş hücre yok");

            GoalTracker gt = Priv<GoalTracker>(s, "_goalTracker");
            if (gt == null) { E("GoalTracker yok"); return; }
            foreach (GoalEntry g in gt.Entries) L($"hedef {g.Kind} = {g.Remaining}");
            if (box > 0)
            {
                GameConfig gc = Object.FindFirstObjectByType<BlastGame.Core.GameManager>()?.Config;
                int expect = box * (gc != null ? gc.ChaliceBoxGoal : 10);
                GoalEntry ce = null;
                foreach (GoalEntry g in gt.Entries) if (g.Kind == GoalKind.Chalice) ce = g;
                if (ce == null) E("kadeh hedefi yok");
                else if (ce.Remaining != expect) E($"kadeh hedefi {ce.Remaining} != kutu({box})x10={expect}");
                else Ok($"[SPEC] 'Collect 10 chalices' x {box} kutu = {expect}");
            }
        }

        /// <summary>[SPEC] "Cube groups should display a special item logo as a hint..."</summary>
        private static void VerifyHints(LevelSession s)
        {
            BoardModel b = Board(s);
            MatchFinder mf = new MatchFinder(b);
            List<List<GridPosition>> groups = mf.FindAllGroups();
            int bad = 0, hinted = 0;
            foreach (List<GridPosition> g in groups)
            {
                CubeVisualState want = HintService.StateForGroupSize(g.Count);
                if (want != CubeVisualState.Default) hinted++;
                foreach (GridPosition p in g)
                    if (b[p] is CubeItem c && c.VisualState != want) bad++;
            }
            if (bad > 0) E($"{bad} küpün hint durumu yanlış");
            else Ok($"[SPEC] hint doğru — {groups.Count} grup, {hinted} tanesi ipucu taşıyor");
        }

        /// <summary>[SPEC] "A move is spent after a VALID tap operation." — engele tıklama geçersiz.</summary>
        private static void TestInvalidTap(LevelSession s)
        {
            BoardModel b = Board(s);
            MoveExecutor me = Exec(s);
            GridPosition? target = null;
            for (int y = 0; y < b.Height && target == null; y++)
                for (int x = 0; x < b.Width; x++)
                    if (b.GetAt(x, y) is ObstacleItem) { target = new GridPosition(x, y); break; }
            if (target == null) { L("engel yok — geçersiz tık testi atlandı"); return; }

            int before = s.MovesLeft;
            s.StartCoroutine(me.ResolveTap(target.Value));
            if (s.MovesLeft != before) E($"engele tıklama hamle harcadı ({before} -> {s.MovesLeft})");
            else Ok($"[SPEC] engele tıklama hamle harcamadı ({target.Value})");
        }

        private static bool TapGroup(LevelSession s)
        {
            BoardModel b = Board(s);
            MoveExecutor me = Exec(s);
            MatchFinder mf = new MatchFinder(b);
            List<GridPosition> buf = new List<GridPosition>();
            GridPosition best = default; int bestN = 0;
            for (int y = 0; y < b.Height; y++)
                for (int x = 0; x < b.Width; x++)
                {
                    GridPosition p = new GridPosition(x, y);
                    if (!(b[p] is CubeItem)) continue;
                    int n = mf.FindGroup(p, buf);
                    if (n > bestN) { bestN = n; best = p; }
                }
            if (bestN < 2) { E("patlatılabilir grup yok"); return false; }
            _tapped = best; _groupSize = bestN; _movesAtStart = s.MovesLeft;
            L($"tıklama {best}, grup={bestN} -> beklenen: " +
              (bestN >= MatchFinder.TntThreshold ? "TNT" : bestN >= MatchFinder.RocketThreshold ? "Rocket" : "özel item yok"));
            s.StartCoroutine(me.ResolveTap(best));
            return true;
        }

        private static void VerifyAfterMove(LevelSession s)
        {
            if (s.MovesLeft != _movesAtStart - 1)
                E($"[SPEC] geçerli tık 1 hamle harcamalı: {_movesAtStart} -> {s.MovesLeft}");
            else Ok($"[SPEC] hamle harcandı {_movesAtStart} -> {s.MovesLeft}");

            BoardModel b = Board(s);
            GridItem at = b[_tapped];
            if (_groupSize >= MatchFinder.TntThreshold)
            {
                if (at is TntItem) Ok($"[SPEC] grup {_groupSize} (>=6) -> TIKLANAN hücrede TNT");
                else E($"grup {_groupSize} (>=6) sonrası tıklanan hücrede TNT yok, var: {(at == null ? "boş" : at.GetType().Name)}");
            }
            else if (_groupSize >= MatchFinder.RocketThreshold)
            {
                if (at is RocketItem) Ok($"[SPEC] grup {_groupSize} (4-5) -> TIKLANAN hücrede Rocket");
                else E($"grup {_groupSize} (4-5) sonrası tıklanan hücrede Rocket yok, var: {(at == null ? "boş" : at.GetType().Name)}");
            }
            else Ok($"grup {_groupSize} (<4) -> özel item üretilmedi (doğru)");

            int empty = CountEmpty(b);
            L($"hamle sonrası boş hücre = {empty} (engel altındaki kapalı boşluklar olabilir)");
        }

        private static void Finish()
        {
            EditorApplication.update -= Tick;
            Application.logMessageReceived -= OnLog;
            EditorSettings.enterPlayModeOptionsEnabled = _prevOptsEnabled;
            EditorSettings.enterPlayModeOptions = _prevOpts;
            Debug.Log("[PLAYTEST] ================= SONUÇ =================");
            foreach (string l in _log) Debug.Log("[PLAYTEST] " + l);
            Debug.Log(_errors == 0 ? "[PLAYTEST] ============ GEÇTİ ============"
                                   : $"[PLAYTEST] ======= {_errors} HATA =======");
            EditorApplication.Exit(_errors == 0 ? 0 : 1);
        }
    }
}

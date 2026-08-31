using System.Collections.Generic;
using System.Reflection;
using BlastGame.Board;
using BlastGame.Config;
using BlastGame.Data;
using BlastGame.Gameplay;
using BlastGame.Items;
using BlastGame.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace BlastGame.EditorTools
{
    /// <summary>
    /// Bir level'ı SONUNA KADAR otomatik oynar ve her hamlede değişmezleri denetler:
    /// hamle sayacı, hedef sayaçlarının board ile tutarlılığı, HUD ikon ölçeği, istisnalar.
    /// Sonunda kazanma/kaybetme akışının doğru tetiklendiğini doğrular.
    /// </summary>
    public static class BlastGameAutoPlay
    {
        private static int _frames, _errors, _moves;
        private static double _t0;
        private static bool _pe; private static EnterPlayModeOptions _po;
        private static int _prevMoves = -1;
        private static float _maxIconScale;
        private static string _maxIconName = "-";
        private static bool _tapPending;
        private static bool _lastTapWasSpecial;
        private static int _comboMoves;          // [SPEC] "Adjacent special item groups create a combo explosion"
        private static int _comboMembersSeen;
        private static readonly List<GridPosition> _comboCells = new List<GridPosition>();
        private static readonly HashSet<int> _comboMemberIds = new HashSet<int>();
        private static int _stonesBefore;
        private static readonly Dictionary<int,int> _vaseHealthBefore = new Dictionary<int,int>();
        private static readonly List<string> _log = new List<string>();

        private static void L(string m) { _log.Add("     " + m); }
        private static void Ok(string m) { _log.Add("  OK " + m); }
        private static void E(string m) { _errors++; _log.Add("FAIL " + m); Debug.LogError("[AUTO] FAIL " + m); }

        public static void Run()
        {
            int lv = 1;
            string a = System.Environment.GetEnvironmentVariable("BLAST_LEVEL");
            if (!string.IsNullOrEmpty(a)) int.TryParse(a, out lv);
            PlayerPrefs.SetInt(ProgressService.PrefsKey, lv); PlayerPrefs.Save();
            _log.Add($"===== LEVEL {lv} OTOMATIK OYNANIYOR =====");

            _pe = EditorSettings.enterPlayModeOptionsEnabled; _po = EditorSettings.enterPlayModeOptions;
            EditorSettings.enterPlayModeOptionsEnabled = true;
            EditorSettings.enterPlayModeOptions = EnterPlayModeOptions.DisableDomainReload;
            EditorSceneManager.OpenScene("Assets/_Project/Scenes/LevelScene.unity", OpenSceneMode.Single);
            Application.logMessageReceived += OnLog;
            EditorApplication.update += Tick; _t0 = EditorApplication.timeSinceStartup;
            EditorApplication.EnterPlaymode();
        }

        private static bool Noise(string c) =>
            c.Contains("SearchDatabase") || c.Contains("QuickSearch") || c.Contains("Index was out of range");

        private static void OnLog(string cond, string stack, LogType type)
        {
            if (type != LogType.Exception && type != LogType.Error) return;
            if (cond.StartsWith("[AUTO]") || Noise(cond) || Noise(stack ?? "")) return;
            _errors++; _log.Add("OYUN-HATASI " + cond);
        }

        private static T Priv<T>(object o, string f) where T : class
        {
            FieldInfo fi = o?.GetType().GetField(f, BindingFlags.Instance | BindingFlags.NonPublic);
            return fi?.GetValue(o) as T;
        }
        private static MoveExecutor Exec(LevelSession s) => Priv<MoveExecutor>(s, "_moveExecutor");
        private static BoardModel Board(LevelSession s) => Priv<BoardModel>(Exec(s), "_board");
        private static GoalTracker Goals(LevelSession s) => Priv<GoalTracker>(s, "_goalTracker");
        private static bool Busy(LevelSession s) { MoveExecutor m = Exec(s); return m != null && m.IsBusy; }

        private static void Tick()
        {
            if (!EditorApplication.isPlaying) return;
            if (Time.captureFramerate != 60) Time.captureFramerate = 60;
            _frames++;
            if (EditorApplication.timeSinceStartup - _t0 > 600) { E("zaman aşımı"); Fin(); return; }

            LevelSession s = LevelSession.Instance;
            if (s == null || s.Data == null || Exec(s) == null) return;
            if (_frames < 20) return;
            if (Busy(s)) return;

            TrackIconScale();

            if (_tapPending)                       // önceki hamle oturdu -> denetle
            {
                _tapPending = false;
                VerifyAfterMove(s);
            }

            if (s.IsFinished) { VerifyFinish(s); Fin(); return; }
            if (_moves > 200) { E("hamle sınırı (200)"); Fin(); return; }

            if (!PlayOneMove(s)) { VerifyFinish(s); Fin(); return; }
        }

        /// <summary>HUD ikonlarının ölçeği 1'e yakın kalmalı (punch animasyonu katlanmamalı).</summary>
        private static void TrackIconScale()
        {
            TopBarView tb = Object.FindFirstObjectByType<TopBarView>();
            if (tb == null) return;
            RectTransform gp = Priv<RectTransform>(tb, "_goalPanel");
            if (gp == null) return;
            for (int i = 0; i < gp.childCount; i++)
                foreach (RectTransform r in gp.GetChild(i).GetComponentsInChildren<RectTransform>(true))
                    if (r.localScale.x > _maxIconScale)
                    { _maxIconScale = r.localScale.x; _maxIconName = $"{r.parent?.name}/{r.name}"; }
        }

        private static bool PlayOneMove(LevelSession s)
        {
            BoardModel b = Board(s);
            MoveExecutor me = Exec(s);
            MatchFinder mf = new MatchFinder(b);
            List<GridPosition> buf = new List<GridPosition>();

            // 1) Engele KOMŞU özel item varsa onu patlat (engelleri kırmanın tek yolu taş için)
            for (int y = 0; y < b.Height; y++)
                for (int x = 0; x < b.Width; x++)
                {
                    GridPosition p = new GridPosition(x, y);
                    if (!(b[p] is SpecialItem)) continue;
                    Snapshot(b); _lastTapWasSpecial = true;
                    MeasureComboGroup(b, p);
                    _prevMoves = s.MovesLeft; _moves++; _tapPending = true;
                    s.StartCoroutine(me.ResolveTap(p));
                    return true;
                }

            // 2) Yoksa en büyük küp grubunu patlat
            GridPosition best = default; int bestN = 0;
            for (int y = 0; y < b.Height; y++)
                for (int x = 0; x < b.Width; x++)
                {
                    GridPosition p = new GridPosition(x, y);
                    if (!(b[p] is CubeItem)) continue;
                    int n = mf.FindGroup(p, buf);
                    if (n > bestN) { bestN = n; best = p; }
                }
            if (bestN < MatchFinder.MinBlastSize) { L("oynanabilir hamle kalmadı"); return false; }

            Snapshot(b); _lastTapWasSpecial = false;
            _prevMoves = s.MovesLeft; _moves++; _tapPending = true;
            s.StartCoroutine(me.ResolveTap(best));
            return true;
        }

        /// <summary>
        /// Tıklanan özel item'ın BİTİŞİK özel item grubunu 4-komşuluk flood-fill ile ölçer.
        /// [SPEC] "Adjacent special item groups create a combo explosion when tapped."
        /// Grup >= 2 ise bu hamle bir COMBO'dur; üyelerinin hepsi board'dan kalkmalıdır
        /// ([SPEC] "All special items should animate to the tapped cell and explode as a
        /// single combo" + "Individual explosions of special items are ignored").
        /// </summary>
        private static void MeasureComboGroup(BoardModel b, GridPosition tapped)
        {
            _comboCells.Clear();
            HashSet<GridPosition> seen = new HashSet<GridPosition> { tapped };
            Queue<GridPosition> q = new Queue<GridPosition>();
            q.Enqueue(tapped);
            while (q.Count > 0)
            {
                GridPosition c = q.Dequeue();
                _comboCells.Add(c);
                for (int i = 0; i < GridPosition.NeighbourCount; i++)
                {
                    GridPosition n = c.GetNeighbour(i);
                    if (!b.IsInside(n) || seen.Contains(n)) continue;
                    if (!(b[n] is SpecialItem)) continue;
                    seen.Add(n); q.Enqueue(n);
                }
            }
            _comboMemberIds.Clear();
            for (int i = 0; i < _comboCells.Count; i++)
                if (b[_comboCells[i]] is SpecialItem m) _comboMemberIds.Add(m.ItemId);
            if (_comboCells.Count >= 2) { _comboMoves++; _comboMembersSeen += _comboCells.Count; }
        }

        /// <summary>Hamle öncesi taş sayısı ve vazo canlarını kaydeder (kural denetimi için).</summary>
        private static void Snapshot(BoardModel b)
        {
            _stonesBefore = 0; _vaseHealthBefore.Clear();
            for (int y = 0; y < b.Height; y++)
                for (int x = 0; x < b.Width; x++)
                {
                    GridItem it = b.GetAt(x, y);
                    if (it is StoneObstacle) _stonesBefore++;
                    else if (it is VaseObstacle v) _vaseHealthBefore[v.GetInstanceID()] = v.Health;
                }
        }

        /// <summary>Her hamleden sonra: hamle -1 ve hedef sayaçları board ile TUTARLI olmalı.</summary>
        private static void VerifyAfterMove(LevelSession s)
        {
            if (_prevMoves >= 0 && !s.IsFinished && s.MovesLeft != _prevMoves - 1)
                E($"hamle {_prevMoves} -> {s.MovesLeft} (tam 1 azalmalıydı)");

            BoardModel b = Board(s);
            GoalTracker gt = Goals(s);
            if (b == null || gt == null) return;

            int vase = 0, stone = 0, chalice = 0;
            HashSet<int> boxes = new HashSet<int>();
            for (int y = 0; y < b.Height; y++)
                for (int x = 0; x < b.Width; x++)
                {
                    GridItem it = b.GetAt(x, y);
                    if (it is VaseObstacle) vase++;
                    else if (it is StoneObstacle) stone++;
                    else if (it is ChaliceBoxObstacle cb && boxes.Add(cb.GetInstanceID()))
                        chalice += cb.ChalicesRemaining;
                }
            foreach (GoalEntry g in gt.Entries)
            {
                int actual = g.Kind == GoalKind.Vase ? vase : g.Kind == GoalKind.Stone ? stone : chalice;
                if (g.Remaining != actual)
                    E($"hamle {_moves}: {g.Kind} sayacı {g.Remaining} ama board'da {actual}");
            }

            if (_lastTapWasSpecial && _comboCells.Count >= 2)
            {
                for (int i = 0; i < _comboCells.Count; i++)
                {
                    GridPosition c = _comboCells[i];
                    // O hücrede AYNI özel item hâlâ duruyorsa combo eksik çalışmıştır.
                    // (Düşen yeni bir özel item olabilir; bu yüzden IsConsumed ile ayırt ediyoruz.)
                    if (b[c] is SpecialItem si && !si.IsConsumed && si.Position == c
                        && _comboMemberIds.Contains(si.ItemId))
                        E($"hamle {_moves}: combo üyesi {c} patlamadı — " +
                          "[SPEC] 'explode as a single combo' ihlali");
                }
                _comboCells.Clear();
            }

            if (!_lastTapWasSpecial)
            {
                // [SPEC] Stone: "Takes damage ONLY from a special item explosion."
                // Saf küp patlaması taşa DOKUNAMAZ.
                if (stone != _stonesBefore)
                    E($"hamle {_moves}: saf küp patlaması taş sayısını {_stonesBefore} -> {stone} " +
                      "değiştirdi — [SPEC] taş yalnız özel item patlamasından hasar alır!");

                // [SPEC] Vase: "It takes no more than one damage from a single blast."
                // Sağlığı 2 olan bir vazo tek küp patlamasıyla YOK OLAMAZ.
                HashSet<int> alive = new HashSet<int>();
                for (int y = 0; y < b.Height; y++)
                    for (int x = 0; x < b.Width; x++)
                        if (b.GetAt(x, y) is VaseObstacle v) alive.Add(v.GetInstanceID());
                foreach (KeyValuePair<int,int> kv in _vaseHealthBefore)
                    if (!alive.Contains(kv.Key) && kv.Value >= 2)
                        E($"hamle {_moves}: sağlığı {kv.Value} olan vazo TEK blast'ta yok oldu — " +
                          "[SPEC] 'no more than one damage from a single blast'!");
            }
        }

        private static void VerifyFinish(LevelSession s)
        {
            GoalTracker gt = Goals(s);
            L($"{_moves} hamle oynandı, kalan hamle {s.MovesLeft}, sonuç {s.Outcome}");
            foreach (GoalEntry g in gt.Entries) L($"  hedef {g.Kind}: {g.Remaining}/{g.Total}");

            if (s.Outcome == LevelOutcome.Won)
            {
                if (!gt.AllCleared) E("Won ama hedefler bitmemiş");
                else Ok("[SPEC] tüm engeller temizlendi -> KAZANILDI");
                WinCelebrationView w = Object.FindFirstObjectByType<WinCelebrationView>(FindObjectsInactive.Include);
                if (w == null || !w.gameObject.activeInHierarchy) E("kutlama ekranı açılmadı");
                else Ok("[SPEC] kutlama ekranı açıldı");
            }
            else if (s.Outcome == LevelOutcome.Failed)
            {
                if (s.MovesLeft != 0) E($"Failed ama {s.MovesLeft} hamle kalmış");
                else Ok("[SPEC] hamle bitti + engel kaldı -> KAYBEDİLDİ");
                FailPopupView f = Object.FindFirstObjectByType<FailPopupView>(FindObjectsInactive.Include);
                if (f == null || !f.gameObject.activeInHierarchy) E("fail popup açılmadı");
                else Ok("[SPEC] fail popup açıldı");
            }
            else L("sonuç: devam ediyor (oynanabilir hamle kalmadı)");

            if (_comboMoves > 0)
                Ok($"[SPEC] {_comboMoves} COMBO patlaması gerçekleşti "
                   + $"({_comboMembersSeen} özel item tek patlamada birleşti)");
            else
                L("  --  bu levelde combo oluşmadı (bitişik özel item denk gelmedi)");

            if (_maxIconScale > 1.6f) E($"HUD ikon ölçeği {_maxIconScale:F2} ({_maxIconName}) — punch katlanıyor!");
            else Ok($"HUD ikon ölçeği en fazla {_maxIconScale:F2} (katlanma yok)");
        }

        private static void Fin()
        {
            EditorApplication.update -= Tick;
            Application.logMessageReceived -= OnLog;
            EditorSettings.enterPlayModeOptionsEnabled = _pe; EditorSettings.enterPlayModeOptions = _po;
            foreach (string l in _log) Debug.Log("[AUTO] " + l);
            Debug.Log(_errors == 0 ? "[AUTO] ===== GECTI =====" : $"[AUTO] ===== {_errors} HATA =====");
            EditorApplication.Exit(_errors == 0 ? 0 : 1);
        }
    }
}

using System.Reflection;
using BlastGame.Core;
using BlastGame.Data;
using BlastGame.Gameplay;
using BlastGame.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace BlastGame.EditorTools
{
    /// <summary>
    /// KAZANMA ve KAYBETME akışlarının UÇTAN UCA doğrulaması — kabul testleri R11, R13, R14, R15.
    ///
    /// [SPEC] Kazanma: "Celebration particles and animation should be shown to the user" +
    ///                 "MainScene should be loaded"
    /// [SPEC] Kaybetme: "A fail popup should be shown to the user, which has options to return to
    ///                  MainScene with a close button and replay the level with a try again button."
    /// [SPEC] "The user's last played level number should be persisted locally."
    ///
    /// BLAST_FLOW=win  -> LevelSession'ı zorla kazandırır, kutlamaya dokunur,
    ///                    MainScene yüklendiğini ve ilerlemenin ARTTIĞINI doğrular.
    /// BLAST_FLOW=fail -> hamleleri tüketip kaybettirir, popup'ın Close'una basar,
    ///                    MainScene yüklendiğini ve ilerlemenin ARTMADIĞINI doğrular.
    /// BLAST_FLOW=retry-> aynı ama Try Again'e basar; LevelScene'in YENİDEN yüklendiğini doğrular.
    /// </summary>
    public static class BlastGameFlowTest
    {
        private enum Phase { Boot, Trigger, WaitPopup, Clicked, WaitScene, Done }

        private static Phase _phase;
        private static int _frames, _errors;
        private static string _mode;
        private static int _levelAtStart;
        private static int _sessionIdBefore;   // retry: sahnenin GERÇEKTEN yeniden yüklendiğini kanıtlar
        private static double _t0;
        private static bool _pe;
        private static EnterPlayModeOptions _po;

        private static void Ok(string m) { Debug.Log("[FLOW] OK " + m); }
        private static void E(string m) { _errors++; Debug.LogError("[FLOW] FAIL " + m); }

        public static void Run()
        {
            _mode = System.Environment.GetEnvironmentVariable("BLAST_FLOW") ?? "win";
            int lv = 4;
            string a = System.Environment.GetEnvironmentVariable("BLAST_LEVEL");
            if (!string.IsNullOrEmpty(a)) int.TryParse(a, out lv);
            PlayerPrefs.SetInt(ProgressService.PrefsKey, lv);
            PlayerPrefs.Save();
            _levelAtStart = lv;
            _phase = Phase.Boot; _frames = 0; _errors = 0;
            Debug.Log($"[FLOW] ===== AKIŞ TESTİ: {_mode} (level {lv}) =====");

            _pe = EditorSettings.enterPlayModeOptionsEnabled;
            _po = EditorSettings.enterPlayModeOptions;
            EditorSettings.enterPlayModeOptionsEnabled = true;
            EditorSettings.enterPlayModeOptions = EnterPlayModeOptions.DisableDomainReload;

            EditorSceneManager.OpenScene("Assets/_Project/Scenes/LevelScene.unity", OpenSceneMode.Single);
            EditorApplication.update += Tick;
            _t0 = EditorApplication.timeSinceStartup;
            EditorApplication.EnterPlaymode();
        }

        private static T Field<T>(object o, string name) where T : class
        {
            FieldInfo f = o.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic);
            return f == null ? null : f.GetValue(o) as T;
        }

        private static void Tick()
        {
            if (!EditorApplication.isPlaying) return;
            Time.captureFramerate = 60;
            // [IMPL] Kare SAYISI ile zaman aşımı KOYMA: `-batchmode`'da oyun döngüsü
            // `EditorApplication.update`'ten ~80 kat yavaş atar (ölçüldü: 3000 editör tick'i =
            // 38 oyun karesi). Duvar saati tek güvenilir ölçüdür — `BlastGameAutoPlay` de bunu
            // kullanır.
            _frames++;
            double elapsed = EditorApplication.timeSinceStartup - _t0;
            if (elapsed > 240) { E($"zaman aşımı ({elapsed:F0} sn) — akış tamamlanmadı"); Dump(); Finish(); return; }
            if (_frames % 3000 == 0)
                Debug.Log($"[FLOW] .. {elapsed:F0} sn, oyun karesi {Time.frameCount}, faz={_phase}, sahne={SceneManager.GetActiveScene().name}");

            LevelSession s = LevelSession.Instance;

            switch (_phase)
            {
                case Phase.Boot:
                    if (s == null || s.Data == null) return;
                    if (Time.frameCount < 60) return;         // board otursun (OYUN karesi)
                    _phase = Phase.Trigger;
                    return;

                case Phase.Trigger:
                {
                    if (_mode == "win")
                    {
                        // Hedefleri temizlenmiş say: GoalTracker'ı bitir ve Evaluate ettir.
                        GoalTracker gt = Field<GoalTracker>(s, "_goalTracker");
                        if (gt == null) { E("_goalTracker bulunamadı"); Finish(); return; }
                        foreach (GoalEntry g in gt.Entries)
                        {
                            MethodInfo dec = typeof(GoalEntry).GetMethod(
                                "Decrease", BindingFlags.Instance | BindingFlags.NonPublic);
                            dec.Invoke(g, new object[] { g.Remaining });
                        }
                        if (!gt.AllCleared) { E("hedefler temizlenemedi"); Finish(); return; }
                        s.Evaluate(gt);
                        if (s.Outcome != LevelOutcome.Won) { E($"beklenen Won, gelen {s.Outcome}"); Finish(); return; }
                        Ok("[SPEC] tüm engeller temizlendi -> LevelWon tetiklendi");
                    }
                    else
                    {
                        GoalTracker gt = Field<GoalTracker>(s, "_goalTracker");
                        while (s.MovesLeft > 0) s.SpendMove();
                        s.Evaluate(gt);
                        if (s.Outcome != LevelOutcome.Failed) { E($"beklenen Failed, gelen {s.Outcome}"); Finish(); return; }
                        Ok("[SPEC] hamle bitti + hedef sürüyor -> LevelFailed tetiklendi");
                    }
                    _phase = Phase.WaitPopup;
                    return;
                }

                case Phase.WaitPopup:
                {
                    if (_mode == "win")
                    {
                        WinCelebrationView w = Field<WinCelebrationView>(s, "_winCelebration");
                        if (w == null) { E("_winCelebration bulunamadı"); Finish(); return; }
                        if (!w.gameObject.activeSelf) return;      // kutlama açılmasını bekle
                        FieldInfo acc = typeof(WinCelebrationView).GetField(
                            "_acceptsInput", BindingFlags.Instance | BindingFlags.NonPublic);
                        if (acc == null || !(bool)acc.GetValue(w)) return;   // animasyon bitsin
                        Ok("[SPEC] kutlama ekranı açıldı ve dokunuşa hazır");
                        w.OnPointerClick(new PointerEventData(EventSystem.current));
                        Ok("[IMG] \"Tap To Continue\" dokunuşu gönderildi");
                    }
                    else
                    {
                        FailPopupView p = Field<FailPopupView>(s, "_failPopup");
                        if (p == null) { E("_failPopup bulunamadı"); Finish(); return; }
                        if (!p.IsVisible || !p.gameObject.activeSelf) return;
                        CanvasGroup cg = Field<CanvasGroup>(p, "_canvasGroup");
                        if (cg == null || !cg.interactable) return;   // açılış animasyonu bitsin
                        Ok("[SPEC] fail popup gösterildi");

                        string btnField = _mode == "retry" ? "_tryAgainButton" : "_closeButton";
                        Button b = Field<Button>(p, btnField);
                        if (b == null) { E($"{btnField} bulunamadı"); Finish(); return; }
                        // [IMPL] retry aynı sahneye döner; sahne ADI kontrolü sahne hiç
                        // yüklenmese de doğru çıkardı. Bu yüzden mevcut oturumun kimliğini
                        // saklayıp SONRA farklı bir örnek gelmesini şart koşuyoruz.
                        _sessionIdBefore = s.GetInstanceID();
                        b.onClick.Invoke();
                        Ok(_mode == "retry"
                            ? "[SPEC] \"try again button\" tıklandı"
                            : "[SPEC] \"close button\" tıklandı");
                    }
                    _phase = Phase.WaitScene;
                    return;
                }

                case Phase.WaitScene:
                {
                    string want = _mode == "retry" ? "LevelScene" : "MainScene";
                    if (SceneManager.GetActiveScene().name != want) return;
                    if (_mode == "retry")
                    {
                        // Yeni bir LevelSession örneği gelmeden "yüklendi" DEME.
                        if (s == null || s.GetInstanceID() == _sessionIdBefore) return;
                        Ok("[SPEC] LevelScene YENİDEN yüklendi (yeni LevelSession örneği)");
                        if (s.MovesLeft != s.Data.move_count)
                            E($"tekrar denemede hamle {s.MovesLeft}, beklenen {s.Data.move_count}");
                        else
                            Ok($"[SPEC] hamle sayacı sıfırlandı ({s.MovesLeft})");
                    }
                    else Ok($"[SPEC] {want} yüklendi");

                    int now = new ProgressService().CurrentLevel;
                    if (_mode == "win")
                    {
                        if (now == _levelAtStart + 1)
                            Ok($"[SPEC] ilerleme kalıcı: {_levelAtStart} -> {now}");
                        else
                            E($"[SPEC] ilerleme {_levelAtStart} -> {now}, beklenen {_levelAtStart + 1}");
                    }
                    else
                    {
                        if (now == _levelAtStart)
                            Ok($"[SPEC] kaybedince ilerleme ARTMADI (level {now})");
                        else
                            E($"kaybedince ilerleme değişti: {_levelAtStart} -> {now}");
                    }
                    Finish();
                    return;
                }
            }
        }

        /// <summary>Takılma anındaki durumu dök — teşhis için.</summary>
        private static void Dump()
        {
            LevelSession s = LevelSession.Instance;
            Debug.Log($"[FLOW] DUMP faz={_phase} sahne={SceneManager.GetActiveScene().name} session={(s == null ? "null" : s.Outcome.ToString())}");
            if (s != null)
            {
                WinCelebrationView w = Field<WinCelebrationView>(s, "_winCelebration");
                FailPopupView f = Field<FailPopupView>(s, "_failPopup");
                if (w != null)
                {
                    FieldInfo acc = typeof(WinCelebrationView).GetField("_acceptsInput", BindingFlags.Instance | BindingFlags.NonPublic);
                    CanvasGroup cg = Field<CanvasGroup>(w, "_canvasGroup");
                    Debug.Log($"[FLOW] DUMP win: active={w.gameObject.activeSelf} acceptsInput={(acc == null ? "?" : acc.GetValue(w).ToString())} alpha={(cg == null ? -1f : cg.alpha)}");
                    Image dm = Field<Image>(w, "_dimmer");
                    RectTransform sr = Field<RectTransform>(w, "_starRoot");
                    RectTransform pr = Field<RectTransform>(w, "_perfectRect");
                    CanvasGroup tc = Field<CanvasGroup>(w, "_tapToContinueGroup");
                    Debug.Log($"[FLOW] DUMP asama: dimA={(dm == null ? -1f : dm.color.a):F3} star={(sr == null ? -1f : sr.localScale.x):F3} perfect={(pr == null ? -1f : pr.localScale.x):F3} tapA={(tc == null ? -1f : tc.alpha):F3}");
                }
                if (f != null) Debug.Log($"[FLOW] DUMP fail: active={f.gameObject.activeSelf} visible={f.IsVisible}");
            }
            GameObject go = GameObject.Find("[Bootstrap]");
            Debug.Log($"[FLOW] DUMP bootstrap={(go == null ? "YOK" : "var")}");
            Debug.Log($"[FLOW] DUMP zaman: frameCount={Time.frameCount} deltaTime={Time.deltaTime:F5} captureFramerate={Time.captureFramerate} timeScale={Time.timeScale}");
            foreach (SceneLoader sl in Object.FindObjectsByType<SceneLoader>(FindObjectsSortMode.None))
                Debug.Log($"[FLOW] DUMP SceneLoader.IsLoading={sl.IsLoading}");
        }

        private static void Finish()
        {
            EditorApplication.update -= Tick;
            Debug.Log(_errors == 0 ? "[FLOW] ===== GECTI =====" : $"[FLOW] ===== {_errors} HATA =====");
            EditorSettings.enterPlayModeOptionsEnabled = _pe;
            EditorSettings.enterPlayModeOptions = _po;
            EditorApplication.isPlaying = false;
            EditorApplication.Exit(_errors == 0 ? 0 : 1);
        }
    }
}

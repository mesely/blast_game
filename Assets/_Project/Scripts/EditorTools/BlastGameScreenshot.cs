using System.IO;
using BlastGame.Data;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace BlastGame.EditorTools
{
    /// <summary>Play modunda ekran görüntüsü alır (görsel doğrulama için).</summary>
    public static class BlastGameScreenshot
    {
        private static int _frames;
        private static double _t0;
        private static bool _prevEnabled;
        private static EnterPlayModeOptions _prevOpts;
        private static string _outDir, _scene;
        private static bool _shot;

        /// <summary>
        /// `BLAST_SHOT_STATE`:
        /// <list type="bullet">
        /// <item>`none` (varsayılan) — board oturduktan sonra tek kare.</item>
        /// <item>`win` / `fail` — `LevelSession` zorla o sonuca sürülür; kutlama / fail popup yakalanır.</item>
        /// <item>`blast` — geçerli bir küp grubu bulunup patlatılır.</item>
        /// <item>`tnt` / `rocket` — board'daki ilk TNT / roket tıklanır (komşuysa combo olur).</item>
        /// </list>
        /// Diğer değişkenler: `BLAST_SCENE`, `BLAST_LEVEL`, `BLAST_SHOT_DIR`, `BLAST_SHOT_FRAMES`.
        /// Yalnızca görsel doğrulama içindir; oyun kurallarını veya çalışma zamanı kodunu
        /// değiştirmez.
        /// </summary>
        private static string _state;
        private static int _triggerFrame = -1;
        private static int _shotIndex;
        private static int[] _shotFrames = new int[0];

        public static void Run()
        {
            _outDir = System.Environment.GetEnvironmentVariable("BLAST_SHOT_DIR") ?? "/tmp/blastshots";
            _scene  = System.Environment.GetEnvironmentVariable("BLAST_SCENE") ?? "LevelScene";
            _state  = System.Environment.GetEnvironmentVariable("BLAST_SHOT_STATE") ?? "none";
            string lv = System.Environment.GetEnvironmentVariable("BLAST_LEVEL");
            if (!string.IsNullOrEmpty(lv) && int.TryParse(lv, out int n))
            { PlayerPrefs.SetInt(ProgressService.PrefsKey, n); PlayerPrefs.Save(); }
            Directory.CreateDirectory(_outDir);
            _frames = 0; _shot = false; _triggerFrame = -1; _shotIndex = 0;
            _shotFrames = ResolveShotFrames(_state);

            _prevEnabled = EditorSettings.enterPlayModeOptionsEnabled;
            _prevOpts = EditorSettings.enterPlayModeOptions;
            EditorSettings.enterPlayModeOptionsEnabled = true;
            EditorSettings.enterPlayModeOptions = EnterPlayModeOptions.DisableDomainReload;

            EditorSceneManager.OpenScene($"Assets/_Project/Scenes/{_scene}.unity", OpenSceneMode.Single);
            EditorApplication.update += Tick;
            _t0 = EditorApplication.timeSinceStartup;
            EditorApplication.EnterPlaymode();
        }

        private static void Tick()
        {
            if (!EditorApplication.isPlaying) return;
            if (Time.captureFramerate != 60) Time.captureFramerate = 60;
            _frames++;
            if (EditorApplication.timeSinceStartup - _t0 > 180.0) { Debug.LogError("[SHOT] zaman aşımı"); Finish(); return; }

            if (_state == "none")
            {
                if (_frames == 90 && !_shot)
                {
                    _shot = true;
                    Capture(Path.Combine(_outDir, $"{_scene}.png"));
                }
                if (_frames > 150) Finish();
                return;
            }

            // --- win / fail durumunu zorla, sonra iki kare yakala ---
            // [IMPL] Zamanlama OYUN KARESİYLE (`Time.frameCount`) ölçülür, editör tick'iyle
            // DEĞİL: `-batchmode`'da `EditorApplication.update` oyun döngüsünden ~80 kat hızlı
            // atar (CLAUDE.md Bölüm 22.10). Editör tick'i sayılırsa yakalama, kutlama
            // animasyonu daha ilk karesindeyken yapılır ve ekran boş görünür (bu hata oldu).
            if (_triggerFrame < 0)
            {
                if (Time.frameCount < 60) return;         // board otursun (OYUN karesi)
                if (!ForceOutcome()) { Finish(); return; }
                _triggerFrame = Time.frameCount;
                return;
            }

            int since = Time.frameCount - _triggerFrame;

            if (_shotIndex < _shotFrames.Length && since >= _shotFrames[_shotIndex])
            {
                // [IMPL] Sonek harf DEĞİL, sıfır dolgulu SAYI: 26'dan fazla kare istendiğinde
                // ('a' + index) 'z'yi aşıp noktalama ve kontrol karakterlerine taşıyor, dosya
                // adları bozuluyor ve alfabetik sıralama zaman sırasını vermiyordu (GIF üretirken
                // yaşandı). Sayı hem sınırsız hem doğru sıralanır.
                string suffix = _shotIndex.ToString("00");
                _shotIndex++;
                DumpOverlayState();
                Capture(Path.Combine(_outDir, $"{_scene}_{_state}_{suffix}.png"));
                return;
            }

            if (_shotIndex >= _shotFrames.Length && since > _shotFrames[_shotFrames.Length - 1] + 30)
                Finish();
        }

        /// <summary>
        /// Yakalama anları (tetiklemeden sonra kaç OYUN karesi). `BLAST_SHOT_FRAMES="10,40,70"`
        /// ile dışarıdan verilebilir; verilmezse duruma göre makul varsayılan kullanılır.
        /// Kısa ömürlü efektler (küp/TNT/roket patlaması, 0.45-0.60 sn) erken yakalanmalıdır;
        /// kutlama ise ~1.5 sn sürer.
        /// </summary>
        private static int[] ResolveShotFrames(string state)
        {
            string raw = System.Environment.GetEnvironmentVariable("BLAST_SHOT_FRAMES");
            if (!string.IsNullOrEmpty(raw))
            {
                string[] parts = raw.Split(',');
                var list = new System.Collections.Generic.List<int>(parts.Length);
                foreach (string p in parts)
                    if (int.TryParse(p.Trim(), out int v) && v >= 0) list.Add(v);
                if (list.Count > 0) { list.Sort(); return list.ToArray(); }
            }

            switch (state)
            {
                case "blast":
                case "tnt":
                case "rocket": return new[] { 10, 26, 45 };
                default:       return new[] { 45, 95 };      // win / fail
            }
        }

        /// <summary>
        /// `BLAST_SHOT_CELL="x,y"` verilmişse o hücreyi döndürür; verilmemişse `Invalid`.
        /// Otomatik arama her zaman "ilk uygun"u seçtiği için istenen kareyi (ör. board ortasındaki
        /// TNT-Roket ikilisi) yakalamak imkânsız olabiliyordu; bu değişken onu çözer.
        /// </summary>
        private static BlastGame.Board.GridPosition ExplicitCell()
        {
            string raw = System.Environment.GetEnvironmentVariable("BLAST_SHOT_CELL");
            if (string.IsNullOrEmpty(raw)) return BlastGame.Board.GridPosition.Invalid;

            string[] parts = raw.Split(',');
            if (parts.Length == 2
                && int.TryParse(parts[0].Trim(), out int x)
                && int.TryParse(parts[1].Trim(), out int y))
            {
                Debug.Log($"[SHOT] hedef hücre elle verildi: ({x},{y})");
                return new BlastGame.Board.GridPosition(x, y);
            }

            Debug.LogWarning($"[SHOT] BLAST_SHOT_CELL çözümlenemedi: '{raw}' (beklenen: \"x,y\")");
            return BlastGame.Board.GridPosition.Invalid;
        }

        /// <summary>Kutlama / popup katmanının yakalama anındaki durumunu loglar (teşhis).</summary>
        private static void DumpOverlayState()
        {
            foreach (Canvas c in Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None))
                Debug.Log($"[SHOT] canvas {c.name}: mode={c.renderMode} order={c.sortingOrder} " +
                          $"cam={(c.worldCamera == null ? "NULL" : c.worldCamera.name)} enabled={c.enabled} active={c.gameObject.activeInHierarchy}");

            foreach (CanvasGroup g in Object.FindObjectsByType<CanvasGroup>(FindObjectsSortMode.None))
                Debug.Log($"[SHOT] group {g.name}: alpha={g.alpha:F2} active={g.gameObject.activeInHierarchy}");

            foreach (ParticleSystem ps in Object.FindObjectsByType<ParticleSystem>(FindObjectsSortMode.None))
            {
                ParticleSystemRenderer r = ps.GetComponent<ParticleSystemRenderer>();
                Debug.Log($"[SHOT] ps {ps.name}: playing={ps.isPlaying} alive={ps.particleCount} " +
                          $"order={r.sortingOrder} mat={(r.sharedMaterial == null ? "NULL" : r.sharedMaterial.name)} " +
                          $"active={ps.gameObject.activeInHierarchy} lossyScale={ps.transform.lossyScale.x:F4}");
            }
        }

        /// <summary>`LevelSession`'ı zorla Won/Failed'a sürer (yalnız görsel yakalama için).</summary>
        private static bool ForceOutcome()
        {
            BlastGame.Gameplay.LevelSession s = BlastGame.Gameplay.LevelSession.Instance;
            if (s == null || s.Data == null) { Debug.LogError("[SHOT] LevelSession hazır değil"); return false; }

            System.Reflection.FieldInfo f = typeof(BlastGame.Gameplay.LevelSession).GetField(
                "_goalTracker",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            BlastGame.Gameplay.GoalTracker gt = f?.GetValue(s) as BlastGame.Gameplay.GoalTracker;
            if (gt == null) { Debug.LogError("[SHOT] GoalTracker bulunamadı"); return false; }

            if (_state == "tnt" || _state == "rocket")
            {
                // Board'daki ilk TNT / roketi bul ve tıkla — patlama partiküllerini görmek için.
                System.Reflection.FieldInfo bf2 = typeof(BlastGame.Gameplay.InputRouter).GetField(
                    "_board",
                    System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
                BlastGame.Gameplay.InputRouter router2 = Object.FindFirstObjectByType<BlastGame.Gameplay.InputRouter>();
                BlastGame.Board.BoardModel board2 = bf2?.GetValue(router2) as BlastGame.Board.BoardModel;
                if (board2 == null) { Debug.LogError("[SHOT] BoardModel bulunamadı"); return false; }

                BlastGame.Board.GridPosition hit = ExplicitCell();
                if (!hit.IsValid)
                {
                    for (int y = 0; y < board2.Height && !hit.IsValid; y++)
                    for (int x = 0; x < board2.Width; x++)
                    {
                        var p = new BlastGame.Board.GridPosition(x, y);
                        BlastGame.Items.GridItem it = board2[p];
                        bool match = _state == "tnt"
                            ? it is BlastGame.Items.TntItem
                            : it is BlastGame.Items.RocketItem;
                        if (match) { hit = p; break; }
                    }
                }
                if (!hit.IsValid) { Debug.LogError($"[SHOT] board'da {_state} yok"); return false; }

                System.Reflection.FieldInfo mf2 = typeof(BlastGame.Gameplay.LevelSession).GetField(
                    "_moveExecutor",
                    System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
                var exec2 = mf2?.GetValue(s) as BlastGame.Gameplay.MoveExecutor;
                if (exec2 == null) { Debug.LogError("[SHOT] MoveExecutor bulunamadı"); return false; }

                s.StartCoroutine(exec2.ResolveTap(hit));
                Debug.Log($"[SHOT] {_state} tetiklendi: {hit}");
                return true;
            }

            if (_state == "blast")
            {
                // Geçerli bir küp grubu bul ve patlat — oyun-içi partiküllerin GERÇEKTEN
                // yayınlandığını kanıtlamak için (ParticleBurst materyali + SetBursts düzeltmesi).
                System.Reflection.FieldInfo bf = typeof(BlastGame.Gameplay.InputRouter).GetField(
                    "_board",
                    System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
                BlastGame.Gameplay.InputRouter router = Object.FindFirstObjectByType<BlastGame.Gameplay.InputRouter>();
                BlastGame.Board.BoardModel board = bf?.GetValue(router) as BlastGame.Board.BoardModel;
                if (board == null) { Debug.LogError("[SHOT] BoardModel bulunamadı"); return false; }

                var finder = new BlastGame.Gameplay.MatchFinder(board);
                var buf = new System.Collections.Generic.List<BlastGame.Board.GridPosition>(64);
                BlastGame.Board.GridPosition target = ExplicitCell();
                int bestSize = 0;

                // [IMPL] EN BÜYÜK grup seçilir, ilk bulunan değil: 2-3'lük bir grup özel item
                // ÜRETMEZ (Bölüm 13.2) ve "özel item tıklanan hücrede oluştu" karesi boş çıkar.
                // `BLAST_GROUP_MAX=3` verilirse tersi istenir — sade bir küp patlaması için
                // özel item ÜRETMEYEN bir grup gerekir.
                int cap = int.MaxValue;
                string capRaw = System.Environment.GetEnvironmentVariable("BLAST_GROUP_MAX");
                if (!string.IsNullOrEmpty(capRaw) && int.TryParse(capRaw, out int parsedCap)) cap = parsedCap;

                if (!target.IsValid)
                {
                    for (int y = 0; y < board.Height; y++)
                    for (int x = 0; x < board.Width; x++)
                    {
                        var p = new BlastGame.Board.GridPosition(x, y);
                        int size = finder.FindGroup(p, buf);
                        if (size > cap) continue;
                        if (size > bestSize) { bestSize = size; target = p; }
                    }
                }
                if (!target.IsValid || bestSize < BlastGame.Gameplay.MatchFinder.MinBlastSize)
                { Debug.LogError("[SHOT] patlatılabilir grup yok"); return false; }
                finder.FindGroup(target, buf);

                System.Reflection.FieldInfo mf = typeof(BlastGame.Gameplay.LevelSession).GetField(
                    "_moveExecutor",
                    System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
                var exec = mf?.GetValue(s) as BlastGame.Gameplay.MoveExecutor;
                if (exec == null) { Debug.LogError("[SHOT] MoveExecutor bulunamadı"); return false; }

                s.StartCoroutine(exec.ResolveTap(target));
                Debug.Log($"[SHOT] blast tetiklendi: {target} (grup {buf.Count})");
                return true;
            }

            if (_state == "win")
            {
                System.Reflection.MethodInfo dec = typeof(BlastGame.Gameplay.GoalEntry).GetMethod(
                    "Decrease",
                    System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
                foreach (BlastGame.Gameplay.GoalEntry g in gt.Entries)
                    dec.Invoke(g, new object[] { g.Remaining });
            }
            else
            {
                while (s.MovesLeft > 0) s.SpendMove();
            }

            s.Evaluate(gt);
            Debug.Log($"[SHOT] durum zorlandı: {_state} -> Outcome={s.Outcome}");
            return true;
        }

        /// <summary>
        /// Kamerayı 1080x1920 RenderTexture'a çizer. Overlay canvas'lar kameraya render
        /// olmadığı için geçici olarak ScreenSpaceCamera'ya alınır, sonra geri konur.
        /// </summary>
        private static void Capture(string path)
        {
            Camera cam = Camera.main;
            if (cam == null) { Debug.LogError("[SHOT] kamera yok"); return; }

            // Başsız modda Screen 640x480 (4:3) raporlar; BoardView çerçevelemeyi ona göre
            // hesaplar. Görsel doğrulama 9:16 olmalı -> kamerayı 1080x1920'ye göre yeniden çerçevele.
            // (Yalnızca YAKALAMA içindir; oyun kodu değişmez.)
            const float shotAspect = 1080f / 1920f;
            BlastGame.Board.BoardView bv = Object.FindFirstObjectByType<BlastGame.Board.BoardView>();
            if (bv != null && bv.Mapper != null)
            {
                float size = BlastGame.Board.BoardView.ComputeOrthographicSize(
                    bv.Mapper.Width, bv.Mapper.Height, shotAspect);
                cam.aspect = shotAspect;
                cam.orthographicSize = size;
                float boardCenterY = bv.Mapper.Center.y;
                cam.transform.position = new Vector3(
                    bv.Mapper.Center.x,
                    boardCenterY + BlastGame.Board.BoardView.TopUiScreenFraction * size,
                    -10f);
                Debug.Log($"[SHOT] 9:16 çerçeveleme: orthoSize={size:F2} board={bv.Mapper.Width}x{bv.Mapper.Height}");
            }

            // Overlay canvas'lar kameraya render OLMAZ. Ayrıca CanvasScaler, ölçeği gerçek
            // Screen'e (batchmode'da 640x480) göre hesapladığı için UI 9:16 render'da kayar.
            // Çözüm: canvas'ları WORLD SPACE'e alıp rect'lerini 1080x1920'ye SABİTLEMEK —
            // böylece görüntü gerçek bir 1080x1920 ekranı birebir temsil eder.
            Canvas[] canvases = Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None);
            RenderMode[] modes = new RenderMode[canvases.Length];
            Camera[] cams = new Camera[canvases.Length];
            float[] dists = new float[canvases.Length];
            Vector3[] poss = new Vector3[canvases.Length];
            Vector3[] scls = new Vector3[canvases.Length];
            Vector2[] sizes = new Vector2[canvases.Length];
            bool[] scalerOn = new bool[canvases.Length];

            float camH = cam.orthographicSize * 2f;                 // dünya yüksekliği
            float uiScale = camH / 1920f;                            // 1920 UI birimi = kamera yüksekliği

            for (int i = 0; i < canvases.Length; i++)
            {
                Canvas c = canvases[i];
                RectTransform crt = (RectTransform)c.transform;
                modes[i] = c.renderMode; cams[i] = c.worldCamera; dists[i] = c.planeDistance;
                poss[i] = crt.position; scls[i] = crt.localScale; sizes[i] = crt.sizeDelta;

                UnityEngine.UI.CanvasScaler sc = c.GetComponent<UnityEngine.UI.CanvasScaler>();
                scalerOn[i] = sc != null && sc.enabled;
                if (sc != null) sc.enabled = false;

                c.renderMode = RenderMode.WorldSpace;
                c.worldCamera = cam;
                crt.sizeDelta = new Vector2(1080f, 1920f);
                crt.localScale = Vector3.one * uiScale;
                // sortingOrder'a göre kameraya yakınlık (HUD board'un ÖNÜNDE)
                float z = c.sortingOrder >= 100 ? -5f : 5f;
                crt.position = new Vector3(cam.transform.position.x, cam.transform.position.y, z);
            }

            Canvas.ForceUpdateCanvases();

            RenderTexture rt = new RenderTexture(1080, 1920, 24, RenderTextureFormat.ARGB32);
            RenderTexture prevTarget = cam.targetTexture;
            RenderTexture prevActive = RenderTexture.active;
            cam.targetTexture = rt;
            cam.Render();
            RenderTexture.active = rt;
            Texture2D tex = new Texture2D(1080, 1920, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, 1080, 1920), 0, 0);
            tex.Apply();
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Debug.Log($"[SHOT] kaydedildi: {path}");

            cam.targetTexture = prevTarget;
            RenderTexture.active = prevActive;
            rt.Release();
            for (int i = 0; i < canvases.Length; i++)
            {
                Canvas c = canvases[i];
                RectTransform crt = (RectTransform)c.transform;
                c.renderMode = modes[i]; c.worldCamera = cams[i]; c.planeDistance = dists[i];
                crt.position = poss[i]; crt.localScale = scls[i]; crt.sizeDelta = sizes[i];
                UnityEngine.UI.CanvasScaler sc = c.GetComponent<UnityEngine.UI.CanvasScaler>();
                if (sc != null) sc.enabled = scalerOn[i];
            }
        }

        private static void Finish()
        {
            EditorApplication.update -= Tick;
            EditorSettings.enterPlayModeOptionsEnabled = _prevEnabled;
            EditorSettings.enterPlayModeOptions = _prevOpts;
            Debug.Log("[SHOT] bitti");
            EditorApplication.Exit(0);
        }
    }
}

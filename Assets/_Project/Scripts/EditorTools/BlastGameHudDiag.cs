using System.Reflection;
using BlastGame.Data;
using BlastGame.UI;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace BlastGame.EditorTools
{
    /// <summary>HUD yerleşim teşhisi: çalışma anındaki gerçek rect/scale değerlerini yazar.</summary>
    public static class BlastGameHudDiag
    {
        private static int _frames; private static double _t0;
        private static bool _pe; private static EnterPlayModeOptions _po;

        public static void Run()
        {
            string lv = System.Environment.GetEnvironmentVariable("BLAST_LEVEL");
            if (!string.IsNullOrEmpty(lv) && int.TryParse(lv, out int n))
            { PlayerPrefs.SetInt(ProgressService.PrefsKey, n); PlayerPrefs.Save(); }
            _pe = EditorSettings.enterPlayModeOptionsEnabled; _po = EditorSettings.enterPlayModeOptions;
            EditorSettings.enterPlayModeOptionsEnabled = true;
            EditorSettings.enterPlayModeOptions = EnterPlayModeOptions.DisableDomainReload;
            EditorSceneManager.OpenScene("Assets/_Project/Scenes/LevelScene.unity", OpenSceneMode.Single);
            EditorApplication.update += Tick; _t0 = EditorApplication.timeSinceStartup;
            EditorApplication.EnterPlaymode();
        }

        private static string R(RectTransform r) =>
            $"rect={r.rect.width:F0}x{r.rect.height:F0} scale={r.localScale.x:F2} " +
            $"aMin={r.anchorMin} aMax={r.anchorMax} sizeDelta={r.sizeDelta} pos={r.anchoredPosition}";

        private static void Tick()
        {
            if (!EditorApplication.isPlaying) return;
            _frames++;
            if (EditorApplication.timeSinceStartup - _t0 > 120) { Fin(); return; }
            if (_frames < 40) return;

            Debug.Log($"[HUD] Screen={Screen.width}x{Screen.height}");
            Canvas[] cs = Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None);
            foreach (Canvas c in cs)
                if (c.isRootCanvas) Debug.Log($"[HUD] Canvas '{c.name}' scaleFactor={c.scaleFactor:F3}");

            TopBarView tb = Object.FindFirstObjectByType<TopBarView>();
            if (tb == null) { Debug.LogError("[HUD] TopBarView yok"); Fin(); return; }
            Debug.Log($"[HUD] TopBar        {R((RectTransform)tb.transform)}");

            RectTransform gp = Priv<RectTransform>(tb, "_goalPanel");
            GridLayoutGroup gg = Priv<GridLayoutGroup>(tb, "_goalGrid");
            if (gp != null) Debug.Log($"[HUD] GoalPanel     {R(gp)}  cocuk={gp.childCount}");
            if (gg != null) Debug.Log($"[HUD] Grid cellSize={gg.cellSize} spacing={gg.spacing} " +
                                      $"cols={gg.constraintCount} pad={gg.padding.left},{gg.padding.top} " +
                                      $"align={gg.childAlignment}");
            if (gp != null)
                for (int i = 0; i < gp.childCount; i++)
                {
                    RectTransform ch = (RectTransform)gp.GetChild(i);
                    Debug.Log($"[HUD]   entry[{i}] {ch.name}  {R(ch)}");
                    Image img = ch.GetComponentInChildren<Image>(true);
                    if (img != null)
                        Debug.Log($"[HUD]     icon {img.sprite?.name}  {R(img.rectTransform)} " +
                                  $"preserveAspect={img.preserveAspect}");
                    TextMeshProUGUI lb = ch.GetComponentInChildren<TextMeshProUGUI>(true);
                    if (lb != null)
                        Debug.Log($"[HUD]     label '{lb.text}' fontSize={lb.fontSize} {R(lb.rectTransform)}");
                }

            MoveCounterView mc = Object.FindFirstObjectByType<MoveCounterView>();
            if (mc != null)
            {
                Debug.Log($"[HUD] MovePanel    {R((RectTransform)mc.transform)}");
                TextMeshProUGUI ml = Priv<TextMeshProUGUI>(mc, "_label");
                if (ml != null) Debug.Log($"[HUD]   moveLabel '{ml.text}' fontSize={ml.fontSize} " +
                                          $"auto={ml.enableAutoSizing} {R(ml.rectTransform)}");
            }
            Fin();
        }

        private static T Priv<T>(object o, string f) where T : class
        {
            FieldInfo fi = o?.GetType().GetField(f, BindingFlags.Instance | BindingFlags.NonPublic);
            return fi?.GetValue(o) as T;
        }

        private static void Fin()
        {
            EditorApplication.update -= Tick;
            EditorSettings.enterPlayModeOptionsEnabled = _pe; EditorSettings.enterPlayModeOptions = _po;
            EditorApplication.Exit(0);
        }
    }
}

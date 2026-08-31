using System.Collections.Generic;
using System.Reflection;
using BlastGame.Data;
using BlastGame.UI.MainSceneUI;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace BlastGame.EditorTools
{
    /// <summary>MainScene kabul testi: LevelButton metni ve "Finished" durumu (R05–R07, V01).</summary>
    public static class BlastGameMainSceneTest
    {
        private static int _errors, _frames, _phase;
        private static double _t0;
        private static bool _prevEnabled;
        private static EnterPlayModeOptions _prevOpts;
        private static readonly List<string> _log = new List<string>();

        private static void Ok(string m) { _log.Add("  OK " + m); Debug.Log("[MAINTEST] OK " + m); }
        private static void E(string m) { _errors++; _log.Add("FAIL " + m); Debug.LogError("[MAINTEST] FAIL " + m); }

        public static void Run()
        {
            PlayerPrefs.SetInt(ProgressService.PrefsKey, 3);   // "Level 3" beklenir
            PlayerPrefs.Save();
            _prevEnabled = EditorSettings.enterPlayModeOptionsEnabled;
            _prevOpts = EditorSettings.enterPlayModeOptions;
            EditorSettings.enterPlayModeOptionsEnabled = true;
            EditorSettings.enterPlayModeOptions = EnterPlayModeOptions.DisableDomainReload;

            EditorSceneManager.OpenScene("Assets/_Project/Scenes/MainScene.unity", OpenSceneMode.Single);
            EditorApplication.update += Tick;
            _t0 = EditorApplication.timeSinceStartup;
            EditorApplication.EnterPlaymode();
        }

        private static LevelButtonView FindButton() => Object.FindFirstObjectByType<LevelButtonView>();

        private static TextMeshProUGUI LabelOf(LevelButtonView v)
        {
            FieldInfo f = typeof(LevelButtonView).GetField("_label", BindingFlags.Instance | BindingFlags.NonPublic);
            return f?.GetValue(v) as TextMeshProUGUI;
        }
        private static Button BtnOf(LevelButtonView v)
        {
            FieldInfo f = typeof(LevelButtonView).GetField("_button", BindingFlags.Instance | BindingFlags.NonPublic);
            return f?.GetValue(v) as Button;
        }

        private static void Tick()
        {
            if (!EditorApplication.isPlaying) return;
            if (Time.captureFramerate != 60) Time.captureFramerate = 60;
            _frames++;
            if (EditorApplication.timeSinceStartup - _t0 > 180.0) { E("zaman aşımı"); Finish(); return; }
            if (_frames < 20) return;

            LevelButtonView v = FindButton();
            if (v == null) { E("MainScene'de LevelButton yok"); Finish(); return; }
            TextMeshProUGUI lbl = LabelOf(v);
            Button btn = BtnOf(v);
            if (lbl == null || btn == null) { E("LevelButtonView referansları boş"); Finish(); return; }

            if (_phase == 0)
            {
                // [SPEC] "LevelButton displays the user's current level."
                if (lbl.text == "Level 3") Ok($"[SPEC] buton metni = \"{lbl.text}\" (PlayerPrefs=3)");
                else E($"buton metni \"{lbl.text}\", beklenen \"Level 3\"");
                if (!btn.interactable) E("buton tıklanabilir olmalı");
                else Ok("buton tıklanabilir");

                // [SPEC] "When all levels are finished, the LevelButton should display finished text."
                PlayerPrefs.SetInt(ProgressService.PrefsKey, ProgressService.FinishedValue);
                PlayerPrefs.Save();
                v.Refresh();
                _phase = 1;
                return;
            }

            if (lbl.text == LevelButtonView.FinishedLabel) Ok($"[SPEC]+[IMG] tümü bitince metin = \"{lbl.text}\"");
            else E($"metin \"{lbl.text}\", beklenen \"{LevelButtonView.FinishedLabel}\"");
            if (btn.interactable) E("Finished durumunda buton tıklanabilir kalmamalı");
            else Ok("[IMPL] Finished durumunda buton etkisiz");

            PlayerPrefs.SetInt(ProgressService.PrefsKey, 1); PlayerPrefs.Save();   // temizle
            Finish();
        }

        private static void Finish()
        {
            EditorApplication.update -= Tick;
            EditorSettings.enterPlayModeOptionsEnabled = _prevEnabled;
            EditorSettings.enterPlayModeOptions = _prevOpts;
            foreach (string l in _log) Debug.Log("[MAINTEST] " + l);
            Debug.Log(_errors == 0 ? "[MAINTEST] ==== GEÇTİ ====" : $"[MAINTEST] ==== {_errors} HATA ====");
            EditorApplication.Exit(_errors == 0 ? 0 : 1);
        }
    }
}

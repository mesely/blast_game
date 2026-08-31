using System.Collections.Generic;
using System.IO;
using BlastGame.Board;
using BlastGame.Config;
using BlastGame.Core;
using BlastGame.Gameplay;
using BlastGame.Items;
using BlastGame.UI;
using BlastGame.UI.MainSceneUI;
using BlastGame.Vfx;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace BlastGame.EditorTools
{
    /// <summary>MainScene + LevelScene'i CLAUDE.md Bölüm 6, 7 ve 19'daki ölçülerle kurar.</summary>
    public static class BlastGameSceneBuilder
    {
        private const string ScenesDir = "Assets/_Project/Scenes/";
        private static readonly Color Cream  = new Color32(0xFF, 0xF6, 0xD8, 0xFF);  // Bölüm 19.1
        private static readonly Color Purple = new Color32(0x3E, 0x00, 0x76, 0xFF);
        private static readonly Color Olive  = new Color32(0x2A, 0x2A, 0x00, 0xFF);

        private static ItemSpriteLibrary _lib;
        private static GameConfig _game;
        private static AnimationConfig _anim;

        // ---------------------------------------------------------------- yardımcılar
        private static RectTransform UI(string name, Transform parent)
        {
            GameObject go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return (RectTransform)go.transform;
        }

        private static void Stretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
        }

        private static Image Img(RectTransform rt, Sprite sprite, bool sliced = false, bool raycast = false)
        {
            Image i = rt.gameObject.AddComponent<Image>();
            i.sprite = sprite; i.raycastTarget = raycast;
            if (sliced) { i.type = Image.Type.Sliced; i.fillCenter = true; }
            return i;
        }

        private static TextMeshProUGUI Label(RectTransform rt, string text, float size,
                                             Color color, Color outline, float outlineW)
        {
            TextMeshProUGUI t = rt.gameObject.AddComponent<TextMeshProUGUI>();
            t.text = text; t.fontSize = size; t.color = color;
            t.fontStyle = FontStyles.Bold;
            t.alignment = TextAlignmentOptions.Center;
            t.textWrappingMode = TextWrappingModes.NoWrap; t.raycastTarget = false;
            TMP_FontAsset fa = DefaultFont();
            if (fa != null)
            {
                t.font = fa;
                // [IMG] p3_tnt_rocket_combo.png / p1_win_celebration.png: yazılar krem dolgu +
                // KALIN koyu kontur. `outlineWidth` materyal ÖRNEĞİ üretir ve sahnede güvenilir
                // serileşmez; bunun yerine PAYLAŞILAN bir materyal varyantı atanır.
                t.fontSharedMaterial = SharedOutlineMaterial(fa, outline, outlineW);
            }
            return t;
        }

        private static TMP_FontAsset _font;
        private static readonly Dictionary<string, Material> _outlineMats = new Dictionary<string, Material>();

        /// <summary>
        /// Verilen kontur rengi/kalınlığı için PAYLAŞILAN TMP materyali üretir (varsa yeniden kullanır).
        /// `Assets/_Project/Settings/TMP/` altına asset olarak yazılır ki sahnede kalıcı olsun.
        /// </summary>
        public static Material SharedOutlineMaterial(TMP_FontAsset fa, Color outline, float width)
        {
            string key = $"{ColorUtility.ToHtmlStringRGB(outline)}_{width:F2}";
            if (_outlineMats.TryGetValue(key, out Material cached) && cached != null) return cached;

            string dir = "Assets/_Project/Settings/TMP";
            if (!System.IO.Directory.Exists(dir)) System.IO.Directory.CreateDirectory(dir);
            string path = $"{dir}/TMP_Outline_{key}.mat";

            Material m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m == null)
            {
                m = new Material(fa.material);
                AssetDatabase.CreateAsset(m, path);
            }
            m.EnableKeyword("OUTLINE_ON");
            m.SetFloat(ShaderUtilities.ID_OutlineWidth, width);
            m.SetColor(ShaderUtilities.ID_OutlineColor, outline);
            EditorUtility.SetDirty(m);
            _outlineMats[key] = m;
            return m;
        }

        /// <summary>TMP Essential Resources içindeki varsayılan SDF fontu (kontur için gerekli).</summary>
        private static TMP_FontAsset DefaultFont()
        {
            if (_font != null) return _font;
            _font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(
                "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
            if (_font == null) _font = TMP_Settings.defaultFontAsset;
            return _font;
        }

        private static Canvas MakeCanvas(string name, int order, RenderMode mode, Camera cam)
        {
            GameObject go = new GameObject(name, typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            Canvas c = go.GetComponent<Canvas>();
            c.renderMode = mode; c.sortingOrder = order;
            if (mode == RenderMode.ScreenSpaceCamera) { c.worldCamera = cam; c.planeDistance = 100f; }
            CanvasScaler cs = go.GetComponent<CanvasScaler>();
            cs.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            cs.referenceResolution = new Vector2(1080f, 1920f);
            cs.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            cs.matchWidthOrHeight = 0f;                    // Bölüm 6.2: genişliğe kilit
            cs.referencePixelsPerUnit = 100f;
            return c;
        }

        /// <summary>Bölüm 6.3 / 7.2 — arka plan "Envelope Parent" ile taşarak kaplar.</summary>
        private static void Background(Transform parent)
        {
            RectTransform holder = UI("Background", parent);
            Stretch(holder);
            holder.gameObject.AddComponent<RectMask2D>();
            RectTransform img = UI("BackgroundImage", holder);
            img.anchorMin = img.anchorMax = img.pivot = new Vector2(0.5f, 0.5f);
            Img(img, _lib.MenuBackground);
            AspectRatioFitter fit = img.gameObject.AddComponent<AspectRatioFitter>();
            fit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            fit.aspectRatio = 1736f / 2893f;               // 0.6001
        }

        private static Camera MakeCamera()
        {
            GameObject go = new GameObject("Main Camera", typeof(Camera));
            go.tag = "MainCamera";
            Camera c = go.GetComponent<Camera>();
            c.orthographic = true; c.orthographicSize = 5f;
            c.clearFlags = CameraClearFlags.SolidColor; c.backgroundColor = Color.black;
            go.transform.position = new Vector3(0f, 0f, -10f);
            return c;
        }

        private static void MakeEventSystem()
        {
            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
        }

        /// <summary>[Bootstrap]: GameManager + SceneLoader + fade perdesi. İki sahnede de bulunur.</summary>
        private static void MakeBootstrap()
        {
            GameObject root = new GameObject("[Bootstrap]");

            GameObject fadeCanvasGo = new GameObject("FadeCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            fadeCanvasGo.transform.SetParent(root.transform, false);
            Canvas fc = fadeCanvasGo.GetComponent<Canvas>();
            fc.renderMode = RenderMode.ScreenSpaceOverlay; fc.sortingOrder = 1000;

            RectTransform fadeRt = UI("FadeImage", fadeCanvasGo.transform);
            Stretch(fadeRt);
            Image fadeImg = fadeRt.gameObject.AddComponent<Image>();
            fadeImg.color = Color.black; fadeImg.raycastTarget = false;
            CanvasGroup cg = fadeRt.gameObject.AddComponent<CanvasGroup>();
            cg.alpha = 0f; cg.blocksRaycasts = false;

            SceneLoader loader = root.AddComponent<SceneLoader>();
            SerializedObject lso = new SerializedObject(loader);
            lso.FindProperty("_fadeGroup").objectReferenceValue = cg;
            lso.ApplyModifiedPropertiesWithoutUndo();

            GameManager gm = root.AddComponent<GameManager>();
            SerializedObject gso = new SerializedObject(gm);
            gso.FindProperty("_sceneLoader").objectReferenceValue     = loader;
            gso.FindProperty("_gameConfig").objectReferenceValue      = _game;
            gso.FindProperty("_animationConfig").objectReferenceValue = _anim;
            gso.FindProperty("_sprites").objectReferenceValue         = _lib;
            gso.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void LoadConfigs()
        {
            _lib  = AssetDatabase.LoadAssetAtPath<ItemSpriteLibrary>(BlastGameSetup.Settings + "ItemSpriteLibrary.asset");
            _game = AssetDatabase.LoadAssetAtPath<GameConfig>(BlastGameSetup.Settings + "GameConfig.asset");
            _anim = AssetDatabase.LoadAssetAtPath<AnimationConfig>(BlastGameSetup.Settings + "AnimationConfig.asset");
            if (_lib == null || _game == null || _anim == null)
                Debug.LogError("[SceneBuilder] Config varlıkları yok — önce BlastGame/Setup/1 çalıştırın.");
        }

        // ================================================================ İki yarımlı buton
        // [IMG] p1_level_1_button.png + Bölüm 3.5/6.4: `button.png` (83x267) ve
        // `button_frame.png` (83x295) sprite'ları butonun YALNIZCA SOL YARISIDIR — sağ
        // border'ları 0'dır, çünkü sağ kenarları düz kesimdir. Tek parça olarak esnetilirse
        // butonun SAĞ kenarı yuvarlatılmaz ve buton ASİMETRİK görünür. (Bu hata Fail
        // popup'ın "Try Again" butonunda gerçekten görüldü ve buradan düzeltildi.)
        // Tam buton daima iki AYNALANMIŞ yarımla kurulur; ortak kod burada tutulur ki
        // MainScene'in LevelButton'ı ile popup'ın Try Again butonu ayrışamasın.

        /// <summary>Butonun bir yarısı. `left=false` ise sprite localScale.x = -1 ile aynalanır.</summary>
        private static void ButtonHalf(RectTransform r, bool left, float inset, Sprite sp, bool ray)
        {
            r.anchorMin = new Vector2(left ? 0f : 0.5f, 0f);
            r.anchorMax = new Vector2(left ? 0.5f : 1f, 1f);
            r.pivot = new Vector2(0.5f, 0.5f);
            if (!left) r.localScale = new Vector3(-1f, 1f, 1f);
            // İnset RECT uzayında uygulanır (aynalama rect'i taşımaz, yalnız içeriği çevirir):
            // sol yarıda dış kenar = SOL, sağ yarıda dış kenar = SAĞ. Merkeze bakan kenarda
            // inset OLMAZ ki iki yarı tam ortada birleşsin (aksi halde dikey DİKİŞ oluşur).
            r.offsetMin = new Vector2(left ? inset : 0f, inset);
            r.offsetMax = new Vector2(left ? 0f : -inset, -inset);
            Img(r, sp, sliced: true, raycast: ray);
        }

        /// <summary>
        /// `btn` altına FrameLeft/FrameRight + BodyLeft/BodyRight kurar.
        /// Dönüş: `Button.targetGraphic` olarak kullanılacak çerçeve grafiği.
        /// </summary>
        private static Image BuildTwoHalfButton(RectTransform btn, float bodyInset)
        {
            RectTransform fl = UI("FrameLeft", btn), fr = UI("FrameRight", btn);
            RectTransform bl = UI("BodyLeft", btn),  br = UI("BodyRight", btn);
            ButtonHalf(fl, true,  0f,        _lib.MenuButtonFrame, true);
            ButtonHalf(fr, false, 0f,        _lib.MenuButtonFrame, true);
            ButtonHalf(bl, true,  bodyInset, _lib.MenuButtonBody,  false);
            ButtonHalf(br, false, bodyInset, _lib.MenuButtonBody,  false);
            return fl.GetComponent<Image>();
        }

        // ================================================================ MainScene
        [MenuItem("BlastGame/Setup/2) Sahneleri Üret", false, 201)]
        public static void BuildScenes()
        {
            LoadConfigs();
            if (!Directory.Exists(ScenesDir)) Directory.CreateDirectory(ScenesDir);
            BuildMainScene();
            BuildLevelScene();
            AssetDatabase.SaveAssets(); AssetDatabase.Refresh();
            Debug.Log("[SceneBuilder] MainScene + LevelScene üretildi.");
        }

        private static void BuildMainScene()
        {
            Scene sc = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            MakeCamera(); MakeEventSystem(); MakeBootstrap();

            Canvas canvas = MakeCanvas("UICanvas", 0, RenderMode.ScreenSpaceOverlay, null);
            RectTransform safe = UI("SafeArea", canvas.transform);
            Stretch(safe);
            SafeAreaFitter saf = safe.gameObject.AddComponent<SafeAreaFitter>();
            SerializedObject sso = new SerializedObject(saf);
            sso.FindProperty("_applyTop").boolValue = true;
            sso.FindProperty("_applyBottom").boolValue = true;
            sso.ApplyModifiedPropertiesWithoutUndo();

            Background(safe);

            // Bölüm 6.4 ölçüleri (1080x1920 referansı)
            RectTransform btn = UI("LevelButton", safe);
            btn.anchorMin = btn.anchorMax = new Vector2(0.5f, 0f);
            btn.pivot = new Vector2(0.5f, 0.5f);
            btn.sizeDelta = new Vector2(520f, 212f);
            btn.anchoredPosition = new Vector2(0f, 259f);

            Image frameGraphic = BuildTwoHalfButton(btn, 18f);

            RectTransform lbl = UI("Label", btn);
            Stretch(lbl); lbl.sizeDelta = new Vector2(-40f, -40f);
            TextMeshProUGUI label = Label(lbl, "Level 1", 76f, Cream, Olive, 0.22f);
            label.enableAutoSizing = true; label.fontSizeMin = 44f; label.fontSizeMax = 76f;

            Button button = btn.gameObject.AddComponent<Button>();
            button.transition = Selectable.Transition.None;
            button.targetGraphic = frameGraphic;

            LevelButtonView view = btn.gameObject.AddComponent<LevelButtonView>();
            SerializedObject vso = new SerializedObject(view);
            vso.FindProperty("_button").objectReferenceValue    = button;
            vso.FindProperty("_label").objectReferenceValue     = label;
            vso.FindProperty("_pressRoot").objectReferenceValue = btn;
            vso.ApplyModifiedPropertiesWithoutUndo();

            GameObject ctrlGo = new GameObject("MainSceneController");
            MainSceneController ctrl = ctrlGo.AddComponent<MainSceneController>();
            SerializedObject cso = new SerializedObject(ctrl);
            cso.FindProperty("_levelButton").objectReferenceValue = view;
            cso.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.SaveScene(sc, ScenesDir + "MainScene.unity");
        }

        // ================================================================ LevelScene
        private static void BuildLevelScene()
        {
            Scene sc = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Camera cam = MakeCamera(); MakeEventSystem(); MakeBootstrap();

            // arka plan: board'un ARKASINDA kalmalı -> Screen Space - Camera (Bölüm 7.1)
            Canvas bgCanvas = MakeCanvas("BackgroundCanvas", -100, RenderMode.ScreenSpaceCamera, cam);
            Background(bgCanvas.transform);

            GameObject levelRoot = new GameObject("LevelRoot");

            GameObject boardRoot = new GameObject("BoardRoot", typeof(SpriteRenderer));
            boardRoot.transform.SetParent(levelRoot.transform, false);
            SpriteRenderer bgSr = boardRoot.GetComponent<SpriteRenderer>();
            bgSr.sprite = _lib.GridBackground;
            bgSr.drawMode = SpriteDrawMode.Sliced;
            bgSr.size = new Vector2(10f, 10f);
            bgSr.sortingOrder = SortingOffsets.BoardBackground;
            BoardView boardView = boardRoot.AddComponent<BoardView>();
            SerializedObject bvso = new SerializedObject(boardView);
            bvso.FindProperty("_background").objectReferenceValue = bgSr;
            bvso.FindProperty("_camera").objectReferenceValue     = cam;
            bvso.ApplyModifiedPropertiesWithoutUndo();

            GameObject itemsRoot = new GameObject("ItemsRoot");
            itemsRoot.transform.SetParent(levelRoot.transform, false);

            GameObject vfxRoot = new GameObject("VfxRoot");
            vfxRoot.transform.SetParent(levelRoot.transform, false);
            ScreenShake shake = vfxRoot.AddComponent<ScreenShake>();
            SerializedObject shso = new SerializedObject(shake);
            shso.FindProperty("_cameraTransform").objectReferenceValue = cam.transform;
            shso.ApplyModifiedPropertiesWithoutUndo();
            VfxService vfx = vfxRoot.AddComponent<VfxService>();
            SerializedObject vfso = new SerializedObject(vfx);
            vfso.FindProperty("_burstPrefab").objectReferenceValue      = AssetDatabase.LoadAssetAtPath<ParticleBurst>(BlastGameSetup.Prefabs + "Vfx/ParticleBurst.prefab");
            vfso.FindProperty("_rocketPartPrefab").objectReferenceValue = AssetDatabase.LoadAssetAtPath<RocketTrailVfx>(BlastGameSetup.Prefabs + "Vfx/RocketTrailVfx.prefab");
            vfso.FindProperty("_screenShake").objectReferenceValue      = shake;
            vfso.FindProperty("_sprites").objectReferenceValue          = _lib;
            vfso.FindProperty("_config").objectReferenceValue           = _anim;
            vfso.ApplyModifiedPropertiesWithoutUndo();

            // BoardBuilder + InputRouter
            BoardBuilder builder = levelRoot.AddComponent<BoardBuilder>();
            SerializedObject bso = new SerializedObject(builder);
            bso.FindProperty("_cubePrefab").objectReferenceValue       = AssetDatabase.LoadAssetAtPath<CubeItem>(BlastGameSetup.Prefabs + "Items/Cube.prefab");
            bso.FindProperty("_rocketPrefab").objectReferenceValue     = AssetDatabase.LoadAssetAtPath<RocketItem>(BlastGameSetup.Prefabs + "Items/Rocket.prefab");
            bso.FindProperty("_tntPrefab").objectReferenceValue        = AssetDatabase.LoadAssetAtPath<TntItem>(BlastGameSetup.Prefabs + "Items/Tnt.prefab");
            bso.FindProperty("_stonePrefab").objectReferenceValue      = AssetDatabase.LoadAssetAtPath<StoneObstacle>(BlastGameSetup.Prefabs + "Items/Stone.prefab");
            bso.FindProperty("_vasePrefab").objectReferenceValue       = AssetDatabase.LoadAssetAtPath<VaseObstacle>(BlastGameSetup.Prefabs + "Items/Vase.prefab");
            bso.FindProperty("_chaliceBoxPrefab").objectReferenceValue = AssetDatabase.LoadAssetAtPath<ChaliceBoxObstacle>(BlastGameSetup.Prefabs + "Items/ChaliceBox.prefab");
            bso.FindProperty("_sprites").objectReferenceValue          = _lib;
            bso.FindProperty("_config").objectReferenceValue           = _game;
            bso.ApplyModifiedPropertiesWithoutUndo();

            InputRouter input = levelRoot.AddComponent<InputRouter>();
            SerializedObject iso = new SerializedObject(input);
            iso.FindProperty("_camera").objectReferenceValue = cam;
            iso.ApplyModifiedPropertiesWithoutUndo();

            // ---- HUD (Bölüm 19.4)
            // [IMPL] RENDER MODU: Screen Space - CAMERA (Overlay DEĞİL).
            // Gerekçe (Bölüm 20.5): kutlama partikülleri bir `ParticleSystem`'dir ve
            // ParticleSystem bir Screen Space - OVERLAY canvas'ının içinde ASLA çizilemez
            // (Overlay tüm kameralardan SONRA çizilir). PopupCanvas bu yüzden kamera uzayına
            // alınır; HudCanvas Overlay kalırsa bu kez HUD, kutlamanın karartma katmanının
            // ÜSTÜNDE kalır ve [IMG] p1_win_celebration.png'deki "HUD da kararır" görüntüsü
            // bozulur. Bu yüzden İKİSİ BİRDEN kamera uzayına alınır ve sıralama
            // `sortingOrder` ile yapılır.
            // Sıralama bütçesi: dünya item'leri 0..~110, dünya VFX'i 1000
            // (`SortingOffsets.Vfx`), HUD 5000, Popup 6000, kutlama partikülü 6010.
            // FadeCanvas ([Bootstrap], Overlay 1000) en üstte kalır — sahne perdesi olduğu
            // için bu doğrudur.
            Canvas hud = MakeCanvas("HudCanvas", 5000, RenderMode.ScreenSpaceCamera, cam);
            RectTransform hudSafe = UI("SafeArea", hud.transform);
            Stretch(hudSafe);
            SafeAreaFitter hsaf = hudSafe.gameObject.AddComponent<SafeAreaFitter>();
            SerializedObject hso = new SerializedObject(hsaf);
            hso.FindProperty("_applyTop").boolValue = true;
            hso.FindProperty("_applyBottom").boolValue = false;
            hso.ApplyModifiedPropertiesWithoutUndo();

            RectTransform topBar = UI("TopBar", hudSafe);
            topBar.anchorMin = new Vector2(0f, 1f); topBar.anchorMax = new Vector2(1f, 1f);
            topBar.pivot = new Vector2(0.5f, 1f);
            topBar.sizeDelta = new Vector2(0f, 410f);          // Bölüm 7.10
            topBar.anchoredPosition = Vector2.zero;

            RectTransform barImg = UI("BarImage", topBar); Stretch(barImg);
            Img(barImg, _lib.TopUi, sliced: true);

            // [IMPL] Konumlar top_ui.png'nin İÇİNDEKİ krem panel/sekme piksellerinden TÜRETİLİR
            // (Bölüm 19.4.1): sprite 1125x650 -> bar 1080x410, 9-slice border L=R=360.
            // Sol/sağ 360 px blok 1:1 kalır, orta esner; dikeyde border yok -> 410/650 ölçek.
            // Elle "yaklaşık" değer yazmak paneli krem alanla ÖRTÜŞMEZ hale getirir (bu hata oldu).
            RectTransform goalTab = UI("GoalTab", topBar);
            goalTab.anchorMin = goalTab.anchorMax = new Vector2(0f, 1f); goalTab.pivot = new Vector2(0f, 1f);
            goalTab.sizeDelta = new Vector2(295f, 68f); goalTab.anchoredPosition = new Vector2(32f, -53.6f);
            RectTransform goalTabLbl = UI("GoalTabLabel", goalTab); Stretch(goalTabLbl);
            Label(goalTabLbl, "Goal", 46f, Color.white, new Color32(0x2E, 0x00, 0x60, 0xFF), 0.14f);

            RectTransform moveTab = UI("MoveTab", topBar);
            moveTab.anchorMin = moveTab.anchorMax = new Vector2(0f, 1f); moveTab.pivot = new Vector2(0f, 1f);
            moveTab.sizeDelta = new Vector2(295f, 68f); moveTab.anchoredPosition = new Vector2(752f, -53.6f);
            RectTransform moveTabLbl = UI("MoveTabLabel", moveTab); Stretch(moveTabLbl);
            Label(moveTabLbl, "Move", 46f, Color.white, new Color32(0x2E, 0x00, 0x60, 0xFF), 0.14f);

            RectTransform goalPanel = UI("GoalPanel", topBar);
            goalPanel.anchorMin = goalPanel.anchorMax = new Vector2(0f, 1f); goalPanel.pivot = new Vector2(0f, 1f);
            goalPanel.sizeDelta = new Vector2(241f, 152f); goalPanel.anchoredPosition = new Vector2(57f, -150.1f);
            // GridLayoutGroup YOK: eksik son satırı ortalayamıyor (Bölüm 19.4.2).
            // Yerleşimi TopBarView.LayoutEntries elle hesaplar.

            RectTransform movePanel = UI("MovePanel", topBar);
            movePanel.anchorMin = movePanel.anchorMax = new Vector2(0f, 1f); movePanel.pivot = new Vector2(0f, 1f);
            movePanel.sizeDelta = new Vector2(241f, 152f); movePanel.anchoredPosition = new Vector2(784f, -150.1f);
            RectTransform moveLblRt = UI("MoveLabel", movePanel); Stretch(moveLblRt);
            TextMeshProUGUI moveLbl = Label(moveLblRt, "0", 118f, Cream, Color.black, 0.28f);
            moveLbl.enableAutoSizing = true; moveLbl.fontSizeMin = 70f; moveLbl.fontSizeMax = 118f;
            MoveCounterView mcv = movePanel.gameObject.AddComponent<MoveCounterView>();
            SerializedObject mso = new SerializedObject(mcv);
            mso.FindProperty("_label").objectReferenceValue     = moveLbl;
            mso.FindProperty("_labelRect").objectReferenceValue = moveLblRt;
            mso.ApplyModifiedPropertiesWithoutUndo();

            TopBarView topBarView = topBar.gameObject.AddComponent<TopBarView>();
            SerializedObject tso = new SerializedObject(topBarView);
            tso.FindProperty("_goalPanel").objectReferenceValue       = goalPanel;
            tso.FindProperty("_goalEntryPrefab").objectReferenceValue = AssetDatabase.LoadAssetAtPath<GoalEntryView>(BlastGameSetup.Prefabs + "UI/GoalEntry.prefab");
            tso.FindProperty("_moveCounter").objectReferenceValue    = mcv;
            tso.ApplyModifiedPropertiesWithoutUndo();

            // ---- Popup'lar (Bölüm 19.5 / 19.6)
            Canvas popupCanvas = MakeCanvas("PopupCanvas", 6000, RenderMode.ScreenSpaceCamera, cam);
            FailPopupView fail = BuildFailPopup(popupCanvas.transform);
            WinCelebrationView win = BuildWinCelebration(popupCanvas.transform);

            // ---- LevelSession (kompozisyon kökü)
            LevelSession session = levelRoot.AddComponent<LevelSession>();
            SerializedObject lso = new SerializedObject(session);
            lso.FindProperty("_boardView").objectReferenceValue      = boardView;
            lso.FindProperty("_boardBuilder").objectReferenceValue   = builder;
            lso.FindProperty("_itemsRoot").objectReferenceValue      = itemsRoot.transform;
            lso.FindProperty("_inputRouter").objectReferenceValue    = input;
            lso.FindProperty("_vfxService").objectReferenceValue     = vfx;
            lso.FindProperty("_topBarView").objectReferenceValue     = topBarView;
            lso.FindProperty("_failPopup").objectReferenceValue      = fail;
            lso.FindProperty("_winCelebration").objectReferenceValue = win;
            lso.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.SaveScene(sc, ScenesDir + "LevelScene.unity");
        }

        private static FailPopupView BuildFailPopup(Transform parent)
        {
            RectTransform root = UI("FailPopup", parent); Stretch(root);
            CanvasGroup cg = root.gameObject.AddComponent<CanvasGroup>();

            RectTransform dim = UI("Dimmer", root); Stretch(dim);
            Image dimImg = dim.gameObject.AddComponent<Image>();
            dimImg.color = new Color(0f, 0f, 0f, 0.78f); dimImg.raycastTarget = true;

            RectTransform body = UI("PopupRoot", root);
            body.anchorMin = body.anchorMax = body.pivot = new Vector2(0.5f, 0.5f);
            body.sizeDelta = new Vector2(760f, 1016f);
            RectTransform bodyImg = UI("Body", body); Stretch(bodyImg);
            Img(bodyImg, _lib.PopupBase, sliced: true);

            RectTransform ribbon = UI("Ribbon", body);
            ribbon.anchorMin = ribbon.anchorMax = ribbon.pivot = new Vector2(0.5f, 0.5f);
            ribbon.sizeDelta = new Vector2(700f, 238f); ribbon.anchoredPosition = new Vector2(0f, 508f);
            Img(ribbon, _lib.PopupRibbon, sliced: true);
            RectTransform titleRt = UI("TitleLabel", ribbon);
            titleRt.anchorMin = titleRt.anchorMax = titleRt.pivot = new Vector2(0.5f, 0.5f);
            titleRt.sizeDelta = new Vector2(600f, 130f); titleRt.anchoredPosition = new Vector2(0f, 14f);
            TextMeshProUGUI title = Label(titleRt, "Level Failed", 64f, Cream, Purple, 0.22f);

            RectTransform bodyLblRt = UI("BodyLabel", body);
            bodyLblRt.anchorMin = bodyLblRt.anchorMax = bodyLblRt.pivot = new Vector2(0.5f, 0.5f);
            bodyLblRt.sizeDelta = new Vector2(620f, 300f); bodyLblRt.anchoredPosition = new Vector2(0f, 90f);
            TextMeshProUGUI bodyLbl = Label(bodyLblRt, "Out of moves!", 48f, Cream, Purple, 0.12f);

            // Try Again — MainScene butonuyla aynı stil
            RectTransform tryRt = UI("TryAgainButton", body);
            tryRt.anchorMin = tryRt.anchorMax = tryRt.pivot = new Vector2(0.5f, 0.5f);
            tryRt.sizeDelta = new Vector2(471f, 206f); tryRt.anchoredPosition = new Vector2(0f, -350f);
            // MainScene'in LevelButton'ı ile AYNI kompozisyon: iki aynalanmış yarım.
            // Tek parça esnetilmiş `Frame`+`BodyImg` kullanılırsa butonun sağ kenarı düz
            // kesik kalır ve buton asimetrik görünür (Bölüm 3.5: sprite'ların sağ border'ı 0).
            Image tryFrame = BuildTwoHalfButton(tryRt, 18f);
            RectTransform tl = UI("Label", tryRt); Stretch(tl); tl.sizeDelta = new Vector2(-40f, -40f);
            Label(tl, "Try Again", 62f, Cream, Olive, 0.22f);
            Button tryBtn = tryRt.gameObject.AddComponent<Button>();
            tryBtn.transition = Selectable.Transition.None; tryBtn.targetGraphic = tryFrame;

            RectTransform closeRt = UI("CloseButton", body);
            closeRt.anchorMin = closeRt.anchorMax = closeRt.pivot = new Vector2(0.5f, 0.5f);
            closeRt.sizeDelta = new Vector2(132f, 132f); closeRt.anchoredPosition = new Vector2(352f, 470f);
            RectTransform closeIcon = UI("Icon", closeRt); Stretch(closeIcon);
            Image ci = Img(closeIcon, _lib.PopupCloseButton, false, true); ci.preserveAspect = true;
            Button closeBtn = closeRt.gameObject.AddComponent<Button>();
            closeBtn.transition = Selectable.Transition.None; closeBtn.targetGraphic = ci;

            FailPopupView v = root.gameObject.AddComponent<FailPopupView>();
            SerializedObject so = new SerializedObject(v);
            so.FindProperty("_canvasGroup").objectReferenceValue   = cg;
            so.FindProperty("_popupRoot").objectReferenceValue     = body;
            so.FindProperty("_dimmer").objectReferenceValue        = dimImg;
            so.FindProperty("_titleLabel").objectReferenceValue    = title;
            so.FindProperty("_bodyLabel").objectReferenceValue     = bodyLbl;
            so.FindProperty("_closeButton").objectReferenceValue   = closeBtn;
            so.FindProperty("_tryAgainButton").objectReferenceValue= tryBtn;
            so.ApplyModifiedPropertiesWithoutUndo();
            root.gameObject.SetActive(false);
            return v;
        }

        private static WinCelebrationView BuildWinCelebration(Transform parent)
        {
            RectTransform root = UI("WinCelebration", parent); Stretch(root);
            CanvasGroup cg = root.gameObject.AddComponent<CanvasGroup>();

            RectTransform dim = UI("Dimmer", root); Stretch(dim);
            Image dimImg = dim.gameObject.AddComponent<Image>();
            dimImg.color = new Color(0f, 0f, 0f, 0f); dimImg.raycastTarget = true;

            RectTransform perfect = UI("PerfectLabel", root);
            perfect.anchorMin = perfect.anchorMax = new Vector2(0.5f, 1f); perfect.pivot = new Vector2(0.5f, 0.5f);
            perfect.sizeDelta = new Vector2(900f, 190f); perfect.anchoredPosition = new Vector2(0f, -384f);
            TextMeshProUGUI perfectLbl = Label(perfect, "Perfect!", 124f, Cream, Purple, 0.24f);

            RectTransform starRoot = UI("StarRoot", root);
            starRoot.anchorMin = starRoot.anchorMax = starRoot.pivot = new Vector2(0.5f, 0.5f);
            starRoot.sizeDelta = new Vector2(443f, 417f); starRoot.anchoredPosition = new Vector2(0f, 30f);
            RectTransform starImg = UI("StarImage", starRoot); Stretch(starImg);
            Image si = Img(starImg, _lib.CelebrationStar); si.preserveAspect = true;

            GameObject burstGo = new GameObject("StarBurst");
            burstGo.transform.SetParent(starRoot, false);
            ParticleSystem burst = burstGo.AddComponent<ParticleSystem>();

            ParticleSystem.MainModule bm = burst.main;
            bm.playOnAwake = false; bm.loop = false; bm.duration = 1f;
            bm.startLifetime = new ParticleSystem.MinMaxCurve(1.2f, 1.6f);
            bm.startSpeed = new ParticleSystem.MinMaxCurve(3f, 8f);
            // [IMG] p1_win_celebration.png ölçümü: küçük yıldızlar 1080 px genişlikte ~33-55 px
            // görünüyor. Bu çerçevede 1 dünya birimi ≈ 91 px olduğundan boy 0.22..0.55 birimdir.
            bm.startSize = new ParticleSystem.MinMaxCurve(0.22f, 0.55f);
            // [IMG] Aynı görselde partikül çekirdeği (255,255,146) — sıcak açık sarı. Sprite
            // (`additive_particle_star.png`) saf BEYAZ olduğu için altın ton startColor ile verilir.
            bm.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 1f, 0.57f, 1f));
            bm.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
            bm.gravityModifier = 0.8f; bm.maxParticles = 160;
            bm.simulationSpace = ParticleSystemSimulationSpace.World;
            // [IMPL] ZORUNLU: sistem Screen Space - Camera bir Canvas'ın ALTINDADIR ve o
            // canvas'ın localScale'i ~0.01'dir. Varsayılan `Local` ölçekleme modunda partikül
            // BOYU ve HIZI bu ölçekle çarpılır -> partiküller gözle görülemeyecek kadar küçülür.
            // `Shape` modunda boyut/hız DÜNYA biriminde kalır, transform ölçeği yalnız emisyon
            // şekline uygulanır.
            bm.scalingMode = ParticleSystemScalingMode.Shape;

            // [IMPL] EMISSION: burst tanımlanmazsa `Play()` HİÇBİR partikül yaymaz — kutlama
            // efektinin görünmemesinin kök nedeni buydu. Bölüm 20.5: 60 partikül @ t=0 +
            // 20 partikül @ t=0.25.
            ParticleSystem.EmissionModule be = burst.emission;
            be.enabled = true;
            be.rateOverTime = 0f;
            be.SetBursts(new[]
            {
                new ParticleSystem.Burst(0f,    (short)60),
                new ParticleSystem.Burst(0.25f, (short)20),
            });

            ParticleSystem.ShapeModule bsh = burst.shape;
            bsh.enabled = true;
            bsh.shapeType = ParticleSystemShapeType.Circle;
            bsh.radius = 0.4f; bsh.radiusThickness = 1f; bsh.arc = 360f;

            // [IMG] p1_win_celebration.png: yıldızlar sönerek ve küçülerek kayboluyor.
            ParticleSystem.ColorOverLifetimeModule bcol = burst.colorOverLifetime;
            bcol.enabled = true;
            Gradient grad = new Gradient();
            grad.SetKeys(
                new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 0.55f), new GradientAlphaKey(0f, 1f) });
            bcol.color = new ParticleSystem.MinMaxGradient(grad);

            ParticleSystem.SizeOverLifetimeModule bsz = burst.sizeOverLifetime;
            bsz.enabled = true;
            bsz.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.EaseInOut(0f, 1f, 1f, 0.2f));

            ParticleSystem.RotationOverLifetimeModule brot = burst.rotationOverLifetime;
            brot.enabled = true;
            brot.z = new ParticleSystem.MinMaxCurve(-Mathf.Deg2Rad * 90f, Mathf.Deg2Rad * 90f);

            // Physics yasağı (Bölüm 12.2 / 20.4): çarpışma ve tetikleyici modülleri kapalı.
            ParticleSystem.CollisionModule bcl = burst.collision; bcl.enabled = false;
            ParticleSystem.TriggerModule btg = burst.trigger;     btg.enabled = false;

            ParticleSystemRenderer br = burstGo.GetComponent<ParticleSystemRenderer>();
            br.renderMode = ParticleSystemRenderMode.Billboard;
            br.alignment = ParticleSystemRenderSpace.View;
            br.sortingLayerID = 0;
            br.sortingOrder = 6010;                    // PopupCanvas (6000) üstünde
            Shader additive = Shader.Find("Legacy Shaders/Particles/Additive")
                           ?? Shader.Find("Particles/Standard Unlit")
                           ?? Shader.Find("Sprites/Default");
            br.sharedMaterial = new Material(additive) { name = "CelebrationStarParticle" };
            if (_lib.CelebrationStarParticle != null)
                br.sharedMaterial.mainTexture = _lib.CelebrationStarParticle.texture;

            RectTransform tap = UI("TapToContinue", root);
            tap.anchorMin = tap.anchorMax = new Vector2(0.5f, 0f); tap.pivot = new Vector2(0.5f, 0.5f);
            tap.sizeDelta = new Vector2(900f, 120f); tap.anchoredPosition = new Vector2(0f, 209f);
            TextMeshProUGUI tapLbl = Label(tap, "Tap To Continue", 78f, Cream, Purple, 0.18f);
            CanvasGroup tapCg = tap.gameObject.AddComponent<CanvasGroup>();

            WinCelebrationView v = root.gameObject.AddComponent<WinCelebrationView>();
            SerializedObject so = new SerializedObject(v);
            so.FindProperty("_canvasGroup").objectReferenceValue       = cg;
            so.FindProperty("_dimmer").objectReferenceValue            = dimImg;
            so.FindProperty("_starRoot").objectReferenceValue          = starRoot;
            so.FindProperty("_starBurst").objectReferenceValue         = burst;
            so.FindProperty("_perfectRect").objectReferenceValue       = perfect;
            so.FindProperty("_perfectLabel").objectReferenceValue      = perfectLbl;
            so.FindProperty("_tapToContinueGroup").objectReferenceValue= tapCg;
            so.FindProperty("_tapToContinueLabel").objectReferenceValue= tapLbl;
            so.ApplyModifiedPropertiesWithoutUndo();
            root.gameObject.SetActive(false);
            return v;
        }
    }
}

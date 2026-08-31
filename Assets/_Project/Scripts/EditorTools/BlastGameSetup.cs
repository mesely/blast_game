using System.IO;
using BlastGame.Config;
using BlastGame.Items;
using BlastGame.Vfx;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using BlastGame.UI;

namespace BlastGame.EditorTools
{
    /// <summary>
    /// CLAUDE.md'deki .asset ve prefab varlıklarını KODLA üretir; elle Inspector doldurmaya
    /// gerek kalmaz. `BlastGame > Setup > 1) Varlıkları Üret` ya da batchmode'dan çalıştırılır.
    /// </summary>
    public static class BlastGameSetup
    {
        public const string Art       = "Assets/_Project/Art/";
        public const string Settings  = "Assets/_Project/Settings/";
        public const string Prefabs   = "Assets/_Project/Prefabs/";

        private static Sprite S(string rel)
        {
            Sprite s = AssetDatabase.LoadAssetAtPath<Sprite>(Art + rel);
            if (s == null) Debug.LogError($"[Setup] sprite bulunamadi: {Art + rel}");
            return s;
        }

        private static void EnsureDir(string dir)
        {
            if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
        }

        // ============================================================ 1) ScriptableObject'ler
        [MenuItem("BlastGame/Setup/1) Varlıkları Üret (Config + Prefab)", false, 200)]
        public static void CreateAssets()
        {
            EnsureDir(Settings);
            EnsureDir(Prefabs + "Items");
            EnsureDir(Prefabs + "UI");
            EnsureDir(Prefabs + "Vfx");

            GameConfig      game = GetOrCreate<GameConfig>(Settings + "GameConfig.asset");
            AnimationConfig anim = GetOrCreate<AnimationConfig>(Settings + "AnimationConfig.asset");
            ItemSpriteLibrary lib = GetOrCreate<ItemSpriteLibrary>(Settings + "ItemSpriteLibrary.asset");

            FillSpriteLibrary(lib);
            EditorUtility.SetDirty(game); EditorUtility.SetDirty(anim); EditorUtility.SetDirty(lib);

            CreateItemPrefabs(lib);
            CreateVfxPrefabs();
            CreateGoalEntryPrefab();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[Setup] Config + prefab varlıkları üretildi.");
        }

        private static T GetOrCreate<T>(string path) where T : ScriptableObject
        {
            T a = AssetDatabase.LoadAssetAtPath<T>(path);
            if (a != null) return a;
            a = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(a, path);
            return a;
        }

        /// <summary>Bölüm 3.8 tablosu — dizi sırası CubeColor (Red,Green,Blue,Yellow) ile aynı.</summary>
        private static void FillSpriteLibrary(ItemSpriteLibrary lib)
        {
            SerializedObject so = new SerializedObject(lib);
            so.FindProperty("_pixelsPerUnit").floatValue = 100f;

            SetArr(so, "_cubeDefault",    "Cubes/DefaultState/red.png", "Cubes/DefaultState/green.png", "Cubes/DefaultState/blue.png", "Cubes/DefaultState/yellow.png");
            SetArr(so, "_cubeRocketHint", "Cubes/RocketState/red_rocket.png", "Cubes/RocketState/green_rocket.png", "Cubes/RocketState/blue_rocket.png", "Cubes/RocketState/yellow_rocket.png");
            SetArr(so, "_cubeTntHint",    "Cubes/TntState/red_tnt.png", "Cubes/TntState/green_tnt.png", "Cubes/TntState/blue_tnt.png", "Cubes/TntState/yellow_tnt.png");
            SetArr(so, "_cubeParticle",   "Cubes/Particles/particle_red.png", "Cubes/Particles/particle_green.png", "Cubes/Particles/particle_blue.png", "Cubes/Particles/particle_yellow.png");

            Set(so, "_vaseIntact",  "Obstacles/Vase/vase_01.png");
            Set(so, "_vaseCracked", "Obstacles/Vase/vase_02.png");
            SetArr(so, "_vaseParticles", "Obstacles/Vase/Particles/particle_vase_01.png", "Obstacles/Vase/Particles/particle_vase_02.png", "Obstacles/Vase/Particles/particle_vase_03.png");

            Set(so, "_stone", "Obstacles/Stone/stone.png");
            SetArr(so, "_stoneParticles", "Obstacles/Stone/Particles/particle_stone_01.png", "Obstacles/Stone/Particles/particle_stone_02.png", "Obstacles/Stone/Particles/particle_stone_03.png");

            Set(so, "_chaliceBoxBackground", "Obstacles/ChaliceBox/ChaliceBoxBg.png");
            Set(so, "_chaliceBoxDoors",      "Obstacles/ChaliceBox/ChaliceBoxDoors.png");
            Set(so, "_chalice",              "Obstacles/ChaliceBox/Chalice.png");
            string[] body = new string[5];
            for (int i = 0; i < 5; i++) body[i] = $"Obstacles/ChaliceBox/Particles/BaseParticles/chalice_box_particle_0{i + 1}.png";
            SetArr(so, "_chaliceBoxBodyParticles", body);
            string[] door = new string[10];
            for (int i = 0; i < 10; i++) door[i] = $"Obstacles/ChaliceBox/Particles/DoorParticles/chalice_box_door_particle_{i + 1:00}.png";
            SetArr(so, "_chaliceBoxDoorParticles", door);

            Set(so, "_tnt", "SpecialItems/TNT/TNT.png");
            SetArr(so, "_tntParticles", "SpecialItems/TNT/Particles/particle_tnt_01.png", "SpecialItems/TNT/Particles/particle_tnt_02.png");
            Set(so, "_horizontalRocket",   "SpecialItems/Rocket/horizontal_rocket.png");
            Set(so, "_verticalRocket",     "SpecialItems/Rocket/vertical_rocket.png");
            Set(so, "_rocketPartLeft",     "SpecialItems/Rocket/horizontal_rocket_part_left.png");
            Set(so, "_rocketPartRight",    "SpecialItems/Rocket/horizontal_rocket_part_right.png");
            Set(so, "_rocketPartTop",      "SpecialItems/Rocket/vertical_rocket_part_top.png");
            Set(so, "_rocketPartBottom",   "SpecialItems/Rocket/vertical_rocket_part_bottom.png");
            Set(so, "_rocketSmokeParticle","SpecialItems/Rocket/Particles/particle_smoke.png");
            Set(so, "_rocketStarParticle", "SpecialItems/Rocket/Particles/particle_star.png");

            Set(so, "_gridBackground", "UI/Gameplay/grid_background.png");
            Set(so, "_topUi",          "UI/Gameplay/Top/top_ui.png");
            Set(so, "_goalCheck",      "UI/Gameplay/Top/goal_check.png");
            Set(so, "_popupBase",        "UI/Gameplay/Popup/popup_base.png");
            Set(so, "_popupRibbon",      "UI/Gameplay/Popup/popup_ribbon.png");
            Set(so, "_popupCloseButton", "UI/Gameplay/Popup/close_button.png");
            Set(so, "_celebrationStar",         "UI/Gameplay/Celebration/star.png");
            Set(so, "_celebrationStarParticle", "UI/Gameplay/Celebration/Particles/additive_particle_star.png");
            Set(so, "_menuButtonBody",  "UI/Menu/button.png");
            Set(so, "_menuButtonFrame", "UI/Menu/button_frame.png");
            Set(so, "_menuBackground",  "Menu/background.png");

            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void Set(SerializedObject so, string field, string rel)
        {
            SerializedProperty p = so.FindProperty(field);
            if (p == null) { Debug.LogError($"[Setup] alan yok: {field}"); return; }
            p.objectReferenceValue = S(rel);
        }

        private static void SetArr(SerializedObject so, string field, params string[] rels)
        {
            SerializedProperty p = so.FindProperty(field);
            if (p == null) { Debug.LogError($"[Setup] dizi alani yok: {field}"); return; }
            p.arraySize = rels.Length;
            for (int i = 0; i < rels.Length; i++)
                p.GetArrayElementAtIndex(i).objectReferenceValue = S(rels[i]);
        }

        // ============================================================ 2) Item prefabları
        private static GameObject NewSpriteGO(string name, Sprite sprite, int order)
        {
            GameObject go = new GameObject(name);
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite; sr.sortingOrder = order;
            return go;
        }

        private static void SaveP(GameObject go, string path)
        {
            PrefabUtility.SaveAsPrefabAsset(go, path);
            Object.DestroyImmediate(go);
        }

        private static void CreateItemPrefabs(ItemSpriteLibrary lib)
        {
            // Cube
            GameObject cube = NewSpriteGO("Cube", lib.CubeDefault(CubeColor.Red), 0);
            cube.AddComponent<CubeItem>();
            SaveP(cube, Prefabs + "Items/Cube.prefab");

            // Rocket
            GameObject rocket = NewSpriteGO("Rocket", lib.HorizontalRocket, 0);
            rocket.AddComponent<RocketItem>();
            SaveP(rocket, Prefabs + "Items/Rocket.prefab");

            // TNT
            GameObject tnt = NewSpriteGO("Tnt", lib.Tnt, 0);
            tnt.AddComponent<TntItem>();
            SaveP(tnt, Prefabs + "Items/Tnt.prefab");

            // Stone
            GameObject stone = NewSpriteGO("Stone", lib.Stone, 0);
            stone.AddComponent<StoneObstacle>();
            SaveP(stone, Prefabs + "Items/Stone.prefab");

            // Vase
            GameObject vase = NewSpriteGO("Vase", lib.VaseIntact, 0);
            VaseObstacle vo = vase.AddComponent<VaseObstacle>();
            SerializedObject vso = new SerializedObject(vo);
            vso.FindProperty("_intactSprite").objectReferenceValue  = lib.VaseIntact;
            vso.FindProperty("_crackedSprite").objectReferenceValue = lib.VaseCracked;
            vso.ApplyModifiedPropertiesWithoutUndo();
            SaveP(vase, Prefabs + "Items/Vase.prefab");

            // ChaliceBox (2x2): gövde + kapı + kadeh rafları  ([IMG] p3_board_with_all_items)
            GameObject box = NewSpriteGO("ChaliceBox", lib.ChaliceBoxBackground, 0);
            GameObject doors = NewSpriteGO("Doors", lib.ChaliceBoxDoors, 2);
            doors.transform.SetParent(box.transform, false);
            GameObject chaliceRoot = new GameObject("ChaliceRoot");
            chaliceRoot.transform.SetParent(box.transform, false);
            GameObject chalicePrefabGo = NewSpriteGO("Chalice", lib.Chalice, 3);
            chalicePrefabGo.transform.SetParent(chaliceRoot.transform, false);
            chalicePrefabGo.SetActive(false);

            ChaliceBoxView view = box.AddComponent<ChaliceBoxView>();
            SerializedObject bso = new SerializedObject(view);
            bso.FindProperty("_background").objectReferenceValue    = box.GetComponent<SpriteRenderer>();
            bso.FindProperty("_doors").objectReferenceValue         = doors.GetComponent<SpriteRenderer>();
            bso.FindProperty("_chaliceRoot").objectReferenceValue   = chaliceRoot.transform;
            bso.FindProperty("_chalicePrefab").objectReferenceValue = chalicePrefabGo.GetComponent<SpriteRenderer>();
            bso.ApplyModifiedPropertiesWithoutUndo();

            ChaliceBoxObstacle cbo = box.AddComponent<ChaliceBoxObstacle>();
            SerializedObject cso = new SerializedObject(cbo);
            cso.FindProperty("_view").objectReferenceValue = view;
            cso.ApplyModifiedPropertiesWithoutUndo();
            SaveP(box, Prefabs + "Items/ChaliceBox.prefab");
        }

        // ============================================================ 3) VFX prefabları

        private const string MaterialsDir = "Assets/_Project/Settings/Materials/";

        /// <summary>
        /// Partikül materyalini DİSKTE BİR ASSET olarak üretir/günceller.
        ///
        /// [IMPL] KRİTİK: `new Material(shader)` ile üretilip prefab'a atanan materyal diskte bir
        /// asset OLMADIĞI için `PrefabUtility.SaveAsPrefabAsset` sırasında referans NULL'a düşer
        /// (`m_Materials: - {fileID: 0}`) ve partikül sistemi HİÇBİR ŞEY çizmez. (Bu hata gerçekten
        /// yaşandı: tüm oyun-içi partikül efektleri görünmüyordu.) Sahnelerde durum farklıdır —
        /// sahne dosyası materyali gömer — ama PREFAB'lar gömmez, bu yüzden asset şart.
        /// </summary>
        private static Material EnsureParticleMaterial(string fileName, bool additive, Texture texture)
        {
            if (!Directory.Exists(MaterialsDir)) Directory.CreateDirectory(MaterialsDir);
            string path = MaterialsDir + fileName + ".mat";

            Shader sh = Shader.Find(additive ? "Legacy Shaders/Particles/Additive" : "Sprites/Default");
            if (sh == null) sh = Shader.Find("Sprites/Default");

            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                mat = new Material(sh) { name = fileName };
                AssetDatabase.CreateAsset(mat, path);
            }
            else
            {
                mat.shader = sh;
            }

            if (texture != null) mat.mainTexture = texture;
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static ParticleSystem NewPS(GameObject go, Material material)
        {
            ParticleSystem ps = go.AddComponent<ParticleSystem>();
            ParticleSystem.MainModule main = ps.main;
            main.playOnAwake = false; main.loop = false;
            main.duration = 1f;                     // havuza hızlı iade (ParticleBurst.ReturnWhenDone)
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.45f, 0.60f);
            main.startSpeed    = new ParticleSystem.MinMaxCurve(2.2f, 4.0f);
            main.startSize     = new ParticleSystem.MinMaxCurve(0.32f, 0.48f);
            main.gravityModifier = 3.5f;
            main.maxParticles = 64;
            ParticleSystem.EmissionModule em = ps.emission;
            em.enabled = true;
            em.rateOverTime = 0f;                   // burst ile yayınlanır (ParticleBurst.Play)
            ParticleSystem.CollisionModule col = ps.collision; col.enabled = false;   // [SPEC] Physics YOK
            ParticleSystem.TriggerModule trg = ps.trigger;     trg.enabled = false;

            ParticleSystemRenderer r = go.GetComponent<ParticleSystemRenderer>();
            r.renderMode = ParticleSystemRenderMode.Billboard;
            r.sortingOrder = 1000;                                   // Bölüm 7.6 SortingOffsets.Vfx
            r.sharedMaterial = material;
            return ps;
        }

        /// <summary>
        /// Roket izi partikülü: burst DEĞİL, SÜREKLİ yayınlar (Bölüm 20.5 tablosu:
        /// duman 60/sn, yıldız 45/sn). `RocketTrailVfx` yalnızca `Play()`/`Stop()` çağırır,
        /// hiç burst/texture ayarlamaz — bu yüzden hız ve materyal BURADA doğru kurulmalıdır.
        /// </summary>
        private static ParticleSystem NewTrailPS(GameObject go, Material material, float rate,
                                                 Vector2 lifetime, Vector2 speed, Vector2 size, bool cone)
        {
            ParticleSystem ps = go.AddComponent<ParticleSystem>();
            ParticleSystem.MainModule main = ps.main;
            main.playOnAwake = false; main.loop = true; main.duration = 1f;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.startLifetime = new ParticleSystem.MinMaxCurve(lifetime.x, lifetime.y);
            main.startSpeed    = new ParticleSystem.MinMaxCurve(speed.x, speed.y);
            main.startSize     = new ParticleSystem.MinMaxCurve(size.x, size.y);
            main.gravityModifier = 0f;
            main.maxParticles = 128;

            ParticleSystem.EmissionModule em = ps.emission;
            em.enabled = true;
            em.rateOverTime = rate;

            ParticleSystem.ShapeModule sh = ps.shape;
            sh.enabled = true;
            if (cone) { sh.shapeType = ParticleSystemShapeType.Cone; sh.angle = 25f; sh.radius = 0.05f; }
            else      { sh.shapeType = ParticleSystemShapeType.Sphere; sh.radius = 0.08f; }

            ParticleSystem.ColorOverLifetimeModule co = ps.colorOverLifetime;
            co.enabled = true;
            Gradient g = new Gradient();
            g.SetKeys(
                new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(0.85f, 0f), new GradientAlphaKey(0f, 1f) });
            co.color = new ParticleSystem.MinMaxGradient(g);

            ParticleSystem.CollisionModule col = ps.collision; col.enabled = false;   // [SPEC] Physics YOK
            ParticleSystem.TriggerModule trg = ps.trigger;     trg.enabled = false;

            ParticleSystemRenderer r = go.GetComponent<ParticleSystemRenderer>();
            r.renderMode = ParticleSystemRenderMode.Billboard;
            r.sortingOrder = 1000;
            r.sharedMaterial = material;
            return ps;
        }

        private static void CreateVfxPrefabs()
        {
            ItemSpriteLibrary lib = AssetDatabase.LoadAssetAtPath<ItemSpriteLibrary>(Settings + "ItemSpriteLibrary.asset");

            // Burst materyalinin dokusu çalışma zamanında `ParticleBurst.Play` tarafından atanır
            // (her efekt kendi sprite setini kullanır), bu yüzden burada doku verilmez.
            Material burstMat = EnsureParticleMaterial("VfxParticleAlpha", false, null);
            Material smokeMat = EnsureParticleMaterial("VfxRocketSmoke", false,
                lib != null && lib.RocketSmokeParticle != null ? lib.RocketSmokeParticle.texture : null);
            Material starMat  = EnsureParticleMaterial("VfxRocketStar", true,
                lib != null && lib.RocketStarParticle != null ? lib.RocketStarParticle.texture : null);
            AssetDatabase.SaveAssets();

            GameObject burst = new GameObject("ParticleBurst");
            ParticleSystem ps = NewPS(burst, burstMat);
            ParticleBurst pb = burst.AddComponent<ParticleBurst>();
            SerializedObject so = new SerializedObject(pb);
            so.FindProperty("_system").objectReferenceValue   = ps;
            so.FindProperty("_renderer").objectReferenceValue = burst.GetComponent<ParticleSystemRenderer>();
            so.ApplyModifiedPropertiesWithoutUndo();
            SaveP(burst, Prefabs + "Vfx/ParticleBurst.prefab");

            GameObject part = NewSpriteGO("RocketPart", null, 1000);
            GameObject smokeGo = new GameObject("Smoke"); smokeGo.transform.SetParent(part.transform, false);
            ParticleSystem smoke = NewTrailPS(smokeGo, smokeMat, 60f,
                new Vector2(0.35f, 0.45f), new Vector2(0.2f, 0.6f), new Vector2(0.45f, 0.65f), false);
            GameObject starGo = new GameObject("Stars"); starGo.transform.SetParent(part.transform, false);
            ParticleSystem stars = NewTrailPS(starGo, starMat, 45f,
                new Vector2(0.30f, 0.40f), new Vector2(0.8f, 2.0f), new Vector2(0.20f, 0.34f), true);
            RocketTrailVfx rt = part.AddComponent<RocketTrailVfx>();
            SerializedObject rso = new SerializedObject(rt);
            rso.FindProperty("_renderer").objectReferenceValue = part.GetComponent<SpriteRenderer>();
            rso.FindProperty("_smoke").objectReferenceValue    = smoke;
            rso.FindProperty("_stars").objectReferenceValue    = stars;
            rso.ApplyModifiedPropertiesWithoutUndo();
            SaveP(part, Prefabs + "Vfx/RocketTrailVfx.prefab");
        }

        // ============================================================ 4) GoalEntry prefabı
        private static void CreateGoalEntryPrefab()
        {
            ItemSpriteLibrary lib = AssetDatabase.LoadAssetAtPath<ItemSpriteLibrary>(Settings + "ItemSpriteLibrary.asset");

            GameObject root = new GameObject("GoalEntry", typeof(RectTransform));
            RectTransform rt = (RectTransform)root.transform;
            rt.sizeDelta = new Vector2(84f, 84f);

            GameObject iconGo = new GameObject("Icon", typeof(RectTransform), typeof(Image));
            iconGo.transform.SetParent(root.transform, false);
            RectTransform ir = (RectTransform)iconGo.transform;
            ir.anchorMin = Vector2.zero; ir.anchorMax = Vector2.one; ir.offsetMin = Vector2.zero; ir.offsetMax = Vector2.zero;
            Image icon = iconGo.GetComponent<Image>();
            icon.preserveAspect = true; icon.raycastTarget = false;

            GameObject countGo = new GameObject("CountLabel", typeof(RectTransform), typeof(TextMeshProUGUI));
            countGo.transform.SetParent(root.transform, false);
            RectTransform cr = (RectTransform)countGo.transform;
            cr.anchorMin = new Vector2(0.42f, 0f); cr.anchorMax = new Vector2(1f, 0.42f);
            cr.pivot = new Vector2(1f, 0f); cr.offsetMin = Vector2.zero; cr.offsetMax = new Vector2(-2f, 0f);
            TextMeshProUGUI count = countGo.GetComponent<TextMeshProUGUI>();
            count.fontSize = 26f; count.fontStyle = FontStyles.Bold; count.color = Color.white;
            count.alignment = TextAlignmentOptions.BottomRight; count.raycastTarget = false;
            TMP_FontAsset gf = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(
                "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
            if (gf != null)
            {
                count.font = gf;
                // [IMG] ikon üstündeki sayı KALIN siyah konturla okunur (Bölüm 19.4.3).
                count.fontSharedMaterial = BlastGameSceneBuilder.SharedOutlineMaterial(
                    gf, new Color32(0, 0, 0, 255), 0.20f);
            }

            GameObject checkGo = new GameObject("CheckIcon", typeof(RectTransform), typeof(Image));
            checkGo.transform.SetParent(root.transform, false);
            RectTransform kr = (RectTransform)checkGo.transform;
            kr.anchorMin = new Vector2(0.45f, 0.02f); kr.anchorMax = new Vector2(1f, 0.52f);
            kr.offsetMin = Vector2.zero; kr.offsetMax = Vector2.zero;
            Image check = checkGo.GetComponent<Image>();
            check.sprite = lib != null ? lib.GoalCheck : null;
            check.preserveAspect = true; check.raycastTarget = false;
            checkGo.SetActive(false);

            GoalEntryView gev = root.AddComponent<GoalEntryView>();
            SerializedObject so = new SerializedObject(gev);
            so.FindProperty("_icon").objectReferenceValue       = icon;
            so.FindProperty("_countLabel").objectReferenceValue = count;
            so.FindProperty("_checkIcon").objectReferenceValue  = check;
            so.FindProperty("_iconRect").objectReferenceValue   = ir;
            so.ApplyModifiedPropertiesWithoutUndo();

            SaveP(root, Prefabs + "UI/GoalEntry.prefab");
        }
    }
}

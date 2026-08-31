// Assets/_Project/Scripts/EditorTools/GameViewSizeSetup.cs
using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace BlastGame.EditorTools
{
    /// <summary>
    /// `[SPEC]` "The game should support portrait (9:16) orientation."
    ///
    /// Bölüm 2.4, Game view'a **Portrait 1080x1920** (Fixed Resolution) kaydının eklenmesini ve
    /// geliştirme boyunca orada bırakılmasını şart koşar; `Free Aspect`'te board ölçekleme
    /// formülü yanıltıcı sonuç verir. Bu sınıf o kaydı **kodla** ekler ve seçer, böylece projeyi
    /// açan herkes elle uğraşmaz.
    ///
    /// `[IMPL]` Unity'nin Game view boyut listesi (`UnityEditor.GameViewSizes`) **public API
    /// değildir**; erişim reflection ile yapılır ve bu yüzden her adım ayrı ayrı korunur — API
    /// değişirse araç sessizce devre dışı kalır, derleme veya oyun ASLA kırılmaz.
    ///
    /// `[IMPL]` Kayıt **repoya girmez**: Unity bu listeyi projede değil, kullanıcı tercihlerinde
    /// tutar (`~/Library/Preferences/Unity/Editor-5.x/GameViewSizes.asset`, Windows'ta
    /// `%APPDATA%/Unity/Editor-5.x`). Bu yüzden dosyayı commit'lemek mümkün değildir; bunun
    /// yerine sınıf `[InitializeOnLoad]`'dur — projeyi açan **her makinede** kayıt ilk açılışta
    /// kendiliğinden oluşur. Seçim (hangi kaydın aktif olduğu) pencere düzeninde tutulduğu için
    /// editör oturumu başına bir kez uygulanır; kullanıcı bilerek başka boyuta geçerse
    /// oturum içinde geri alınmaz.
    /// </summary>
    [InitializeOnLoad]
    public static class GameViewSizeSetup
    {
        private const string SizeLabel = "Portrait 1080x1920";
        private const int Width = 1080;
        private const int Height = 1920;

        private const string MenuPath = "BlastGame/Setup/3) Game View 1080x1920";
        private static string AppliedKey => "BlastGame.GameViewSizeApplied." + Application.dataPath;

        static GameViewSizeSetup()
        {
            EditorApplication.delayCall += () =>
            {
                // Kayıt her zaman garanti edilir (ucuz, idempotent).
                int index = EnsureSizeExists();
                // Seçim yalnızca bu editör oturumunda bir kez zorlanır ki kullanıcı
                // bilerek başka bir boyuta geçtiyse sürekli geri alınmasın.
                if (index >= 0 && !SessionState.GetBool(AppliedKey, false))
                {
                    SessionState.SetBool(AppliedKey, true);
                    SelectSize(index);
                }
            };
        }

        [MenuItem(MenuPath, false, 202)]
        public static void Apply()
        {
            int index = EnsureSizeExists();
            if (index < 0)
            {
                Debug.LogWarning("[GameView] Boyut kaydı eklenemedi (Unity iç API'si değişmiş olabilir). " +
                                 $"Elle ekle: Game view > Aspect > + > Fixed Resolution, {Width}x{Height}, '{SizeLabel}'.");
                return;
            }

            SelectSize(index);
            Debug.Log($"[GameView] '{SizeLabel}' ({Width}x{Height}) ayarlandı.");
        }

        /// <summary>Kayıt yoksa ekler. Dönüş: gruptaki indeks, başarısızsa -1.</summary>
        private static int EnsureSizeExists()
        {
            try
            {
                Assembly editorAsm = typeof(Editor).Assembly;
                Type sizesType = editorAsm.GetType("UnityEditor.GameViewSizes");
                Type sizeType = editorAsm.GetType("UnityEditor.GameViewSize");
                Type sizeTypeEnum = editorAsm.GetType("UnityEditor.GameViewSizeType");
                if (sizesType == null || sizeType == null || sizeTypeEnum == null) return -1;

                Type singleton = typeof(ScriptableSingleton<>).MakeGenericType(sizesType);
                object sizes = singleton.GetProperty("instance", BindingFlags.Public | BindingFlags.Static)
                                        ?.GetValue(null);
                if (sizes == null) return -1;

                object group = sizesType.GetProperty("currentGroup", BindingFlags.Public | BindingFlags.Instance)
                                        ?.GetValue(sizes);
                if (group == null) return -1;

                Type groupType = group.GetType();
                MethodInfo getTotal = groupType.GetMethod("GetTotalCount");
                MethodInfo getSize = groupType.GetMethod("GetGameViewSize", new[] { typeof(int) });
                if (getTotal == null || getSize == null) return -1;

                int total = (int)getTotal.Invoke(group, null);
                PropertyInfo baseTextProp = sizeType.GetProperty("baseText");
                PropertyInfo widthProp = sizeType.GetProperty("width");
                PropertyInfo heightProp = sizeType.GetProperty("height");

                // [IMPL] Eşleşme önce ETİKETE, bulunamazsa ÖLÇÜYE bakar. Ölçü kontrolü şart:
                // kullanıcı daha önce elle isimsiz bir 1080x1920 eklemiş olabilir; yalnız etikete
                // baksaydık her açılışta aynı ölçüde ikinci bir kayıt daha eklerdik.
                int bySize = -1;
                for (int i = 0; i < total; i++)
                {
                    object existing = getSize.Invoke(group, new object[] { i });
                    string text = baseTextProp?.GetValue(existing) as string;
                    if (text == SizeLabel) return i;                       // tam eşleşme

                    if (bySize < 0
                        && widthProp?.GetValue(existing) is int w && w == Width
                        && heightProp?.GetValue(existing) is int h && h == Height)
                    {
                        bySize = i;                                        // aynı ölçü, farklı ad
                    }
                }
                if (bySize >= 0) return bySize;

                ConstructorInfo ctor = sizeType.GetConstructor(
                    new[] { sizeTypeEnum, typeof(int), typeof(int), typeof(string) });
                if (ctor == null) return -1;

                object fixedResolution = Enum.Parse(sizeTypeEnum, "FixedResolution");
                object created = ctor.Invoke(new[] { fixedResolution, (object)Width, (object)Height, SizeLabel });

                MethodInfo addCustom = groupType.GetMethod("AddCustomSize");
                if (addCustom == null) return -1;
                addCustom.Invoke(group, new[] { created });

                Persist(sizesType, singleton, sizes);

                return (int)getTotal.Invoke(group, null) - 1;
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[GameView] Boyut kaydı eklenemedi: {e.GetType().Name} — {e.Message}");
                return -1;
            }
        }

        /// <summary>
        /// Kaydı `ProjectSettings/GameViewSizes.asset`'e yazar ki repoya girsin ve projeyi
        /// klonlayan herkeste hazır gelsin.
        /// `[IMPL]` `GameViewSizes` bir `ScriptableSingleton`'dır; diske yazma metodu sürüme göre
        /// ya public `SaveToHDD()` ya da temel sınıftaki **protected** `Save(bool)`'dur. İkisi de
        /// denenir; hiçbiri yoksa Unity ayarı yalnızca editör kapanırken yazar (kayıp değil,
        /// sadece gecikmeli).
        /// </summary>
        private static void Persist(Type sizesType, Type singletonType, object sizes)
        {
            MethodInfo saveToHdd = sizesType.GetMethod("SaveToHDD", BindingFlags.Public | BindingFlags.Instance);
            if (saveToHdd != null) { saveToHdd.Invoke(sizes, null); return; }

            MethodInfo save = singletonType.GetMethod(
                "Save", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
            if (save != null && save.GetParameters().Length == 1)
            {
                save.Invoke(sizes, new object[] { true });
                return;
            }

            Debug.LogWarning("[GameView] Kayıt diske yazılamadı; Unity kapanırken yazacak.");
        }

        /// <summary>Açık Game view penceresinde verilen indeksi seçer (pencere yoksa sessizce çıkar).</summary>
        private static void SelectSize(int index)
        {
            try
            {
                Type gameViewType = typeof(Editor).Assembly.GetType("UnityEditor.GameView");
                if (gameViewType == null) return;

                UnityEngine.Object[] windows = Resources.FindObjectsOfTypeAll(gameViewType);
                if (windows == null || windows.Length == 0) return;   // Game view açık değil

                MethodInfo select = gameViewType.GetMethod(
                    "SizeSelectionCallback", BindingFlags.Public | BindingFlags.Instance);
                foreach (UnityEngine.Object w in windows)
                {
                    select?.Invoke(w, new object[] { index, null });
                    (w as EditorWindow)?.Repaint();
                }
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[GameView] Boyut seçilemedi: {e.GetType().Name} — {e.Message}");
            }
        }
    }
}

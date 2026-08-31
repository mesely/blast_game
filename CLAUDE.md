# CLAUDE.md — Dream Games Blast Game: Uçtan Uca Uygulama Talimatı

> **Bu dosyanın amacı:** Bu dosyayı okuyan bir Claude oturumu, başka hiçbir soru sormadan,
> `MakeBlastGameGuide.pdf` şartnamesini **%100** karşılayan Unity oyununu baştan sona yapabilmelidir.
> Tek komut yeterlidir: *"CLAUDE.md'yi oku ve oyunu yap."*

---

## 0. Bu Doküman Nasıl Kullanılır — Değiştirilemez Kurallar

### 0.1 Etiket sistemi
Bu dokümandaki her kural bir etiket taşır. Etiket, kuralın **kaynağını** ve **esneme payını** belirtir.

| Etiket | Anlamı | Değiştirilebilir mi? |
|---|---|---|
| `[SPEC]` | Doğrudan PDF cümlesine dayanır; alıntı yanındadır. | **HAYIR.** Harfiyen uygulanır. |
| `[IMG]` | PDF'in içindeki ekran görüntüsünden okunmuş görsel bilgi. Hangi görsel olduğu yazılıdır. | **HAYIR.** Görsele birebir uyulur. |
| `[IMPL]` | PDF'in sessiz kaldığı bir noktada seçilmiş uygulama detayı. Gözlemlenebilir oyun kuralını değiştirmez. | Gerekçesi korunmak şartıyla evet. |
| `[FREE]` | PDF'in açıkça serbest bıraktığı alan (özellikle animasyonlar). | Evet. |

### 0.2 Mutlak yasaklar
1. **Dokümanda olmayan hiçbir oyun özelliği eklenmeyecek.** Skor, yıldız derecesi, can/kalp sistemi,
   coin, mağaza, ses/müzik, tutorial, günlük ödül, level haritası, ayar menüsü, booster, shuffle,
   "hamle kalmadı" tespiti, ekstra hamle ödülü — **HİÇBİRİ YOK.** Proje içinde ses asset'i de yoktur.
2. **Dokümandaki hiçbir kural yumuşatılmayacak, atlanmayacak, "sonra ekleriz" denmeyecek.**
3. **Physics / Rigidbody / Animator ile düşüş yasak.** `[SPEC]` *"Fall mechanics and animations should
   be implemented by coding, not Physics or Unity animations."*
4. **Üçüncü parti DI kütüphanesi yasak.** `[SPEC]` *"You shouldn't use third-party dependency injection
   libraries like Zenject."*
5. **Built-in render pipeline.** URP/HDRP kurulmayacak. `[SPEC]` *"with Unity's built-in renderer"*.
6. `if (item is StoneObstacle)` türü tip-kontrolüyle davranış dallandırmak yasak; polimorfizm kullanılacak
   (bkz. Bölüm 21).

### 0.3 Çelişki çözümü
Bir çelişki hissedersen sıralama şudur:
`Docs/SPEC_SOURCE.md` (PDF metni) → PDF görselleri → bu dosyadaki `[IMPL]` kararları → kendi tercihin.
**Bu dosya ile `Docs/SPEC_SOURCE.md` çelişirse `Docs/SPEC_SOURCE.md` kazanır** ve bu dosya düzeltilir.

### 0.4 Uygulama sırası (bu sırayı takip et)
```
Bölüm 2  → Unity projesini oluştur ve ayarla
Bölüm 3  → Asset'leri içeri al, import ayarlarını yap, ItemSpriteLibrary'yi doldur
Bölüm 4  → Klasör/namespace iskeletini ve Core sınıflarını yaz
Bölüm 5  → Data katmanı + ProgressService + Editor menü öğesi
Bölüm 6  → MainScene (LevelButton) — burada ilk oynanabilir çıktı alınır
Bölüm 7  → LevelScene bootstrap + yerleşim matematiği
Bölüm 8  → Item hiyerarşisi ve BoardModel
Bölüm 9  → Level JSON → board kurulumu (board ekranda görünür olmalı)
Bölüm 10 → Grup bulma + hint
Bölüm 11 → Girdi + MoveExecutor (ilk oynanabilir blast)
Bölüm 12 → Gravity + yeni küp üretimi
Bölüm 13 → Özel item oluşturma
Bölüm 14 → Combo tespiti
Bölüm 15 → Patlama çözümleyici
Bölüm 16 → Hasar sistemi
Bölüm 17 → Engeller
Bölüm 18 → Hedef takibi + kazanma/kaybetme
Bölüm 19 → UI/UX
Bölüm 20 → Animasyon ve VFX
Bölüm 21 → Kod kalitesi geçişi
Bölüm 22 → Kabul testleri (hepsi yeşil olana kadar tekrarla)
Bölüm 23 → Definition of Done
```
Her bölüm bittiğinde Bölüm 22'deki ilgili testleri koş. Test kırmızıysa bir sonraki bölüme geçme.

---

## 1. Kaynak, Varlıklar ve Kapsam

### 1.1 Kaynak doküman
- **`MakeBlastGameGuide.pdf`** — Dream Games Software Engineering Study, 4 sayfa.
- **`Docs/SPEC_SOURCE.md`** — PDF'in %100 birebir metni (4 sayfa, 6643 karakter), 7 gömülü görselin
  ayrıntılı analizi, 65 görsel asset'in envanteri, 10 level JSON'unun tamamı ve türetilmiş
doğrulama tabloları.
  **Şüpheye düştüğün her an buraya bak.**
- **`Docs/GuideImages/`** — PDF'ten kayıpsız çıkarılmış 7 görsel + 4 sayfanın 200 DPI render'ı:

| Dosya | PDF'teki başlığı | Ne kanıtlıyor |
|---|---|---|
| `p1_level_1_button.png` | "Level 1" | MainScene yerleşimi, buton konumu/metni, arka plan |
| `p1_all_levels_finished.png` | "All levels are finished" | Bitince buton metni: **`Finished`** |
| `p1_win_celebration.png` | "Win Celebration" | Karartma + altın yıldız + "Perfect!" + "Tap To Continue", HUD'da tamamlanmış hedef tiki |
| `p3_board_with_all_items.png` | "Board with all items" | HUD anatomisi, goal/move panelleri, board çerçevesi, 3 engel türü, kadeh kutusu fazları, hint'ler |
| `p3_rocket_hint.png` | "Rocket Hint" | Hint, eligible grubun **her** küpüne uygulanır |
| `p3_rocket_created_on_clicked_cell.png` | "Rocket created on the clicked cell" | Özel item tıklanan hücrede oluşur; düşüş sonradan |
| `p3_tnt_rocket_combo.png` | "TNT-Rocket Combo" | TNT-Rocket combo = 3 satır + 3 sütun = 6 roket |

### 1.2 Hazır varlıklar (proje kökünde, `Assets/` altına taşınacak)
`Cubes/`, `Obstacles/`, `SpecialItems/`, `UI/`, `Menu/`, `Levels/` — toplam **75 dosya**
(**65 PNG** + **10 level JSON**). Klasör dağılımı: `Cubes/` 16, `Obstacles/` 27,
`SpecialItems/` 11, `UI/` 10, `Menu/` 1 PNG; `Levels/` 10 JSON.
Tam envanter ve boyutlar: `Docs/SPEC_SOURCE.md` Bölüm C.
**Yeni sanat varlığı üretilmeyecek**; her ihtiyaç mevcut asset'lerden karşılanır.

### 1.3 Level verisi özeti
10 level, hepsi `grid_width` ve `grid_height` bakımından **6..10** aralığında (`[SPEC]` *"The grid can
have a width and height of six to ten cells."*). Doğrulanmış istatistikler:

| Level | W×H | Moves | Vase | Stone | ChaliceBox | Rocket | TNT |
|---|---|---|---|---|---|---|---|
| 1 | 10×7 | 15 | 0 | 20 | 0 | 0 | 0 |
| 2 | 9×8 | 30 | 25 | 0 | 0 | 0 | 0 |
| 3 | 10×8 | 20 | 0 | 0 | 4 | 1 | 1 |
| 4 | 7×8 | 20 | 4 | 14 | 1 | 0 | 0 |
| 5 | 9×9 | 23 | 30 | 0 | 0 | 14 | 1 |
| 6 | 8×9 | 23 | 16 | 0 | 0 | 11 | 3 |
| 7 | 9×8 | 24 | 4 | 12 | 2 | 2 | 1 |
| 8 | 9×7 | 18 | 5 | 23 | 0 | 0 | 4 |
| 9 | 8×9 | 20 | 0 | 0 | 4 | 1 | 1 |
| 10 | 10×8 | 10 | 0 | 27 | 0 | 12 | 0 |

Her level'da `grid` dizisinin uzunluğu `grid_width * grid_height`'a eşittir (doğrulandı) ve tüm
`cbBL/cbBR/cbTL/cbTR` dörtlüleri geçerli 2×2 bloklar oluşturur (doğrulandı).

### 1.4 Kapsam dışı
Şartnamede geçmeyen her şey. Özellikle: sunucu/ağ, analytics, reklam, IAP, kayıt/giriş,
çoklu dil, platform build'i (Editor'de oynanabilir olması yeterli — `[SPEC]` *"The game must be
playable on Unity Editor."*).

---

## 2. Unity Proje Kurulumu

### 2.1 Sürüm ve şablon

- `[SPEC]` Editör sürümü **Unity 6000.3.10f1** olacak. Kaynak: "Unity 6000.3.10f1 and C# should be used in the implementation with Unity's built-in renderer."
- `[SPEC]` Render pipeline **built-in** olacak. URP ve HDRP **kullanılmayacak**. Aynı cümle: "with Unity's built-in renderer".
- `[IMPL]` Proje oluşturma adımları:
  1. Unity Hub → **Installs** → 6000.3.10f1 kurulu değilse ekle (modüller: iOS Build Support ve Android Build Support opsiyoneldir; teslim Editör'de oynanabilirlik olduğu için zorunlu değil).
  2. Unity Hub → **New project** → sürüm listesinden `6000.3.10f1` seç.
  3. Şablon: **2D (Built-In Render Pipeline)**. Bu şablon `com.unity.render-pipelines.universal` paketini **kurmaz**; doğru olan budur.
  4. `[IMPL]` Eğer Hub yalnızca "Universal 2D" gösteriyorsa: **3D (Built-In Render Pipeline)** şablonunu seç, sonra `Edit > Project Settings > Editor > Default Behavior Mode = 2D` yap. URP şablonunu seçip sonradan sökme yoluna **girme**.
  5. Project name: `BlastGame`.
- `[IMPL]` Doğrulama: `Edit > Project Settings > Graphics > Default Render Pipeline` alanı **None** olmalı. Doluysa built-in değildir.
- `[IMPL]` Doğrulama: `Window > Package Manager > In Project` listesinde `Universal RP` **bulunmamalı**.

### 2.2 Player Settings — yönlendirme ve çözünürlük

`Edit > Project Settings > Player`:

- `[SPEC]` "The game should support portrait (9:16) orientation."
- **Resolution and Presentation** (Android/iOS sekmeleri ve Standalone için ayrı ayrı kontrol et):
  - `Default Orientation` = **Portrait**
  - `Allowed Orientations for Auto Rotation` altındaki dört kutunun **hepsi kapalı** (Default Orientation = Portrait seçilince bu grup zaten devre dışı kalır; Auto Rotation seçili kalmışsa Portrait'e çevir).
  - Standalone sekmesi: `Fullscreen Mode` = **Windowed**, `Default Screen Width` = **1080**, `Default Screen Height` = **1920**, `Resizable Window` = kapalı.
  - `[IMPL]` 1080x1920 referans çözünürlüktür; tüm UI ölçüleri bu koordinat sisteminde verilir (9:16 = 0.5625 en-boy oranı).
- **Other Settings**:
  - `Color Space` = **Gamma**. `[IMPL]` Gerekçe: tüm sprite'lar sRGB olarak boyanmış 2D varlıklar; built-in pipeline + Gamma, kaynak PNG renklerini birebir ekrana verir. Linear'a geçmek küpleri ve mor HUD'ı soluklaştırır ve hiçbir observable kuralı iyileştirmez.
  - `Active Input Handling` = **Input Manager (Old)**. `[IMPL]` Gerekçe: dokunma/tık okuması `Input.GetMouseButtonDown(0)` + `Camera.ScreenToWorldPoint` ile yapılacak, uGUI da eski `StandaloneInputModule` ile çalışacak. Yeni Input System paketi bu oyunda hiçbir ek kabiliyet sağlamıyor.
  - `Api Compatibility Level` = **.NET Standard 2.1**
  - `Scripting Backend` = Mono (Editör teslimi için yeterli)
  - `Scripting Define Symbols` = boş bırak (DOTween kurulursa `BLASTGAME_DOTWEEN` eklenecek — bkz. 2.6).
- **Splash Image**: `Show Splash Screen` kapatılabilir `[FREE]`.

### 2.3 Quality Settings

`Edit > Project Settings > Quality`:

- `[IMPL]` Tek bir kalite seviyesi yeterli. Varsayılan seviyede:
  - `Anti Aliasing` = **Disabled** (sprite tabanlı 2D; MSAA kazanç sağlamaz)
  - `Anisotropic Textures` = **Disabled**
  - `Texture Quality` = **Full Res**
  - `VSync Count` = **Every V Blank**
  - `Shadows` = **Disable Shadows**, `Realtime Reflection Probes` = kapalı
- `[IMPL]` `GameManager.Awake()` içinde `Application.targetFrameRate = 60;` ve `QualitySettings.vSyncCount = 1;` ayarlanır (düşüş/patlama animasyonlarının kare hızından bağımsız olması için tween'ler `Time.deltaTime` tabanlıdır, ama sabit 60 fps hedefi görsel tutarlılığı artırır).

### 2.4 Game view — 9:16 aspect

- `[IMPL]` Game view üst barındaki **Aspect** açılır listesi → **+** → şu kaydı ekle:
  - Label: `Portrait 1080x1920`
  - Type: **Fixed Resolution**
  - Width: `1080`, Height: `1920`
- `[IMPL]` **Bu adım elle yapılmaz — `EditorTools/GameViewSizeSetup.cs` otomatikleştirir.**
  Sınıf `[InitializeOnLoad]`'dur: proje her açıldığında kaydın var olduğunu garantiler ve oturum
  başına bir kez Game view'ı ona geçirir. Menüden de tetiklenebilir:
  **`BlastGame > Setup > 3) Game View 1080x1920`**.
  Unity bu listeyi **projede değil kullanıcı tercihlerinde** tutar
  (`~/Library/Preferences/Unity/Editor-5.x/GameViewSizes.asset`), yani repoya commit'lenemez —
  `[InitializeOnLoad]` tam olarak bu yüzden gereklidir, projeyi klonlayan herkeste kayıt ilk
  açılışta kendiliğinden oluşur. Liste `UnityEditor.GameViewSizes` üzerinden **reflection** ile
  yönetilir (public API yok); her adım ayrı korunur, API değişirse araç sessizce devre dışı kalır
  ve oyunu asla kırmaz. Mükerrer kayıt eklenmemesi için eşleşme önce etikete, bulunamazsa
  **1080x1920 ölçüsüne** bakar.
- `[IMPL]` Geliştirme boyunca Game view daima bu kayıtta bırakılır. Ek olarak `Portrait 9:16` (Type: Aspect Ratio, 9:16) kaydı da eklenir; kamera/board sığdırma matematiği (Bölüm 7) her iki modda da doğrulanır.
- `[IMPL]` `Free Aspect` ile test etme; board ölçekleme formülü ekran en-boy oranına bağlıdır ve serbest oranda yanıltıcı sonuç verir.

### 2.5 Paketler

`Window > Package Manager`:

| Paket | Durum | Gerekçe |
|---|---|---|
| `com.unity.ugui` (Unity UI + TextMeshPro) | **Gerekli** | Canvas, Button, Image, TextMeshProUGUI |
| TMP Essential Resources | **Gerekli** | `Window > TextMeshPro > Import TMP Essential Resources` bir kez çalıştırılır |
| `com.unity.inputsystem` | **Kaldır** | Eski Input Manager kullanılıyor |
| `com.unity.visualscripting` | **Kaldır** | Kullanılmıyor, derleme süresini uzatıyor |
| `com.unity.timeline` | **Kaldır** | Animasyonlar kodla yapılıyor |
| `com.unity.ai.navigation` | **Kaldır** | Kullanılmıyor |
| `com.unity.multiplayer.center` | **Kaldır** | Kullanılmıyor |
| `com.unity.collab-proxy` (Version Control) | **Kaldır** | Teslim özel GitHub repo ile |
| `com.unity.test-framework` | **Kalabilir** | Zorunlu değil |
| `com.unity.render-pipelines.*` | **Bulunmamalı** | `[SPEC]` built-in renderer |

- `[IMPL]` TMP font asset: `Window > TextMeshPro > Font Asset Creator` ile kalın (Bold/Black) bir sans-serif TTF'ten `Assets/_Project/Art/UI/Fonts/BlastGame_SDF.asset` üretilir. Atlas: 1024x1024, Render Mode: **SDFAA**, Padding: 9, Character Set: `ASCII`. `[IMG]` `p1_level_1_button.png` ve `p1_all_levels_finished.png`: yazı kalın, beyaz-krem, koyu konturlu ve gölgeli — bu ancak SDF font + outline/underlay material ile elde edilir.

### 2.6 Assembly Definition yapısı

`[IMPL]` İki asmdef kullanılır. Editor kodunun runtime'a sızmaması ve build'e girmemesi için zorunludur.

**`Assets/_Project/Scripts/BlastGame.Runtime.asmdef`**

```json
{
    "name": "BlastGame.Runtime",
    "rootNamespace": "BlastGame",
    "references": [ "Unity.TextMeshPro", "UnityEngine.UI" ],
    "includePlatforms": [],
    "excludePlatforms": [],
    "allowUnsafeCode": false,
    "overrideReferences": false,
    "autoReferenced": true,
    "noEngineReferences": false
}
```

**`Assets/_Project/Scripts/EditorTools/BlastGame.Editor.asmdef`**

```json
{
    "name": "BlastGame.Editor",
    "rootNamespace": "BlastGame.EditorTools",
    "references": [ "BlastGame.Runtime" ],
    "includePlatforms": [ "Editor" ],
    "excludePlatforms": [],
    "autoReferenced": true,
    "noEngineReferences": false
}
```

- `[IMPL]` `EditorTools/` klasörü `Scripts/` altındadır ama kendi asmdef'i olduğu için içindeki dosyalar `BlastGame.Runtime`'a **dahil değildir**.
- `[IMPL]` `BlastGame.Editor`, `BlastGame.Runtime`'ı referans alır (ters yönde asla).

### 2.7 DOTween — opsiyonel kurulum ve `ITweenRunner` soyutlaması

- `[SPEC]` "You can use third-party tween libraries for animations." — izinli, zorunlu değil.
- `[SPEC]` "You shouldn't use third-party dependency injection libraries like Zenject." — Zenject/VContainer/Extenject **yasak**.
- `[IMPL]` Proje, DOTween **kurulu olmadan da eksiksiz derlenip oynanır**. Tüm animasyon çağrıları `ITweenRunner` arayüzünden geçer; varsayılan implementasyon `CoroutineTweenRunner` üçüncü parti bağımlılığı olmayan saf coroutine + lerp'tir.

DOTween kurulumu (isteğe bağlı):
1. `Window > Asset Store` → tarayıcıda **DOTween (HOTween v2)** → *Add to My Assets*.
2. Package Manager → **My Assets** → DOTween → *Download* → *Import*.
3. `Tools > Demigiant > DOTween Utility Panel` → **Setup DOTween...** → **Create ASMDEF** kutusunu işaretle → Apply. Bu `DOTween` adında bir assembly üretir.
4. `BlastGame.Runtime.asmdef` → Inspector → `Assembly Definition References` listesine **DOTween** ekle.
5. `Edit > Project Settings > Player > Other Settings > Scripting Define Symbols` alanına `BLASTGAME_DOTWEEN` ekle.

> **TEK DOĞRU KAYNAK — `ITweenRunner` ailesi.**
> `Ease`, `ITweenHandle`, `ITweenRunner`, `EaseEvaluator`, `CoroutineTweenRunner`, `DotweenRunner`
> ve `TweenRunnerFactory` tiplerinin **tam kodu Bölüm 20.2'dedir** ve namespace'leri
> `BlastGame.Vfx`'tir. Dosyalar `Assets/_Project/Scripts/Vfx/` altındadır. Bu bölüm yalnızca
> **kurulum** adımlarını verir; tip tanımı burada tekrarlanmaz (çift tanım = derleme hatası).
> `TweenRunnerFactory.Create(GameObject host)` bir `MonoBehaviour` runner'ı `host` üzerine ekler;
> `GameManager.Awake()` bunu bir kez çağırır ve örneği tüm sistemlere `Initialize(...)` ile dağıtır.

- `[IMPL]` Kural: hiçbir sınıf `DG.Tweening` veya `StartCoroutine(...)` ile doğrudan animasyon yazmaz; hepsi `ITweenRunner` üzerinden gider. Runner örneği `LevelSession.Initialize(...)` sırasında bir kez `TweenRunnerFactory.Create()` ile üretilir ve alt sistemlere `Initialize(...)` ile geçirilir.

---

## 3. Asset İçe Aktarma ve Klasör Haritası

### 3.1 Taşıma haritası

`[IMPL]` Proje kökündeki klasörler Finder/terminal ile Unity projesinin `Assets/` ağacına **kopyalanır** (Unity kapalıyken kopyala, sonra Unity'yi aç ki `.meta` dosyaları bir kerede üretilsin).

| Kaynak (proje kökü) | Hedef (Unity) |
|---|---|
| `Cubes/` | `Assets/_Project/Art/Cubes/` |
| `Obstacles/` | `Assets/_Project/Art/Obstacles/` |
| `SpecialItems/` | `Assets/_Project/Art/SpecialItems/` |
| `UI/` | `Assets/_Project/Art/UI/` |
| `Menu/` | `Assets/_Project/Art/Menu/` |
| `Levels/level_01.json … level_10.json` | `Assets/_Project/Resources/Levels/` |

- `[IMPL]` Kopyalama sırasında tüm `.DS_Store` dosyaları silinir (`find Assets -name '.DS_Store' -delete`). Unity bunları içe aktarmaz ama repo kirliliği yaratır.
- `[SPEC]` "All 10 levels should be included in the project to make them available to users for the initial launch." — 10 JSON dosyasının **hepsi** `Resources/Levels/` altında olacak; `Resources` klasörü Unity tarafından build'e otomatik dahil edilir.
- `[IMPL]` JSON dosyaları `.json` uzantısıyla `Resources` altında `TextAsset` olarak içe aktarılır; ek bir import ayarı gerekmez. Yeniden adlandırma yapılmaz (`level_01` … `level_10`, iki haneli sıfır dolgulu).

### 3.2 Tüm sprite'lar için ortak import ayarları

`[IMPL]` Aşağıdakiler `Art/` altındaki **her** PNG için geçerlidir (Inspector → Texture Import Settings):

| Alan | Değer |
|---|---|
| `Texture Type` | **Sprite (2D and UI)** |
| `Sprite Mode` | **Single** |
| `Generate Physics Shape` | **KAPALI** (fizik kullanılmıyor; `[SPEC]` "Fall mechanics and animations should be implemented by coding, not Physics") |
| `Mesh Type` | **Full Rect** |
| `Extrude Edges` | 1 |
| `sRGB (Color Texture)` | Açık |
| `Alpha Source` | Input Texture Alpha |
| `Alpha Is Transparency` | **Açık** |
| `Wrap Mode` | Clamp |
| `Filter Mode` | **Bilinear** |
| `Aniso Level` | 0 |
| `Read/Write` | Kapalı |
| `Generate Mip Maps` | **Kapalı** (ortografik 2D, ölçek ~1:1) |
| `Use Crunch Compression` | Kapalı |

`[IMPL]` `Mesh Type = Full Rect` zorunludur: `Tight` mesh, 9-slice (`SpriteDrawMode.Sliced`) ve `Image.Type = Sliced` ile birlikte çalışmaz ve şeffaf kenarlı sprite'larda kırpma hatası üretir.

### 3.3 Pixels Per Unit stratejisi

`[IMPL]` **Hücre adımı (cell pitch) = 1 dünya birimi** olacak. Bunun için her sprite'ın PPU'su, o sprite'ın *bir hücre genişliğine karşılık gelen piksel sayısına* eşitlenir:

| Sprite grubu | Native px | PPU | Sonuç (dünya birimi) |
|---|---|---|---|
| Küpler (`DefaultState/*.png`), `vase_01/02`, `stone` | 142x162 | **142** | 1.000 x 1.141 |
| İpucu küpleri (`RocketState/*`, `TntState/*`) | 140x160 | **140** | 1.000 x 1.143 |
| Roketler ve roket parçaları | 140x140 | **140** | 1.000 x 1.000 |
| `TNT.png` | 142x142 | **142** | 1.000 x 1.000 |
| `ChaliceBoxBg.png`, `ChaliceBoxDoors.png` | 300x300 | **150** | **2.000 x 2.000** (= 2x2 hücre) |
| `Chalice.png` | 77x90 | **142** | 0.542 x 0.634 |
| `grid_background.png` | 66x66 | **142** | 9-slice ile WxH'ye esnetilir |
| Tüm partikül sprite'ları | çeşitli | **142** | dünya ölçeğiyle tutarlı |
| Tüm UI sprite'ları (`UI/`, `Menu/`) | çeşitli | **100** | Canvas referans PPU'su ile 1:1 |

- `[IMPL]` UI sprite'larının PPU'su **100** olmalıdır çünkü `CanvasScaler.referencePixelsPerUnit` varsayılanı 100'dür; `Image.Type = Sliced` border kalınlıkları `border_px * (canvasRefPPU / spritePPU)` ile ölçeklenir. 100/100 = 1 → border değerleri UI pikseliyle birebir eşleşir.
- `[IMPL]` `ChaliceBox` için PPU 150 seçildi ki 300 px tam **2.000** birim olsun. 142 kullanılsaydı 2.113 birim çıkar, kutu 2x2 hücreyi 5.6% taşardı ve `Transform.localScale` ile düzeltme gerekirdi — bu istenmiyor.
- `[SPEC]` ChaliceBox'ın 2x2 olması: "It is a 2x2 item and it does not fall down to empty cells."

### 3.4 Pivot değerleri

| Sprite | Pivot | Gerekçe |
|---|---|---|
| Küpler, `vase_01/02`, `stone` (142x162) | **Center (0.5, 0.5)** | `[IMPL]` Aşağıda açıklanıyor |
| İpucu küpleri (140x160) | Center | Varsayılan küple aynı hizada dursun |
| `TNT.png`, roketler, roket parçaları | Center | Hücre merkezine oturur |
| `ChaliceBoxBg`, `ChaliceBoxDoors` | Center | 2x2 bloğun merkezine oturur |
| `Chalice.png` | **Bottom (0.5, 0.0)** | Raf çizgisine oturtularak dizilecek |
| `grid_background.png` | Center | Sliced SpriteRenderer merkezden büyür |
| Partiküller | Center | Parçacık sistemi merkezden yayar |
| Tüm UI sprite'ları | Center | RectTransform ile konumlanır |

`[IMPL]` **142x162 sprite'ların pivot analizi.** Sprite tam bir 142x162 yuvarlatılmış dikdörtgendir (alfa 1..140 x 1..160); 142x142'lik bir yüz + 20 px ek katman değildir. Hücre adımı genişlikten (142 px = 1 birim) alındığı için sprite dikeyde 1.141 birim yer kaplar; yani ardışık iki satır **0.141 birim üst üste biner**. Bölüm 7'deki sıralama kuralı gereği alt satır üst satırın önünde çizildiğinden, her küpün *görünen bandı daima sprite'ın 142 px'lik bir dilimi* olur — pivot bu dilimin hücreye göre nereye oturacağını belirler:

- Pivot (0.5, 0.4383) (= alt 142 px karenin merkezi, fazlalık tamamen yukarı taşar): görünen dilim hücrenin 0.141 birim yukarısına kayar, küpün koyu alt pahı tamamen alttaki küpün altında kalır.
- **Pivot (0.5, 0.5) (seçilen):** fazlalık yukarı ve aşağı 0.0707'şer birim bölüşülür; görünen dilim hücreye göre yalnızca 0.0707 birim yukarıda kalır ve küpün koyu alt pahı yarıya kadar görünür.
- `[IMG]` `p3_board_with_all_items.png` (ölçüm: hücre adımı 45.0 px, board iç kenarı x=42..448, y=291..748): sütunlar arasında board'un siyah zemini görünüyor, **satırlar arasında görünmüyor** (küpler dikeyde bindirmiş) ve her küpün koyu alt pahı seçilebiliyor. Bu davranışı veren pivot **Center**'dır.

`[IMPL]` Board çerçevesi board'un dışına 0.15 birim taşırılır (Bölüm 7, `FramePadding`), bu da en üst satırın 0.0707 birimlik taşmasını çerçevenin siyah alanı içinde tutar.

### 3.5 9-slice gereken sprite'lar ve border değerleri

`[IMPL]` Border değerleri `Sprite Editor` (Sprite Mode = Single iken açılır) içindeki **Border L/B/R/T** alanlarına girilir. Değerler ölçülerek belirlendi; her biri, sprite'ın esnetilmemesi gereken kenar süslemesini tam kapsar.

| Sprite | Boyut | Border (L, B, R, T) | Neden gerekli |
|---|---|---|---|
| `UI/Gameplay/grid_background.png` | 66x66 | **16, 16, 16, 16** | `[IMG]` Sprite yapısı: 1..5 px yumuşak gölge, 6..13 px altın kenarlık, 14..51 px siyah dolgu, 52..58 altın, 59..64 gölge. 16 px border altın+gölgeyi tam kapsar, ortada 34 px esneyen siyah kalır. Board her seviyede farklı WxH (6..10) olduğu için tek sprite'ın esnemesi zorunludur. |
| `UI/Menu/button.png` | 83x267 | **50, 60, 0, 60** | `[IMG]` Sprite butonun **sol yarısıdır**: sol kenarda koyu kontur + yuvarlak pah (x 2..47), sağ kenar düz kesim (x=82'ye kadar düz dolgu). Dikey pahlar y 2..56 ve y 210..264. Sağ border 0'dır çünkü sağ kenar zaten düz. Buton genişliği ekrana göre değiştiği için yatay esneme şart. |
| `UI/Menu/button_frame.png` | 83x295 | **64, 64, 0, 64** | `[IMG]` Aynı yapı, daha kalın altın çerçeve: sol pah x 2..58, dikey pahlar y 2..58 ve y 240..292. |
| `UI/Gameplay/Popup/popup_base.png` | 1193x1594 | **120, 120, 120, 120** | `[IMG]` Köşe yarıçapı ~100 px (y=100'de alfa x=0'a ulaşıyor), altın çerçeve kalınlığı ~34 px. 120 px border köşeyi + çerçeveyi kapsar; popup içeriği (fail popup) farklı yükseklikte olabildiği için dikey esneme gerekir. |
| `UI/Gameplay/Popup/popup_ribbon.png` | 962x327 | **150, 0, 150, 0** | `[IMG]` Kurdelenin iki ucu (x<85 ve x>874 bölgelerinde) kırlangıç kuyruğu biçiminde daralıyor; ortadaki düz mor bant esnetilmeli, uçlar korunmalı. Dikeyde esneme istenmediği için üst/alt border 0 ve yükseklik native oranında bırakılır. |
| `UI/Gameplay/Top/top_ui.png` | 1125x650 | **360, 0, 360, 0** | `[IMG]` Sprite'ın içinde iki krem panel **gömülü** (sol panel x≈38..315, sağ panel x≈810..1090; sekmeler x≈18..345 ve x≈780..1110). Yalnızca **ortadaki düz mor alan** esnetilebilir. L=R=360 bu iki bloğu korur, ortada 405 px esneme payı bırakır. Böylece HUD her ekran genişliğinde tam ekranı kaplar, paneller bozulmaz. |

- `[IMPL]` `button.png` ve `button_frame.png` yalnızca sol yarıdır; tam buton **iki ayna parça** ile kurulur (Bölüm 6.4). Sağ parçanın `RectTransform.localScale = (-1, 1, 1)`.
- `[IMPL]` `grid_background.png` bir **SpriteRenderer** ile dünya uzayında kullanılır: `drawMode = SpriteDrawMode.Sliced`, `size = (W + 0.30, H + 0.30)`. PPU 142'de 16 px border = 0.1127 birim; iki kenar toplamı 0.225 birim < en küçük board (6x6 → 6.3 birim) olduğu için sıkışma olmaz.
- `[IMPL]` `top_ui.png`, `popup_base.png` ve `popup_ribbon.png` **UI Image** ile kullanılır: `Image.Type = Sliced`, `Fill Center = açık`, `Pixels Per Unit Multiplier = 1`.

### 3.6 Özel dosyalar

- `[SPEC]` `Menu/background.png` (1736x2893) — "The background of the MainScene should be an area image."
  - `Max Size` = **4096** (2048'de 1736x2893 küçültülür ve manzara bulanıklaşır)
  - `Compression` = **Normal Quality**, `Format` = Auto, Crunch kapalı
  - `Alpha Is Transparency` = kapalı (opak arka plan)
  - PPU = 100 (UI Image olarak kullanılıyor)
  - `[IMG]` `p1_level_1_button.png` ve `p1_all_levels_finished.png` ile birebir aynı görsel; `[IMG]` `p3_board_with_all_items.png`'de LevelScene arka planı da bu görseldir.
- `[IMPL]` **Partikül sprite'ları** (`Cubes/Particles/*`, `Obstacles/*/Particles/*`, `SpecialItems/*/Particles/*`, `UI/Gameplay/Celebration/Particles/*`):
  - Texture Type yine **Sprite (2D and UI)** kalır; Unity'nin Particle System'i sprite'ın texture'ını materyal üzerinden kullanabilir.
  - Her partikül grubu için `Assets/_Project/Art/.../Materials/` altında bir materyal üretilir:
    - Normal (alpha blend) partiküller: `Shader = Particles/Standard Unlit`, `Rendering Mode = Fade`, `Color Mode = Multiply`.
    - `UI/Gameplay/Celebration/Particles/additive_particle_star.png`: `Rendering Mode = Additive`. `[IMG]` `p1_win_celebration.png`: küçük yıldızlar üst üste bindiğinde parlaklık toplanıyor, bu ancak additive blend ile olur.
  - Particle System `Renderer` modülünde `Sorting Layer = Default`, `Order in Layer = 1000` (Bölüm 7.6 sıralama tablosu).
  - `Generate Mip Maps` = kapalı, `Max Size` = 512.
- `[IMPL]` `UI/Gameplay/Top/goal_check.png` (47x43) ve `UI/Gameplay/Popup/close_button.png` (197x197): 9-slice yok, `Max Size` 256, PPU 100.
- `[IMPL]` `UI/Gameplay/Celebration/star.png` (223x210): 9-slice yok, PPU 100, `Max Size` 256.

### 3.7 Sıkıştırma ve Max Size tablosu (tam liste)

`[IMPL]` "Compression = None" seçilen sprite'lar, 9-slice ile büyük ölçekte esnetildiği veya geniş düz renk alanları içerdiği için blok artefaktı gösterir; teslim Editör'de oynanacağı için boyut kısıtı yoktur.

| Dosya | Max Size | Compression | 9-slice | Kullanıldığı yer |
|---|---|---|---|---|
| `Art/Cubes/DefaultState/{red,green,blue,yellow}.png` | 256 | Normal | — | `CubeItem` varsayılan görünüm |
| `Art/Cubes/RocketState/{...}_rocket.png` | 256 | Normal | — | Roket ipucu (`HintService`) |
| `Art/Cubes/TntState/{...}_tnt.png` | 256 | Normal | — | TNT ipucu (`HintService`) |
| `Art/Cubes/Particles/particle_{...}.png` | 512 | Normal | — | Küp patlama partikülü |
| `Art/Obstacles/Vase/vase_01.png` | 256 | Normal | — | Vazo, hasarsız (health 2) |
| `Art/Obstacles/Vase/vase_02.png` | 256 | Normal | — | Vazo, çatlak (health 1) |
| `Art/Obstacles/Vase/Particles/particle_vase_0{1,2,3}.png` | 512 | Normal | — | Vazo kırılma partikülü |
| `Art/Obstacles/Stone/stone.png` | 256 | Normal | — | Taş engel |
| `Art/Obstacles/Stone/Particles/particle_stone_0{1,2,3}.png` | 256 | Normal | — | Taş kırılma partikülü |
| `Art/Obstacles/ChaliceBox/ChaliceBoxBg.png` | 512 | Normal | — | 2x2 dolap gövdesi |
| `Art/Obstacles/ChaliceBox/ChaliceBoxDoors.png` | 512 | Normal | — | Door phase kapağı |
| `Art/Obstacles/ChaliceBox/Chalice.png` | 128 | Normal | — | Toplanan kadeh ikonu |
| `Art/Obstacles/ChaliceBox/Particles/BaseParticles/*.png` | 256 | Normal | — | Dolap kırılma partikülü |
| `Art/Obstacles/ChaliceBox/Particles/DoorParticles/*.png` | 256 | Normal | — | Kapı kırılma partikülü |
| `Art/SpecialItems/TNT/TNT.png` | 256 | Normal | — | TNT özel item |
| `Art/SpecialItems/TNT/Particles/particle_tnt_0{1,2}.png` | 512 | Normal | — | TNT patlaması |
| `Art/SpecialItems/Rocket/horizontal_rocket.png` | 256 | Normal | — | Yatay roket |
| `Art/SpecialItems/Rocket/vertical_rocket.png` | 256 | Normal | — | Dikey roket |
| `Art/SpecialItems/Rocket/horizontal_rocket_part_{left,right}.png` | 256 | Normal | — | Roket yarımları (zıt yönde uçar) |
| `Art/SpecialItems/Rocket/vertical_rocket_part_{top,bottom}.png` | 256 | Normal | — | Roket yarımları |
| `Art/SpecialItems/Rocket/Particles/particle_smoke.png` | 256 | Normal | — | Roket izi dumanı |
| `Art/SpecialItems/Rocket/Particles/particle_star.png` | 128 | Normal | — | Roket izi yıldızı |
| `Art/UI/Gameplay/grid_background.png` | 128 | **None** | **16,16,16,16** | `BoardView` board zemini |
| `Art/UI/Gameplay/Top/top_ui.png` | 2048 | **None** | **360,0,360,0** | `TopBarView` HUD bandı |
| `Art/UI/Gameplay/Top/goal_check.png` | 256 | Normal | — | Tamamlanan hedef tiki |
| `Art/UI/Gameplay/Popup/popup_base.png` | 2048 | **None** | **120,120,120,120** | `FailPopupView` gövdesi |
| `Art/UI/Gameplay/Popup/popup_ribbon.png` | 1024 | **None** | **150,0,150,0** | Popup başlık kurdelesi |
| `Art/UI/Gameplay/Popup/close_button.png` | 256 | Normal | — | Popup kapatma butonu |
| `Art/UI/Gameplay/Celebration/star.png` | 256 | Normal | — | Kazanma yıldızı |
| `Art/UI/Gameplay/Celebration/Particles/additive_particle_star.png` | 128 | Normal | — | Kutlama partikülü (additive) |
| `Art/UI/Menu/button.png` | 512 | **None** | **50,60,0,60** | `LevelButtonView` gövdesi |
| `Art/UI/Menu/button_frame.png` | 512 | **None** | **64,64,0,64** | `LevelButtonView` çerçevesi |
| `Art/Menu/background.png` | **4096** | Normal | — | MainScene ve LevelScene arka planı |

### 3.8 `ItemSpriteLibrary` — tek sprite kaynağı

`[IMPL]` Projede hiçbir sınıf sprite'ı `Resources.Load` ile veya prefab üzerinde dağınık `[SerializeField] Sprite` alanlarıyla almaz. **Tüm** sprite referansları tek bir ScriptableObject'te toplanır: `Assets/_Project/Settings/ItemSpriteLibrary.asset`. Sonraki bölümler sprite'a ihtiyaç duyduğunda bu sınıfın alanlarına isimle atıf yapar.

`[IMPL]` `CubeColor` ve `CubeVisualState` enum'ları `BlastGame.Items` namespace'indedir
(tam tanım: Bölüm 8.7); burada yalnızca kullanılırlar.

```csharp
using UnityEngine;
using BlastGame.Items;

namespace BlastGame.Config
{
    [CreateAssetMenu(menuName = "BlastGame/Item Sprite Library", fileName = "ItemSpriteLibrary")]
    public sealed class ItemSpriteLibrary : ScriptableObject
    {
        [Header("Global")]
        [SerializeField] private float _pixelsPerUnit = 100f;

        [Header("Cubes — DefaultState (index: Red, Green, Blue, Yellow)")]
        [SerializeField] private Sprite[] _cubeDefault = new Sprite[4];
        [Header("Cubes — RocketState (rocket hint)")]
        [SerializeField] private Sprite[] _cubeRocketHint = new Sprite[4];
        [Header("Cubes — TntState (tnt hint)")]
        [SerializeField] private Sprite[] _cubeTntHint = new Sprite[4];
        [Header("Cubes — Particles")]
        [SerializeField] private Sprite[] _cubeParticle = new Sprite[4];

        [Header("Vase")]
        [SerializeField] private Sprite _vaseIntact;                 // vase_01.png  (health 2)
        [SerializeField] private Sprite _vaseCracked;                // vase_02.png  (health 1)
        [SerializeField] private Sprite[] _vaseParticles = new Sprite[3];

        [Header("Stone")]
        [SerializeField] private Sprite _stone;                      // stone.png
        [SerializeField] private Sprite[] _stoneParticles = new Sprite[3];

        [Header("Chalice Box")]
        [SerializeField] private Sprite _chaliceBoxBackground;       // ChaliceBoxBg.png (300x300)
        [SerializeField] private Sprite _chaliceBoxDoors;            // ChaliceBoxDoors.png
        [SerializeField] private Sprite _chalice;                    // Chalice.png
        [SerializeField] private Sprite[] _chaliceBoxBodyParticles = new Sprite[5];
        [SerializeField] private Sprite[] _chaliceBoxDoorParticles = new Sprite[10];

        [Header("Special Items")]
        [SerializeField] private Sprite _tnt;                        // TNT.png
        [SerializeField] private Sprite[] _tntParticles = new Sprite[2];
        [SerializeField] private Sprite _horizontalRocket;           // horizontal_rocket.png
        [SerializeField] private Sprite _verticalRocket;             // vertical_rocket.png
        [SerializeField] private Sprite _rocketPartLeft;             // horizontal_rocket_part_left.png
        [SerializeField] private Sprite _rocketPartRight;            // horizontal_rocket_part_right.png
        [SerializeField] private Sprite _rocketPartTop;              // vertical_rocket_part_top.png
        [SerializeField] private Sprite _rocketPartBottom;           // vertical_rocket_part_bottom.png
        [SerializeField] private Sprite _rocketSmokeParticle;        // particle_smoke.png
        [SerializeField] private Sprite _rocketStarParticle;         // particle_star.png

        [Header("Board & HUD")]
        [SerializeField] private Sprite _gridBackground;             // grid_background.png
        [SerializeField] private Sprite _topUi;                      // top_ui.png
        [SerializeField] private Sprite _goalCheck;                  // goal_check.png

        [Header("Popup")]
        [SerializeField] private Sprite _popupBase;                  // popup_base.png
        [SerializeField] private Sprite _popupRibbon;                // popup_ribbon.png
        [SerializeField] private Sprite _popupCloseButton;           // close_button.png

        [Header("Celebration")]
        [SerializeField] private Sprite _celebrationStar;            // star.png
        [SerializeField] private Sprite _celebrationStarParticle;    // additive_particle_star.png

        [Header("Menu")]
        [SerializeField] private Sprite _menuButtonBody;             // UI/Menu/button.png
        [SerializeField] private Sprite _menuButtonFrame;            // UI/Menu/button_frame.png
        [SerializeField] private Sprite _menuBackground;             // Menu/background.png

        public float PixelsPerUnit => _pixelsPerUnit;

        public Sprite CubeDefault(CubeColor color)    => _cubeDefault[(int)color];
        public Sprite CubeRocketHint(CubeColor color) => _cubeRocketHint[(int)color];
        public Sprite CubeTntHint(CubeColor color)    => _cubeTntHint[(int)color];
        public Sprite CubeParticle(CubeColor color)   => _cubeParticle[(int)color];

        /// <summary>
        /// Küpün görsel durumuna göre doğru sprite'ı verir — `CubeItem.SetVisualState` ve
        /// `HintService` bunu kullanır (Bölüm 8.7 / 10.4).
        /// [SPEC] "Cube groups should display a special item logo as a hint on them if they are
        /// eligible to create one."
        /// </summary>
        public Sprite GetCubeSprite(CubeColor color, CubeVisualState state)
        {
            switch (state)
            {
                case CubeVisualState.RocketHint: return CubeRocketHint(color);
                case CubeVisualState.TntHint:    return CubeTntHint(color);
                default:                         return CubeDefault(color);
            }
        }

        public Sprite VaseIntact => _vaseIntact;
        public Sprite VaseCracked => _vaseCracked;
        public Sprite[] VaseParticles => _vaseParticles;

        public Sprite Stone => _stone;
        public Sprite[] StoneParticles => _stoneParticles;

        public Sprite ChaliceBoxBackground => _chaliceBoxBackground;
        public Sprite ChaliceBoxDoors => _chaliceBoxDoors;
        public Sprite Chalice => _chalice;
        public Sprite[] ChaliceBoxBodyParticles => _chaliceBoxBodyParticles;
        public Sprite[] ChaliceBoxDoorParticles => _chaliceBoxDoorParticles;

        public Sprite Tnt => _tnt;
        public Sprite[] TntParticles => _tntParticles;
        public Sprite HorizontalRocket => _horizontalRocket;
        public Sprite VerticalRocket => _verticalRocket;
        public Sprite RocketPartLeft => _rocketPartLeft;
        public Sprite RocketPartRight => _rocketPartRight;
        public Sprite RocketPartTop => _rocketPartTop;
        public Sprite RocketPartBottom => _rocketPartBottom;
        public Sprite RocketSmokeParticle => _rocketSmokeParticle;
        public Sprite RocketStarParticle => _rocketStarParticle;

        public Sprite GridBackground => _gridBackground;
        public Sprite TopUi => _topUi;
        public Sprite GoalCheck => _goalCheck;

        public Sprite PopupBase => _popupBase;
        public Sprite PopupRibbon => _popupRibbon;
        public Sprite PopupCloseButton => _popupCloseButton;

        public Sprite CelebrationStar => _celebrationStar;
        public Sprite CelebrationStarParticle => _celebrationStarParticle;

        public Sprite MenuButtonBody => _menuButtonBody;
        public Sprite MenuButtonFrame => _menuButtonFrame;
        public Sprite MenuBackground => _menuBackground;
    }
}
```

`[IMPL]` Asset üretimi: `Assets/_Project/Settings/` klasöründe sağ tık → `Create > BlastGame > Item Sprite Library` → dosya adı `ItemSpriteLibrary`. Dizi alanları sırasıyla doldurulur:

| Alan | Atanacak dosyalar (sıra önemli) |
|---|---|
| `_pixelsPerUnit` | `100` (Bölüm 3.2 import ayarıyla aynı değer) |
| `_cubeDefault[0..3]` | `red.png`, `green.png`, `blue.png`, `yellow.png` |
| `_cubeRocketHint[0..3]` | `red_rocket.png`, `green_rocket.png`, `blue_rocket.png`, `yellow_rocket.png` |
| `_cubeTntHint[0..3]` | `red_tnt.png`, `green_tnt.png`, `blue_tnt.png`, `yellow_tnt.png` |
| `_cubeParticle[0..3]` | `particle_red.png`, `particle_green.png`, `particle_blue.png`, `particle_yellow.png` |
| `_vaseParticles[0..2]` | `particle_vase_01/02/03.png` |
| `_stoneParticles[0..2]` | `particle_stone_01/02/03.png` |
| `_chaliceBoxBodyParticles[0..4]` | `chalice_box_particle_01..05.png` |
| `_chaliceBoxDoorParticles[0..9]` | `chalice_box_door_particle_01..10.png` |
| `_tntParticles[0..1]` | `particle_tnt_01.png`, `particle_tnt_02.png` |

`[IMPL]` Dizi sırası `CubeColor` enum sırasına (`Red=0, Green=1, Blue=2, Yellow=3`) **bağlıdır**; enum değiştirilirse asset yeniden doldurulmalıdır.

---

## 4. Mimari Genel Bakış

### 4.1 Katmanlar ve bağımlılık yönü

`[SPEC]` "Your code should follow Object Oriented Programming (OOP) principles such as encapsulation, inheritance, and polymorphism."
`[SPEC]` "The structure should be well-designed to make new additions and changes easily."

```
  Data          LevelData, LevelItemCode, LevelRepository, ProgressService
    │           (saf C#, UnityEngine.Object'e bağımlı değil — yalnızca PlayerPrefs/Resources)
    ▼
  Model         GridPosition, BoardModel
    │           (saf C#; sahne, sprite, kamera bilmez)
    ▼
  Gameplay      LevelSession, MoveExecutor, MatchFinder, BlastResolver, ExplosionResolver,
    │           ComboResolver, SpecialItemFactory, GravitySystem, CubeSpawner,
    │           GoalTracker, HintService, InputRouter
    ▼
  View / UI     BoardView, BoardBuilder, BoardCoordinateMapper, GridItem türevleri,
    │           TopBarView, GoalEntryView, MoveCounterView, FailPopupView,
    │           WinCelebrationView, LevelButtonView, MainSceneController
    ▼
  VFX           VfxService, ParticleBurst, RocketTrailVfx, ScreenShake, FallAnimator,
                ITweenRunner ailesi
```

**Bağımlılık kuralı (tek yön):** ok yönünde referans **serbest**, ters yönde referans **yasak**.

- `Data` hiçbir üst katmanı tanımaz.
- `Model` yalnızca `Data`'yı tanır.
- `Gameplay` `Model` + `Data`'yı tanır; `View`'a **doğrudan** dokunmaz, `event` ve `Initialize(...)` ile verilmiş arayüzler üzerinden konuşur.
- `View/UI` `Gameplay`'in event'lerini dinler; `Gameplay`'e yalnızca `InputRouter` üzerinden girdi verir.
- `VFX` en dışta; kimse `VfxService`'e bağımlı olmadan da oyun mantığı çalışır (VFX yoksa kural değişmez).

`[IMPL]` `Config` katmanı (`GameConfig`, `ItemSpriteLibrary`, `AnimationConfig`) katman dışıdır; salt-okunur veri olarak her katmandan okunabilir, hiçbir şeye yazmaz.

`[IMPL]` **Kuralın iki resmi muafiyeti** (ikisi de bilinçlidir; başka muafiyet YOKTUR):

1. **Kompozisyon kökleri.** `LevelSession` (ve `MainSceneController`) tanımı gereği tüm
   katmanları birbirine bağlar; `LevelSession.cs`'in `using BlastGame.UI;` satırı bu yüzden
   ihlal **değildir** (Bölüm 4.6). Bir kompozisyon kökü katman kuralının dışındadır — nesneleri
   üreten ve bağlayan tek yer odur. `Gameplay`'deki **diğer** hiçbir sınıf `UI`'ı tanımaz.
2. **`FallAnimator` `Vfx` katmanındadır, `Gameplay`'de değil.** İçinde hiçbir oyun kuralı
   yoktur — yalnızca `Time.deltaTime` ile konum/ölçek interpolasyonu yapar. `Gameplay`'de
   bırakılsaydı `CubeItem` ve `SpecialItem` (View katmanı) ondan `Gameplay`'e **ters** bir
   referans vermek zorunda kalırdı. `Vfx` en dışta olduğu için hem `Items` hem `Gameplay`
   ona **ok yönünde** başvurur.

`[IMPL]` Denetim (Bölüm 21): aşağıdaki komut **boş** çıktı vermelidir —
```
grep -rl "^using BlastGame\.Gameplay;" Assets/_Project/Scripts/Items Assets/_Project/Scripts/Board Assets/_Project/Scripts/Data
```

### 4.2 Klasör ağacı (ARCH_CONTRACT ile birebir)

```
Assets/
  _Project/
    Scenes/            MainScene.unity, LevelScene.unity
    Scripts/
      BlastGame.Runtime.asmdef
      Core/            MonoSingleton.cs, GameManager.cs, SceneLoader.cs, ObjectPool.cs
      Data/            LevelData.cs, LevelItemCode.cs, LevelRepository.cs, ProgressService.cs
      Board/           GridPosition.cs, BoardModel.cs, BoardView.cs, BoardBuilder.cs,
                       BoardCoordinateMapper.cs, SortingOffsets.cs
      Items/           GridItem.cs, IDamageable.cs, IFallable.cs, DamageInfo.cs,
                       Cubes/CubeItem.cs, Cubes/CubeColor.cs,
                       Specials/SpecialItem.cs, Specials/RocketItem.cs, Specials/TntItem.cs,
                       Specials/RocketOrientation.cs,
                       Obstacles/ObstacleItem.cs, Obstacles/VaseObstacle.cs,
                       Obstacles/StoneObstacle.cs, Obstacles/ChaliceBoxObstacle.cs,
                       Obstacles/ChaliceBoxView.cs
      Gameplay/        LevelSession.cs, MoveExecutor.cs, MatchFinder.cs, HintService.cs,
                       SpecialItemFactory.cs, ComboResolver.cs, ExplosionResolver.cs,
                       BlastResolver.cs, GravitySystem.cs, CubeSpawner.cs,
                       GoalTracker.cs, InputRouter.cs
      UI/              SafeAreaFitter.cs,
                       MainSceneUI/LevelButtonView.cs, MainSceneUI/MainSceneController.cs,
                       Gameplay/TopBarView.cs, Gameplay/GoalEntryView.cs,
                       Gameplay/MoveCounterView.cs,
                       Popups/FailPopupView.cs, Popups/WinCelebrationView.cs
      Vfx/             VfxService.cs, ParticleBurst.cs, RocketTrailVfx.cs, ScreenShake.cs,
                       FallAnimator.cs,
                       ITweenRunner.cs, CoroutineTweenRunner.cs, DotweenRunner.cs,
                       TweenRunnerFactory.cs
      Config/          GameConfig.cs, ItemSpriteLibrary.cs, AnimationConfig.cs
      EditorTools/     BlastGame.Editor.asmdef, LevelProgressMenu.cs
    Prefabs/           Items/, UI/, Vfx/
    Art/               Cubes/, Obstacles/, SpecialItems/, UI/, Menu/
    Resources/
      Levels/          level_01.json … level_10.json
    Settings/          GameConfig.asset, ItemSpriteLibrary.asset, AnimationConfig.asset
```

`[IMPL]` **Unity dosya kuralı:** her `MonoBehaviour` (ve `ScriptableObject`) **kendi dosyasında**
ve dosya adı sınıf adıyla **birebir aynı** olmalıdır. Enum/struct/plain-C# sınıfları başka bir
dosyaya eklenebilir (ör. `GoalKind` → `ObstacleItem.cs`, `TapKind` → `MoveExecutor.cs`), ama iki
MonoBehaviour asla aynı dosyayı paylaşmaz — paylaşırsa ikincisinin script referansı boş kalır.

`[IMPL]` Namespace kökü `BlastGame`; alt namespace'ler klasörle birebir: `BlastGame.Core`, `.Data`, `.Board`, `.Items`, `.Items.Cubes`, `.Items.Specials`, `.Items.Obstacles`, `.Gameplay`, `.UI`, `.UI.MainSceneUI`, `.UI.Gameplay`, `.UI.Popups`, `.Vfx`, `.Config`, `.EditorTools`.

### 4.3 Sınıf sorumlulukları (tek cümle)

| Sınıf | Sorumluluk |
|---|---|
| `Core/MonoSingleton<T>` | Sahne içi tekil MonoBehaviour altyapısı: `Instance`, kopya koruması, opsiyonel `DontDestroyOnLoad`. |
| `Core/GameManager` | Kalıcı uygulama kökü: `ProgressService` ve `LevelRepository` örneklerini tutar, sahne geçişlerini tetikler. |
| `Core/SceneLoader` | `MainScene`/`LevelScene` arasında asenkron sahne yükleme ve fade perdesi. |
| `Core/ObjectPool<T>` | Sık üretilip yok edilen `Component`'ler (küpler, partikül yayınları, roket parçaları) için havuz. |
| `Vfx/ITweenRunner` | Animasyon çağrılarının tek arayüzü; DOTween varlığından bağımsız (Bölüm 20.2). |
| `Vfx/CoroutineTweenRunner` | `ITweenRunner`'ın üçüncü parti bağımsız coroutine implementasyonu. |
| `Vfx/DotweenRunner` | `BLASTGAME_DOTWEEN` tanımlıysa devreye giren DOTween implementasyonu. |
| `Vfx/TweenRunnerFactory` | Derleme sembolüne göre doğru `ITweenRunner`'ı üretir. |
| `Vfx/FallAnimator` | Kodla yazılmış ivmeli düşüş ve iniş squash'ı (Physics YOK). `Vfx`'tedir çünkü hiçbir oyun kuralı içermez — bkz. Bölüm 4.1 muafiyet 2. |
| `UI/SafeAreaFitter` | `Screen.safeArea`'yı RectTransform anchor'larına uygular. |
| `Data/LevelData` | JSON'un birebir karşılığı olan `[Serializable]` veri kabı. |
| `Data/LevelItemCode` | 14 grid kodunun enum karşılığı ve string→enum çözümlemesi. |
| `Data/LevelRepository` | `Resources/Levels/level_XX.json` okuma, doğrulama ve önbellekleme. |
| `Data/ProgressService` | `PlayerPrefs` üzerinde son oynanan seviye numarasının okunması/yazılması. |
| `Board/GridPosition` | Değişmez (x, y) hücre koordinatı. |
| `Board/BoardModel` | Grid'in mantıksal durumu: hangi hücrede hangi `GridItem` var. |
| `Board/BoardView` | Board zeminini (`grid_background`) çizer ve kamerayı board boyutuna göre çerçeveler. |
| `Board/BoardBuilder` | `LevelData`'yı okuyup prefab'ları örnekleyerek başlangıç board'unu kurar. |
| `Board/BoardCoordinateMapper` | Hücre ↔ dünya koordinatı dönüşümü ve sıralama sırası hesabı. |
| `Board/SortingOffsets` | Katman ofset sabitleri (zemin, engel, küp, özel item, düşen item, VFX). |
| `Items/GridItem` | Board üzerindeki her nesnenin soyut tabanı: konum, düşebilirlik, yok olma VFX'i. |
| `Items/IDamageable` | Hasar alabilen nesnelerin sözleşmesi. |
| `Items/IFallable` | Boş hücreye düşebilen nesnelerin sözleşmesi. |
| `Items/DamageInfo` | Bir hasar olayının kaynağı, miktarı ve tekil kimliği. |
| `Items/Cubes/CubeItem` | Renkli küp; ipucu sprite'ı değişimi ve patlama davranışı. |
| `Items/Cubes/CubeColor` | Dört küp rengi enum'u. |
| `Items/Specials/SpecialItem` | Özel item'lerin soyut tabanı: tıklanınca/hasar alınca patlama. |
| `Items/Specials/RocketItem` | Yatay/dikey roket; iki parçaya bölünüp zıt yönlere ilerleyen patlama. |
| `Items/Specials/TntItem` | 5x5 alanda patlayan TNT. |
| `Items/Specials/RocketOrientation` | Roketin yatay/dikey yönü enum'u. |
| `Items/Obstacles/ObstacleItem` | Engellerin soyut tabanı; hedef sayacına katılır. |
| `Items/Obstacles/VaseObstacle` | İki hasarla kırılan, düşebilen vazo. |
| `Items/Obstacles/StoneObstacle` | Yalnızca özel item patlamasından hasar alan, düşmeyen taş. |
| `Items/Obstacles/ChaliceBoxObstacle` | 2x2, kapı ve kadeh fazlı, düşmeyen kadeh kutusu. |
| `Gameplay/LevelSession` | Seviyenin canlı durumu: `LevelData`, kalan hamle, kazanma/kaybetme olayları. |
| `Gameplay/MoveExecutor` | Bir tıklamanın tüm sonuçlarını sırayla yürüten tek giriş noktası. |
| `Gameplay/MatchFinder` | Aynı renkli komşu küp gruplarını bulur. |
| `Gameplay/HintService` | Özel item üretmeye uygun grupların küplerine ipucu sprite'ı uygular. |
| `Gameplay/SpecialItemFactory` | Grup büyüklüğüne göre roket/TNT üretimi. |
| `Gameplay/ComboResolver` | Tıklanan hücrenin komşu özel item grubunu ve combo tipini belirler. |
| `Gameplay/ExplosionResolver` | Bir patlamanın etkilediği hücre kümesini hesaplar. |
| `Gameplay/BlastResolver` | Küp grubunun yok edilmesi ve komşu engellere hasar dağıtımı. |
| `Gameplay/GravitySystem` | Boş hücrelere dikey düşüşün kod tabanlı hesabı ve animasyonu. |
| `Gameplay/CubeSpawner` | Grid'in üstünden yeni rastgele küp üretimi. |
| `Gameplay/GoalTracker` | Kalan engel sayılarını izler ve hepsi bitince kazanmayı bildirir. |
| `Gameplay/InputRouter` | Ekran dokunuşunu hücre koordinatına çevirip `MoveExecutor`'a iletir. |
| `UI/MainSceneUI/LevelButtonView` | `Level {n}` / `Finished` metnini gösteren ve seviyeyi başlatan buton. |
| `UI/MainSceneUI/MainSceneController` | MainScene'in kurulumunu ve butona bağımlılık enjeksiyonunu yapar. |
| `UI/Gameplay/TopBarView` | Üst HUD bandı: hedef paneli + hamle paneli. |
| `UI/Gameplay/GoalEntryView` | Tek bir engel türünün ikonu, kalan sayısı ve tamamlanma tiki. |
| `UI/Gameplay/MoveCounterView` | Kalan hamle sayısının gösterimi. |
| `UI/Popups/FailPopupView` | Kaybedince açılan, kapat ve tekrar dene seçenekli popup. |
| `UI/Popups/WinCelebrationView` | Kazanma kutlaması: yıldız, partiküller ve devam etme. |
| `Vfx/VfxService` | VFX taleplerinin tek giriş noktası; havuzlanmış efektleri yayınlar. |
| `Vfx/ParticleBurst` | Verilen sprite kümesiyle tek seferlik partikül patlaması. |
| `Vfx/RocketTrailVfx` | Roket parçalarının uçuşu ve iz partikülleri. |
| `Vfx/ScreenShake` | Kamera sarsıntısı. |
| `Config/GameConfig` | Sayısal oyun sabitleri (grup eşikleri, hasar kuralları) tek yerde. |
| `Config/ItemSpriteLibrary` | Tüm sprite referanslarının tek kaynağı. |
| `Config/AnimationConfig` | Tüm animasyon süreleri ve easing türleri. |
| `EditorTools/LevelProgressMenu` | Son oynanan seviyeyi Editor menüsünden ayarlama. |

### 4.4 `MonoSingleton<T>` — tam kod

```csharp
using UnityEngine;

namespace BlastGame.Core
{
    /// <summary>
    /// Sahne içi tekil MonoBehaviour tabanı.
    /// Persistent == true ise nesne kök seviyeye taşınır ve sahneler arası korunur.
    /// </summary>
    public abstract class MonoSingleton<T> : MonoBehaviour where T : MonoSingleton<T>
    {
        public static T Instance { get; private set; }

        /// <summary>Sahne değişiminde hayatta kalsın mı?</summary>
        protected virtual bool Persistent => false;

        protected virtual void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Debug.LogWarning($"[BlastGame] Duplicate {typeof(T).Name} destroyed on '{name}'.", this);
                Destroy(gameObject);
                return;
            }

            Instance = (T)this;

            if (Persistent)
            {
                transform.SetParent(null, true);
                DontDestroyOnLoad(gameObject);
            }
        }

        protected virtual void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }
    }
}
```

- `[IMPL]` Kopya koruması: ikinci örnek `Awake` içinde kendi `gameObject`'ini yok eder ve `Instance`'a dokunmaz. `[Bootstrap]` prefab'ı hem `MainScene` hem `LevelScene` içinde bulunduğu için bu koruma zorunludur.
- `[IMPL]` `OnDestroy` yalnızca `Instance == this` ise temizler; kopyanın yok olması gerçek örneğin referansını **silmez**.
- `[IMPL]` `Persistent` nesne kök seviyeye taşınır (`SetParent(null, true)`), aksi halde `DontDestroyOnLoad` uyarı üretir.

### 4.5 Hangi sınıf singleton olur, hangisi olmaz

`[IMPL]` Aşırı singleton kullanımı test edilebilirliği ve "yeni ekleme kolaylığı" hedefini (`[SPEC]` "The structure should be well-designed to make new additions and changes easily.") bozar. Yalnızca **iki** sınıf singleton'dır:

| Sınıf | Singleton? | Gerekçe |
|---|---|---|
| `GameManager` | **Evet** (`Persistent => true`) | Sahne yaşam döngüsünün üstünde tek bir uygulama kökü gerekiyor; `MainScene` ve `LevelScene` arasında `ProgressService` ve `LevelRepository`'nin aynı örneği korunmalı. |
| `LevelSession` | **Evet** (`Persistent => false`) | `LevelScene` içinde tek bir seviye oturumu vardır; `TopBarView`, `FailPopupView`, `WinCelebrationView` gibi UI bileşenlerinin sahne yüklenirken bulabileceği tek bir çapa lazım. Sahne kapanınca yok olmalıdır, bu yüzden `Persistent = false`. |
| `VfxService` | **Evet** (`Persistent => false`) | Efekt çağrıları kural katmanının HER yerinden (item'lerin içinden dahil) gelir; bu tiplere ayrıca bir referans enjekte etmek `GridItem` API'sini VFX'e bağlardı. Çağrılar `VfxService.InstanceOrNull?.X()` biçimindedir: servis yoksa kural aynen işler (Bölüm 20.7). |
| Diğer **hepsi** | **Hayır** | `MoveExecutor`, `MatchFinder`, `GravitySystem`, `CubeSpawner`, `GoalTracker`, `HintService`, `BlastResolver`, `ExplosionResolver`, `ComboResolver`, `SpecialItemFactory`, `BoardModel`, `BoardBuilder`, `BoardView`, `InputRouter` ve tüm UI görünümleri `LevelSession` tarafından üretilir/bulunur ve `Initialize(...)` ile bağımlılıklarını alır. |

### 4.6 DI kütüphanesi yasağı ve manuel enjeksiyon deseni

- `[SPEC]` "You shouldn't use third-party dependency injection libraries like Zenject."
- `[IMPL]` `ServiceLocator` sınıfı da **yazılmaz** (gizli global bağımlılık üretir; ARCH_CONTRACT'ta açıkça yok).
- `[IMPL]` Desen: her sınıf bağımlılıklarını ya **constructor** (saf C# sınıflar) ya da **`Initialize(...)`** (MonoBehaviour'lar) ile alır. `Awake`/`Start` içinde `FindObjectOfType` veya `GameObject.Find` **kullanılmaz**.

`[IMPL]` **Aşağıdaki iki blok yalnızca DESENİ gösterir; sınıf TANIMI değildir.**
`MatchFinder`'ın tam kodu Bölüm 10.2'de, `TopBarView`'ınki Bölüm 19.4.7'dedir. Kod yazarken
o bölümlerdeki gövdeler kullanılır; buradaki kısaltılmış gövdeler kopyalanmaz.

```csharp
// Saf C# sınıf → constructor injection
// (DESEN ÖRNEĞİ. Gerçek `MatchFinder` tanımı Bölüm 10.2'dedir; bu blok kopyalanmaz.)
public sealed class ExampleSystem
{
    private readonly BoardModel _board;
    public ExampleSystem(BoardModel board) { _board = board; }
}

// MonoBehaviour → Initialize injection
// (DESEN ÖRNEĞİ. Gerçek `TopBarView` tanımı Bölüm 19.4.7'dedir; bu blok kopyalanmaz.)
public sealed class ExampleView : MonoBehaviour
{
    private LevelSession _session;
    private ItemSpriteLibrary _sprites;

    public void Initialize(LevelSession session, ItemSpriteLibrary sprites)
    {
        _session = session;
        _sprites = sprites;
        _session.MovesChanged += HandleMovesChanged;
    }

    private void OnDestroy()
    {
        if (_session != null) _session.MovesChanged -= HandleMovesChanged;
    }

    private void HandleMovesChanged(int movesLeft) { /* MoveCounterView güncellenir */ }
}
```

`[IMPL]` **Kompozisyon kökü** iki noktadadır ve başka hiçbir yerde `new` ile sistem üretilmez:
- `MainSceneController.Start()` → `LevelButtonView.Initialize(...)`
- `LevelSession.Awake()/Start()` → `BoardModel`, `BoardBuilder`, `MatchFinder`, `BlastResolver`, `ExplosionResolver`, `ComboResolver`, `SpecialItemFactory`, `GravitySystem`, `CubeSpawner`, `GoalTracker`, `HintService`, `MoveExecutor`, `InputRouter` üretilir ve birbirine bağlanır.

`[IMPL]` Event aboneliği kuralı: `Initialize` içinde `+=` yapan her sınıf `OnDestroy` içinde `-=` yapar. `LevelSession` yeniden yüklendiğinde ölü delegate kalmaz.

### 4.7 `ObjectPool<T>` — tam kod

```csharp
using System.Collections.Generic;
using UnityEngine;

namespace BlastGame.Core
{
    /// <summary>
    /// Component tabanlı basit havuz. Instantiate/Destroy yükünü kaldırır;
    /// düşüş ve patlama sırasında GC dalgalanmasını önler.
    /// </summary>
    public sealed class ObjectPool<T> where T : Component
    {
        private readonly T _prefab;
        private readonly Transform _root;
        private readonly Stack<T> _idle;

        public ObjectPool(T prefab, Transform root, int prewarmCount = 0)
        {
            if (prefab == null) throw new System.ArgumentNullException(nameof(prefab));
            _prefab = prefab;
            _root = root;
            _idle = new Stack<T>(Mathf.Max(4, prewarmCount));

            for (int i = 0; i < prewarmCount; i++)
            {
                T created = Object.Instantiate(_prefab, _root);
                created.gameObject.SetActive(false);
                _idle.Push(created);
            }
        }

        public int IdleCount => _idle.Count;

        public T Rent(Transform parent = null)
        {
            T item = _idle.Count > 0 ? _idle.Pop() : Object.Instantiate(_prefab, _root);
            if (item == null) item = Object.Instantiate(_prefab, _root);
            item.transform.SetParent(parent != null ? parent : _root, false);
            item.gameObject.SetActive(true);
            return item;
        }

        public void Return(T item)
        {
            if (item == null) return;
            item.gameObject.SetActive(false);
            item.transform.SetParent(_root, false);
            item.transform.localScale = Vector3.one;
            _idle.Push(item);
        }

        public void Clear()
        {
            while (_idle.Count > 0)
            {
                T item = _idle.Pop();
                if (item != null) Object.Destroy(item.gameObject);
            }
        }
    }
}
```

`[IMPL]` Havuz kullanan yerler: `CubeSpawner` (küp prefab'ı), `VfxService` (`ParticleBurst`, `RocketTrailVfx`). Engeller ve özel item'ler seviye içinde az sayıda üretildiği için havuzlanmaz.

### 4.8 Genişletilebilirlik — yeni engel / yeni özel item ekleme

`[SPEC]` "The structure should be well-designed to make new additions and changes easily."

**Yeni bir engel eklemek için dokunulacak yerler (tam liste):**
1. `Data/LevelItemCode.cs` → yeni enum değeri.
2. `Data/LevelItemCode.cs` içindeki `LevelItemCodeParser.Map` → yeni kod dizesi eşlemesi.
3. `Items/Obstacles/` → `ObstacleItem`'dan türeyen yeni sınıf; `IDamageable` (ve düşecekse `IFallable`) uygulanır.
4. `Config/ItemSpriteLibrary.cs` → sprite alanı + `.asset` üzerinde atama.
5. `Prefabs/Items/` → yeni prefab.
6. `Board/BoardBuilder.cs` → `LevelItemCode` → prefab eşlemesindeki `switch`/sözlük girdisi.
7. `Gameplay/GoalTracker.cs` → hedef sayacı otomatik çalışır (`GridItem.IsObstacleGoal == true` yeter), ek kod gerekmez.
8. `UI/Gameplay/GoalEntryView` → HUD ikonu `ItemSpriteLibrary`'den geldiği için ek kod gerekmez.

**Yeni bir özel item eklemek için:**
1. `Data/LevelItemCode.cs` → enum + parse eşlemesi (seviye dosyasından doğrudan yerleştirilecekse).
2. `Items/Specials/` → `SpecialItem`'dan türeyen yeni sınıf; `Explode()` polimorfik olarak override edilir.
3. `Gameplay/ExplosionResolver.cs` → yeni tipin etkilediği hücre kümesini döndüren dal.
4. `Gameplay/ComboResolver.cs` → yeni tip combo'ya katılıyorsa `ComboType` ve karar tablosu.
5. `Gameplay/SpecialItemFactory.cs` → grup büyüklüğünden üretiliyorsa eşik kuralı.
6. `Config/ItemSpriteLibrary.cs` + `Prefabs/Items/` + `Board/BoardBuilder.cs` eşlemesi.

`[IMPL]` Bu listenin kısa olması mimarinin ölçütüdür: `MoveExecutor`, `GravitySystem`, `BoardModel`, `MatchFinder` **hiçbir** yeni tip için değiştirilmez — polimorfizm (`GridItem.CanFall`, `GridItem.BlocksFall`, `IDamageable.TryTakeDamage`) bunu sağlar.

---

## 5. Veri Katmanı, Kalıcılık ve Editor Menü Öğesi

### 5.1 `LevelData`

`[SPEC]` Seviye dosyası yapısı: "level_number: number of the level / grid_width: width of the grid / grid_height: height of the grid / move_count: given move count for the level / grid: a list of items…"

```csharp
using System;

namespace BlastGame.Data
{
    /// <summary>
    /// level_XX.json'un birebir karşılığı.
    /// Alan adları JsonUtility'nin eşleşebilmesi için JSON anahtarlarıyla AYNI yazılmıştır;
    /// bu yüzden C# adlandırma kuralından bilinçli olarak sapılmıştır.
    /// </summary>
    [Serializable]
    public sealed class LevelData
    {
        public int level_number;
        public int grid_width;
        public int grid_height;
        public int move_count;
        public string[] grid;
    }
}
```

`[IMPL]` `JsonUtility.FromJson<LevelData>` alan adlarını harfi harfine eşler; `levelNumber` gibi bir yeniden adlandırma sessizce `0` üretir. Bu yüzden alan adları **değiştirilmeyecek**. Sınıf `public` alanlar içerdiği için kapsülleme `LevelRepository`'nin doğrulama katmanında sağlanır (dışarıya yalnızca doğrulanmış nesne verilir).

### 5.2 `LevelItemCode` ve string→enum tablosu

`[SPEC]` 14 kodun tamamı: "r: Red / g: Green / b: Blue / y: Yellow / rand: One of random colors(r, g, b, y) / vro: Vertical Rocket / hro: Horizontal Rocket / t: TNT / s: Stone / v: Vase / cbTL: Chalice Box Top Left Corner / cbTR: Chalice Box Top Right Corner / cbBL: Chalice Box Bottom Left Corner / cbBR: Chalice Box Bottom Right Corner"

| JSON kodu | `LevelItemCode` | Anlam |
|---|---|---|
| `r` | `Red` | Kırmızı küp |
| `g` | `Green` | Yeşil küp |
| `b` | `Blue` | Mavi küp |
| `y` | `Yellow` | Sarı küp |
| `rand` | `Random` | r, g, b, y'den biri (rastgele) |
| `vro` | `VerticalRocket` | Dikey roket |
| `hro` | `HorizontalRocket` | Yatay roket |
| `t` | `Tnt` | TNT |
| `s` | `Stone` | Taş |
| `v` | `Vase` | Vazo |
| `cbTL` | `ChaliceBoxTL` | Kadeh kutusu sol üst köşesi |
| `cbTR` | `ChaliceBoxTR` | Kadeh kutusu sağ üst köşesi |
| `cbBL` | `ChaliceBoxBL` | Kadeh kutusu sol alt köşesi |
| `cbBR` | `ChaliceBoxBR` | Kadeh kutusu sağ alt köşesi |

```csharp
using System;
using System.Collections.Generic;

namespace BlastGame.Data
{
    public enum LevelItemCode
    {
        Red, Green, Blue, Yellow, Random, VerticalRocket, HorizontalRocket,
        Tnt, Stone, Vase, ChaliceBoxTL, ChaliceBoxTR, ChaliceBoxBL, ChaliceBoxBR
    }

    public static class LevelItemCodeParser
    {
        private static readonly Dictionary<string, LevelItemCode> Map =
            new Dictionary<string, LevelItemCode>(14, StringComparer.Ordinal)
            {
                { "r",    LevelItemCode.Red              },
                { "g",    LevelItemCode.Green            },
                { "b",    LevelItemCode.Blue             },
                { "y",    LevelItemCode.Yellow           },
                { "rand", LevelItemCode.Random           },
                { "vro",  LevelItemCode.VerticalRocket   },
                { "hro",  LevelItemCode.HorizontalRocket },
                { "t",    LevelItemCode.Tnt              },
                { "s",    LevelItemCode.Stone            },
                { "v",    LevelItemCode.Vase             },
                { "cbTL", LevelItemCode.ChaliceBoxTL     },
                { "cbTR", LevelItemCode.ChaliceBoxTR     },
                { "cbBL", LevelItemCode.ChaliceBoxBL     },
                { "cbBR", LevelItemCode.ChaliceBoxBR     },
            };

        public static bool TryParse(string raw, out LevelItemCode code) => Map.TryGetValue(raw, out code);

        /// <summary>Kod, 2x2 kadeh kutusunun dört köşesinden biri mi?</summary>
        public static bool IsChaliceBoxPart(LevelItemCode code)
            => code == LevelItemCode.ChaliceBoxTL || code == LevelItemCode.ChaliceBoxTR
            || code == LevelItemCode.ChaliceBoxBL || code == LevelItemCode.ChaliceBoxBR;

        public static LevelItemCode Parse(string raw, int levelNumber, int index)
        {
            if (raw != null && Map.TryGetValue(raw, out LevelItemCode code)) return code;
            throw new FormatException(
                $"[BlastGame] level_{levelNumber:00}.json: grid[{index}] = '{raw}' is not a known item code. " +
                "Valid codes: r, g, b, y, rand, vro, hro, t, s, v, cbTL, cbTR, cbBL, cbBR.");
        }
    }
}
```

`[IMPL]` **Bilinmeyen kod davranışı:** `Parse` derhal `FormatException` fırlatır; hata mesajı seviye numarasını, dizin indeksini, okunan dizeyi ve geçerli kod listesini içerir. `LevelRepository.Load` bu istisnayı yakalamaz — hatalı seviye dosyası sessizce yarım board üretmek yerine yüklemeyi durdurur ve Console'da net biçimde görünür. `StringComparer.Ordinal` kullanılır: `cbTL` ile `cbtl` **farklıdır**, JSON'daki büyük/küçük harf birebir korunur.

### 5.3 `grid` dizisi indeksleme

`[SPEC]` "grid: a list of items starts from the bottom left of the grid and continues horizontally, ends at the top right of the grid."

Bundan çıkan tek formül:

```
index = y * grid_width + x
x  = index % grid_width        (0 = en sol sütun)
y  = index / grid_width        (0 = EN ALT satır, grid_height-1 = en üst satır)
```

`[IMPL]` **Somut örnek — `level_03.json`** (`grid_width = 10`, `grid_height = 8`). JSON dizisinin ilk 20 elemanı:

```
index:  0       1       2    3       4       5       6       7    8       9
value: "cbBL", "cbBR", "b", "cbBL", "cbBR", "cbBL", "cbBR", "y", "cbBL", "cbBR"

index: 10      11      12   13      14      15      16      17   18      19
value: "cbTL", "cbTR", "r", "cbTL", "cbTR", "cbTL", "cbTR", "g", "cbTL", "cbTR"
```

- `index = 0` → `x = 0 % 10 = 0`, `y = 0 / 10 = 0` → **sol alt hücre** = `cbBL` (kadeh kutusunun sol alt köşesi). ✔
- `index = 1` → `x = 1`, `y = 0` → `cbBR` (aynı kutunun sağ alt köşesi). ✔
- `index = 10` → `x = 0`, `y = 1` → `cbTL` (aynı kutunun sol üst köşesi, bir satır yukarıda). ✔
- `index = 11` → `x = 1`, `y = 1` → `cbTR`. ✔
- `index = 13` → `x = 3`, `y = 1` → `cbTL`; `index = 3` (`x = 3, y = 0`) `cbBL` ile aynı sütunda, bir alt satırda. ✔

`[IMPL]` Doğrulama kuralı: `cbBL` bulunan her `(x, y)` için `(x+1, y) = cbBR`, `(x, y+1) = cbTL`, `(x+1, y+1) = cbTR` olmalıdır. 10 seviyenin tamamı bu kuralı sağlar (toplam 11 kutu; `cbTL = cbTR = cbBL = cbBR = 11`).

`[IMPL]` **Ekran yönü:** `y` arttıkça hücre **yukarı** gider. Dünya dönüşümü Bölüm 7.3'te bunu birebir korur; hiçbir yerde `y` ters çevrilmez.

### 5.4 `LevelRepository`

```csharp
using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlastGame.Data
{
    public sealed class LevelRepository
    {
        public const int TotalLevelCount = 10;
        public const int MinGridSide = 6;
        public const int MaxGridSide = 10;

        private const string ResourcePathFormat = "Levels/level_{0:00}";

        private readonly Dictionary<int, LevelData> _cache = new Dictionary<int, LevelData>(TotalLevelCount);

        public LevelData Load(int levelNumber)
        {
            if (levelNumber < 1 || levelNumber > TotalLevelCount)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(levelNumber), levelNumber, $"[BlastGame] Level number must be in 1..{TotalLevelCount}.");
            }

            if (_cache.TryGetValue(levelNumber, out LevelData cached)) return cached;

            string path = string.Format(ResourcePathFormat, levelNumber);
            TextAsset asset = Resources.Load<TextAsset>(path);
            if (asset == null)
            {
                throw new InvalidOperationException($"[BlastGame] Missing TextAsset at Resources/{path}.json");
            }

            LevelData data = JsonUtility.FromJson<LevelData>(asset.text);
            Validate(data, levelNumber);
            _cache[levelNumber] = data;
            return data;
        }

        private static void Validate(LevelData data, int expected)
        {
            if (data == null)
                throw new FormatException($"[BlastGame] level_{expected:00}.json could not be parsed.");

            if (data.level_number != expected)
                throw new FormatException(
                    $"[BlastGame] level_{expected:00}.json declares level_number = {data.level_number}.");

            if (data.grid_width < MinGridSide || data.grid_width > MaxGridSide ||
                data.grid_height < MinGridSide || data.grid_height > MaxGridSide)
            {
                throw new FormatException(
                    $"[BlastGame] level_{expected:00}.json grid is {data.grid_width}x{data.grid_height}; " +
                    $"width and height must be {MinGridSide}..{MaxGridSide}.");
            }

            if (data.move_count <= 0)
                throw new FormatException($"[BlastGame] level_{expected:00}.json move_count must be positive.");

            int required = data.grid_width * data.grid_height;
            if (data.grid == null || data.grid.Length != required)
            {
                throw new FormatException(
                    $"[BlastGame] level_{expected:00}.json grid has {(data.grid == null ? 0 : data.grid.Length)} " +
                    $"entries, expected {required}.");
            }

            for (int i = 0; i < data.grid.Length; i++)
            {
                LevelItemCodeParser.Parse(data.grid[i], expected, i);
            }
        }
    }
}
```

- `[SPEC]` `MinGridSide`/`MaxGridSide` doğrulaması: "The grid can have a width and height of six to ten cells."
- `[SPEC]` `TotalLevelCount = 10`: "All 10 levels should be included in the project…"
- `[IMPL]` Önbellek: aynı seviye tekrar yüklendiğinde (Try Again) dosya yeniden okunmaz.
- `[IMPL]` `Resources.Load<TextAsset>` yolunda **uzantı yazılmaz** (`Levels/level_03`).

### 5.5 `ProgressService` — kalıcılık

- `[SPEC]` "The user's last played level number should be persisted locally. When Unity is restarted, the LevelButton should display the persisted level number."
- `[SPEC]` "When all levels are finished, the LevelButton should display finished text."

```csharp
using UnityEngine;

namespace BlastGame.Data
{
    /// <summary>
    /// Son oynanan seviye numarasının yerel kalıcılığı.
    /// Değer aralığı 1..11; 11 "tüm seviyeler bitti" anlamındadır.
    /// </summary>
    public sealed class ProgressService
    {
        public const string PrefsKey = "BlastGame.CurrentLevel";
        public const int FirstLevel = 1;
        public const int FinishedValue = LevelRepository.TotalLevelCount + 1;   // 11

        public int CurrentLevel
        {
            get
            {
                int stored = PlayerPrefs.GetInt(PrefsKey, FirstLevel);
                return Mathf.Clamp(stored, FirstLevel, FinishedValue);
            }
        }

        public bool AllLevelsFinished => CurrentLevel > LevelRepository.TotalLevelCount;

        public void SetCurrentLevel(int value)
        {
            int clamped = Mathf.Clamp(value, FirstLevel, FinishedValue);
            PlayerPrefs.SetInt(PrefsKey, clamped);
            PlayerPrefs.Save();
        }

        public void AdvanceLevel()
        {
            if (AllLevelsFinished) return;
            SetCurrentLevel(CurrentLevel + 1);
        }
    }
}
```

| Davranış | Kural |
|---|---|
| Anahtar | `"BlastGame.CurrentLevel"` (`ProgressService.PrefsKey`) |
| Varsayılan | `1` — anahtar hiç yazılmamışsa `PlayerPrefs.GetInt(PrefsKey, 1)` |
| Geçerli aralık | `1..11`; okuma ve yazmada `Mathf.Clamp` uygulanır (bozuk/elle düzenlenmiş değer oyunu kırmaz) |
| Oynanabilir aralık | `1..10` |
| "Finished" | `11` → `AllLevelsFinished == true` |
| İlerletme | `AdvanceLevel()`; 10. seviye kazanılınca değer 11 olur ve orada kalır |
| Diske yazma | Her `SetCurrentLevel` sonunda `PlayerPrefs.Save()` — `[SPEC]` Unity yeniden başlatıldığında değerin okunabilmesi için editörün düzgün kapanmasına güvenilmez |

`[IMPL]` `AdvanceLevel()` çağrı noktası: seviye kazanıldığında (`LevelSession.LevelWon`) **bir kez** çağrılır. Kaybedilen seviye ilerlemeyi değiştirmez.
`[IMPL]` `PlayerPrefs` macOS'ta `~/Library/Preferences/unity.<Company>.<Product>.plist`, Windows'ta `HKCU\Software\<Company>\<Product>` altında saklanır; Editör oturumları arasında korunur.

### 5.6 Editor menü öğesi — `EditorTools/LevelProgressMenu.cs`

`[SPEC]` "A Unity editor menu item should be implemented to set the last played level number."

`[IMPL]` Dosya `Assets/_Project/Scripts/EditorTools/LevelProgressMenu.cs`; `BlastGame.Editor` asmdef içinde olduğu için build'e girmez.

```csharp
using UnityEditor;
using UnityEngine;
using BlastGame.Data;

namespace BlastGame.EditorTools
{
    /// <summary>
    /// "A Unity editor menu item should be implemented to set the last played level number."
    /// PlayerPrefs anahtarı: ProgressService.PrefsKey ("BlastGame.CurrentLevel").
    /// </summary>
    public static class LevelProgressMenu
    {
        private const string SetLevelRoot = "BlastGame/Set Level/";
        private const string RootMenu = "BlastGame/";

        [MenuItem(SetLevelRoot + "Level 1",  false, 1)]  private static void SetLevel1()  => Apply(1);
        [MenuItem(SetLevelRoot + "Level 2",  false, 2)]  private static void SetLevel2()  => Apply(2);
        [MenuItem(SetLevelRoot + "Level 3",  false, 3)]  private static void SetLevel3()  => Apply(3);
        [MenuItem(SetLevelRoot + "Level 4",  false, 4)]  private static void SetLevel4()  => Apply(4);
        [MenuItem(SetLevelRoot + "Level 5",  false, 5)]  private static void SetLevel5()  => Apply(5);
        [MenuItem(SetLevelRoot + "Level 6",  false, 6)]  private static void SetLevel6()  => Apply(6);
        [MenuItem(SetLevelRoot + "Level 7",  false, 7)]  private static void SetLevel7()  => Apply(7);
        [MenuItem(SetLevelRoot + "Level 8",  false, 8)]  private static void SetLevel8()  => Apply(8);
        [MenuItem(SetLevelRoot + "Level 9",  false, 9)]  private static void SetLevel9()  => Apply(9);
        [MenuItem(SetLevelRoot + "Level 10", false, 10)] private static void SetLevel10() => Apply(10);

        [MenuItem(SetLevelRoot + "Custom...", false, 40)]
        private static void OpenCustomWindow() => LevelProgressWindow.Open();

        [MenuItem(RootMenu + "Mark All Levels Finished", false, 100)]
        private static void MarkAllFinished() => Apply(ProgressService.FinishedValue);

        [MenuItem(RootMenu + "Reset Progress", false, 101)]
        private static void ResetProgress() => Apply(ProgressService.FirstLevel);

        [MenuItem(RootMenu + "Log Current Progress", false, 120)]
        private static void LogCurrent()
        {
            ProgressService progress = new ProgressService();
            Debug.Log($"[BlastGame] {ProgressService.PrefsKey} = {progress.CurrentLevel}" +
                      (progress.AllLevelsFinished ? "  (all levels finished)" : string.Empty));
        }

        /// <summary>Değeri PlayerPrefs'e yazar ve diske kaydeder.</summary>
        internal static void Apply(int levelNumber)
        {
            ProgressService progress = new ProgressService();
            progress.SetCurrentLevel(levelNumber);

            Debug.Log($"[BlastGame] {ProgressService.PrefsKey} set to {progress.CurrentLevel}" +
                      (progress.AllLevelsFinished ? "  (LevelButton will display \"Finished\")" : string.Empty));

            EditorApplication.RepaintHierarchyWindow();
        }
    }
}
```

```csharp
using UnityEditor;
using UnityEngine;
using BlastGame.Data;

namespace BlastGame.EditorTools
{
    /// <summary>Serbest sayı girilebilen pencere: BlastGame > Set Level > Custom...</summary>
    public sealed class LevelProgressWindow : EditorWindow
    {
        private int _level = ProgressService.FirstLevel;

        public static void Open()
        {
            LevelProgressWindow window = GetWindow<LevelProgressWindow>(true, "Set Last Played Level", true);
            window.minSize = new Vector2(360f, 156f);
            window.maxSize = new Vector2(360f, 156f);
            window._level = new ProgressService().CurrentLevel;
            window.ShowUtility();
        }

        private void OnGUI()
        {
            ProgressService progress = new ProgressService();

            EditorGUILayout.LabelField("PlayerPrefs key", ProgressService.PrefsKey);
            EditorGUILayout.LabelField(
                "Stored value",
                progress.AllLevelsFinished
                    ? $"{progress.CurrentLevel}  (Finished)"
                    : progress.CurrentLevel.ToString());

            EditorGUILayout.Space(6f);

            _level = EditorGUILayout.IntSlider(
                "Level", _level, ProgressService.FirstLevel, ProgressService.FinishedValue);

            EditorGUILayout.HelpBox(
                $"1..{LevelRepository.TotalLevelCount}: playable level number.\n" +
                $"{ProgressService.FinishedValue}: all levels finished — LevelButton shows \"Finished\".",
                MessageType.Info);

            EditorGUILayout.Space(4f);

            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Apply"))
                {
                    LevelProgressMenu.Apply(_level);
                    Repaint();
                }

                if (GUILayout.Button("Reset To 1"))
                {
                    _level = ProgressService.FirstLevel;
                    LevelProgressMenu.Apply(_level);
                    Repaint();
                }
            }
        }
    }
}
```

`[IMPL]` Menü ağacı Editör'de şöyle görünür:

```
BlastGame
 ├─ Set Level
 │   ├─ Level 1 … Level 10
 │   └─ Custom...
 ├─ Mark All Levels Finished
 ├─ Reset Progress
 └─ Log Current Progress
```

`[IMPL]` Play modunda çalışırken menü kullanılırsa değer anında yazılır; `MainScene` yeniden yüklendiğinde (`GameManager.GoToMainScene()`) buton metni güncellenir. Play modunu durdurup MainScene'i yeniden başlatmak da aynı sonucu verir.

---

## 6. MainScene

`[SPEC]` "When the user launches the game, s/he will see a LevelButton in the MainScene. LevelButton displays the user's current level."
`[SPEC]` "The background of the MainScene should be an area image."

### 6.1 Sahne hiyerarşisi

```
MainScene
├─ [Bootstrap]                       (prefab örneği — LevelScene'de de bulunur)
│   ├─ GameManager                   (MonoSingleton, Persistent => true)
│   ├─ SceneLoader
│   └─ FadeCanvas                    (Canvas, Screen Space - Overlay, Sorting Order 1000)
│       └─ FadeImage                 (Image, siyah, CanvasGroup alpha 0, Raycast Target kapalı)
├─ Main Camera                       (Orthographic, Size 5, Background siyah)
├─ EventSystem                       (Standalone Input Module)
└─ UICanvas                          (Canvas, Screen Space - Overlay, Sorting Order 0)
    ├─ Background                    (Image + AspectRatioFitter + RectMask2D üzerinde)
    ├─ LevelButton                   (LevelButtonView + Button)
    │   ├─ FrameLeft   / FrameRight  (Image, button_frame.png)
    │   └─ BodyLeft    / BodyRight   (Image, button.png)
    │   └─ Label                     (TextMeshProUGUI)
    └─ MainSceneController           (boş GameObject, MainSceneController bileşeni)
```

`[IMPL]` `Main Camera` MainScene'de yalnızca temiz bir arka plan sağlar; tüm içerik Overlay Canvas'tadır. `Clear Flags = Solid Color`, `Background = #000000`.

### 6.2 Canvas kurulumu

| Bileşen | Alan | Değer |
|---|---|---|
| `Canvas` | Render Mode | **Screen Space - Overlay** |
| | Pixel Perfect | Kapalı |
| | Sort Order | 0 |
| `CanvasScaler` | UI Scale Mode | **Scale With Screen Size** |
| | Reference Resolution | **1080 x 1920** |
| | Screen Match Mode | **Match Width Or Height** |
| | Match | **0** (Width) |
| | Reference Pixels Per Unit | 100 |
| `GraphicRaycaster` | Ignore Reversed Graphics | Açık |

`[IMPL]` **Match = 0 gerekçesi:** Oyun yalnızca portre (`[SPEC]` "The game should support portrait (9:16) orientation"). Portrede bağlayıcı kısıt genişliktir; buton ve arka planın ekran genişliğine oranı sabit kalmalıdır. Match = 0 ile `scaleFactor = Screen.width / 1080` olur; buton daima ekran genişliğinin sabit bir yüzdesini kaplar. Match = 0.5 seçilseydi 20:9 gibi uzun ekranlarda buton genişliği %6 küçülür ve `[IMG]` `p1_level_1_button.png`'deki oran bozulurdu. Dikey konumlandırma zaten alt kenara **anchor**'ludur, bu yüzden fazla yükseklik ekranın ortasına dağılır ve düzeni bozmaz.

### 6.3 Arka plan — cover davranışı

`[IMG]` `p1_level_1_button.png` / `p1_all_levels_finished.png`: manzara ekranın tamamını doldurur, hiçbir kenarda boşluk yoktur; `Menu/background.png` ile birebir aynıdır.

| Nesne | Ayar |
|---|---|
| `Background` (RectTransform) | Anchors: `min (0,0)`, `max (1,1)`, `offsetMin (0,0)`, `offsetMax (0,0)` — Canvas'ı tam kaplar |
| | `RectMask2D` bileşeni eklenir (taşan pikselleri kırpar, overdraw'ı sınırlar) |
| `Background/Image` (çocuk) | `Image.sprite = ItemSpriteLibrary.MenuBackground`, `Image.Type = Simple`, `Preserve Aspect = kapalı`, `Raycast Target = kapalı` |
| | `AspectRatioFitter`: `Aspect Mode = **Envelope Parent**`, `Aspect Ratio = **0.6001**` (1736 / 2893) |
| | Anchors: `min (0.5, 0.5)`, `max (0.5, 0.5)`, `pivot (0.5, 0.5)` |

`[IMPL]` **Envelope Parent** davranışı:
- 9:16 (0.5625) ekranda: görüntünün oranı (0.6001) ekrandan **geniş** olduğu için yüksekliğe göre ölçeklenir; genişlik `1920 * 0.6001 = 1152 px` olur ve soldan/sağdan `(1152 - 1080) / 2 = 36 px` kırpılır. `[IMG]` `p1_level_1_button.png` 1151x2048 olarak çıkarılmıştır — bu oran (0.562) tam olarak bu kırpma davranışını doğrular.
- Daha uzun ekranda (örn. 20:9 = 0.45): yine yüksekliğe göre ölçeklenir, yanlardan daha fazla kırpılır.
- Daha kare ekranda (örn. 3:4 = 0.75): genişliğe göre ölçeklenir, alttan/üstten kırpılır.
- Hiçbir durumda kenarda boşluk kalmaz ve görüntü **hiç deforme olmaz**.

`[IMPL]` `Menu/background.png` sprite'ının pivot'u Center; `RectMask2D` ebeveyn üzerinde olduğu için taşan bölge Canvas dışına yazılmaz.

### 6.4 `LevelButtonView` — kompozisyon

`[IMG]` `p1_level_1_button.png` üzerinden ölçülen değerler (görsel 1151x2048, altın çerçevenin dış sınırı x 322..878, y 1660..1885):

| Ölçü | Ölçülen oran | 1080x1920 referansında |
|---|---|---|
| Buton genişliği | ekran genişliğinin **%48.3**'ü | **520 px** |
| Buton yüksekliği | genişliğin **%40.5**'i | **212 px** |
| Yatay konum | ortalanmış | `anchoredPosition.x = 0` |
| Alt kenar boşluğu | ekran yüksekliğinin **%7.96**'sı | 153 px |
| Merkez yüksekliği | ekran altından **%13.4** | `anchoredPosition.y = 259` |

`[IMG]` Buton, `button_frame.png`'in altın gövdesi üzerine `button.png`'in yeşil mücevher gövdesinin oturmasıyla oluşur; yeşil gövde çerçevenin içinde her kenardan ~18 px içeridedir.

**RectTransform ayarları:**

| Nesne | Anchor | Pivot | sizeDelta | anchoredPosition |
|---|---|---|---|---|
| `LevelButton` | min (0.5, 0), max (0.5, 0) | (0.5, 0.5) | **(520, 212)** | **(0, 259)** |
| `FrameLeft` | min (0, 0), max (0.5, 1) | (0.5, 0.5) | (0, 0) | (0, 0) |
| `FrameRight` | min (0.5, 0), max (1, 1) | (0.5, 0.5) | (0, 0) | (0, 0) |
| `BodyLeft` | min (0, 0), max (0.5, 1) | (0.5, 0.5) | `offsetMin = (18, 18)`, `offsetMax = (0, -18)` | — |
| `BodyRight` | min (0.5, 0), max (1, 1) | (0.5, 0.5) | `offsetMin = (0, 18)`, `offsetMax = (-18, -18)` | — |
| `Label` | min (0, 0), max (1, 1) | (0.5, 0.5) | (-40, -40) | (0, 0) |

- `[IMPL]` `FrameRight.localScale = (-1, 1, 1)` ve `BodyRight.localScale = (-1, 1, 1)` — sprite'lar butonun **sol yarısıdır** (Bölüm 3.5), sağ yarı aynalanarak elde edilir.
- `[IMPL]` **Gövde inset'i yalnız DIŞ kenara uygulanır.** `sizeDelta = (-36, -36)` KULLANILMAZ: merkez pivotlu bir yarıda bu inset'i **iki yana** dağıtır ve iki yarı ortada birleşmez; aradan çerçevenin altın rengi sızarak dikey bir **DİKİŞ** oluşur (bu hata gerçekten görüldü ve buradan düzeltildi). Bunun yerine `offsetMin/offsetMax` ile yalnız dış kenar içeri alınır. Aynalama rect'i taşımaz, yalnız içeriği çevirir; bu yüzden inset **rect uzayında** doğru tarafa yazılmalıdır: sol yarıda sol kenar, sağ yarıda sağ kenar.
- `[IMPL]` `Image.Type = Sliced`, `Fill Center = açık`, `Pixels Per Unit Multiplier = 1` (dört Image için de).
- `[IMPL]` `Button` bileşeni `LevelButton` üzerindedir: `Transition = **None**`, `Target Graphic = FrameLeft`. Basma animasyonu koddan yapılır; `interactable = false` olduğunda hiçbir renk değişimi olmaz.
- `[IMPL]` Raycast: `FrameLeft/FrameRight` `Raycast Target = açık`; `BodyLeft/BodyRight/Label` `Raycast Target = kapalı`.

**`Label` (TextMeshProUGUI) stili** `[IMG]` `p1_level_1_button.png` + `p1_all_levels_finished.png`:

| Alan | Değer |
|---|---|
| Font Asset | `BlastGame_SDF` (kalın/black ağırlık) |
| Font Style | **Bold** |
| Font Size | **86** (Auto Size kapalı) |
| Alignment | Center / Middle |
| Vertex Color | `#FFF6DC` (beyaz-krem) |
| Material Preset | `Outline` etkin **paylaşılan materyal varyantı** — `[IMPL]` `TMP_Text.outlineWidth` setter'ı bir materyal **örneği** üretir; sahnede güvenilir serileşmez ve font materyali atanmadan çağrılırsa `NullReferenceException` atar. Bunun yerine `new Material(fontAsset.material)` ile bir `.mat` asset'i üretilip `fontSharedMaterial`'a atanır (`OUTLINE_ON` keyword + `_OutlineWidth` + `_OutlineColor`). |
| Outline Color | `#3A5B12` (koyu yeşil), Thickness `0.18` |
| Underlay (gölge) | Offset X `0`, Offset Y `-0.12`, Dilate `0.1`, Softness `0.25`, Color `#00000080` |
| Wrapping | Disabled |

### 6.5 Metin kuralı

- `[SPEC]` "LevelButton displays the user's current level." → `CurrentLevel` 1..10 iken metin **`Level {n}`** (örn. `Level 1`, `Level 7`).
- `[SPEC]` "When all levels are finished, the LevelButton should display finished text." + `[IMG]` `p1_all_levels_finished.png`: yazı **birebir `Finished`** dizesidir (başka kelime, ünlem veya ek yoktur).
- `[IMG]` İki görsel piksel piksel aynıdır; **buton görseli, konumu ve boyutu Finished durumunda değişmez** — yalnızca metin değişir.
- `[IMPL]` Finished durumunda butona basılınca **hiçbir şey olmaz**: `Button.interactable = false` yapılır, `Transition = None` olduğu için görünüm değişmez. `GameManager.StartCurrentLevel()` ayrıca kendi içinde `AllLevelsFinished` kontrolü yapar (çift savunma). `LevelScene` yüklenmez, herhangi bir popup veya mesaj gösterilmez — dokümanda böyle bir davranış tanımlı değildir.

### 6.6 `LevelButtonView` — tam kod

```csharp
using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using BlastGame.Core;
using BlastGame.Data;
using BlastGame.Vfx;

namespace BlastGame.UI.MainSceneUI
{
    [RequireComponent(typeof(Button))]
    public sealed class LevelButtonView : MonoBehaviour
    {
        public const string FinishedLabel = "Finished";
        public const string LevelLabelFormat = "Level {0}";

        [SerializeField] private Button _button;
        [SerializeField] private TextMeshProUGUI _label;
        [SerializeField] private RectTransform _pressRoot;
        [SerializeField] private float _pressedScale = 0.94f;
        [SerializeField] private float _pressDownDuration = 0.07f;
        [SerializeField] private float _pressUpDuration = 0.11f;

        private ProgressService _progress;
        private Action _onActivated;
        private ITweenRunner _tween;
        private bool _isAnimating;

        /// <summary>`ITweenRunner` DIŞARIDAN verilir — bu sınıf kendi runner'ını ÜRETMEZ
        /// (tek üretim noktası `GameManager.Awake()`, bkz. Bölüm 20.2.4).</summary>
        public void Initialize(ProgressService progress, ITweenRunner tween, Action onActivated)
        {
            _progress = progress ?? throw new ArgumentNullException(nameof(progress));
            _tween = tween ?? throw new ArgumentNullException(nameof(tween));
            _onActivated = onActivated;

            _button.onClick.RemoveListener(HandleClick);
            _button.onClick.AddListener(HandleClick);

            Refresh();
        }

        /// <summary>PlayerPrefs'ten okunan güncel değere göre metni ve tıklanabilirliği tazeler.</summary>
        public void Refresh()
        {
            bool finished = _progress.AllLevelsFinished;
            _label.text = finished
                ? FinishedLabel
                : string.Format(LevelLabelFormat, _progress.CurrentLevel);
            _button.interactable = !finished;
        }

        private void HandleClick()
        {
            if (_isAnimating) return;
            if (_progress.AllLevelsFinished) return;
            StartCoroutine(PressRoutine());
        }

        private IEnumerator PressRoutine()
        {
            _isAnimating = true;
            _button.interactable = false;

            yield return _tween.WaitFor(
                _tween.Scale(_pressRoot, Vector3.one * _pressedScale, _pressDownDuration, Ease.OutQuad));
            yield return _tween.WaitFor(
                _tween.Scale(_pressRoot, Vector3.one, _pressUpDuration, Ease.OutBack));

            _isAnimating = false;
            _onActivated?.Invoke();
        }

        private void OnDestroy()
        {
            if (_button != null) _button.onClick.RemoveListener(HandleClick);
        }
    }
}
```

`[FREE]` Basma animasyonu (0.94'e küçülme + `OutBack` ile geri açılma) dokümanın "Try to make nice animations as best as you can." maddesinin kapsamındadır; herhangi bir kuralı değiştirmez. `_pressRoot` olarak `LevelButton`'ın kendi RectTransform'u atanır.

### 6.7 `MainSceneController`

```csharp
using UnityEngine;
using BlastGame.Core;

namespace BlastGame.UI.MainSceneUI
{
    /// <summary>MainScene'in kompozisyon kökü. Bağımlılıkları burada elle enjekte edilir.</summary>
    public sealed class MainSceneController : MonoBehaviour
    {
        [SerializeField] private LevelButtonView _levelButton;

        private void Start()
        {
            GameManager game = GameManager.Instance;
            _levelButton.Initialize(game.Progress, game.Tween, game.StartCurrentLevel);
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            // Editor menüsünden seviye değiştirildiğinde metin anında güncellensin.
            if (hasFocus) _levelButton.Refresh();
        }
    }
}
```

### 6.8 `GameManager` ve `SceneLoader`

```csharp
using UnityEngine;
using BlastGame.Config;
using BlastGame.Data;
using BlastGame.Vfx;

namespace BlastGame.Core
{
    [DefaultExecutionOrder(-100)]
    public sealed class GameManager : MonoSingleton<GameManager>
    {
        [SerializeField] private SceneLoader _sceneLoader;

        [SerializeField] private GameConfig _gameConfig;
        [SerializeField] private AnimationConfig _animationConfig;
        [SerializeField] private ItemSpriteLibrary _sprites;

        private ProgressService _progress;
        private LevelRepository _levels;
        private ITweenRunner _tween;

        public ProgressService Progress => _progress;
        public LevelRepository Levels => _levels;

        /// <summary>Projedeki TEK tween motoru örneği (Bölüm 20.2.4).
        /// Hiçbir sınıf kendi runner'ını üretmez; hepsi bunu `Initialize(...)` ile alır.</summary>
        public ITweenRunner Tween => _tween;

        public GameConfig Config => _gameConfig;
        public AnimationConfig Animation => _animationConfig;
        public ItemSpriteLibrary Sprites => _sprites;

        protected override bool Persistent => true;

        protected override void Awake()
        {
            base.Awake();
            if (Instance != this) return;

            _progress = new ProgressService();
            _levels = new LevelRepository();
            _tween = TweenRunnerFactory.Create(gameObject);

            Application.targetFrameRate = 60;
            QualitySettings.vSyncCount = 1;
        }

        public void GoToMainScene() => _sceneLoader.Load(SceneLoader.MainSceneName);

        public void StartCurrentLevel()
        {
            if (_progress.AllLevelsFinished) return;   // "Finished" durumunda etkisiz
            _sceneLoader.Load(SceneLoader.LevelSceneName);
        }

        public void RestartLevel() => _sceneLoader.Load(SceneLoader.LevelSceneName);
    }
}
```

```csharp
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BlastGame.Core
{
    public sealed class SceneLoader : MonoBehaviour
    {
        public const string MainSceneName = "MainScene";
        public const string LevelSceneName = "LevelScene";

        [SerializeField] private CanvasGroup _fadeGroup;
        [SerializeField] private float _fadeDuration = 0.20f;

        private bool _isLoading;

        public bool IsLoading => _isLoading;

        public void Load(string sceneName)
        {
            if (_isLoading) return;
            StartCoroutine(LoadRoutine(sceneName));
        }

        private IEnumerator LoadRoutine(string sceneName)
        {
            _isLoading = true;

            yield return Fade(0f, 1f);

            AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);
            operation.allowSceneActivation = false;
            while (operation.progress < 0.9f) yield return null;
            operation.allowSceneActivation = true;
            while (!operation.isDone) yield return null;

            yield return Fade(1f, 0f);

            _isLoading = false;
        }

        private IEnumerator Fade(float from, float to)
        {
            if (_fadeGroup == null) yield break;

            _fadeGroup.blocksRaycasts = true;
            float elapsed = 0f;
            while (elapsed < _fadeDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                _fadeGroup.alpha = Mathf.Lerp(from, to, Mathf.Clamp01(elapsed / _fadeDuration));
                yield return null;
            }

            _fadeGroup.alpha = to;
            _fadeGroup.blocksRaycasts = to > 0.5f;
        }
    }
}
```

- `[FREE]` Fade perdesi dokümanda yoktur; sahne geçişini yumuşatan bir sunum detayıdır ("Try to make nice animations as best as you can.").
- `[IMPL]` `Build Settings > Scenes In Build` sırası: `0 = MainScene`, `1 = LevelScene`. MainScene 0 numarada olmalıdır — `[SPEC]` "When the user launches the game, s/he will see a LevelButton in the MainScene."
- `[IMPL]` **Editör'de Play, Build Settings'in 0. sahnesini DEĞİL, o an AÇIK olan sahneyi oynatır.**
  LevelScene açıkken Play'e basılırsa oyun doğrudan level'a girer ve LevelButton hiç görülmez — bu
  bir kod hatası değil, Unity'nin varsayılan davranışıdır. Şartnamedeki akışın Editör'de de birebir
  yaşanması için `EditorTools/PlayFromMainSceneMenu.cs`, `EditorSceneManager.playModeStartScene`
  değerini MainScene'e sabitler. Menü: **`BlastGame > Play From MainScene`** — bir aç/kapa
  anahtarıdır, varsayılanı **açık**, tercih `EditorPrefs`'te saklanır. Kapatıldığında Unity'nin
  varsayılan davranışı geri gelir (LevelScene'i tek başına test etmek için). Editor-only'dir,
  build'e girmez ve çalışma zamanı kodunu etkilemez.
- `[IMPL]` `[Bootstrap]` prefab örneği **her iki sahnede** bulunur; `MonoSingleton` kopya koruması sayesinde ikinci örnek kendini yok eder. Bu sayede her iki sahne de tek başına Play'e alınabilir (Editör'de test kolaylığı).

---

## 7. LevelScene Bootstrap ve Yerleşim Matematiği

### 7.1 Sahne hiyerarşisi

```
LevelScene
├─ [Bootstrap]                          (MainScene ile aynı prefab; kopya kendini yok eder)
├─ Main Camera                          (Orthographic, size runtime'da hesaplanır, pos (0, 0, -10))
├─ Background                           (SpriteRenderer? HAYIR — bkz. 7.2: Canvas Image)
├─ LevelRoot
│   ├─ LevelSession                     (MonoSingleton<LevelSession>, Persistent => false)
│   ├─ BoardRoot                        (BoardView + SpriteRenderer: grid_background, sliced)
│   ├─ ItemsRoot                        (tüm GridItem örneklerinin ebeveyni)
│   └─ VfxRoot                          (VfxService + havuz kökleri)
├─ EventSystem
└─ Canvas                               (Screen Space - Overlay, Sort Order 0)
    ├─ BackgroundImage                  (Menu/background.png, Envelope Parent, en arkada)
    ├─ TopBar                           (TopBarView)
    │   ├─ TopUiImage                   (top_ui.png, Sliced 360/0/360/0)
    │   ├─ GoalPanel                    (GoalEntryView örnekleri)
    │   └─ MovePanel                    (MoveCounterView)
    └─ Popups
        ├─ FailPopup                    (FailPopupView, başlangıçta kapalı)
        └─ WinCelebration               (WinCelebrationView, başlangıçta kapalı)
```

`[IMPL]` Board ve item'ler **dünya uzayında** (SpriteRenderer), HUD ve popup'lar **Overlay Canvas**'ta yaşar. Bu ayrım zorunludur: board'un hücre matematiği dünya birimleriyle çalışır, HUD ise ekran pikseliyle.

`[IMPL]` `BackgroundImage` Canvas'ın **ilk** çocuğudur (en arkada çizilir), `TopBar` ve `Popups` sonra gelir. Board dünya uzayında olduğu için Overlay Canvas'ın **altında** kalır; bu yüzden `BackgroundImage`'ın board'u örtmemesi için board dünya uzayında değil de Canvas'ın arkasında olması gerekir — bunu sağlamak için:

- `[IMPL]` `BackgroundImage` ayrı bir Canvas'a alınır: `BackgroundCanvas`, `Render Mode = Screen Space - Camera`, `Render Camera = Main Camera`, `Plane Distance = 100`. Böylece arka plan board'un **arkasında**, HUD ise board'un **önünde** kalır.
- `[IMG]` `p3_board_with_all_items.png`: HUD bandı en önde, board ortada, manzara en arkada.

### 7.2 Arka plan (LevelScene)

- `[IMG]` `p3_board_with_all_items.png`: HUD'ın altındaki alanda yel değirmeni, tarla ve taş yol görünüyor — MainScene ile aynı `Menu/background.png`.
- `[IMPL]` `BackgroundCanvas` içindeki `Image`, MainScene'deki ile birebir aynı ayarları kullanır: `AspectRatioFitter` `Envelope Parent`, `Aspect Ratio 0.6001`, `Raycast Target` kapalı.

### 7.3 Board yerleşim matematiği

**Hücre adımı (cell pitch) = 1.0 dünya birimi.** Bölüm 3.3'teki PPU seçimi (küp genişliği 142 px, PPU 142) bunu garanti eder.

Tanımlar:
- `W = LevelData.grid_width` (6..10), `H = LevelData.grid_height` (6..10) `[SPEC]` "The grid can have a width and height of six to ten cells."
- Board dünya boyutu: `W x H` birim.
- `boardCenter`: board'un dünya merkezi (7.5'te hesaplanır).
- `boardOrigin = boardCenter - (W / 2, H / 2)` → board'un **sol alt köşesi**.

Hücre → dünya dönüşümü:

```
world(x, y) = boardOrigin + (x + 0.5, y + 0.5)
```

`+0.5` hücrenin merkezine gitmek içindir. `y` arttıkça yukarı gidilir (`[SPEC]` grid dizisi alttan başlar — Bölüm 5.3).

Dünya → hücre dönüşümü:

```
x = floor((world.x - boardOrigin.x) / 1.0)
y = floor((world.y - boardOrigin.y) / 1.0)
```

> **TEK DOĞRU KAYNAK — `GridPosition`.** Tam kod **Bölüm 8.1'dedir**
> (`Board/GridPosition.cs`): `X`, `Y`, `Up/Down/Left/Right`, `NeighbourOffsets` (4 yön, çapraz YOK),
> `GetNeighbour(int)`, `Invalid`/`IsValid`, `==`/`!=`/`+`/`-`, `IEquatable<GridPosition>`.
> Burada tekrarlanmaz.

```csharp
using UnityEngine;

namespace BlastGame.Board
{
    /// <summary>
    /// Hücre <-> dünya koordinatı dönüşümü. Hücre adımı sabit 1 dünya birimidir
    /// (sprite PPU'ları buna göre seçilmiştir: 142 px küp genişliği / PPU 142 = 1 birim).
    /// </summary>
    public sealed class BoardCoordinateMapper
    {
        public const float CellSize = 1f;

        private readonly int _width;
        private readonly int _height;
        private readonly Vector2 _origin;

        public BoardCoordinateMapper(int width, int height, Vector2 boardCenter)
        {
            _width = width;
            _height = height;
            _origin = new Vector2(
                boardCenter.x - width  * CellSize * 0.5f,
                boardCenter.y - height * CellSize * 0.5f);
        }

        public int Width => _width;
        public int Height => _height;

        /// <summary>Board'un sol alt köşesinin dünya konumu.</summary>
        public Vector2 Origin => _origin;

        public Vector2 Size => new Vector2(_width * CellSize, _height * CellSize);

        public Vector2 Center => _origin + Size * 0.5f;

        /// <summary>Board'un en uzun kenarı (birim). Roket parçasının board'u kesin terk
        /// etmesi için gereken en büyük mesafe (Bölüm 20.7.4).</summary>
        public float MaxSpanInUnits => Mathf.Max(_width, _height) * CellSize;

        /// <summary>Tek hücreli item'in merkez dünya konumu. TEK isim: `CellToWorld`.</summary>
        public Vector3 CellToWorld(GridPosition p, float z = 0f)
            => new Vector3(
                _origin.x + (p.X + 0.5f) * CellSize,
                _origin.y + (p.Y + 0.5f) * CellSize,
                z);

        public Vector3 CellToWorld(int x, int y, float z = 0f) => CellToWorld(new GridPosition(x, y), z);

        /// <summary>
        /// Çok hücreli item'in (ChaliceBox: 2x2) geometrik merkezi.
        /// `anchor` = SOL ALT hücre. `GridItem.Footprint` doğrudan buraya verilir; hiçbir sistem
        /// "2" sayısını sabit yazmaz (Bölüm 8.9).
        /// </summary>
        public Vector3 CellToWorld(GridPosition anchor, Vector2Int footprint, float z = 0f)
            => new Vector3(
                _origin.x + (anchor.X + footprint.x * 0.5f) * CellSize,
                _origin.y + (anchor.Y + footprint.y * 0.5f) * CellSize,
                z);

        public GridPosition WorldToGrid(Vector3 world)
            => new GridPosition(
                Mathf.FloorToInt((world.x - _origin.x) / CellSize),
                Mathf.FloorToInt((world.y - _origin.y) / CellSize));

        /// <summary>
        /// Dokunulan dünya noktası board'un İÇİNDE bir hücreye düşüyor mu?
        /// `InputRouter` bunu kullanır — `Collider2D`/`Physics2D.Raycast` YOKTUR (Bölüm 20.4).
        /// </summary>
        public bool TryWorldToCell(Vector3 world, out GridPosition position)
        {
            position = WorldToGrid(world);
            return position.X >= 0 && position.X < _width
                && position.Y >= 0 && position.Y < _height;
        }

        /// <summary>Grid'in üstünde, yeni küplerin doğduğu nokta (Bölüm 12.6).</summary>
        public Vector3 SpawnPointAbove(int column, int rowsAbove, float z = 0f)
            => CellToWorld(column, _height - 1 + rowsAbove, z);
    }
}
```

### 7.4 Kamera ve ölçek/zoom hesabı

`[IMPL]` Board **ölçeklenmez** (`localScale` daima 1); bunun yerine `Camera.orthographicSize` board boyutuna göre hesaplanır. Böylece bütün dünya matematiği 1 birim = 1 hücre kalır.

`[IMG]` `p3_board_with_all_items.png` (490x868, tam bir 9:16 ekran) üzerinden ölçülen referans değerler:
- Board iç kenarı: `x = 42..448`, `y = 291..748`.
- Sütun dikişleri: 42, 87, 132, 177, 222, 267, 312, 357, 402, 447 → **hücre adımı = 45.0 px**, **9 sütun**.
- Board iç yüksekliği `457 px / 45 = 10.16` → **10 satır**.
- Ekran dünya genişliği = `490 / 45 = 10.889` birim → yatay boşluk `(10.889 - 9) / 2 = 0.944` birim/kenar.
- Ekran dünya yüksekliği = `868 / 45 = 19.289` birim → `orthographicSize = 9.644`.
- HUD yüksekliği = `185 / 868 = **0.213**` (ekran yüksekliğinin oranı).

Formül:

```
aspect = Screen.width / Screen.height                       (9:16'da 0.5625)

byWidth  = (W + 2 * HorizontalMargin) / (2 * aspect)         HorizontalMargin = 0.90
byHeight = (H + 2 * VerticalMargin) / (2 * (1 - TopUiScreenFraction))
                                                             VerticalMargin      = 0.50
                                                             TopUiScreenFraction = 0.2135

orthographicSize = max(byWidth, byHeight)
```

Farklı grid boyutlarında sonuç (aspect = 0.5625):

| W x H | `byWidth` | `byHeight` | `orthographicSize` | Board genişliği / ekran | HUD altındaki boşluk (birim, alt+üst) |
|---|---|---|---|---|---|
| 6 x 6 | 6.93 | 4.45 | **6.93** | %86.5 | 4.90 |
| 6 x 10 | 6.93 | 6.99 | **6.99** | %85.8 | 1.00 |
| 9 x 10 | 9.60 | 6.99 | **9.60** | %82.7 | 5.11 |
| 10 x 7 | 10.49 | 5.08 | **10.49** | %84.7 | 9.51 |
| 10 x 8 | 10.49 | 5.72 | **10.49** | %84.7 | 8.51 |
| 10 x 10 | 10.49 | 6.99 | **10.49** | %84.7 | 6.51 |

- `[IMPL]` 9x10 satırı `p3_board_with_all_items.png` ölçümüyle (9.644) **%0.5 farkla** örtüşür; sabitler bu ölçümden türetilmiştir.
- `[IMPL]` En büyük durum (10x10): `orthographicSize = 10.49`, ekran dünya genişliği `2 * 10.49 * 0.5625 = 11.80` birim → board 10 birim, kenarlarda **0.90 birim güvenli boşluk** kalır (board çerçevesi 0.15 birim taşar, geriye 0.75 birim serbest kenar).
- `[IMPL]` Daha uzun ekranlarda (20:9, aspect ≈ 0.45) `byWidth` büyür ve board dikeyde daha da rahatlar; hiçbir grid boyutunda taşma olmaz.
- `[IMPL]` `TopUiScreenFraction = 0.2135` = `410 / 1920` — HUD RectTransform yüksekliği referans çözünürlükte **410 px**'tir (Bölüm 7.7).

### 7.5 Board merkezi

HUD ekranın üst `TopUiScreenFraction` kadarını kaplar. Board, **HUD'ın altında kalan bölgenin dikey merkezine** yerleştirilir:

```
kullanılabilir bölge : y ∈ [ -orthoSize , orthoSize - 2 * orthoSize * TopUiScreenFraction ]
merkez               : boardCenter.y = -TopUiScreenFraction * orthoSize
boardCenter.x        = 0                    (yatayda ortalı)
```

`[IMG]` Doğrulama: `p3_board_with_all_items.png`'de board merkezi `(291 + 748) / 2 = 519.5 px`, ekran merkezi `434 px` → board merkezi ekran merkezinin `85.5 px = 1.90 birim` altındadır. Formül `0.2135 * 9.60 = 2.05 birim` verir; `[IMPL]` 0.15 birimlik fark (ekran yüksekliğinin %0.8'i) kabul edilebilir sapmadır.

### 7.6 Sorting order kuralı

`[IMG]` `p3_board_with_all_items.png`: alt satırdaki küpler üst satırdakilerin alt kenarını örter → **alt satır daha önde çizilir**.

```
sortingOrder = (Height - y) * 10 + layerOffset
```

- `y = 0` (en alt satır) → `Height * 10` → en büyük değer → **en önde**.
- `y = Height - 1` (en üst satır) → `10` → **en arkada**.
- Satır başına 10 birim aralık bırakılır; katman ofsetleri bu aralığın içinde kalır (0..9), böylece bir satır asla bir alttaki satırın önüne geçemez.

| Katman | `layerOffset` | Not |
|---|---|---|
| Board zemini (`grid_background`) | — | Sabit `sortingOrder = -100`; satır formülüne girmez |
| Engel (Stone, Vase, ChaliceBox gövdesi) | **0** | En arkada; küpler engellerin üzerine düşer |
| ChaliceBox kapısı / kadeh katmanı | **2** | Kutu gövdesinin üstüne çizilir |
| Küp (`CubeItem`) | **4** | |
| Özel item (Rocket, TNT) | **6** | `[IMG]` `p3_board_with_all_items.png`: TNT ve dikey roket küplerin üstünde okunuyor |
| Düşen / animasyon halindeki item | **8** | Düşüş boyunca geçici olarak yükseltilir, iniş bitince kendi ofsetine döner |
| VFX / partiküller | — | Sabit `sortingOrder = 1000` (Particle System Renderer > Order in Layer) |
| Kutlama ve popup'lar | — | Overlay Canvas'ta; dünya sıralamasının tamamen üstünde |

```csharp
namespace BlastGame.Board
{
    /// <summary>Sıralama katmanı ofsetleri. Satır adımı 10'dur; ofsetler 0..9 aralığında kalmalıdır.</summary>
    public static class SortingOffsets
    {
        public const int RowStep = 10;

        public const int BoardBackground = -100;   // mutlak, satır formülünden bağımsız
        public const int Obstacle        = 0;
        public const int ObstacleOverlay = 2;      // ChaliceBox kapısı / kadehler
        public const int Cube            = 4;
        public const int SpecialItem     = 6;
        public const int Falling         = 8;
        public const int Vfx             = 1000;   // mutlak

        public static int ForRow(int boardHeight, int y, int layerOffset)
            => (boardHeight - y) * RowStep + layerOffset;

        /// <summary>
        /// Item'ın kendi katman ofseti. `GravitySystem` gibi tip-bağımsız sistemler bunu kullanır;
        /// `is CubeItem` benzeri tip kontrolü yapmazlar — her `GridItem` kendi ofsetini bildirir.
        /// </summary>
        public static int LayerOf(Items.GridItem item) => item.SortingLayerOffset;
    }
}
```

`[IMPL]` `ChaliceBoxObstacle` 2x2 olduğu için sıralamada **alt satırını** kullanır (`SortingOffsets.ForRow(H, bottomLeft.Y, SortingOffsets.Obstacle)`); böylece kutu, kendi üst satırındaki komşularının önünde, alt satırındaki komşularının arkasında kalır.

### 7.7 Sprite yükseklik taşması ve pivot

- Küp/vazo/taş sprite'ı **142 x 162 px**, PPU **142** → dünyada **1.000 x 1.141 birim**.
- Hücre adımı 1.000 birim olduğundan sprite dikeyde **0.141 birim** (20 px) taşar.
- Pivot **Center (0.5, 0.5)** seçilir (Bölüm 3.4): taşma yukarı ve aşağı 0.0707'şer birim bölüşülür.
- Sıralama kuralı gereği alt satır önde olduğundan, her küpün **görünen bandı sprite'ın üst 142 px'lik dilimidir**; alt 20 px, bir alttaki küpün üst taşması tarafından örtülür.
- `[IMG]` `p3_board_with_all_items.png` doğrulaması: sütunlar arasında board'un siyah zemini görünür (yatayda bindirme yok), satırlar arasında görünmez (dikeyde bindirme var) — ölçümde `x = 100` sütununda `y = 291..560` aralığında hiç siyah piksel yoktur.
- `[IMPL]` En üst satırın 0.0707 birimlik yukarı taşması hiçbir şey tarafından örtülmez; board çerçevesi board'un dışına **0.15 birim** taşırıldığı için (7.8) bu taşma çerçevenin siyah alanı içinde kalır ve dışarı sızmaz.
- `[IMPL]` `RocketState`/`TntState` ipucu sprite'ları 140x160 px / PPU 140 → 1.000 x 1.143 birim; varsayılan küple aynı hizada durur, ipucu değişimi hiçbir sıçrama üretmez.

### 7.8 ChaliceBox ölçeklemesi

- `[SPEC]` "It is a 2x2 item and it does not fall down to empty cells."
- `ChaliceBoxBg.png` ve `ChaliceBoxDoors.png` **300 x 300 px**, PPU **150** → **2.000 x 2.000 birim** = tam 2x2 hücre.
- `localScale` daima `(1, 1, 1)`; hiçbir yerde ölçek düzeltmesi yapılmaz.
- Konum: sol alt hücre `cbBL`'nin koordinatı `bl` ise
  `transform.position = mapper.CellToWorld(bl, new Vector2Int(2, 2))` =
  `boardOrigin + (bl.X + 1.0, bl.Y + 1.0)`.
- `[IMPL]` `BoardModel` içinde kutu **dört hücrenin dördünde de** aynı `ChaliceBoxObstacle` referansını tutar; `cbTL/cbTR/cbBL/cbBR` kodlarından yalnızca `cbBL` görülünce nesne üretilir, diğer üç kod aynı örneğe bağlanır.
- `[IMG]` `p3_board_with_all_items.png`: kutular tam olarak 2x2 hücreyi kaplıyor ve hücre ızgarasıyla hizalı.

### 7.9 `BoardView` — board zemini ve kamera çerçevelemesi

```csharp
using UnityEngine;

namespace BlastGame.Board
{
    /// <summary>
    /// Board zeminini (grid_background, 9-slice) çizer ve kamerayı grid boyutuna göre çerçeveler.
    /// Board asla ölçeklenmez; yalnızca orthographicSize değişir.
    /// </summary>
    public sealed class BoardView : MonoBehaviour
    {
        /// <summary>Board'un her yanında bırakılan en küçük dünya boşluğu (birim).</summary>
        public const float HorizontalMargin = 0.90f;
        public const float VerticalMargin = 0.50f;

        /// <summary>HUD'ın kapladığı ekran yüksekliği oranı (410 / 1920).</summary>
        public const float TopUiScreenFraction = 0.2135f;

        /// <summary>grid_background'ın board'un dışına taştığı miktar (birim).</summary>
        public const float FramePadding = 0.15f;

        [SerializeField] private SpriteRenderer _background;
        [SerializeField] private Camera _camera;

        private BoardCoordinateMapper _mapper;

        public BoardCoordinateMapper Mapper => _mapper;

        public BoardCoordinateMapper Build(int width, int height, Sprite gridBackground)
        {
            float aspect = (float)Screen.width / Screen.height;
            float size = ComputeOrthographicSize(width, height, aspect);

            _camera.orthographic = true;
            _camera.orthographicSize = size;
            _camera.transform.position = new Vector3(0f, 0f, -10f);

            Vector2 center = new Vector2(0f, -TopUiScreenFraction * size);
            _mapper = new BoardCoordinateMapper(width, height, center);

            _background.sprite = gridBackground;
            _background.drawMode = SpriteDrawMode.Sliced;
            _background.size = new Vector2(
                width  * BoardCoordinateMapper.CellSize + 2f * FramePadding,
                height * BoardCoordinateMapper.CellSize + 2f * FramePadding);
            _background.sortingOrder = SortingOffsets.BoardBackground;
            _background.transform.position = new Vector3(center.x, center.y, 0f);

            return _mapper;
        }

        /// <summary>Board'un ekrana sığması için gereken ortografik yarı-yükseklik.</summary>
        public static float ComputeOrthographicSize(int width, int height, float aspect)
        {
            float byWidth  = (width  + 2f * HorizontalMargin) / (2f * aspect);
            float byHeight = (height + 2f * VerticalMargin) / (2f * (1f - TopUiScreenFraction));
            return Mathf.Max(byWidth, byHeight);
        }
    }
}
```

`[IMPL]` `_background` üzerindeki `SpriteRenderer`:
- `Draw Mode = **Sliced**` (bu seçenek yalnızca sprite'ın border değerleri sıfırdan farklıysa çalışır — Bölüm 3.5'te `grid_background.png` için 16/16/16/16 girildi).
- `Sprite Sort Point = Center`, `Sorting Layer = Default`, `Order in Layer = -100`.
- `size` değeri kod tarafından yazılır; Inspector'daki değer önemsizdir.
- `[IMG]` `p3_board_with_all_items.png`: altın çerçeve board'un dışında, içi düz siyah; çerçeve kalınlığı hücre genişliğinin ~%14'ü (6 px / 45 px) — 16 px border / 142 PPU = 0.113 birim bunu birebir verir.

### 7.10 HUD ölçüleri (board matematiğinin girdisi)

`[IMG]` `p3_board_with_all_items.png` ve `p1_win_celebration.png`:

| Öğe | Referans (1080x1920) | Not |
|---|---|---|
| `TopBar` RectTransform | Anchor `min (0,1)` `max (1,1)`, pivot `(0.5, 1)`, `sizeDelta = (0, 410)`, `anchoredPosition = (0, 0)` | HUD ekranın üst %21.35'ini kaplar |
| `TopUiImage` | `TopBar`'ı tam kaplar; `Image.Type = Sliced`, border 360/0/360/0 | Yatayda ortadaki mor alan esner, iki panel korunur |
| `GoalPanel` | Sol krem panel bölgesi: anchor `min (0.035, 0)` `max (0.30, 1)` | `[IMG]` sol panel x≈38..315 / 1125 |
| `MovePanel` | Sağ krem panel bölgesi: anchor `min (0.72, 0)` `max (0.97, 1)` | `[IMG]` sağ panel x≈810..1090 / 1125 |

`[IMPL]` `TopBar` yüksekliği (410 px) `top_ui.png`'in oransal yüksekliğinden (`650 * 1080 / 1125 = 624 px`) küçüktür; sprite dikeyde %65.7 oranında sıkıştırılır. Bu, `[IMG]` `p3_board_with_all_items.png`'deki HUD/ekran oranını (0.213) birebir tutturmak içindir ve `BoardView.TopUiScreenFraction` sabitiyle **tutarlı olmak zorundadır**: `TopBar` yüksekliği değişirse `TopUiScreenFraction` da aynı oranda güncellenmelidir.

### 7.11 `LevelScene` başlatma sırası

`[IMPL]` `LevelSession.Start()` içindeki kesin sıra (her adım bir öncekinin çıktısına bağlıdır):

1. `LevelData data = GameManager.Instance.Levels.Load(GameManager.Instance.Progress.CurrentLevel);`
2. **`Initialize(data);`** → `MovesLeft = data.move_count` (`[SPEC]` "move_count: given move count
   for the level"). Bu adım **atlanamaz**; atlanırsa `MovesLeft == 0` kalır ve ilk geçerli
   tıklamadan sonra `Evaluate` derhal `Failed` üretir.
3. `BoardCoordinateMapper mapper = boardView.Build(data.grid_width, data.grid_height, sprites.GridBackground);`
4. `BoardModel model = boardBuilder.Build(data, itemsRoot, mapper);`
   (grid dizisi `index = y * W + x` ile okunur — Bölüm 9.2. `BoardModel`'i **`BoardBuilder` üretir**;
   ayrı bir `new BoardModel(...)` ya da `boardBuilder.Initialize(...)` **YOKTUR**.)
5. `vfxService.Initialize(mapper);` → VFX havuzları kurulur (Bölüm 20.7.4).
6. `goalTracker.BuildFrom(model, gameConfig);` → board'daki engeller türlerine göre sayılır (Bölüm 18.2).
7. Gameplay sistemleri üretilir ve `Initialize(...)` / constructor ile bağlanır
   (Bölüm 4.6 kompozisyon kökü): `MatchFinder`, `HintService`, `BlastResolver`, `ComboResolver`,
   `ExplosionResolver`, `SpecialItemFactory`, `GravitySystem`, `CubeSpawner`, `MoveExecutor`, `InputRouter`.
8. `topBarView.Initialize(this, goalTracker, sprites, GameManager.Instance.Tween, animationConfig);`
   → hedef ve hamle panelleri ilk değerleriyle çizilir (Bölüm 19.4.7).
9. **Popup/kutlama bağlaması** — `[SPEC]` kazanma ve kaybetme akışlarının TEK kurulum noktası:
   ```csharp
   failPopup.Initialize(GameManager.Instance.Tween, animationConfig,
       onClose:    GameManager.Instance.GoToMainScene,   // [SPEC] "return to MainScene with a close button"
       onTryAgain: GameManager.Instance.RestartLevel);   // [SPEC] "replay the level with a try again button"

   winCelebration.Initialize(GameManager.Instance.Tween, animationConfig, onContinue: () =>
   {
       GameManager.Instance.Progress.AdvanceLevel();     // [SPEC] son oynanan level kalıcı
       GameManager.Instance.GoToMainScene();             // [SPEC] "MainScene should be loaded"
   });

   LevelWon    += OnLevelWon;      // Bölüm 18.7
   LevelFailed += OnLevelFailed;   // Bölüm 18.8
   ```
10. `hintService.Refresh();` → `[SPEC]` "Cube groups should display a special item logo as a hint on them if they are eligible to create one."
11. `inputRouter.SetEnabled(true);`

`[IMPL]` **`LevelSceneController` diye ayrı bir sınıf YOKTUR.** `LevelScene`'in kompozisyon kökü
`LevelSession`'dır (Bölüm 4.5/4.6); yukarıdaki adımların hepsi onun `Start()` metodundadır.

`[IMPL]` Doğrulanmış gövde (`Gameplay/LevelSession.cs`) — bu kod Unity 6000.3.10f1'de derlenip
Play modunda 10 level için çalıştırılmıştır:

```csharp
        [Header("Board")]
        [SerializeField] private BoardView    _boardView;
        [SerializeField] private BoardBuilder _boardBuilder;
        [SerializeField] private Transform    _itemsRoot;

        [Header("Girdi & VFX")]
        [SerializeField] private InputRouter _inputRouter;
        [SerializeField] private VfxService  _vfxService;

        [Header("UI")]
        [SerializeField] private TopBarView         _topBarView;
        [SerializeField] private FailPopupView      _failPopup;
        [SerializeField] private WinCelebrationView _winCelebration;

        private GoalTracker  _goalTracker;
        private MoveExecutor _moveExecutor;

        private void Start()
        {
            GameManager game = GameManager.Instance;
            GameConfig        gameConfig = game.Config;
            AnimationConfig   anim       = game.Animation;
            ItemSpriteLibrary sprites    = game.Sprites;
            ITweenRunner      tween      = game.Tween;

            LevelData data = game.Levels.Load(game.Progress.CurrentLevel);   // 1
            Initialize(data);                                                // 2  [SPEC] move_count

            BoardCoordinateMapper mapper =                                   // 3
                _boardView.Build(data.grid_width, data.grid_height, sprites.GridBackground);
            BoardModel model = _boardBuilder.Build(data, _itemsRoot, mapper); // 4

            if (_vfxService != null) _vfxService.Initialize(mapper);          // 5

            _goalTracker = new GoalTracker();                                 // 6
            _goalTracker.BuildFrom(model, gameConfig);

            MatchFinder        matchFinder = new MatchFinder(model);          // 7
            HintService        hintService = new HintService(model, matchFinder);
            BlastResolver      blast       = new BlastResolver(model, _goalTracker);
            ComboResolver      combo       = new ComboResolver(model, mapper, anim, gameConfig);
            ExplosionResolver  explosion   = new ExplosionResolver(model, gameConfig, anim, _vfxService);
            SpecialItemFactory factory     = new SpecialItemFactory(model, _boardBuilder, mapper, gameConfig, anim);
            GravitySystem      gravity     = new GravitySystem(model, mapper, anim, this);
            CubeSpawner        spawner     = new CubeSpawner(model, mapper, anim, sprites,
                                                             _boardBuilder.CubePrefab, _itemsRoot, this);

            _moveExecutor = new MoveExecutor(model, matchFinder, hintService, blast, combo,
                                             explosion, factory, gravity, spawner, _goalTracker, this);
            _inputRouter.Initialize(model, mapper, _moveExecutor);

            _topBarView.Initialize(this, _goalTracker, sprites, tween, anim);  // 8

            _failPopup.Initialize(tween, anim,                                 // 9
                onClose:    game.GoToMainScene,
                onTryAgain: game.RestartLevel);
            _winCelebration.Initialize(tween, anim, onContinue: () =>
            {
                game.Progress.AdvanceLevel();
                game.GoToMainScene();
            });
            LevelWon    += OnLevelWon;
            LevelFailed += OnLevelFailed;

            hintService.Refresh();              // 10
            _inputRouter.SetEnabled(true);      // 11
        }

        protected override void OnDestroy()
        {
            LevelWon    -= OnLevelWon;
            LevelFailed -= OnLevelFailed;
            base.OnDestroy();
        }
```

`[IMPL]` `LevelSession` `Persistent => false` olduğu için `LevelScene` kapandığında yok olur; `LevelSession.Instance` bir sonraki yüklemede yeni örneği gösterir.

---


## 8. Board Modeli ve Item Hiyerarşisi (OOP Çekirdeği)

`[SPEC]` "Your code should follow Object Oriented Programming (OOP) principles such as encapsulation, inheritance, and polymorphism."
`[SPEC]` "The structure should be well-designed to make new additions and changes easily."

Bu bölüm, yukarıdaki iki cümlenin **somut** karşılığıdır. Üç prensip şu şekilde karşılanır:

- **Encapsulation** → `BoardModel` içindeki `GridItem[,]` dizisi dışarı **hiç** sızmaz; tüm erişim
  `IsInside` / `IsEmpty` / `Place` / `Clear` / indexer üzerinden yapılır.
- **Inheritance** → `GridItem` soyut kökü; `CubeItem`, `SpecialItem`, `ObstacleItem` ara katmanları.
- **Polymorphism** → `CanFall`, `BlocksFall`, `IsObstacleGoal`, `TryTakeDamage` davranışları
  tip başına override edilir; `GravitySystem`, `BlastResolver`, `GoalTracker` **tip kontrolü yapmadan**
  (`is StoneObstacle` gibi kontroller olmadan) çalışır.

---

### 8.1 `GridPosition` (Board/GridPosition.cs)

`[SPEC]` "Adjacent cubes should be direct neighbors, either horizontally or vertically."
→ Komşuluk **yalnızca 4 yön**: yukarı, aşağı, sol, sağ. **Çapraz komşuluk YOKTUR.**

`[IMPL]` `readonly struct` seçildi: değer tipi, kutulama yapmadan `HashSet`/`Dictionary` anahtarı olabilsin
diye `IEquatable<GridPosition>` implemente edilir (aksi halde `ValueType.Equals` reflection'a düşer).

```csharp
using System;
using System.Collections.Generic;

namespace BlastGame.Board
{
    /// <summary>
    /// Grid uzayında bir hücre koordinatı. (0,0) = board'un SOL ALT hücresi.
    /// X sağa, Y yukarı doğru artar. Level JSON'u da sol alttan başladığı için
    /// bu yön seçimi JSON okuma matematiğini sadeleştirir.
    /// </summary>
    public readonly struct GridPosition : IEquatable<GridPosition>
    {
        public readonly int X;
        public readonly int Y;

        public GridPosition(int x, int y)
        {
            X = x;
            Y = y;
        }

        // --- Sabit yönler: SADECE 4 (dikey + yatay). Çapraz YOK. ---
        public static readonly GridPosition Up    = new GridPosition(0, 1);
        public static readonly GridPosition Down  = new GridPosition(0, -1);
        public static readonly GridPosition Left  = new GridPosition(-1, 0);
        public static readonly GridPosition Right = new GridPosition(1, 0);

        public static readonly GridPosition Invalid = new GridPosition(int.MinValue, int.MinValue);

        /// <summary>Doğrudan komşu ofsetleri: yukarı, aşağı, sol, sağ.</summary>
        private static readonly GridPosition[] s_neighbourOffsets =
        {
            new GridPosition(0, 1),
            new GridPosition(0, -1),
            new GridPosition(-1, 0),
            new GridPosition(1, 0)
        };

        public const int NeighbourCount = 4;

        /// <summary>Salt-okunur görünüm; dizi referansı dışarı sızmaz.</summary>
        public static IReadOnlyList<GridPosition> NeighbourOffsets => s_neighbourOffsets;

        /// <summary>index 0..3 -> yukarı, aşağı, sol, sağ komşusu. Alokasyonsuz.</summary>
        public GridPosition GetNeighbour(int index)
        {
            GridPosition o = s_neighbourOffsets[index];
            return new GridPosition(X + o.X, Y + o.Y);
        }

        public bool IsValid => X != int.MinValue && Y != int.MinValue;

        public static GridPosition operator +(GridPosition a, GridPosition b)
            => new GridPosition(a.X + b.X, a.Y + b.Y);

        public static GridPosition operator -(GridPosition a, GridPosition b)
            => new GridPosition(a.X - b.X, a.Y - b.Y);

        public static bool operator ==(GridPosition a, GridPosition b)
            => a.X == b.X && a.Y == b.Y;

        public static bool operator !=(GridPosition a, GridPosition b)
            => a.X != b.X || a.Y != b.Y;

        public bool Equals(GridPosition other) => X == other.X && Y == other.Y;

        public override bool Equals(object obj) => obj is GridPosition other && Equals(other);

        public override int GetHashCode()
        {
            unchecked { return (X * 397) ^ Y; }
        }

        public override string ToString() => $"({X},{Y})";
    }
}
```

---

### 8.2 `BoardModel` (Board/BoardModel.cs)

`[IMPL]` **Saf C# sınıfı** — MonoBehaviour DEĞİL. Board'un mantıksal durumu; görsel taraf `BoardView`.
Dizi `private readonly`; hiçbir property/metot diziyi veya satır referansını dışarı vermez.

`[IMPL]` `Place`/`Clear`, item'ın `Footprint`'i kadar hücreye **aynı referansı** yazar/siler.
Bu sayede 2x2 Chalice Box tek nesne olarak yaşar (bkz. 8.7).

```csharp
using System;
using System.Collections.Generic;
using UnityEngine;
using BlastGame.Items;

namespace BlastGame.Board
{
    /// <summary>
    /// Board'un mantıksal durumu. Dışarıya SADECE davranış açar, veri yapısını açmaz.
    /// Çok hücreli (multi-cell) itemlerde, kapladığı TÜM hücreler AYNI referansı tutar.
    /// </summary>
    public sealed class BoardModel
    {
        private readonly GridItem[,] _cells;

        public int Width  { get; }
        public int Height { get; }

        public BoardModel(int width, int height)
        {
            if (width < 1 || height < 1)
                throw new ArgumentException($"Gecersiz board boyutu {width}x{height}");

            Width  = width;
            Height = height;
            _cells = new GridItem[width, height];
        }

        /// <summary>Board dışı okuma null döner; çağıran taraf sürekli sınır kontrolü yazmasın diye.</summary>
        public GridItem this[GridPosition p]
            => IsInside(p) ? _cells[p.X, p.Y] : null;

        public GridItem GetAt(int x, int y)
            => IsInside(new GridPosition(x, y)) ? _cells[x, y] : null;

        public bool IsInside(GridPosition p)
            => p.X >= 0 && p.X < Width && p.Y >= 0 && p.Y < Height;

        public bool IsEmpty(GridPosition p)
            => IsInside(p) && _cells[p.X, p.Y] == null;

        /// <summary>
        /// item'i anchor hücresi <paramref name="p"/> olacak şekilde yerleştirir.
        /// Footprint'i kadar hücrenin hepsine aynı referans yazılır.
        /// </summary>
        public void Place(GridItem item, GridPosition p)
        {
            if (item == null) throw new ArgumentNullException(nameof(item));

            Vector2Int fp = item.Footprint;
            for (int dx = 0; dx < fp.x; dx++)
            for (int dy = 0; dy < fp.y; dy++)
            {
                GridPosition c = new GridPosition(p.X + dx, p.Y + dy);
                if (!IsInside(c))
                    throw new ArgumentOutOfRangeException(nameof(p), $"{item.name} {p} icin {c} board disi");
                _cells[c.X, c.Y] = item;
            }

            item.Position = p;          // internal set -> sadece bu assembly
            item.OnPlaced(this, p);
        }

        /// <summary>
        /// p hücresindeki item'i board'dan siler. Çok hücreli item'de kapladığı
        /// TÜM hücreler temizlenir (p bunlardan herhangi biri olabilir).
        /// Sahne nesnesini yok etmez; onu çağıran (MoveExecutor) yapar.
        /// </summary>
        public void Clear(GridPosition p)
        {
            if (!IsInside(p)) return;

            GridItem item = _cells[p.X, p.Y];
            if (item == null) return;

            GridPosition anchor = item.Position;
            Vector2Int fp = item.Footprint;
            for (int dx = 0; dx < fp.x; dx++)
            for (int dy = 0; dy < fp.y; dy++)
            {
                GridPosition c = new GridPosition(anchor.X + dx, anchor.Y + dy);
                if (IsInside(c) && ReferenceEquals(_cells[c.X, c.Y], item))
                    _cells[c.X, c.Y] = null;
            }
        }

        /// <summary>
        /// Board'daki her item'i TEK KEZ döndürür (2x2 kutu 4 kez değil, 1 kez).
        /// GoalTracker ve HintService bunu kullanır.
        /// </summary>
        public IEnumerable<GridItem> EnumerateDistinctItems()
        {
            for (int y = 0; y < Height; y++)
            for (int x = 0; x < Width; x++)
            {
                GridItem item = _cells[x, y];
                if (item == null) continue;
                if (item.Position.X != x || item.Position.Y != y) continue; // sadece anchor'da say
                yield return item;
            }
        }
    }
}
```

---

### 8.3 `GridItem` soyut kökü (Items/GridItem.cs)

`[IMPL]` `GridItem` bir `MonoBehaviour`'dır: board'daki her mantıksal hücre bir sahne nesnesine
karşılık gelir; ayrı bir "view" eşlemesi tutmak gereksiz karmaşıklık üretir.

```csharp
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BlastGame.Board;

namespace BlastGame.Items
{
    /// <summary>Board'a konabilen her şeyin soyut kökü.</summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public abstract class GridItem : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer _renderer;

        /// <summary>Anchor hücre (çok hücreli itemlerde SOL-ALT hücre).</summary>
        public GridPosition Position { get; internal set; }

        /// <summary>Kapladığı hücre sayısı (genişlik, yükseklik). Varsayılan 1x1.</summary>
        public virtual Vector2Int Footprint => Vector2Int.one;

        /// <summary>Anchor'un okunabilir adı; Position ile aynı değer.</summary>
        public GridPosition AnchorPosition => Position;

        /// <summary>Gravity bu item'i aşağı taşıyabilir mi?</summary>
        public abstract bool CanFall { get; }

        /// <summary>Üstündeki itemlerin içinden geçmesini engeller mi?</summary>
        public abstract bool BlocksFall { get; }

        /// <summary>Level hedefi sayılan bir engel mi? (GoalTracker bunu sayar)</summary>
        public virtual bool IsObstacleGoal => false;

        /// <summary>
        /// Bu item'ın çizim katmanı ofseti (Bölüm 7.6 `SortingOffsets`).
        /// Türler override eder: `ObstacleItem` → `Obstacle`, `CubeItem` → `Cube`,
        /// `SpecialItem` → `SpecialItem`. Böylece sıralama da polimorfiktir.
        /// </summary>
        public abstract int SortingLayerOffset { get; }

        public SpriteRenderer Renderer => _renderer;

        protected virtual void Reset()
        {
            _renderer = GetComponent<SpriteRenderer>();
        }

        protected virtual void Awake()
        {
            if (_renderer == null) _renderer = GetComponent<SpriteRenderer>();
        }

        /// <summary>Board'a yerleştirildiğinde çağrılır (ilk kurulum + her gravity hareketi sonrası).</summary>
        public abstract void OnPlaced(BoardModel board, GridPosition p);

        /// <summary>Yok edilirken oynatılacak parçacık/efekt. Sahne nesnesini yok ETMEZ.</summary>
        public abstract void PlayDestroyVfx();

        /// <summary>
        /// Alt satırlar üstteki satırların önünde çizilir.
        /// [IMG] p3_board_with_all_items.png: alt satır küpleri üsttekilerin alt kenarını örtüyor.
        /// </summary>
        public virtual void SetSortingOrder(int order)
        {
            if (_renderer != null) _renderer.sortingOrder = order;
        }

        /// <summary>
        /// Toplanma/patlama sırasında item'ı geçici olarak diğerlerinin ÜSTÜNE çıkarır
        /// (`GameConfig.GatherSortingBoost`). Item board'dan sökülmeden önce kullanılır;
        /// [SPEC] "cubes need to animate to the clicked cell" sırasında uçan küpler
        /// komşularının altında kaybolmasın diye gereklidir.
        /// </summary>
        public void ApplySortingBoost(int boost)
        {
            if (_renderer != null) _renderer.sortingOrder += boost;
        }

        /// <summary>Anında konumlandırma (board kurulumu, snap).</summary>
        public void SnapTo(Vector3 world)
        {
            transform.position = world;
        }

        /// <summary>
        /// Kodla yazılmış lineer/eğrili hareket. Physics veya Animator KULLANILMAZ.
        /// Çağıran coroutine ile sürer: yield return item.MoveTo(...)
        /// </summary>
        public IEnumerator MoveTo(Vector3 worldTarget, float duration, AnimationCurve ease)
        {
            if (duration <= 0f)
            {
                transform.position = worldTarget;
                yield break;
            }

            Vector3 start = transform.position;
            float t = 0f;
            while (t < duration)
            {
                t += Time.deltaTime;
                float k = Mathf.Clamp01(t / duration);
                if (ease != null) k = ease.Evaluate(k);
                transform.position = Vector3.LerpUnclamped(start, worldTarget, k);
                yield return null;
            }
            transform.position = worldTarget;
        }

        /// <summary>Kapladığı tüm hücreler. 1x1 itemlerde tek eleman döner.</summary>
        public IEnumerable<GridPosition> OccupiedCells
        {
            get
            {
                Vector2Int fp = Footprint;
                for (int dx = 0; dx < fp.x; dx++)
                for (int dy = 0; dy < fp.y; dy++)
                    yield return new GridPosition(Position.X + dx, Position.Y + dy);
            }
        }
    }
}
```

---

### 8.4 Kalıtım ağacı

```
MonoBehaviour
└── GridItem                       (abstract)  Position, Footprint, CanFall, BlocksFall,
    │                                          IsObstacleGoal, OnPlaced, PlayDestroyVfx,
    │                                          SetSortingOrder, MoveTo
    │
    ├── CubeItem                               CubeColor Color, CubeVisualState VisualState
    │                                          CanFall=true, BlocksFall=true, IsObstacleGoal=false
    │
    ├── SpecialItem                (abstract) : IDamageable
    │   │                                       CanFall=true, BlocksFall=true, IsObstacleGoal=false
    │   │                                       abstract IEnumerator Explode(...)
    │   ├── RocketItem                          RocketOrientation Orientation (Horizontal|Vertical)
    │   └── TntItem
    │
    └── ObstacleItem               (abstract) : IDamageable
        │                                       IsObstacleGoal=true, BlocksFall=true
        ├── VaseObstacle                        CanFall=true   (health 2)
        ├── StoneObstacle                       CanFall=false  (health 1)
        └── ChaliceBoxObstacle                  CanFall=false, Footprint=(2,2)
```

Arayüzler:

```
IDamageable  -> SpecialItem, ObstacleItem (ve türevleri)
IFallable    -> CubeItem, SpecialItem, VaseObstacle
```

---

### 8.5 Arayüzler ve hasar veri tipleri (Items/IDamageable.cs, IFallable.cs, DamageInfo.cs)

`[SPEC]` Vase: "It takes no more than one damage from a single blast."
`[SPEC]` Chalice Box door phase: "Each damage source deals exactly 1 damage, regardless of how many cells are hit."
→ Bu iki cümle, **aynı hasar kaynağının aynı hedefe iki kez saymamasını** zorunlu kılar.
`SourceId` alanı tam olarak bunun için vardır: her blast / her patlama benzersiz bir id alır.

```csharp
namespace BlastGame.Items
{
    /// <summary>Hasar alabilen her şey (engeller + özel itemler).</summary>
    public interface IDamageable
    {
        /// <summary>true = hasar uygulandı; false = bu kaynaktan hasar almadı (bağışık ya da tekrar).</summary>
        bool TryTakeDamage(in DamageInfo info);

        /// <summary>Hasar sonrası yok olmaya hazır mı?</summary>
        bool IsDestroyed { get; }
    }
}
```

```csharp
using BlastGame.Board;
using BlastGame.Config;

namespace BlastGame.Items
{
    /// <summary>
    /// GravitySystem'in taşıyabildiği itemler.
    /// [SPEC] "All falling objects can fall down to empty cells only in the vertical direction."
    /// </summary>
    public interface IFallable
    {
        bool CanFall { get; }
        GridPosition Position { get; }

        /// <summary>
        /// Düşüş bittiğinde çağrılır: iniş squash/bounce efekti buradan tetiklenir.
        /// `config` dışarıdan verilir — hiçbir item singleton/statik config aramaz (DI kuralı).
        /// </summary>
        void OnFallLanded(GridPosition finalPosition, AnimationConfig config);
    }
}
```

```csharp
namespace BlastGame.Items
{
    public enum DamageSourceType
    {
        /// <summary>[SPEC] "Takes damage from an adjacent blast" — küp grubu patlamasının komşusu olmak.</summary>
        AdjacentBlast,
        /// <summary>[SPEC] "or from a special item explosion" — roket/TNT/combo patlaması.</summary>
        SpecialExplosion
    }

    /// <summary>Tek bir hasar olayı.</summary>
    public readonly struct DamageInfo
    {
        /// <summary>Hasarın türü. Stone SADECE SpecialExplosion kabul eder.</summary>
        public readonly DamageSourceType SourceType;

        /// <summary>
        /// Hasar miktarı. Chalice Box'ın chalice fazı dışında hemen hemen her yerde 1'dir.
        /// [SPEC] "Special item explosions deal damage equal to the number of affected cells.
        ///         Adjacent blasts deal damage equal to the number of adjacent cubes."
        /// </summary>
        public readonly int Amount;

        /// <summary>
        /// Bu hasarı üreten olayın benzersiz kimliği.
        /// Aynı SourceId aynı hedefe ikinci kez hasar YAZAMAZ (Vase + ChaliceBox door fazı).
        /// </summary>
        public readonly int SourceId;

        public DamageInfo(DamageSourceType sourceType, int amount, int sourceId)
        {
            SourceType = sourceType;
            Amount     = amount;
            SourceId   = sourceId;
        }

        public static DamageInfo Blast(int amount, int sourceId)
            => new DamageInfo(DamageSourceType.AdjacentBlast, amount, sourceId);

        public static DamageInfo Explosion(int amount, int sourceId)
            => new DamageInfo(DamageSourceType.SpecialExplosion, amount, sourceId);
    }
}
```

`[IMPL]` `SourceId` üretimi: `DamageSourceIdGenerator.Next()` gibi ayrı bir sınıf **yok**;
`BlastResolver` içinde `private int _sourceCounter;` sayacı tutulur; `BlastResolver.NextSourceId()`
projedeki **tek** id kaynağıdır. `MoveExecutor.NextSourceId()` ona yönlendirir
(bkz. Bölüm 11 adım 4-5 ve Bölüm 16.2).

---

### 8.5b Ara soyut katmanlar (Items/Specials/SpecialItem.cs, Items/Obstacles/ObstacleItem.cs)

`[IMPL]` Bu iki sınıf, alt tiplerin ortak davranışını tek yerde toplar; somut tipler
(`RocketItem`, `TntItem`, `VaseObstacle`, `StoneObstacle`) Bölüm 13-15'te implemente edilir.

```csharp
// Assets/_Project/Scripts/Items/Specials/SpecialItem.cs
using BlastGame.Board;
using BlastGame.Config;     // AnimationConfig
using BlastGame.Vfx;        // FallAnimator (Bölüm 12.4)
using UnityEngine;

namespace BlastGame.Items
{
    /// <summary>
    /// Roket ve TNT'nin ortak tabanı — TEK DOĞRU TANIM.
    /// [SPEC] "Special items will fall down to empty cells only in the vertical direction."
    /// [SPEC] "Special items will explode when tapped or get damaged by another special item."
    ///
    /// DİKKAT: `SpecialItem` `IDamageable` **DEĞİLDİR**. Özel item hasar almaz; hasar aldığında
    /// PATLAR. Patlama zinciri `ExplosionResolver` içinde `IsConsumed` bayrağıyla yönetilir
    /// (Bölüm 15.7) — `TryTakeDamage` yoluyla değil. Bu yüzden `BlastResolver`, bir hücrede
    /// özel item bulduğunda `IDamageable` aramaz, doğrudan zincir kuyruğuna alır.
    /// </summary>
    public abstract class SpecialItem : GridItem, IFallable
    {
        /// <summary>Roket mi TNT mi? Combo tespiti ve fabrika bunu okur (enum: Bölüm 13.5).</summary>
        public abstract SpecialItemKind Kind { get; }

        public override bool CanFall    => true;   // [SPEC] "will fall down to empty cells"
        public override bool BlocksFall => true;   // [SPEC] "Cubes cannot fall through ... special items"
        public override int  SortingLayerOffset => SortingOffsets.SpecialItem;

        /// <summary>Zincir/combo çift-tetikleme korumasında kimlik (Bölüm 15.7).</summary>
        public int ItemId => GetInstanceID();

        /// <summary>Bu item bu hamlede zaten patladı/tüketildi mi?</summary>
        public bool IsConsumed { get; private set; }

        public override void OnPlaced(BoardModel board, GridPosition p)
        {
            Position = p;
            IsConsumed = false;
            SetSortingOrder(SortingOffsets.ForRow(board.Height, p.Y, SortingOffsets.SpecialItem));
        }

        /// <summary>Patlama sırasında board'dan sökülürken çağrılır; bir daha zincire girmez.</summary>
        public void MarkConsumed() => IsConsumed = true;

        // --- IFallable ---
        public void OnFallLanded(GridPosition finalPosition, AnimationConfig config)
            => StartCoroutine(FallAnimator.LandingSquash(transform, config));
    }
}
```

`[IMPL]` `RocketOrientation` enum'u ayrı bir dosyadadır (`Items/Specials/RocketOrientation.cs`) ve
**tam tanımı Bölüm 13.5'tedir**; burada tekrarlanmaz. `SpecialItemKind` enum'u da aynı bölümdedir.

> **TEK DOĞRU KAYNAK — `ObstacleItem`.** Engellerin ortak soyut tabanının **tam kodu Bölüm 17.0'dadır**
> (`_health`, `_lastSourceId`, `ConsumeSource(int)`, `GoalKind`, `DestroyVfxDelay`, `IsDestroyed`).
> Burada tekrarlanmaz. Bu bölümün bilmesi gereken tek şey imzasıdır:
> `public abstract class ObstacleItem : GridItem, IDamageable` — `BlocksFall => true`,
> `IsObstacleGoal => true`, `CanFall` türlerde override edilir (Vase `true`, Stone/ChaliceBox `false`).

`[IMPL]` Patlama **davranışı** `SpecialItem` üzerinde DEĞİLDİR: şekil üretimi ve hasar dağıtımı
`ExplosionResolver` (Bölüm 15) ile `BlastResolver` (Bölüm 16) içindedir. Böylece `Items` katmanı
`Gameplay` katmanına bağımlı olmaz (Bölüm 4.1 katman yönü) ve `ExplosionContext` gibi ek bir
taşıyıcı tipe ihtiyaç kalmaz.

---

### 8.6 Polimorfizm tablosu — davranışın PDF karşılığı

| Somut tip | `CanFall` | `BlocksFall` | `IsObstacleGoal` | `TryTakeDamage` davranışı | Dayanak |
|---|---|---|---|---|---|
| `CubeItem` | `true` | `true` | `false` | `IDamageable` implemente **etmez**; küp yalnızca kendi grubu patlatılınca yok olur | `[SPEC]` "New random cubes should fall from atop the grid." + `[SPEC]` "Cubes cannot fall through other cubes, special items, or obstacles." |
| `RocketItem` | `true` | `true` | `false` | Her iki kaynak türünden de tetiklenir → hasar almaz, **patlar** (zincir) | `[SPEC]` "Special items will explode when tapped or get damaged by another special item." + `[SPEC]` "Special items will fall down to empty cells only in the vertical direction." |
| `TntItem` | `true` | `true` | `false` | Aynı: hasar alınca patlar (zincir) | aynı iki cümle |
| `VaseObstacle` | `true` | `true` | `true` | `AdjacentBlast` **ve** `SpecialExplosion` kabul eder; her kaynaktan **en fazla 1** hasar (`SourceId` filtresi); health 2 → 0'da yok olur | `[SPEC]` "Takes damage from an adjacent blast, or from a special item explosion." / "Falls down to empty cells." / "Can be cleared with two damages. It takes no more than one damage from a single blast." |
| `StoneObstacle` | `false` | `true` | `true` | **Yalnızca** `SpecialExplosion`; `AdjacentBlast` gelirse `false` döner; health 1 → tek hasarda yok olur | `[SPEC]` "Takes damage only from a special item explosion." / "Does not fall down to empty cells." / "Can be cleared with one damage." |
| `ChaliceBoxObstacle` | `false` | `true` | `true` | **Door fazı:** her kaynaktan tam **1** hasar (kaç hücreye değdiği önemsiz); kapı kırılınca chalice fazına geçer. **Chalice fazı:** `Amount` kadar kadeh toplanır. Hedef 10 kadeh | `[SPEC]` "It is a 2x2 item and it does not fall down to empty cells." / "Door phase: Each damage source deals exactly 1 damage, regardless of how many cells are hit." / "Chalice phase: ... Each point of damage collects 1 chalice." / "Goal: Collect 10 chalices." |

**Not (BlocksFall hepsi `true`):** `[SPEC]` "Cubes cannot fall through other cubes, special items, or
obstacles." — cümle üç tipin **hepsini** tek tek sayıyor, dolayısıyla `BlocksFall` hiçbir tipte `false`
değildir. Alan yine de `abstract` bırakılır ki ileride "içinden geçilebilen" bir item eklenirse
`GravitySystem`'e dokunmadan eklenebilsin (`[SPEC]` "make new additions and changes easily").

---

### 8.7 `CubeColor` ve `CubeItem` (Items/Cubes/)

`[SPEC]` "There are four types (colors) of Cubes."

```csharp
namespace BlastGame.Items
{
    public enum CubeColor { Red = 0, Green = 1, Blue = 2, Yellow = 3 }

    public static class CubeColorExtensions
    {
        public const int Count = 4;

        /// <summary>Asset dosya adı ön eki: red / green / blue / yellow.</summary>
        public static string ToAssetKey(this CubeColor c)
        {
            switch (c)
            {
                case CubeColor.Red:    return "red";
                case CubeColor.Green:  return "green";
                case CubeColor.Blue:   return "blue";
                default:               return "yellow";
            }
        }
    }
}
```

`[IMG]` `p3_rocket_hint.png` + `p3_board_with_all_items.png`: bir küpün üç ayrı görsel durumu var —
normal ikon (yaprak/alev/kalkan/şimşek), roket ikonu, TNT (yıldız/patlama) ikonu. Küp **rengi**
değişmez, yalnızca üzerindeki kabartma ikon değişir. Bu yüzden hint bir "ek sprite katmanı" değil,
**küpün kendi sprite'ının değişmesi**dir (`Cubes/DefaultState` ↔ `Cubes/RocketState` ↔ `Cubes/TntState`).

```csharp
using UnityEngine;
using BlastGame.Board;
using BlastGame.Config;

namespace BlastGame.Items
{
    /// <summary>Küpün görsel durumu; SADECE ikon değişir, renk sabit kalır.</summary>
    public enum CubeVisualState
    {
        Default,     // Cubes/DefaultState/{color}.png
        RocketHint,  // Cubes/RocketState/{color}_rocket.png
        TntHint      // Cubes/TntState/{color}_tnt.png
    }

    public sealed class CubeItem : GridItem, IFallable
    {
        [SerializeField] private CubeColor _color;

        private ItemSpriteLibrary _sprites;
        private CubeVisualState _visualState = CubeVisualState.Default;

        public CubeColor Color => _color;
        public CubeVisualState VisualState => _visualState;

        public override bool CanFall => true;      // [SPEC] "New random cubes should fall from atop the grid."
        public override bool BlocksFall => true;   // [SPEC] "Cubes cannot fall through other cubes..."

        /// <summary>BoardBuilder tarafından instantiate sonrası çağrılır.</summary>
        public void Initialize(CubeColor color, ItemSpriteLibrary sprites)
        {
            _color   = color;
            _sprites = sprites;
            _visualState = CubeVisualState.Default;
            ApplySprite();
        }

        public override int SortingLayerOffset => SortingOffsets.Cube;

        public override void OnPlaced(BoardModel board, GridPosition p)
        {
            SetSortingOrder(SortingOffsets.ForRow(board.Height, p.Y, SortingLayerOffset));
        }

        /// <summary>
        /// Hint görselini değiştirir. Aynı duruma tekrar geçiş no-op'tur (gereksiz sprite atama yok).
        /// </summary>
        public void SetVisualState(CubeVisualState state)
        {
            if (_visualState == state) return;
            _visualState = state;
            ApplySprite();
            PlayHintTransition();   // [FREE]
        }

        private void ApplySprite()
        {
            if (_sprites == null || Renderer == null) return;
            Renderer.sprite = _sprites.GetCubeSprite(_color, _visualState);
        }

        /// <summary>[FREE] "Try to make nice animations as best as you can."</summary>
        private void PlayHintTransition()
        {
            // Kısa bir "pop": scale 1 -> 1.12 -> 1, kodla, ~0.12 sn.
            StopCoroutine(nameof(HintPopRoutine));
            StartCoroutine(nameof(HintPopRoutine));
        }

        private System.Collections.IEnumerator HintPopRoutine()
        {
            const float half = 0.06f;
            Vector3 baseScale = Vector3.one;
            Vector3 peak = baseScale * 1.12f;

            for (float t = 0f; t < half; t += Time.deltaTime)
            {
                transform.localScale = Vector3.Lerp(baseScale, peak, t / half);
                yield return null;
            }
            for (float t = 0f; t < half; t += Time.deltaTime)
            {
                transform.localScale = Vector3.Lerp(peak, baseScale, t / half);
                yield return null;
            }
            transform.localScale = baseScale;
        }

        public override void PlayDestroyVfx()
        {
            VfxService.InstanceOrNull?.SpawnCubeBurst(_color, transform.position);
        }

        /// <summary>
        /// Partikül OYNATMADAN yok eder. [SPEC] "cubes need to animate to the clicked cell and
        /// create a Special Item" — bu küpler kırılmaz, özel item'e **emilir**; kırılma partikülü
        /// oynatmak görsel olarak yanlış olurdu (Bölüm 13.4 `PlayGatherAnimation` sonu).
        /// </summary>
        public void DespawnSilently()
        {
            Destroy(gameObject);
        }

        // --- IFallable ---
        public void OnFallLanded(GridPosition finalPosition, AnimationConfig config)
        {
            StartCoroutine(FallAnimator.LandingSquash(transform, config));  // bkz. Bölüm 12.4
        }
    }
}
```

`[IMPL]` Sıralama **tek bir yerden** gelir: `SortingOffsets.ForRow(boardHeight, y, layerOffset)`
= `(boardHeight - y) * 10 + layerOffset` (Bölüm 7.6). `BoardSorting` adında ikinci bir yardımcı
sınıf **yoktur**; her `GridItem.OnPlaced` kendi katman ofsetini (`Obstacle`/`Cube`/`SpecialItem`)
geçirir — bu, polimorfizmin sıralamaya yansımasıdır.
`[IMG]` `p3_board_with_all_items.png`: alt satırdaki küpler üst satırdakilerin alt kenarını örter,
yani **Y küçüldükçe sortingOrder büyür**. `*10` boşluğu, patlama sırasında geçici olarak öne alınan
nesneler için ara değer bırakır.

---

### 8.8 Chalice Box'ın 2x2 özel durumu

`[SPEC]` "It is a 2x2 item and it does not fall down to empty cells."
`[IMG]` `p3_board_with_all_items.png`: sol alttaki yeşil dolaplar açıkça **2 hücre genişliğinde ve
2 hücre yüksekliğinde** tek bir görsel nesne (300x300 px sprite = 2x2 hücre).

**Kural:** Tek bir `ChaliceBoxObstacle` MonoBehaviour, board'da **4 hücreyi** işgal eder ve
`BoardModel`'de bu 4 hücrenin **hepsi aynı referansı** tutar.

**Anchor:** sol-alt hücre (`cbBL`'in bulunduğu hücre). `Position` = anchor.
`OccupiedCells` = { (ax,ay), (ax+1,ay), (ax,ay+1), (ax+1,ay+1) }.

**Komşuluk tekilleştirmesi (kritik):** Bir küp grubunun komşularını toplarken aynı Chalice Box
4 hücreden birden komşu görünebilir. Bu durumda 4 kez hasar uygulanması `[SPEC]` "Each damage source
deals exactly 1 damage, regardless of how many cells are hit" cümlesine **aykırı** olur.
Çözüm iki katmanlı ve ikisi de gereklidir:

1. Komşu toplarken `HashSet<GridItem>` kullanılır → aynı referans bir kez toplanır.
2. `TryTakeDamage` içinde `SourceId` filtresi vardır → farklı yollardan gelen aynı olay yine sayılmaz.

> **TEK DOĞRU KAYNAK — `ChaliceBoxObstacle` / `ChaliceBoxPhase` / `ChaliceBoxView`.**
> Tam kod **Bölüm 17.3.3 ve 17.3.4'tedir**; burada tekrarlanmaz. Bu bölümün konusu yalnızca
> 2x2 item'in **board modeli** tarafıdır:
>
> - `Footprint => new Vector2Int(2, 2)`; anchor = **sol-alt** hücre (JSON'daki `cbBL`).
> - `BoardModel.Place` aynı referansı 4 hücreye yazar, `BoardModel.Clear` 4 hücreyi birden boşaltır.
> - `OccupiedCells` = { (ax,ay), (ax+1,ay), (ax,ay+1), (ax+1,ay+1) } — `GridItem`'dan miras alınır,
>   `ChaliceBoxObstacle` bunu **override etmez**.
> - `[SPEC]` "It is a 2x2 item and it does not fall down to empty cells." → `CanFall => false`.
>
> Faz sayısı **ikidir** (`Door`, `Chalice`); üçüncü bir `Cleared` fazı YOKTUR — kutunun temizlenmesi
> `ObstacleItem.IsDestroyed` (`_health <= 0`) ile ifade edilir (Bölüm 17.0).
>
> Yukarıdaki iki katmanlı tekilleştirme (`HashSet<GridItem>` + `SourceId` filtresi) `ObstacleItem`
> tabanındaki `ConsumeSource(int sourceId)` yardımcısıyla uygulanır.

`[IMPL]` `_lastSourceId` alanı `TryTakeDamage`'in ilk satırında güncellenir; bu, hem
door fazındaki "1 damage per source" kuralını hem de chalice fazında aynı patlamanın 2 kez
sayılmasını tek yerde engeller. `Amount` üretimi (kaç hücre etkilendi / kaç komşu küp vardı)
Bölüm 13-14'ün sorumluluğudur; bu sınıf yalnızca gelen `Amount`'u kadehe çevirir.

---

### 8.9 Multi-cell genişletilebilirliği

`[SPEC]` "The structure should be well-designed to make new additions and changes easily."

`GridItem.Footprint` (`Vector2Int`) tek başına genişletme noktasıdır. Sistemlerin hiçbiri
"2" sayısını sabit yazmaz:

- `BoardModel.Place/Clear` → `Footprint.x * Footprint.y` hücreye yazar/siler.
- `BoardModel.EnumerateDistinctItems` → yalnızca anchor hücresinde sayar.
- `GravitySystem` → bariyer atlarken `writeY = item.Position.Y + item.Footprint.y` kullanır.
- `BoardCoordinateMapper.CellToWorld(anchor, footprint)` → çok hücreli item'ı bloğun geometrik
  merkezine yerleştirir.

Yarın 3x3 bir engel eklemek için gereken tek şey: `Footprint => new Vector2Int(3,3)` override'ı,
bir prefab ve `BoardBuilder`'da kod eşlemesi. Diğer hiçbir dosya değişmez.

```csharp
// BoardCoordinateMapper (tam tanımı Bölüm 7'de) — çok hücreli yerleşimin imzası:
// public Vector3 CellToWorld(GridPosition anchor, Vector2Int footprint);
//   -> merkez = origin + cellSize * (anchor + (footprint - 1) * 0.5f)
```

---

## 9. Level Yükleme → Board Kurulumu

`[SPEC]` "grid: a list of items starts from the bottom left of the grid and continues horizontally,
ends at the top right of the grid."
→ `grid[i]` → `x = i % grid_width`, `y = i / grid_width`, ve **y=0 en alt satırdır**.
`GridPosition`'ın Y-yukarı seçimi (8.1) bu formülü birebir karşılar.

`[SPEC]` "The grid can have a width and height of six to ten cells."
→ `LevelRepository.Load` sonrası doğrulama: `6 <= grid_width <= 10` ve `6 <= grid_height <= 10`,
ayrıca `grid.Length == grid_width * grid_height`. Sağlanmıyorsa `Debug.LogError` + level yüklenmez.
(10 level'ın hepsi bu doğrulamadan geçer — SPEC_SOURCE Bölüm E tablosu.)

---

### 9.1 14 kodun tamamının eşlemesi

`[SPEC]` Sayfa 4'teki kod listesi birebir:

| JSON kodu | `LevelItemCode` | Üretilen nesne | Not |
|---|---|---|---|
| `r` | `Red` | `CubeItem(CubeColor.Red)` | `Cubes/DefaultState/red.png` |
| `g` | `Green` | `CubeItem(CubeColor.Green)` | `green.png` |
| `b` | `Blue` | `CubeItem(CubeColor.Blue)` | `blue.png` |
| `y` | `Yellow` | `CubeItem(CubeColor.Yellow)` | `yellow.png` |
| `rand` | `Random` | `CubeItem(rastgele 4 renkten biri)` | `[SPEC]` "rand: One of random colors(r, g, b, y)" |
| `vro` | `VerticalRocket` | `RocketItem(RocketOrientation.Vertical)` | `vertical_rocket.png` |
| `hro` | `HorizontalRocket` | `RocketItem(RocketOrientation.Horizontal)` | `horizontal_rocket.png` |
| `t` | `Tnt` | `TntItem` | `TNT.png` |
| `s` | `Stone` | `StoneObstacle` | `stone.png`, health 1 |
| `v` | `Vase` | `VaseObstacle` | `vase_01.png` (health 2) → hasar sonrası `vase_02.png` |
| `cbBL` | `ChaliceBoxBL` | **anchor** → 1 adet `ChaliceBoxObstacle` | 2x2 bloğun sol-alt köşesi |
| `cbBR` | `ChaliceBoxBR` | (anchor'a bağlanır) | ayrı nesne üretilmez |
| `cbTL` | `ChaliceBoxTL` | (anchor'a bağlanır) | ayrı nesne üretilmez |
| `cbTR` | `ChaliceBoxTR` | (anchor'a bağlanır) | ayrı nesne üretilmez |

> **TEK DOĞRU KAYNAK — `LevelItemCode` + string ayrıştırıcı.**
> `enum LevelItemCode` ve `static class LevelItemCodeParser` (`TryParse(string, out LevelItemCode)`)
> **tam kodu Bölüm 5.2'dedir** (`Assets/_Project/Scripts/Data/LevelItemCode.cs`). Burada
> tekrarlanmaz; ikinci bir `LevelItemCodes` sınıfı **yazılmaz**. Bu bölüm yalnızca 14 kodun
> **board'a ne ürettiğini** tarif eder (yukarıdaki tablo).

```

---

### 9.2 `BoardBuilder` (Board/BoardBuilder.cs)

`[IMPL]` `BoardBuilder`, `LevelData`'yı iki geçişte işler:
**1. geçiş** kodları `LevelItemCode[,]`'e çevirir ve doğrular;
**2. geçiş** hücre hücre gezip prefab instantiate eder ve `BoardModel`'e yerleştirir.
İki geçiş gerekir çünkü Chalice Box birleştirmesi komşu hücrelere bakmayı zorunlu kılar.

```csharp
using System;
using UnityEngine;
using BlastGame.Data;
using BlastGame.Items;
using BlastGame.Config;

namespace BlastGame.Board
{
    public sealed class BoardBuilder : MonoBehaviour
    {
        [Header("Item Prefabs")]
        [SerializeField] private CubeItem            _cubePrefab;
        [SerializeField] private RocketItem          _rocketPrefab;
        [SerializeField] private TntItem             _tntPrefab;
        [SerializeField] private StoneObstacle       _stonePrefab;
        [SerializeField] private VaseObstacle        _vasePrefab;
        [SerializeField] private ChaliceBoxObstacle  _chaliceBoxPrefab;

        [Header("Config")]
        [SerializeField] private ItemSpriteLibrary _sprites;
        [SerializeField] private GameConfig        _config;   // engel canları (Bölüm 18.10)

        /// <summary>
        /// `CubeSpawner` yeni küpleri bu prefabtan üretir (Bölüm 12.6); prefab sahipliği
        /// TEK yerdedir: `BoardBuilder`. İkinci bir prefab alanı tanımlanmaz.
        /// </summary>
        public CubeItem CubePrefab => _cubePrefab;

        private BoardCoordinateMapper _mapper;
        private Transform _itemRoot;

        /// <summary>
        /// LevelData'dan dolu bir BoardModel üretir ve sahne nesnelerini itemRoot altına kurar.
        /// </summary>
        public BoardModel Build(LevelData data, Transform itemRoot, BoardCoordinateMapper mapper)
        {
            _itemRoot = itemRoot;
            _mapper   = mapper;

            int w = data.grid_width;
            int h = data.grid_height;

            // --- 1. GEÇİŞ: kodları çöz ---
            var codes = new LevelItemCode[w, h];
            for (int i = 0; i < data.grid.Length; i++)
            {
                int x = i % w;
                int y = i / w;                       // [SPEC] "starts from the bottom left ... ends at the top right"
                if (!LevelItemCodeParser.TryParse(data.grid[i], out LevelItemCode code))
                {
                    Debug.LogError($"[BoardBuilder] level {data.level_number}: bilinmeyen kod '{data.grid[i]}' @ index {i}. 'rand' varsayildi.");
                    code = LevelItemCode.Random;
                }
                codes[x, y] = code;
            }

            // --- 2. GEÇİŞ: nesneleri kur ---
            var board = new BoardModel(w, h);
            var consumed = new bool[w, h];           // chalice box'ın 4 hücresi tek kez işlensin

            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                if (consumed[x, y]) continue;

                var pos  = new GridPosition(x, y);
                var code = codes[x, y];

                if (LevelItemCodeParser.IsChaliceBoxPart(code))
                {
                    BuildChaliceBox(board, codes, consumed, pos, data.level_number);
                    continue;
                }

                GridItem item = CreateSingleCellItem(code);
                if (item == null) continue;

                board.Place(item, pos);
                item.SnapTo(_mapper.CellToWorld(pos, item.Footprint));
                consumed[x, y] = true;
            }

            return board;
        }

        // ---------------------------------------------------------------- ÇALIŞMA ZAMANI ÜRETİMİ
        // Prefablar YALNIZCA bu sınıfta tutulur (tek sahiplik). `SpecialItemFactory` hamle
        // sırasında özel item doğururken bu iki metodu çağırır.

        /// <summary>Yeni bir roket üretir (yönü çağıran verir).</summary>
        public RocketItem SpawnRocket(GridPosition at)
        {
            RocketItem rocket = Instantiate(_rocketPrefab, _itemRoot);
            rocket.Initialize(_sprites, RocketOrientation.Horizontal);
            rocket.SnapTo(_mapper.CellToWorld(at, rocket.Footprint));
            return rocket;
        }

        /// <summary>Yeni bir TNT üretir.</summary>
        public TntItem SpawnTnt(GridPosition at)
        {
            TntItem tnt = Instantiate(_tntPrefab, _itemRoot);
            tnt.Initialize(_sprites);
            tnt.SnapTo(_mapper.CellToWorld(at, tnt.Footprint));
            return tnt;
        }

        private GridItem CreateSingleCellItem(LevelItemCode code)
        {
            switch (code)
            {
                case LevelItemCode.Red:    return NewCube(CubeColor.Red);
                case LevelItemCode.Green:  return NewCube(CubeColor.Green);
                case LevelItemCode.Blue:   return NewCube(CubeColor.Blue);
                case LevelItemCode.Yellow: return NewCube(CubeColor.Yellow);
                case LevelItemCode.Random: return NewCube(RandomCubeColor());

                case LevelItemCode.VerticalRocket:
                {
                    var r = Instantiate(_rocketPrefab, _itemRoot);
                    r.Initialize(_sprites, RocketOrientation.Vertical);   // [SPEC] "vro: Vertical Rocket"
                    return r;
                }
                case LevelItemCode.HorizontalRocket:
                {
                    var r = Instantiate(_rocketPrefab, _itemRoot);
                    r.Initialize(_sprites, RocketOrientation.Horizontal); // [SPEC] "hro: Horizontal Rocket"
                    return r;
                }

                // DİKKAT: Her engel/özel item `Initialize` ile KURULUR. Atlanırsa `_health == 0`
                // kalır ve engel daha başlangıçta "yok edilmiş" sayılır (`IsDestroyed == true`),
                // hiçbir hasarı kabul etmez; ayrıca sprite'ı atanmaz.
                case LevelItemCode.Tnt:
                {
                    var tnt = Instantiate(_tntPrefab, _itemRoot);
                    tnt.Initialize(_sprites);
                    return tnt;
                }
                case LevelItemCode.Stone:
                {
                    var s = Instantiate(_stonePrefab, _itemRoot);
                    s.Initialize(_config, _sprites);   // [SPEC] "Can be cleared with one damage."
                    return s;
                }
                case LevelItemCode.Vase:
                {
                    var v = Instantiate(_vasePrefab, _itemRoot);
                    v.Initialize(_config, _sprites);   // [SPEC] "Can be cleared with two damages."
                    return v;
                }

                default:
                    Debug.LogError($"[BoardBuilder] islenemeyen kod {code}");
                    return null;
            }
        }

        private CubeItem NewCube(CubeColor color)
        {
            var cube = Instantiate(_cubePrefab, _itemRoot);
            cube.Initialize(color, _sprites);
            return cube;
        }

        /// <summary>
        /// [SPEC] "rand: One of random colors(r, g, b, y)"
        /// [IMPL] Doküman "başlangıçta eşleşme olmasın" gibi HİÇBİR kısıt koymuyor
        ///        -> düz uniform rastgele. Kısıt EKLENMEZ.
        /// </summary>
        public static CubeColor RandomCubeColor()
            => (CubeColor)UnityEngine.Random.Range(0, CubeColorExtensions.Count);
    }
}
```

---

### 9.3 Chalice Box birleştirme algoritması

`cbBL` bulunduğunda tek bir `ChaliceBoxObstacle` üretilir ve 4 hücreye aynı referans yazılır:

- `cbBL` @ (x, y) — **anchor**
- `cbBR` beklenen @ (x+1, y)
- `cbTL` beklenen @ (x, y+1)
- `cbTR` beklenen @ (x+1, y+1)

`cbBR` / `cbTL` / `cbTR` ile **başlanmaz**: tarama sırası (y artan, x artan) `cbBL`'i her zaman
önce görür. Yine de savunmacı davranmak için, `cbBL` olmayan bir parça `consumed` işaretlenmemiş
halde karşılaşılırsa bu **bozuk veri**dir ve loglanır.

```csharp
private void BuildChaliceBox(BoardModel board, LevelItemCode[,] codes, bool[,] consumed,
                             GridPosition p, int levelNumber)
{
    if (codes[p.X, p.Y] != LevelItemCode.ChaliceBoxBL)
    {
        // Buraya düşmek = eşleşmemiş bir köşe kodu. Level datası bozuk.
        Debug.LogError($"[BoardBuilder] level {levelNumber}: eslesmemis chalice box parcasi " +
                       $"{codes[p.X, p.Y]} @ {p}. Hucre BOS birakildi.");
        consumed[p.X, p.Y] = true;
        return;
    }

    int w = board.Width, h = board.Height;
    bool fits = p.X + 1 < w && p.Y + 1 < h;
    bool cornersOk = fits
        && codes[p.X + 1, p.Y]     == LevelItemCode.ChaliceBoxBR
        && codes[p.X,     p.Y + 1] == LevelItemCode.ChaliceBoxTL
        && codes[p.X + 1, p.Y + 1] == LevelItemCode.ChaliceBoxTR;

    if (!cornersOk)
    {
        Debug.LogError($"[BoardBuilder] level {levelNumber}: cbBL @ {p} icin eksik/yanlis kose " +
                       $"(beklenen cbBR/cbTL/cbTR). Kutu OLUSTURULMADI, 4 hucre bos birakildi.");
        consumed[p.X, p.Y] = true;
        if (p.X + 1 < w) consumed[p.X + 1, p.Y] = true;
        if (p.Y + 1 < h) consumed[p.X, p.Y + 1] = true;
        if (fits)        consumed[p.X + 1, p.Y + 1] = true;
        return;
    }

    var box = Instantiate(_chaliceBoxPrefab, _itemRoot);
    box.Initialize(_config, _sprites);   // [SPEC] "Goal: Collect 10 chalices." + door fazı canı
    box.SetOrigin(p);                    // anchor = cbBL (sol-alt hücre)

    // Tek referans, 4 hücre: BoardModel.Place bunu Footprint(2,2) sayesinde kendisi yapar.
    board.Place(box, p);
    box.SnapTo(_mapper.CellToWorld(p, box.Footprint));

    consumed[p.X,     p.Y]     = true;
    consumed[p.X + 1, p.Y]     = true;
    consumed[p.X,     p.Y + 1] = true;
    consumed[p.X + 1, p.Y + 1] = true;
}
```

**Gerçek level yerleşimleri (SPEC_SOURCE Bölüm D/E'den doğrulanmış, `y=0` en alt satır):**

| Level | Kutu adedi | Anchor (`cbBL`) hücreleri | Not |
|---|---|---|---|
| `level_03` (10x8) | 4 | (0,0), (3,0), (5,0), (8,0) | Hepsi taban satırında; aralarda `b`/`y` küpleri var (x=2 ve x=7) |
| `level_04` (7x8) | 1 | (0,2) | Kutu **havada**: altında (0,0),(0,1),(1,0),(1,1) hücrelerinde `s` (Stone) var |
| `level_07` (9x8) | 2 | (0,0), (7,0) | Board'un iki alt köşesi |
| `level_09` (8x9) | 4 | (6,0), (6,2), (0,5), (0,7) | **Dikey olarak üst üste yığılmış çiftler** — sağ sütunda (6,0)+(6,2), sol sütunda (0,5)+(0,7) |

`level_09`'un (0,5) ve (0,7) kutuları board'un ortasında havada durur ve altlarındaki küpler
patladığında **düşmezler** (`CanFall == false`). Bu, `[SPEC]` "it does not fall down to empty cells"
cümlesinin doğrudan sonucudur ve Bölüm 12'deki "kapalı boşluk" durumunu üretir.

---

### 9.4 Prefab listesi ve bileşenleri

| Prefab | Kök bileşenler | Not |
|---|---|---|
| `Prefabs/Items/Cube.prefab` | `SpriteRenderer`, `CubeItem` | Sprite runtime'da `ItemSpriteLibrary`'den atanır |
| `Prefabs/Items/Rocket.prefab` | `SpriteRenderer`, `RocketItem` | Orientation'a göre sprite |
| `Prefabs/Items/Tnt.prefab` | `SpriteRenderer`, `TntItem` | `TNT.png` |
| `Prefabs/Items/Stone.prefab` | `SpriteRenderer`, `StoneObstacle` | `stone.png` |
| `Prefabs/Items/Vase.prefab` | `SpriteRenderer`, `VaseObstacle` | `vase_01.png` / `vase_02.png` |
| `Prefabs/Items/ChaliceBox.prefab` | `SpriteRenderer` (`ChaliceBoxBg`), child `SpriteRenderer` (`ChaliceBoxDoors`), child `ChaliceBoxView` (2 raf, raf başına max 5 `Chalice.png` slotu — Bölüm 17.3.4), `ChaliceBoxObstacle` | `[IMG]` `p3_board_with_all_items.png`: 2 raflı dolap; raf başına en fazla 5 kadeh |

**`Collider2D` YOK — gerekçe `[IMPL]`:**
- Board bir tam sayı ızgarasıdır; dokunulan hücre `BoardCoordinateMapper.WorldToGrid` ile
  **tek bir bölme işlemiyle** bulunur. 100 collider + raycast bunun yanında hem gereksiz hem yavaştır.
- Sprite'lar **142x162** (kareden yüksek) olduğu için collider sınırları hücre sınırlarıyla
  örtüşmez; raycast kullanılsa üst-alt hücrelerde belirsiz isabetler oluşurdu.
- Chalice Box tek collider ile 2x2 kaplardı; hangi hücreye basıldığını yine matematikle bulmak gerekirdi.
- Boş hücreye dokunuş raycast ile "hiçbir şey" döner; matematikle ise geçerli bir `GridPosition`
  döner ve "boş hücre → geçersiz tap" kuralı (Bölüm 11) net biçimde uygulanabilir.

```csharp
// BoardCoordinateMapper — tam tanımı Bölüm 7'de. Bölüm 9/11'in kullandığı imzalar:
// public Vector3       CellToWorld(GridPosition p, Vector2Int footprint);
// public GridPosition  WorldToGrid(Vector3 world);   // yuvarlama: Floor((world - origin) / cellSize)
// public bool          IsInsideBoard(GridPosition p);
```

---

### 9.5 Board kurulum giriş animasyonu `[FREE]`

`[FREE]` "Try to make nice animations as best as you can." — Doküman kurulum animasyonu hakkında
hiçbir şey söylemez, dolayısıyla bu tamamen serbesttir. Önerilen (kurala etki etmeyen) davranış:

- Board arka planı (`grid_background.png`) `scale 0.9 → 1.0` + fade-in, 0.20 sn.
- Itemler **sütun sütun soldan sağa** board'un üstünden düşerek yerleşir; sütun başına 0.03 sn
  gecikme, düşüş Bölüm 12'deki aynı `FallAnimator` ile yapılır (kod tabanı tekrar kullanılır).
- Kurulum animasyonu bitmeden `InputRouter` kilitli kalır (`MoveExecutor.IsBusy == true`).
- **Hamle harcanmaz**, hint kurulum bittikten sonra bir kez `HintService.Refresh()` ile hesaplanır.

---

## 10. Grup Bulma ve Hint (Special Item Logo) Sistemi

### 10.1 Eşikler — tek kaynak

`[SPEC]` "At least 2 adjacent cubes with the same color can be blasted by tapping any cube in the group."
→ **geçerli blast eşiği: grup boyutu >= 2**

`[SPEC]` "When the blasted cube group count is greater than or equal to 4, cubes need to animate to
the clicked cell and create a Special Item. If the count is equal to 4 or 5 a random
(Horizontal/Vertical) Rocket will be created, if the count is greater than or equal to 6 a TNT will
be created."
→ **4 veya 5 → Rocket**, **>= 6 → TNT**

Bu üç sayı (`2`, `4`, `6`) tek yerde, `MatchFinder` üzerinde `const` olarak tanımlanır.
Bölüm 13.5'teki `SpecialItemFactory` **aynı sabitleri** kullanmak zorundadır; hint eşikleriyle
üretim eşikleri arasında ayrışma olamaz — `[IMG]` `p3_rocket_hint.png` bunu doğrudan gösterir
(4'lü yeşil grup roket hint'i taşıyor ve tıklanınca roket üretiyor: `p3_rocket_created_on_clicked_cell.png`).

---

### 10.2 `MatchFinder` (Gameplay/MatchFinder.cs)

`[IMPL]` Flood-fill **iteratif** (explicit `Stack<GridPosition>`) yazılır; recursive değil.
10x10 board'da recursion pratikte güvenlidir ama iteratif sürüm hem stack overflow riskini
tamamen kaldırır hem de buffer'ları yeniden kullanarak GC baskısını sıfırlar.

```csharp
using System.Collections.Generic;
using BlastGame.Board;
using BlastGame.Items;

namespace BlastGame.Gameplay
{
    /// <summary>
    /// Aynı renk küplerden oluşan bağlantılı grupları bulur.
    /// Komşuluk SADECE 4 yön: [SPEC] "Adjacent cubes should be direct neighbors,
    /// either horizontally or vertically."
    /// </summary>
    public sealed class MatchFinder
    {
        // --- Tek doğruluk kaynağı: eşikler ---
        /// <summary>[SPEC] "At least 2 adjacent cubes with the same color can be blasted..."</summary>
        public const int MinBlastSize = 2;
        /// <summary>[SPEC] "If the count is equal to 4 or 5 a random (Horizontal/Vertical) Rocket will be created"</summary>
        public const int RocketThreshold = 4;
        /// <summary>[SPEC] "if the count is greater than or equal to 6 a TNT will be created"</summary>
        public const int TntThreshold = 6;

        private readonly BoardModel _board;
        private readonly bool[,] _visited;
        private readonly Stack<GridPosition> _stack = new Stack<GridPosition>(128);

        public MatchFinder(BoardModel board)
        {
            _board   = board;
            _visited = new bool[board.Width, board.Height];
        }

        /// <summary>
        /// origin hücresindeki küple aynı renkte, ona 4-komşuluk üzerinden bağlı tüm hücreleri
        /// buffer'a yazar ve grup boyutunu döndürür. origin küp değilse 0 döner.
        /// buffer çağıran tarafından yeniden kullanılabilir (alokasyon yok).
        /// </summary>
        public int FindGroup(GridPosition origin, List<GridPosition> buffer)
        {
            buffer.Clear();
            if (!(_board[origin] is CubeItem originCube)) return 0;

            ClearVisited();
            Flood(origin, originCube.Color, buffer);
            return buffer.Count;
        }

        /// <summary>Kolaylık aşırı yüklemesi; her çağrıda yeni liste ayırır (editor/test kullanımı).</summary>
        public List<GridPosition> FindGroup(GridPosition origin)
        {
            var list = new List<GridPosition>(16);
            FindGroup(origin, list);
            return list;
        }

        /// <summary>
        /// Board'daki TÜM küp gruplarını (boyutu 1 olanlar dahil) döndürür.
        /// HintService bunu kullanır; her küp hücresi tam olarak bir gruba aittir.
        /// </summary>
        public List<List<GridPosition>> FindAllGroups()
        {
            var groups = new List<List<GridPosition>>(32);
            ClearVisited();

            for (int y = 0; y < _board.Height; y++)
            for (int x = 0; x < _board.Width; x++)
            {
                if (_visited[x, y]) continue;

                var start = new GridPosition(x, y);
                if (!(_board[start] is CubeItem startCube))
                {
                    _visited[x, y] = true;   // küp olmayan hücre bir daha incelenmesin
                    continue;
                }

                var group = new List<GridPosition>(16);
                Flood(start, startCube.Color, group);
                groups.Add(group);
            }

            return groups;
        }

        /// <summary>
        /// Iteratif flood-fill (explicit Stack -> recursion yok, stack overflow riski yok).
        /// _visited'i ÇAĞIRAN temizler; FindAllGroups aynı _visited'i tüm gruplar boyunca paylaşır.
        /// </summary>
        private void Flood(GridPosition start, CubeColor color, List<GridPosition> output)
        {
            _stack.Clear();
            _stack.Push(start);
            _visited[start.X, start.Y] = true;

            while (_stack.Count > 0)
            {
                GridPosition cur = _stack.Pop();
                output.Add(cur);

                for (int i = 0; i < GridPosition.NeighbourCount; i++)   // SADECE 4 yön
                {
                    GridPosition n = cur.GetNeighbour(i);
                    if (!_board.IsInside(n)) continue;
                    if (_visited[n.X, n.Y]) continue;
                    if (!(_board[n] is CubeItem nc) || nc.Color != color) continue;

                    _visited[n.X, n.Y] = true;
                    _stack.Push(n);
                }
            }
        }

        private void ClearVisited()
        {
            System.Array.Clear(_visited, 0, _visited.Length);
        }
    }
}
```

`[IMPL]` `FindAllGroups` içinde `_visited` küp olmayan hücreler için de `true` işaretlenir;
böylece dış döngü aynı hücreyi ikinci kez incelemez. `Flood` tek bir yerde tanımlıdır — hem tek
grup hem tüm-grup taraması aynı komşuluk kuralını kullanır, ayrışma imkânsızdır.

---

### 10.3 Hint kuralı

`[SPEC]` "Cube groups should display a special item logo as a hint on them if they are eligible to
create one."

`[IMG]` `p3_rocket_hint.png`: 4 komşu **yeşil** küpten oluşan grubun **DÖRDÜNÜN DE** üzerinde
yaprak yerine roket ikonu (`green_rocket.png`) var; gruptaki sadece bir küp değil, **hepsi** değişmiş.
Diğer renklerdeki küpler normal ikonlarını koruyor.

`[IMG]` `p3_board_with_all_items.png`: aynı board'da hem roket hint'li küpler (kırmızı/sarı)
hem de yıldız/patlama (TNT) hint'li yeşil küpler bir arada görünüyor → iki ayrı hint durumu var.

**Kural (grup boyutu → tüm gruptaki her küpün görsel durumu):**

| Grup boyutu | Görsel durum | Sprite | Dayanak |
|---|---|---|---|
| `>= 6` | `CubeVisualState.TntHint` | `Cubes/TntState/{renk}_tnt.png` | `[SPEC]` "if the count is greater than or equal to 6 a TNT will be created" |
| `4` veya `5` | `CubeVisualState.RocketHint` | `Cubes/RocketState/{renk}_rocket.png` | `[SPEC]` "If the count is equal to 4 or 5 a random (Horizontal/Vertical) Rocket will be created" + `[IMG]` `p3_rocket_hint.png` |
| `2` veya `3` | `CubeVisualState.Default` | `Cubes/DefaultState/{renk}.png` | Bu gruplar patlar ama özel item üretmez → "eligible to create one" değil |
| `1` | `CubeVisualState.Default` | `Cubes/DefaultState/{renk}.png` | Patlamaz bile |

Eşikler Bölüm 15'teki üretim kuralıyla **birebir aynıdır**; ayrı bir "hint eşiği" tanımlanmaz.

---

### 10.4 `HintService` (Gameplay/HintService.cs)

```csharp
using System.Collections.Generic;
using BlastGame.Board;
using BlastGame.Items;

namespace BlastGame.Gameplay
{
    /// <summary>
    /// [SPEC] "Cube groups should display a special item logo as a hint on them if they are
    /// eligible to create one."
    /// Board'daki tüm küp gruplarını tarar ve her küpün görsel durumunu grup boyutuna göre ayarlar.
    /// </summary>
    public sealed class HintService
    {
        private readonly BoardModel _board;
        private readonly MatchFinder _matchFinder;

        public HintService(BoardModel board, MatchFinder matchFinder)
        {
            _board = board;
            _matchFinder = matchFinder;
        }

        /// <summary>
        /// Tüm board'u yeniden tarar ve hint görsellerini günceller.
        /// [IMPL] Kısmi (dirty-region) güncelleme YAPILMAZ: board en fazla 10x10 = 100 hücredir,
        /// tam tarama tek karede ihmal edilebilir maliyettedir ve kısmi güncellemenin
        /// kaçırabileceği uzak grup birleşmelerine karşı bağışıktır.
        /// </summary>
        public void Refresh()
        {
            List<List<GridPosition>> groups = _matchFinder.FindAllGroups();

            for (int gi = 0; gi < groups.Count; gi++)
            {
                List<GridPosition> group = groups[gi];
                CubeVisualState state = StateForGroupSize(group.Count);

                for (int i = 0; i < group.Count; i++)
                {
                    if (_board[group[i]] is CubeItem cube)
                        cube.SetVisualState(state);   // gruptaki HER küp değişir
                }
            }
        }

        public static CubeVisualState StateForGroupSize(int size)
        {
            if (size >= MatchFinder.TntThreshold)    return CubeVisualState.TntHint;      // >= 6
            if (size >= MatchFinder.RocketThreshold) return CubeVisualState.RocketHint;   // 4 veya 5
            return CubeVisualState.Default;                                               // 1..3
        }
    }
}
```

---

### 10.5 Hint ne zaman tazelenir

**Kural:** Hint, bir hamlenin çözümü **tamamen bittikten sonra** — yani gravity oturduktan ve yeni
küpler düşüp yerleştikten sonra — bir kez tazelenir (`MoveExecutor.ResolveTap` adım 10, Bölüm 11).

`[IMG]` `p3_rocket_created_on_clicked_cell.png` kanıtı: bu kare `p3_rocket_hint.png` ile aynı board'un
tıklama sonrası halidir. Yeşil 4'lü grup yok olmuş, tıklanan hücrede yatay roket oluşmuş ve
**sağdaki sarı küpler artık roket hint ikonu taşıyor** — yani board değiştikten sonra hint yeniden
hesaplanmış. Ayrıca roketin bulunduğu hücrenin çevresinde board'un siyah zemini görünüyor:
özel item **düşüş/refill'den önce** yerine konmuş.

`[IMPL]` Hint ara adımlarda (patlama sırasında, düşüş yarıdayken) **hesaplanmaz**: board o anda
tutarsızdır (hücreler boş, itemler havada) ve titreyen ikonlar oluşurdu. Tek `Refresh()` çağrısı vardır.

`[IMPL]` Board ilk kurulduğunda da (Bölüm 9.5 sonunda) bir kez `Refresh()` çağrılır.

`[FREE]` Hint geçiş animasyonu: `CubeItem.PlayHintTransition()` — 0.12 sn'lik küçük bir
scale "pop". Doküman animasyon detayı belirtmez; "Try to make nice animations as best as you can."

**EKLENMEYECEKLER (doküman bunlardan hiç bahsetmiyor):** hint zamanlayıcısı / "hamle yapmazsan
sana ipucu göstereyim" davranışı, oynanabilir hamle kalmadığında shuffle, deadlock çözümü,
"no possible moves" kontrolü. Bunların hiçbiri implemente **edilmez**.

---

## 11. Girdi ve MoveExecutor Durum Makinesi

### 11.1 `InputRouter` (Gameplay/InputRouter.cs)

```csharp
using UnityEngine;
using BlastGame.Board;

namespace BlastGame.Gameplay
{
    /// <summary>
    /// Ekran dokunuşunu GridPosition'a çevirir ve MoveExecutor'a iletir.
    /// Board dışına yapılan dokunuşlar sessizce yok sayılır.
    /// </summary>
    public sealed class InputRouter : MonoBehaviour
    {
        [SerializeField] private Camera _camera;

        private BoardModel _board;
        private BoardCoordinateMapper _mapper;
        private MoveExecutor _moveExecutor;
        private bool _enabled;

        public void Initialize(BoardModel board, BoardCoordinateMapper mapper, MoveExecutor moveExecutor)
        {
            _board = board;
            _mapper = mapper;
            _moveExecutor = moveExecutor;
            if (_camera == null) _camera = Camera.main;
        }

        /// <summary>
        /// Kazanma/kaybetme sonrası KALICI kilit (Bölüm 18.7 / 18.8) ve board kurulum
        /// animasyonu boyunca geçici kilit (Bölüm 9.5) için tek anahtar.
        /// </summary>
        public void SetEnabled(bool value) => _enabled = value;

        private void Update()
        {
            if (!_enabled) return;                 // kutlama/popup sırasında board'a dokunulamaz
            if (_moveExecutor == null) return;

            // Girdi kilidi: bir hamle çözülürken yeni dokunuş kabul edilmez.
            if (_moveExecutor.IsBusy) return;
            if (LevelSession.Instance != null && LevelSession.Instance.IsFinished) return;

            if (!TryGetPointerDown(out Vector3 screenPoint)) return;

            Vector3 world = _camera.ScreenToWorldPoint(screenPoint);
            world.z = 0f;

            GridPosition p = _mapper.WorldToGrid(world);
            if (!_board.IsInside(p)) return;    // board dışı -> yok say

            StartCoroutine(_moveExecutor.ResolveTap(p));
        }

        private static bool TryGetPointerDown(out Vector3 screenPoint)
        {
            if (Input.touchCount > 0)
            {
                Touch t = Input.GetTouch(0);
                if (t.phase == TouchPhase.Began)
                {
                    screenPoint = t.position;
                    return true;
                }
                screenPoint = default;
                return false;
            }

            if (Input.GetMouseButtonDown(0))    // Unity Editor'da oynanabilirlik
            {
                screenPoint = Input.mousePosition;
                return true;
            }

            screenPoint = default;
            return false;
        }
    }
}
```

`[IMPL]` Raycast/Collider yok — gerekçeler 9.4'te. `WorldToGrid` saf matematiktir:
`Floor((world - boardOrigin) / cellSize)`.

---

### 11.2 Geçerli tap sınıflandırması — tam karar ağacı

```
Tap(p)
 │
 ├─ !board.IsInside(p) ..................................... GEÇERSİZ  (InputRouter zaten eler)
 │
 ├─ board.IsEmpty(p) ....................................... GEÇERSİZ
 │     Boş hücrede yapacak bir şey yok. Hamle harcanmaz.
 │
 ├─ board[p] is ObstacleItem ............................... GEÇERSİZ
 │     Vase / Stone / ChaliceBox. Doküman engellerin tıklanmasından HİÇ bahsetmiyor;
 │     engeller yalnızca "adjacent blast" veya "special item explosion" ile hasar alır.
 │     Dolayısıyla tıklama bir davranış üretmez ve hamle harcanmaz.
 │
 ├─ board[p] is SpecialItem ................................ GEÇERLİ
 │     [SPEC] "Special items will explode when tapped or get damaged by another special item."
 │     ├─ Tıklanan hücreye 4-komşuluk üzerinden bağlı başka SpecialItem'lar var mı?
 │     │    EVET -> COMBO   [SPEC] "Adjacent special item groups create a combo explosion when tapped."
 │     │    HAYIR -> TEKİL patlama
 │
 └─ board[p] is CubeItem
       ├─ MatchFinder.FindGroup(p).Count >= 2 ............... GEÇERLİ
       │     [SPEC] "At least 2 adjacent cubes with the same color can be blasted by
       │             tapping any cube in the group."
       └─ Count < 2 (yani 1) ............................... GEÇERSİZ
```

```csharp
namespace BlastGame.Gameplay
{
    public enum TapKind { Invalid, CubeGroup, Special }
}
```

---

### 11.3 Hamlenin ne zaman harcandığı

`[SPEC]` "A move is spent after a valid tap operation."

**Kural:** Hamle **yalnızca** yukarıdaki ağaçta GEÇERLİ dalına düşen bir tap'ta düşer.
Geçersiz tap'ta (boş hücre, engel, 1'lik küp) hamle **harcanmaz**, hiçbir animasyon oynatılmaz.

**Hamlenin düşme anı:** sınıflandırma "geçerli" sonucunu verdikten hemen sonra, **çözüm
başlarken** (`ResolveTap` adım 3). Zincirleme patlamalar, gravity, refill — hepsi tek ve
aynı hamlenin içindedir; bunlar **ek hamle harcamaz**.

`[IMPL]` Hamle sayacı `LevelSession.MovesLeft` üzerindedir; `LevelSession.SpendMove()`
sayacı azaltır ve `MovesChanged` event'ini yayınlar → `MoveCounterView` anında güncellenir.
`[IMG]` `p3_board_with_all_items.png`: Move paneli tek büyük rakam (`8`) gösterir.

---

### 11.4 `MoveExecutor.ResolveTap` — adım adım (sıra kritik)

```csharp
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BlastGame.Board;
using BlastGame.Items;

namespace BlastGame.Gameplay
{
    /// <summary>
    /// Bir hamlenin TEK giriş noktası. Girdi kilidini, hamle düşümünü, patlama zincirini,
    /// gravity/refill'i, hint tazelemeyi ve kazanma/kaybetme değerlendirmesini sıraya koyar.
    /// </summary>
    public sealed class MoveExecutor
    {
        private readonly BoardModel     _board;
        private readonly MatchFinder    _matchFinder;
        private readonly HintService    _hintService;
        private readonly BlastResolver  _blastResolver;
        private readonly ComboResolver  _comboResolver;
        private readonly ExplosionResolver _explosionResolver;
        private readonly SpecialItemFactory _specialFactory;
        private readonly GravitySystem  _gravity;
        private readonly CubeSpawner    _spawner;
        private readonly GoalTracker    _goalTracker;
        private readonly LevelSession   _session;

        private readonly List<GridPosition> _groupBuffer = new List<GridPosition>(64);
        private readonly List<CubeItem>     _group       = new List<CubeItem>(64);

        // SourceId sayacı BlastResolver'dadır (Bölüm 16.2); burada ikinci bir sayaç TUTULMAZ.

        public bool IsBusy { get; private set; }

        public MoveExecutor(BoardModel board, MatchFinder matchFinder, HintService hintService,
                            BlastResolver blastResolver, ComboResolver comboResolver,
                            ExplosionResolver explosionResolver, SpecialItemFactory specialFactory,
                            GravitySystem gravity, CubeSpawner spawner, GoalTracker goalTracker,
                            LevelSession session)
        {
            _board = board;
            _matchFinder = matchFinder;
            _hintService = hintService;
            _blastResolver = blastResolver;
            _comboResolver = comboResolver;
            _explosionResolver = explosionResolver;
            _specialFactory = specialFactory;
            _gravity = gravity;
            _spawner = spawner;
            _goalTracker = goalTracker;
            _session = session;
        }

        /// <summary>Tek sayaca yönlendirir (Bölüm 16.2).</summary>
        public int NextSourceId() => _blastResolver.NextSourceId();

        public IEnumerator ResolveTap(GridPosition tapped)
        {
            // --- 1. Girdi kilidi ---
            if (IsBusy) yield break;
            IsBusy = true;

            // --- 2. Sınıflandır ---
            TapKind kind = Classify(tapped);
            if (kind == TapKind.Invalid)
            {
                IsBusy = false;          // hamle HARCANMAZ
                yield break;
            }

            // --- 3. Hamleyi harca + UI ---
            // [SPEC] "A move is spent after a valid tap operation."
            _session.SpendMove();        // MovesChanged event'i MoveCounterView'i günceller

            // --- 4-6. İlk çözüm: blast / özel item üretimi / combo ---
            if (kind == TapKind.CubeGroup)
            {
                // `_groupBuffer` Classify() içinde dolduruldu; hücreleri küp referansına çevir.
                _group.Clear();
                for (int i = 0; i < _groupBuffer.Count; i++)
                    _group.Add((CubeItem)_board[_groupBuffer[i]]);

                SpecialItemKind spawnKind = _specialFactory.DecideKind(_group.Count);

                if (spawnKind == SpecialItemKind.None)
                {
                    // 2-3'lük grup: yerinde patlar, özel item DOĞMAZ.
                    // Komşu engellere AdjacentBlast hasarını da bu çağrı dağıtır (Bölüm 16.5).
                    _blastResolver.ResolveCubeBlast(_group, destroyCubes: true);
                }
                else
                {
                    // [SPEC] "When the blasted cube group count is greater than or equal to 4,
                    //         cubes need to animate to the clicked cell and create a Special Item."
                    // Önce hasar + model temizliği (küpler HÂLÂ sahnede, animasyon için gerekli),
                    // sonra toplanma animasyonu ve TIKLANAN HÜCREDE üretim.
                    _blastResolver.ResolveCubeBlast(_group, destroyCubes: false);
                    yield return _specialFactory.CreateFromBlast(_group, tapped, spawnKind, null);
                    // [SPEC] "Special items will be created at the location of the tapped cube."
                    // [IMPL] Yeni doğan item BU hamlede patlamaz (Bölüm 13.4).
                }
            }
            else
            {
                ComboResult combo = _comboResolver.Resolve(tapped);

                if (combo.IsCombo)
                {
                    // [SPEC] "Adjacent special item groups create a combo explosion when tapped."
                    // [SPEC] "All special items should animate to the tapped cell and explode as a single combo, centered at that cell, according to the type of the combo."
                    yield return _comboResolver.PlayComboGather(combo);
                    yield return _explosionResolver.Detonate(
                        _explosionResolver.BuildComboShape(combo.Type, tapped),
                        _blastResolver, combo.Members);
                }
                else
                {
                    // Tekil özel item: [SPEC] "Special items will explode when tapped or get damaged by another special item."
                    SpecialItem single = (SpecialItem)_board[tapped];
                    single.MarkConsumed();
                    _board.Clear(tapped);
                    ExplosionShape shape = _explosionResolver.BuildSingleShape(single, tapped);
                    single.PlayDestroyVfx();
                    Object.Destroy(single.gameObject);
                    yield return _explosionResolver.Detonate(
                        shape, _blastResolver, new[] { single });
                }
            }

            // --- 7-9. Yerleşme ---
            // [IMPL] Zincir (`[SPEC]` "or get damaged by another special item") `Detonate`'in
            // KENDİ kuyruğunda kapanır (Bölüm 15.8); burada ikinci bir zincir döngüsü YOKTUR.
            // Bu yüzden gravity + refill tek tur çalışır.
            yield return _gravity.ApplyAndAnimate();          // [SPEC] "only in the vertical direction"
            yield return _spawner.RefillAndAnimate();         // [SPEC] "New random cubes ... from atop the grid"

            // --- 10. Hint tazele (board artık oturdu) ---
            _hintService.Refresh();

            // --- 11. Kazanma / kaybetme değerlendirmesi (Bölüm 18) ---
            _session.Evaluate(_goalTracker);   // LevelWon veya LevelFailed event'ini yayınlayabilir

            // --- 12. Kilidi aç ---
            IsBusy = false;
        }

        private TapKind Classify(GridPosition p)
        {
            if (!_board.IsInside(p)) return TapKind.Invalid;

            GridItem item = _board[p];
            if (item == null) return TapKind.Invalid;          // boş hücre
            if (item is ObstacleItem) return TapKind.Invalid;  // engellere tıklanmaz

            if (item is SpecialItem) return TapKind.Special;   // tekil ya da combo: Resolver ayırır

            if (item is CubeItem)
            {
                int size = _matchFinder.FindGroup(p, _groupBuffer);
                return size >= MatchFinder.MinBlastSize ? TapKind.CubeGroup : TapKind.Invalid;
            }

            return TapKind.Invalid;
        }
    }
}
```

**Adımların gerekçeli sırası:**

| # | Adım | Dayanak |
|---|---|---|
| 1 | `IsBusy = true` (girdi kilidi) | `[IMPL]` Aynı anda iki hamle çözülmesi board'u bozar |
| 2 | Tap sınıflandırma | `[SPEC]` "A move is spent after a **valid** tap operation." |
| 3 | Hamle -1, UI güncelle | `[SPEC]` aynı cümle |
| 4 | Küp grubu → toplama animasyonu → tıklanan hücrede özel item; Özel item → combo veya tekil patlama | `[SPEC]` "cubes need to animate to the clicked cell and create a Special Item" / "Special items will be created at the location of the tapped cube." / "Adjacent special item groups create a combo explosion when tapped." |
| 5 | Komşu engellere `AdjacentBlast` hasarı | `[SPEC]` Vase/ChaliceBox: "Takes damage from an adjacent blast" |
| 6 | Hücreleri boşalt + `PlayDestroyVfx()` | `[IMG]` `p3_rocket_created_on_clicked_cell.png`: yok olan hücreler board zemini (siyah) olarak görünüyor |
| 7 | `GravitySystem` | `[SPEC]` "All falling objects can fall down to empty cells only in the vertical direction." |
| 8 | `CubeSpawner` | `[SPEC]` "New random cubes should fall from atop the grid." |
| 9 | Zincir varsa 5-8 tekrar | `[SPEC]` "Special items will explode when tapped or get damaged by another special item." |
| 10 | `HintService.Refresh()` | `[IMG]` `p3_rocket_created_on_clicked_cell.png`: sağdaki sarı grup yeni hint kazanmış |
| 11 | Kazanma/kaybetme | `[SPEC]` "The level will be won if all obstacles are cleared within a given move count." |
| 12 | `IsBusy = false` | `[IMPL]` |

`[IMPL]` **Sıra neden 6 → 7 → 8?** `p3_rocket_created_on_clicked_cell.png` karesinde roket
tıklanan hücrede duruyor ve etrafındaki hücreler hâlâ boş/siyah — yani özel item **düşüşten önce**
yerine konuyor. Eğer gravity önce çalışsaydı roket zaten aşağı kaymış olurdu.

---

### 11.5 Zincirleme / eşzamanlı patlamalarda sonsuz döngü koruması `[IMPL]`

Üç bağımsız koruma:

1. **`MaxChainIterations = 64`** — `ResolveTap` while döngüsünde sayaç; aşılırsa `Debug.LogError`
   ve döngü kırılır (oyun kilitlenmez, board tutarlı kalır).
2. **`SourceId` filtresi** — aynı patlama olayı aynı hedefe iki kez hasar yazamaz; bu, iki roketin
   birbirini karşılıklı sonsuz tetiklemesini engeller.
3. **"Bir kez patlar" bayrağı** — `SpecialItem.IsConsumed` (`MarkConsumed()`) set edildikten sonra ikinci bir
   `TryTakeDamage` çağrısı `false` döner; patlamakta olan bir item yeniden kuyruğa girmez.

Zincir doğal olarak sonludur: her tur en az bir item board'dan kalıcı olarak çıkar, board sonludur.
64 sınırı yalnızca kod hatasına karşı bir emniyet kemeridir.

---

### 11.6 Durum makinesi (metin diyagramı)

```
                     tap (geçersiz)
                  ┌───────────────────┐
                  │                   │
                  v                   │
   ┌────────┐  tap   ┌────────────┐   │
   │  Idle  ├───────>│ Validating ├───┘
   └────┬───┘        └──────┬─────┘
        ^                   │ tap geçerli -> hamle -1
        │                   v
        │            ┌────────────┐
        │            │  Resolving │  blast / combo / patlama + hasar + VFX
        │            └──────┬─────┘
        │                   v
        │            ┌────────────┐
        │            │  Settling  │  gravity -> refill -> (zincir varsa Resolving'e dön)
        │            └──────┬─────┘
        │                   │ zincir bitti
        │                   v
        │            ┌────────────┐
        └────────────┤ Evaluating │  HintService.Refresh() + GoalTracker.Evaluate()
       hedef sürüyor └──┬──────┬──┘
       ve hamle var      │      │
                         │      └──> [ Failed ]  hamle bitti ve hedef sürüyor
                         └─────────> [ Won ]     tüm engeller temizlendi

   Girdi kilidi: Validating / Resolving / Settling / Evaluating boyunca IsBusy == true.
   Won ve Failed uç durumlardır; oradan Idle'a dönüş yok (sahne değişir / popup açılır).
```

---

## 12. Gravity (Düşme) ve Yeni Küp Üretimi

### 12.1 Dayanak cümleler

`[SPEC]` "All falling objects can fall down to empty cells only in the vertical direction."
`[SPEC]` "New random cubes should fall from atop the grid."
`[SPEC]` "Fall mechanics and animations should be implemented by coding, not Physics or Unity animations."
`[SPEC]` "Cubes cannot fall through other cubes, special items, or obstacles."
`[SPEC]` "Special items will fall down to empty cells only in the vertical direction."
`[SPEC]` Vase: "Falls down to empty cells."
`[SPEC]` Stone: "Does not fall down to empty cells."
`[SPEC]` Chalice Box: "it does not fall down to empty cells."

---

### 12.2 ⚠️ YASAK LİSTESİ — düşüş implementasyonu

> ### ⚠️ UYARI: Physics2D / Rigidbody / Animator KESİNLİKLE YASAK
>
> `[SPEC]` "Fall mechanics and animations should be implemented **by coding, not Physics or Unity
> animations**."
>
> Projede **hiçbir yerde** şunlar kullanılmaz:
> - `Rigidbody`, `Rigidbody2D`, `Physics.gravity`, `Physics2D.gravity`
> - `Collider` / `Collider2D` (çarpışma **ve** tıklama tespiti için — bkz. 9.4)
> - `Animator`, `AnimationClip`, `Animation` bileşeni ile düşüş/blast animasyonu
> - `Project Settings > Physics` ayarlarına bağımlı hiçbir davranış
>
> Tüm düşüş: `GravitySystem` mantığı + `FallAnimator` coroutine'i (`Time.deltaTime` ile manuel
> ivme entegrasyonu). Konum her karede **kodla** yazılır.
>
> **Doğrulama:** projede `grep -R "Rigidbody\|Physics2D\|Animator" Assets/_Project/Scripts` çıktısı
> boş olmalıdır.

`[IMPL]` DOTween veya benzeri bir tween kütüphanesi kullanılacaksa yalnızca **görsel yardımcı**
olarak (ör. `LandingSquash` scale eğrisi) kullanılabilir; düşüşün mesafe/hız matematiği yine
`FallAnimator` içinde koddadır ve kütüphane yoksa da çalışır.

---

### 12.3 `GravitySystem` (Gameplay/GravitySystem.cs)

**Algoritma (sütun sütun, aşağıdan yukarı):**

Her sütun `x` için `writeY` isimli bir "bir sonraki dolacak satır" imleci tutulur.
`y = 0 → Height-1` taranır:

- Hücre boş → atla.
- Hücredeki item **düşemiyorsa** (`CanFall == false`: Stone, ChaliceBox) → bu bir **bariyer**dir;
  `writeY = item.Position.Y + item.Footprint.y` yapılır (yani bariyerin üst kenarı) ve devam edilir.
  Bariyerin **altında** kalan boş hücreler artık doldurulamaz.
- Hücredeki item düşebiliyorsa → hedefi `writeY`'dir; `y != writeY` ise taşınır, sonra `writeY++`.

`[IMPL]` Bariyer dalında `item.Position.Y` kullanılır (`y` değil): Chalice Box'ın sağ sütununda
`y` anchor satırı olmayabilir; `Position` her zaman anchor'dır. Bu tek satır, 2x2 kutunun
**her iki sütununda da doğru** bariyer yüksekliğini verir.

```csharp
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BlastGame.Board;
using BlastGame.Items;
using BlastGame.Config;

namespace BlastGame.Gameplay
{
    public readonly struct FallMove
    {
        public readonly GridItem Item;
        public readonly GridPosition From;
        public readonly GridPosition To;
        public readonly int IndexInColumn;   // stagger gecikmesi için

        public FallMove(GridItem item, GridPosition from, GridPosition to, int indexInColumn)
        {
            Item = item; From = from; To = to; IndexInColumn = indexInColumn;
        }
    }

    /// <summary>
    /// [SPEC] "All falling objects can fall down to empty cells only in the vertical direction."
    /// Yalnızca DİKEY hareket. Yan kaydırma / diagonal doldurma YOKTUR.
    /// </summary>
    public sealed class GravitySystem
    {
        private readonly BoardModel _board;
        private readonly BoardCoordinateMapper _mapper;
        private readonly AnimationConfig _config;
        private readonly MonoBehaviour _coroutineHost;
        private readonly List<FallMove> _moves = new List<FallMove>(64);

        private int _activeFalls;

        public GravitySystem(BoardModel board, BoardCoordinateMapper mapper,
                             AnimationConfig config, MonoBehaviour coroutineHost)
        {
            _board = board;
            _mapper = mapper;
            _config = config;
            _coroutineHost = coroutineHost;
        }

        /// <summary>Board modelini günceller, düşüş animasyonlarını başlatır ve HEPSİ bitene kadar bekler.</summary>
        public IEnumerator ApplyAndAnimate()
        {
            CollectMovesAndUpdateModel();

            if (_moves.Count == 0)
                yield break;

            _activeFalls = 0;
            for (int i = 0; i < _moves.Count; i++)
            {
                FallMove m = _moves[i];
                _activeFalls++;
                _coroutineHost.StartCoroutine(RunFall(m));
            }

            // Tüm düşüşler bitene kadar bekle (aktif sayaç sıfırlanınca).
            while (_activeFalls > 0)
                yield return null;
        }

        /// <summary>Modeli anında günceller ve taşınacak itemlerin listesini üretir.</summary>
        private void CollectMovesAndUpdateModel()
        {
            _moves.Clear();

            for (int x = 0; x < _board.Width; x++)
            {
                int writeY = 0;
                int indexInColumn = 0;

                for (int y = 0; y < _board.Height; y++)
                {
                    GridItem item = _board.GetAt(x, y);
                    if (item == null) continue;

                    if (!item.CanFall)
                    {
                        // BARİYER: Stone, ChaliceBox. Üstündekiler bunun üzerine yığılır.
                        // Position her zaman anchor -> 2x2 kutunun her iki sütununda doğru sonuç.
                        writeY = item.Position.Y + item.Footprint.y;
                        continue;
                    }

                    // Düşebilen itemler bu oyunda daima 1x1'dir; savunmacı kontrol:
                    if (item.Footprint.x != 1 || item.Footprint.y != 1)
                    {
                        writeY = item.Position.Y + item.Footprint.y;
                        continue;
                    }

                    var from = new GridPosition(x, y);
                    var to   = new GridPosition(x, writeY);

                    if (writeY != y)
                    {
                        _board.Clear(from);
                        _board.Place(item, to);
                        _moves.Add(new FallMove(item, from, to, indexInColumn));
                    }

                    writeY++;
                    indexInColumn++;
                }
            }
        }

        private IEnumerator RunFall(FallMove move)
        {
            float delay = move.IndexInColumn * _config.FallStaggerPerCell;
            if (delay > 0f) yield return new WaitForSeconds(delay);

            Vector3 target = _mapper.CellToWorld(move.To, move.Item.Footprint);
            yield return FallAnimator.Fall(move.Item.transform, target, _config);

            move.Item.SetSortingOrder(
                SortingOffsets.ForRow(_board.Height, move.To.Y, SortingOffsets.LayerOf(move.Item)));

            if (move.Item is IFallable fallable)
                fallable.OnFallLanded(move.To, _config);

            _activeFalls--;
        }
    }
}
```

---

### 12.4 `FallAnimator` — kodla yazılmış ivmeli düşüş (`Vfx/FallAnimator.cs`)

`[SPEC]` "Fall mechanics and animations should be implemented by coding, not Physics or Unity animations."

```csharp
using System.Collections;
using UnityEngine;

namespace BlastGame.Vfx
{
    /// <summary>
    /// Yerçekimini KODLA entegre eder. Rigidbody/Animator KULLANMAZ.
    /// v += g * dt;  v = min(v, vMax);  y -= v * dt;
    /// </summary>
    public static class FallAnimator
    {
        /// <summary>Hedefe ulaşana kadar ivmelenerek düşürür, sonra iniş squash'ı oynatır.</summary>
        public static IEnumerator Fall(Transform t, Vector3 target, AnimationConfig config)
        {
            Vector3 pos = t.position;

            // Yatay bileşen anında hizalanır: düşüş SADECE dikeydir, x zaten aynı olmalıdır.
            pos.x = target.x;
            t.position = pos;

            float velocity = config.FallInitialSpeed;

            while (pos.y > target.y + 0.0001f)
            {
                velocity += config.FallGravity * Time.deltaTime;
                if (velocity > config.FallMaxSpeed) velocity = config.FallMaxSpeed;

                pos.y -= velocity * Time.deltaTime;
                if (pos.y < target.y) pos.y = target.y;

                t.position = pos;
                yield return null;
            }

            t.position = target;
            // NOT: iniş squash'ı BURADA çağrılmaz. Onu `IFallable.OnFallLanded(...)` yapar
            // (polimorfik: her tip kendi iniş tepkisini verebilir). İki kez oynatılırsa
            // ölçek animasyonları üst üste biner.
        }

        /// <summary>
        /// [FREE] İniş "squash & stretch": yatayda genişle/dikeyde ez, sonra geri dön.
        /// Doküman animasyon stilini serbest bırakır: "Try to make nice animations as best as you can."
        /// </summary>
        public static IEnumerator LandingSquash(Transform t, AnimationConfig config)
        {
            float squashTime  = config.LandSquashDuration;          // 0.05
            float recoverTime = config.LandSquashRecoverDuration;   // 0.09

            Vector3 normal  = Vector3.one;
            Vector3 squashed = new Vector3(config.LandSquashX, config.LandSquashY, 1f);

            for (float e = 0f; e < squashTime; e += Time.deltaTime)
            {
                t.localScale = Vector3.Lerp(normal, squashed, e / squashTime);
                yield return null;
            }
            for (float e = 0f; e < recoverTime; e += Time.deltaTime)
            {
                // Hafif geri sekme hissi için EaseOutBack benzeri bir eğri.
                float k = e / recoverTime;
                float back = 1f + 2.2f * k * (k - 1f) * (k - 1f);
                t.localScale = Vector3.LerpUnclamped(squashed, normal, back);
                yield return null;
            }

            t.localScale = normal;
        }
    }
}
```

`AnimationConfig` (Config/AnimationConfig.cs) içindeki ilgili alanlar — `[IMPL]` başlangıç değerleri:

| Alan | Değer | Açıklama |
|---|---|---|
| `FallGravity` | `38` birim/sn² | Hücre boyu 1 birim varsayımıyla "tatlı" bir ivme (`[SPEC]` "implemented by coding") |
| `FallMaxSpeed` | `22` birim/sn | Uzun düşüşlerde hücre atlamayı ve göz yormayı engeller |
| `FallInitialSpeed` | `1.5` birim/sn | Hareketin ilk karesinde donuk durmaması için |
| `FallStaggerPerCell` | `0.028` sn | Aynı sütundaki itemlerin sıralı (dalga) başlaması |
| `SpawnStaggerPerCell` | `0.035` sn | Yeni küplerin ardışık düşüşü |
| `SpawnHeightInCells` | `1.5` hücre | İlk yeni küpün board üstünde başlayacağı yükseklik |

`[IMPL]` **Stagger:** `FallMove.IndexInColumn` sütun içindeki sıra numarasıdır (en alttaki 0).
Böylece bir sütun boşaldığında itemler aşağıdan yukarı doğru sırayla harekete geçer;
hepsi aynı karede başlamaz. Bu, "blok halinde kayan sütun" hissini kırar.

---

### 12.5 Chalice Box'ın 2 sütun genişliğinde bariyer olması

`[SPEC]` "It is a 2x2 item and it does not fall down to empty cells."

Chalice Box `CanFall == false` ve `Footprint == (2,2)` olduğu için `CollectMovesAndUpdateModel`
içinde **hem `x` hem `x+1` sütununda** bariyer dalına düşer:

```
sütun x         sütun x+1
  ...             ...
 [küp]           [küp]      <- writeY buradan devam eder (anchorY + 2)
 [CB ]           [CB ]      <- anchorY + 1
 [CB ]           [CB ]      <- anchorY  (Position)
 [boş]           [boş]      <- ASLA dolmaz (bkz. 12.7)
```

Kutunun üstündeki itemler kutunun üst kenarına yığılır; kutunun altındaki hücreler,
başlangıçta doluysa normal şekilde düşebilir ama **boşaldıktan sonra bir daha dolmaz**.

`[IMG]` `p3_board_with_all_items.png`: sol alttaki 2x2 dolapların üzerine küpler oturmuş,
dolaplar hiç kaymamış — sütunun tabanı gibi davranıyorlar.

**Gerçek örnek — `level_09`:** (0,5) ve (0,7) anchorlı iki kutu üst üste durur. (0,5) kutusu
0. ve 1. sütunları y=5..6 aralığında, (0,7) kutusu aynı sütunları y=7..8 aralığında kapatır.
Aradaki hiçbir hücre boş değildir; kutuların altındaki y=0..4 hücreleri boşaldığında
**üstten doldurulamaz**, çünkü yol iki kutu tarafından tıkanmıştır.

**Gerçek örnek — `level_04`:** (0,2) anchorlı tek kutu 0-1. sütunları y=2..3 aralığında kapatır;
altında y=0..1'de Stone vardır. Yani bu sütunlarda kutunun üstündeki hücreler dışında hiçbir
hücre asla hareket etmez.

---

### 12.6 `CubeSpawner` (Gameplay/CubeSpawner.cs)

`[SPEC]` "New random cubes should fall from atop the grid."

**Algoritma:** Gravity çalıştıktan **sonra**, her sütunda **en üstten aşağıya** taranır;
boş hücreler doldurulur, **ilk dolu hücrede durulur**. Bu, "board'un üstünden düşen küp"
davranışının birebir karşılığıdır: yeni küp yalnızca üstten erişilebilen hücrelere inebilir.

```csharp
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BlastGame.Board;
using BlastGame.Items;
using BlastGame.Config;

namespace BlastGame.Gameplay
{
    /// <summary>
    /// [SPEC] "New random cubes should fall from atop the grid."
    /// Yalnızca board'un üstünden ERİŞİLEBİLİR boş hücreleri doldurur.
    /// </summary>
    public sealed class CubeSpawner
    {
        private readonly BoardModel _board;
        private readonly BoardCoordinateMapper _mapper;
        private readonly AnimationConfig _config;
        private readonly ItemSpriteLibrary _sprites;
        private readonly CubeItem _cubePrefab;
        private readonly Transform _itemRoot;
        private readonly MonoBehaviour _coroutineHost;

        private readonly List<FallMove> _spawns = new List<FallMove>(64);
        private int _activeFalls;

        public CubeSpawner(BoardModel board, BoardCoordinateMapper mapper, AnimationConfig config,
                           ItemSpriteLibrary sprites, CubeItem cubePrefab, Transform itemRoot,
                           MonoBehaviour coroutineHost)
        {
            _board = board; _mapper = mapper; _config = config; _sprites = sprites;
            _cubePrefab = cubePrefab; _itemRoot = itemRoot; _coroutineHost = coroutineHost;
        }

        public IEnumerator RefillAndAnimate()
        {
            _spawns.Clear();

            for (int x = 0; x < _board.Width; x++)
            {
                int spawnIndex = 0;

                // Üstten aşağı: ilk DOLU hücrede dur.
                for (int y = _board.Height - 1; y >= 0; y--)
                {
                    var cell = new GridPosition(x, y);
                    if (!_board.IsEmpty(cell)) break;   // altına erişilemez -> doldurma

                    CubeItem cube = Object.Instantiate(_cubePrefab, _itemRoot);
                    cube.Initialize(BoardBuilder.RandomCubeColor(), _sprites);

                    _board.Place(cube, cell);

                    // Board'un üstünde, görünmez bölgede başlat.
                    Vector3 spawnWorld = _mapper.CellToWorld(
                        new GridPosition(x, _board.Height), cube.Footprint);
                    spawnWorld.y += BoardCoordinateMapper.CellSize * (_config.SpawnHeightInCells + spawnIndex);
                    cube.SnapTo(spawnWorld);
                    cube.SetSortingOrder(
                        SortingOffsets.ForRow(_board.Height, cell.Y, SortingOffsets.Cube));

                    _spawns.Add(new FallMove(cube, cell, cell, spawnIndex));
                    spawnIndex++;
                }
            }

            if (_spawns.Count == 0)
                yield break;

            _activeFalls = 0;
            for (int i = 0; i < _spawns.Count; i++)
            {
                _activeFalls++;
                _coroutineHost.StartCoroutine(RunSpawnFall(_spawns[i]));
            }

            while (_activeFalls > 0)
                yield return null;
        }

        private IEnumerator RunSpawnFall(FallMove move)
        {
            float delay = move.IndexInColumn * _config.SpawnStaggerPerCell;
            if (delay > 0f) yield return new WaitForSeconds(delay);

            Vector3 target = _mapper.CellToWorld(move.To, move.Item.Footprint);
            yield return FallAnimator.Fall(move.Item.transform, target, _config);

            if (move.Item is IFallable fallable)
                fallable.OnFallLanded(move.To, _config);

            _activeFalls--;
        }
    }
}
```

`[IMPL]` **Spawn yüksekliği:** `spawnIndex` arttıkça küp bir hücre daha yukarıda başlar
(`SpawnHeightInCells + spawnIndex`). Böylece aynı sütuna doldurulacak N küp, board'un üstünde
**dikey bir kuyruk** oluşturur ve birbirinin içinden geçmiş görünmez.

`[IMPL]` **Aynı anda kaç küp:** sınır yok — bir sütunda kaç boş üst hücre varsa o kadar küp
aynı anda oluşturulur; sıralı görünüm `SpawnStaggerPerCell` (0.035 sn) gecikmesiyle sağlanır.
En kötü durumda (10x10, tüm board boşalmış) 100 küp aynı karede instantiate edilir; bu bir
mobil cihaz için sorunsuzdur, ancak prefab'lar `ObjectPool` üzerinden alınıp verilirse
instantiate maliyeti de ortadan kalkar (`Core/ObjectPool.cs`).

`[IMPL]` **Renk seçimi:** `BoardBuilder.RandomCubeColor()` — düz uniform rastgele.
`[SPEC]` "New **random** cubes" ve "rand: One of random colors(r, g, b, y)" dışında hiçbir kısıt
yoktur; "aynı renk üst üste gelmesin", "hemen eşleşme oluşmasın" gibi kurallar **EKLENMEZ**.

---

### 12.7 ⚠️ Kapalı boşluk problemi — doldurulmaz, çözülmez

`[SPEC]` "All falling objects can fall down to empty cells **only in the vertical direction**."

Bir Stone veya Chalice Box'ın **altında** kalan boş hücreye üstten hiçbir şey inemez.
Bu hücreler **kalıcı olarak boş kalır**.

```
sütun örneği (y yukarı):

  y=5  [ küp ]   <- normal
  y=4  [ küp ]
  y=3  [STONE]   <- bariyer, CanFall=false
  y=2  [ boş  ]  <- BURASI ASLA DOLMAZ
  y=1  [ boş  ]  <- BURASI ASLA DOLMAZ
  y=0  [ boş  ]  <- BURASI ASLA DOLMAZ
```

> ### ⚠️ EKLENMEYECEK DAVRANIŞLAR
>
> Aşağıdakiler dokümanda **yoktur** ve implemente **edilmez**:
> - **Yan kaydırma / diagonal fill** (küpün çapraz kayarak boşluğa akması). Doküman "only in the
>   vertical direction" diyor; çapraz akış bu cümleyi doğrudan ihlal eder.
> - Kapalı boşlukları doldurmak için özel bir "tünel" veya "teleport" mekaniği.
> - Board'da oynanabilir hamle kalmadığında **shuffle** veya deadlock çözümü.
> - "No possible moves" tespiti veya uyarısı.
>
> Kapalı boşluklar oyunun kabul edilmiş bir sonucudur. Level tasarımı (10 level'ın hepsi)
> bunu zaten hesaba katmıştır: engeller board'un tabanına veya kenarlarına yerleştirilmiştir.

`[IMPL]` `level_04`'te (0,2) anchorlı Chalice Box'ın altındaki 4 hücre ve `level_09`'daki
üst üste kutuların altındaki hücreler, oyun ilerledikçe boşalabilir ve boş kalır. Bu bir hata
değildir; `GoalTracker` kazanma koşulunu **engellerin temizlenmesi** üzerinden değerlendirir
(`[SPEC]` "The level will be won if all obstacles are cleared within a given move count."),
board'un doluluğu üzerinden değil.

---

### 12.8 Tüm düşüşlerin bittiğinin tespiti

`[IMPL]` **Aktif düşüş sayacı** kullanılır — `GravitySystem._activeFalls` ve
`CubeSpawner._activeFalls`:

1. Model **anında** güncellenir (`CollectMovesAndUpdateModel` / `RefillAndAnimate`).
   Board mantıksal olarak zaten doğrudur; sadece görsel yakalama bekler.
2. Her hareket için bir coroutine başlatılır ve sayaç `++` edilir.
3. Her coroutine bittiğinde sayaç `--` edilir.
4. `while (_activeFalls > 0) yield return null;` — sayaç sıfırlanınca faz biter.

Bu yaklaşımın avantajları:
- Tween kütüphanesine bağımlı değildir (`ITweenRunner` yoksa da çalışır).
- "Hepsi hedefine ulaştı mı?" diye her karede tüm board'u taramaya gerek kalmaz.
- Stagger gecikmeleri (`WaitForSeconds`) sayacın içindedir; gecikmeli başlayan bir düşüş
  erken "bitti" sayılmaz.

`[IMPL]` `MoveExecutor` bu iki fazı **sırayla** bekler: önce `gravity.ApplyAndAnimate()`,
sonra `spawner.RefillAndAnimate()`. Böylece yeni küpler, mevcut küpler yerine oturmadan
board'a girmez ve üst üste binme oluşmaz.

`[FREE]` İsteğe bağlı görsel iyileştirme: bir sütundaki son küp yerine oturduğunda hafif bir
kamera/board sarsıntısı (`Vfx/ScreenShake.cs`). Kural üzerinde hiçbir etkisi yoktur.

---


## 13. Özel Item Oluşturma

Bu bölüm, bir küp grubu patladığında **hangi durumda** ve **nerede** özel item doğduğunu tanımlar.
Kural kümesi tamamen PDF'in Sayfa 2 "Special Item" bölümünden gelir; hiçbir ek eşik, ek tip veya ek
ödül **yoktur**.

### 13.1 Kaynak cümleler (birebir)

- `[SPEC]` "When the blasted cube group count is greater than or equal to 4, cubes need to animate to the clicked cell and create a Special Item."
- `[SPEC]` "If the count is equal to 4 or 5 a random (Horizontal/Vertical) Rocket will be created, if the count is greater than or equal to 6 a TNT will be created."
- `[SPEC]` "Special items will be created at the location of the tapped cube."
- `[SPEC]` "At least 2 adjacent cubes with the same color can be blasted by tapping any cube in the group."
- `[SPEC]` "Special items will explode when tapped or get damaged by another special item."

### 13.2 Eşik tablosu (TEK doğru tablo)

Grup, `MatchFinder` tarafından bulunan **aynı renkli, 4-komşuluk bağlantılı** küp kümesidir.
`groupCount` = bu kümenin eleman sayısıdır (tıklanan küp dahil).

| `groupCount` | Geçerli hamle mi? | Küpler ne yapar | Oluşan özel item | Kaynak |
|---|---|---|---|---|
| 0 – 1 | Hayır (hamle harcanmaz) | — | — | `[SPEC]` "At least 2 adjacent cubes…" |
| 2 | Evet | Yerinde patlar (`PlayDestroyVfx`) | **YOK** | `[SPEC]` eşik 4'ün altı |
| 3 | Evet | Yerinde patlar | **YOK** | `[SPEC]` eşik 4'ün altı |
| 4 | Evet | Tıklanan hücreye **animasyonla toplanır** | **Rocket** (Horizontal/Vertical %50 rastgele) | `[SPEC]` "count is equal to 4 or 5 a random (Horizontal/Vertical) Rocket" |
| 5 | Evet | Tıklanan hücreye toplanır | **Rocket** (%50/%50) | aynı cümle |
| 6 | Evet | Tıklanan hücreye toplanır | **TNT** | `[SPEC]` "greater than or equal to 6 a TNT" |
| ≥ 7 | Evet | Tıklanan hücreye toplanır | **TNT** | aynı cümle |

`[IMPL]` "random (Horizontal/Vertical)" ifadesi dağılımı belirtmediği için **düzgün dağılım (%50/%50)**
seçildi: `UnityEngine.Random.value < 0.5f`. `GameConfig.HorizontalRocketProbability` (varsayılan `0.5f`)
ile ayarlanabilir. Ağırlığı değiştirmek gözlemlenebilir kuralı bozmaz, sadece dağılımı kaydırır.

`[IMPL]` Küp grubu patlaması **her zaman** grubun tüm küplerini yok eder — 4+ durumunda küpler
"yok olmadan önce" tıklanan hücreye uçar, ama sonuç aynıdır: hepsi board'dan silinir, yerlerine
sadece **1 adet** özel item konur (tıklanan hücreye). Yani 6'lık bir grup 6 hücreyi boşaltır, 1 hücreye
TNT koyar, geriye 5 boş hücre kalır.

### 13.3 `[IMG]` Görsel kanıt — `Docs/GuideImages/p3_rocket_created_on_clicked_cell.png`

Görselde 4'lü yeşil grup tıklandıktan hemen sonraki kare var:

```
tıklamadan ÖNCE (p3_rocket_hint.png)        tıklamadan HEMEN SONRA (p3_rocket_created...)
+----+----+----+----+----+----+              +----+----+----+----+----+----+
| G  | R  | G  | Y  | B  | R  |              | G  | R  | G  | Y  | B  | R  |
+----+----+----+----+----+----+              +----+----+----+----+----+----+
| G* | B  | R  | R  | R  | Y  |              | G  | B  | R  | R  | R  | Y  |
+----+----+----+----+----+----+              +----+----+----+----+----+----+
| B  | Y  | G* | G* | Y* | Y* |   --tap-->   | B  | Y  |[HRO]|    | Y* | Y* |
+----+----+----+----+----+----+              +----+----+----+----+----+----+
| G  | B  | B  | Y* | Y* | R  |              | G  | B  | B  | Y* | Y* | R  |
+----+----+----+----+----+----+              +----+----+----+----+----+----+
   (G* = roket hint'li yeşil küp)              (boş hücreler SİYAH = henüz düşmedi)
```

Görselden çıkan **kesin** üç sonuç:

1. Yeni **yatay roket** (`horizontal_rocket.png`) tam olarak **tıklanan hücrededir**, grubun
   merkezinde/ortalamasında değil. `[SPEC]` "created at the location of the tapped cube" ile birebir.
2. Grubun diğer 3 hücresi görselde **siyah** (board arka planı) — yani **gravity henüz çalışmamıştır**.
   Sıralama kesin: `grup yok ol → özel item tıklanan hücrede doğ → SONRA gravity/refill → SONRA hint tazele`.
3. Sağdaki 4 sarı küp artık roket hint ikonu taşıyor → hint yenilemesi hamle tamamen oturduktan sonra
   yapılır (bkz. Bölüm 18.6 akış sırası).

`[IMG]` `p3_rocket_hint.png`: eligible 4'lü grubun **her küpü** hint sprite'ına geçer (sadece tıklanacak
olan değil). Bu, hint kuralının grup bazlı olduğunu kanıtlar.

### 13.4 KRİTİK KURAL: Yeni doğan özel item aynı hamlede PATLAMAZ

`[SPEC]` "Special items will explode when tapped or get damaged by another special item."

Bu cümle patlamanın **iki** tetikleyicisini sayar: (a) tıklanmak, (b) başka bir özel item tarafından
hasar almak. **Doğmak** bir tetikleyici değildir. Dolayısıyla:

- 4+ küp patlatınca doğan roket/TNT **board'da durur**, oyuncunun sonraki bir hamlesini bekler.
- `[IMG]` `p3_rocket_created_on_clicked_cell.png` bunu görsel olarak da doğrular: roket sağlam durur,
  patlama efekti yoktur.
- Yeni doğan özel item, **kendi doğduğu hamledeki** zincir patlama kuyruğuna **eklenmez**
  (`ExplosionResolver.Detonate` çağrılmaz). Bkz. 15.7.
- Yeni doğan özel item düşebilir: `[SPEC]` "Special items will fall down to empty cells only in the
  vertical direction." → `RocketItem.CanFall == true`, `TntItem.CanFall == true`.

### 13.5 `SpecialItemKind` ve `SpecialItemFactory` — tam kod

`[IMPL]` `SpecialItemKind`, ARCH_CONTRACT'ta ayrıca listelenmediği için **yeni dosya açılmadan**
`Items/Specials/SpecialItem.cs` içine konur (bkz. `## AÇIK NOKTALAR`). `HintService` de aynı enum'u
kullanır, böylece eşik mantığı tek yerde kalır.

```csharp
// Assets/_Project/Scripts/Items/Specials/SpecialItem.cs  (ilgili kısım)
namespace BlastGame.Items
{
    /// <summary>Bir küp grubunun üretebileceği özel item türü.</summary>
    public enum SpecialItemKind
    {
        None = 0,
        Rocket = 1,
        Tnt = 2
    }
}
```

```csharp
// Assets/_Project/Scripts/Items/Specials/RocketOrientation.cs
namespace BlastGame.Items
{
    public enum RocketOrientation
    {
        Horizontal = 0,
        Vertical = 1
    }
}
```

```csharp
// Assets/_Project/Scripts/Gameplay/SpecialItemFactory.cs
using System.Collections;
using System.Collections.Generic;
using BlastGame.Board;
using BlastGame.Config;
using BlastGame.Items;
using UnityEngine;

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
```

`[FREE]` Animasyon sabitleri (`GatherBaseDuration 0.30 / GatherPerCellDelay 0.010 / GatherEndScale 0.55 /
SpecialSpawnDuration 0.28 / SpecialSpawnOvershoot 1.35`) `AnimationConfig.asset` üzerinden
serbestçe ayarlanabilir — `[SPEC]` "Try to make nice animations as best as you can." Gözlemlenebilir
oyun kuralını değiştirmezler.

### 13.6 `SpecialItem` taban sınıfı

> **TEK DOĞRU KAYNAK.** `abstract class SpecialItem : GridItem, IFallable` tanımının **tam kodu
> Bölüm 8.5b'dedir**; burada tekrarlanmaz. Bu bölümün kullandığı üyeler:
>
> | Üye | Anlamı |
> |---|---|
> | `abstract SpecialItemKind Kind` | `Rocket` \| `Tnt` — fabrika ve combo tespiti bunu okur |
> | `CanFall => true`, `BlocksFall => true` | `[SPEC]` "Special items will fall down to empty cells only in the vertical direction." |
> | `int ItemId` | Zincir/combo çift-tetikleme koruması (Bölüm 15.7) |
> | `bool IsConsumed` / `MarkConsumed()` | Bu hamlede zaten patladı mı? |
> | `ApplySortingBoost(int)` | `GridItem`'dan miras (Bölüm 8.3) — toplanma sırasında üstte çizilme (`GameConfig.GatherSortingBoost`) |
>
> `SpecialItem` **`IDamageable` uygulamaz**: hasar almaz, hasar alınca patlar. Zincir yönetimi
> `ExplosionResolver` içindedir (Bölüm 15.7).

### 13.7 `RocketItem` ve `TntItem` — somut özel item'ler

`[SPEC]` "If the count is equal to 4 or 5 a random (Horizontal/Vertical) Rocket will be created,
if the count is greater than or equal to 6 a TNT will be created."
`[SPEC]` "vro: Vertical Rocket" / "hro: Horizontal Rocket" / "t: TNT"

`[IMPL]` PDF "iki tür özel item vardır" cümlesini **kurmaz**; bu, yukarıdaki iki kaynağın
zorunlu sonucudur: üretimden yalnız Rocket ve TNT doğar, level dosyası da yalnız `vro`/`hro`/`t`
kodlarını tanır. Üçüncü bir özel item türü **yoktur ve eklenmez**.

`[IMPL]` İkisi de `SpecialItem`'dan türer ve **yalnızca kendi görselini ve kimliğini** bilir.
Patlama **şekli** bu sınıflarda DEĞİL, `ExplosionResolver`'dadır (Bölüm 15) — böylece `Items`
katmanı `Gameplay`'e bağımlı olmaz ve yeni bir özel item eklemek `ExplosionResolver`'a tek bir
`case` eklemekten ibarettir (`[SPEC]` "make new additions and changes easily").

```csharp
// Assets/_Project/Scripts/Items/Specials/RocketItem.cs
using BlastGame.Board;
using BlastGame.Config;
using UnityEngine;

namespace BlastGame.Items
{
    /// <summary>
    /// [SPEC] "Rockets split into 2 parts which move in opposite directions, damaging cells
    /// one by one as they pass over them."
    /// Yönü yalnızca GÖRSELİ ve patlama hattını belirler; düşme davranışı yönden bağımsızdır.
    /// </summary>
    public sealed class RocketItem : SpecialItem
    {
        [SerializeField] private RocketOrientation _orientation = RocketOrientation.Horizontal;

        public override SpecialItemKind Kind => SpecialItemKind.Rocket;

        public RocketOrientation Orientation => _orientation;

        /// <summary>
        /// [SPEC] "If the count is equal to 4 or 5 a random (Horizontal/Vertical) Rocket will be
        /// created" — yön üretim anında `SpecialItemFactory` tarafından verilir.
        /// [SPEC] Level JSON'unda `vro` -> Vertical, `hro` -> Horizontal.
        /// </summary>
        public void SetOrientation(RocketOrientation orientation)
        {
            _orientation = orientation;
            ApplySprite();
        }

        public void Initialize(ItemSpriteLibrary sprites, RocketOrientation orientation)
        {
            _sprites = sprites;
            SetOrientation(orientation);
        }

        private ItemSpriteLibrary _sprites;

        private void ApplySprite()
        {
            if (_sprites == null || Renderer == null) return;
            Renderer.sprite = _orientation == RocketOrientation.Horizontal
                ? _sprites.HorizontalRocket      // horizontal_rocket.png
                : _sprites.VerticalRocket;       // vertical_rocket.png
        }

        public override void PlayDestroyVfx()
        {
            // Roketin kendi "yok olma" efekti yoktur: patlama görselini ExplosionResolver
            // (parçalara ayrılma + iz) üretir. Burada yalnızca gövde gizlenir.
            if (Renderer != null) Renderer.enabled = false;
        }
    }
}
```

```csharp
// Assets/_Project/Scripts/Items/Specials/TntItem.cs
using BlastGame.Config;
using UnityEngine;

namespace BlastGame.Items
{
    /// <summary>[SPEC] "TNTs explode in a 5x5 area." — alan hesabı ExplosionResolver'dadır.</summary>
    public sealed class TntItem : SpecialItem
    {
        private ItemSpriteLibrary _sprites;

        public override SpecialItemKind Kind => SpecialItemKind.Tnt;

        public void Initialize(ItemSpriteLibrary sprites)
        {
            _sprites = sprites;
            if (Renderer != null) Renderer.sprite = _sprites.Tnt;   // TNT.png
        }

        public override void PlayDestroyVfx()
        {
            if (Renderer != null) Renderer.enabled = false;
            VfxService.InstanceOrNull?.PlayTntFlash(transform.position);
        }
    }
}
```

`[IMPL]` **Neden `PlayDestroyVfx` yalnızca gövdeyi gizliyor?** Özel item'in görsel patlaması,
`ExplosionResolver`'ın ürettiği `ExplosionShape`'e (ışın/parça/partikül) bağlıdır ve hücre hücre
zamanlanır. Item'in kendi başına oynatacağı bir "yok olma" animasyonu olsaydı iki efekt üst üste
binerdi. Sahne nesnesi, patlama bittikten sonra `ExplosionResolver` tarafından havuza iade edilir.

---

## 14. Combo Tespiti

### 14.1 Kaynak cümleler (birebir)

- `[SPEC]` "Adjacent special item groups create a combo explosion when tapped. All special items should animate to the tapped cell and explode as a single combo, centered at that cell, according to the type of the combo. Individual explosions of special items are ignored."
- `[SPEC]` "If the combo is made up only of rockets, it is a Rocket-Rocket combo. It creates an explosion of 2 perpendicular rockets in a + shape."
- `[SPEC]` "If the combo is made up of at least 2 TNTs, it is a TNT-TNT combo, which explodes in a 7x7 area."
- `[SPEC]` "If the combo includes 1 TNT and 1 or more rockets, it is a TNT-Rocket combo. It creates a 3x3 array of exploding rockets in a + shape."

### 14.2 Bitişik özel item grubu nasıl bulunur

`[SPEC]` "**Adjacent** special item groups" → küp gruplarındaki ile **aynı** komşuluk tanımı:
`[SPEC]` "Adjacent cubes should be direct neighbors, either horizontally or vertically." → **4-komşuluk**.

Kritik nokta: küp grubunda renk eşitliği aranır, **özel item grubunda TÜR eşitliği ARANMAZ**. Roket ve
TNT karışık olabilir; zaten combo tipleri (TNT-Rocket) bunu gerektirir. Kural şudur:

> Tıklanan hücredeki özel item'dan başla, 4-komşuluk flood-fill yap, **her türden** özel item'i
> gruba kat. Küp / engel / boş hücre grubu keser.

```
Örnek board parçası (S = özel item, . = küp/engel/boş)
      x:  0    1    2    3    4    5
 y=4      .    .    .    .    .    .
 y=3      .    S    S    .    S    .        <- (4,3) bitişik DEĞİL: (3,3) küp
 y=2      .    .    S*   S    .    .        <- S* = tıklanan
 y=1      .    .    .    S    .    .
 y=0      .    .    .    .    .    .

Flood-fill sonucu grup = { (1,3), (2,3), (2,2), (3,2), (3,1) }  -> 5 özel item
(4,3) gruba GİRMEZ (aradaki (3,3) özel item değil).
```

- Grup boyutu **1** → combo **yok**. Tekil patlama (Bölüm 15.2 / 15.3).
- Grup boyutu **≥ 2** → combo. Tek bir birleşik patlama, merkezi **tıklanan hücre**.

`[SPEC]` "Individual explosions of special items are ignored." → gruptaki 5 item'in
5 ayrı patlaması **hiç çalışmaz**; sadece 1 combo patlaması çalışır.

`[SPEC]` "centered at that cell" → merkez, tıklanan hücredir; grubun geometrik ortalaması **değildir**.

### 14.3 `ComboType` tayin tablosu ve ÖNCELİK SIRASI

`[SPEC]` Dokümandaki üç combo cümlesi tam olarak üç tip verir; dördüncü bir combo tipi **yoktur**.

```csharp
// Assets/_Project/Scripts/Gameplay/ComboResolver.cs  (aynı dosya, dosyanın en üstü)
namespace BlastGame.Gameplay
{
    /// <summary>
    /// [SPEC] "If the combo is made up only of rockets, it is a Rocket-Rocket combo."
    /// [SPEC] "If the combo is made up of at least 2 TNTs, it is a TNT-TNT combo, which explodes
    /// in a 7x7 area."
    /// [SPEC] "If the combo includes 1 TNT and 1 or more rockets, it is a TNT-Rocket combo."
    /// `None` = combo yok; tıklanan tek özel item kendi tekil patlamasını yapar.
    /// </summary>
    public enum ComboType
    {
        None = 0,
        RocketRocket = 1,
        TntTnt = 2,
        TntRocket = 3
    }
}
```

Dokümandaki üç cümle üç ayrı koşul verir ve bu koşullar **çakışabilir**. Örneğin 2 TNT + 1 roket hem
"at least 2 TNTs" hem de "includes 1 TNT and 1 or more rockets" (gevşek okumayla) sanılabilir. Bu yüzden
değerlendirme sırası kesin olarak şudur:

```
1) tntCount >= 2                        -> ComboType.TntTnt
2) tntCount == 1 && rocketCount >= 1    -> ComboType.TntRocket
3) tntCount == 0 && rocketCount >= 2    -> ComboType.RocketRocket
4) aksi (grup boyutu < 2)               -> ComboType.None  (tekil patlama)
```

**Neden bu sıra?** Cümlelerin kapsam genişliğine göre:

- "**at least 2 TNTs**" cümlesi TNT sayısı üzerinde **alt sınır** koyar ve roketlerden hiç bahsetmez;
  yani 2 TNT + 3 roket de bu cümlenin kapsamındadır. En geniş kapsamlı cümle olduğu için **ilk**
  değerlendirilir.
- "**includes 1 TNT and 1 or more rockets**" cümlesi TNT sayısını **tam olarak 1** diye sabitler
  ("1 TNT", "at least 1 TNT" değil). TNT-TNT kuralı zaten 2+ TNT'yi tükettiği için bu cümle geriye
  kalan tek durumu (`tntCount == 1`) yakalar. **İkinci** sırada.
- "**made up only of rockets**" cümlesi "only" diyerek TNT'siz olmayı şart koşar. TNT sayısı 0 olan
  tek durumdur, kalan her şeyi alır. **Üçüncü** sırada. (Ayrıca 3. sıra `tntCount == 0` olduğu için
  1. ve 2. maddelerle asla çakışmaz — sıra bu madde için aslında serbesttir, ama okunabilirlik için
  en sona konur.)

Bu sıralama **exhaustive** ve **mutually exclusive**'dir: grup ≥ 2 iken üç daldan tam olarak biri seçilir.

**Karar matrisi** (satır = TNT sayısı, sütun = Roket sayısı, `-` = grup boyutu < 2, combo yok):

```
              rocketCount
             0        1        2        3
  tnt  0    -        -        RR       RR
       1    -        TR       TR       TR
       2    TT       TT       TT       TT
       3    TT       TT       TT       TT

  RR = RocketRocket   TR = TntRocket   TT = TntTnt
  -  = ComboType.None (tek item veya hiç item -> tekil patlama)
```

Okuma notları:
- `(tnt=1, rocket=0)` → grup boyutu 1 → **combo yok**, tek TNT tekil patlar (5x5).
- `(tnt=0, rocket=1)` → grup boyutu 1 → **combo yok**, tek roket tekil patlar (satır ya da sütun).
- `(tnt=2, rocket=0)` → grup boyutu 2 → **TntTnt** (7x7).
- `(tnt=2, rocket=2)` → **TntTnt** kazanır; TntRocket'a düşmez.

`[IMPL]` Doküman "3 TNT + 5 roket" gibi büyük grupları ayrıca tarif etmiyor. Yukarıdaki üç cümle
kapsayıcı olduğu için **ek combo tipi icat edilmez**; sonuç yine TntTnt (7x7) olur. Combo şiddeti
grup boyutuyla **büyümez** — dokümanda böyle bir kural yoktur.

### 14.4 `ComboResolver` — tam kod

```csharp
// Assets/_Project/Scripts/Gameplay/ComboResolver.cs
using System.Collections;
using System.Collections.Generic;
using BlastGame.Board;
using BlastGame.Config;
using BlastGame.Items;
using UnityEngine;

namespace BlastGame.Gameplay
{
    /// <summary>Bir combo çözümünün sonucu: tip + üyeler + merkez.</summary>
    public readonly struct ComboResult
    {
        public readonly ComboType Type;
        public readonly GridPosition Center;
        public readonly IReadOnlyList<SpecialItem> Members;

        public ComboResult(ComboType type, GridPosition center, IReadOnlyList<SpecialItem> members)
        {
            Type = type;
            Center = center;
            Members = members;
        }

        public bool IsCombo => Type != ComboType.None;
        public int MemberCount => Members == null ? 0 : Members.Count;
    }

    /// <summary>
    /// Tıklanan özel item'ın BİTİŞİK özel item grubunu bulur ve combo tipini belirler.
    /// [SPEC] "Adjacent special item groups create a combo explosion when tapped."
    /// </summary>
    public sealed class ComboResolver
    {
        private static readonly GridPosition[] Neighbours =
        {
            new GridPosition( 1,  0),
            new GridPosition(-1,  0),
            new GridPosition( 0,  1),
            new GridPosition( 0, -1)
        };

        private readonly BoardModel _board;
        private readonly BoardCoordinateMapper _mapper;
        private readonly AnimationConfig _anim;
        private readonly GameConfig _config;

        // Tekrar tekrar allocate etmemek için yeniden kullanılan tamponlar.
        private readonly List<SpecialItem> _members = new List<SpecialItem>(32);
        private readonly HashSet<GridPosition> _visited = new HashSet<GridPosition>();
        private readonly Queue<GridPosition> _frontier = new Queue<GridPosition>();

        public ComboResolver(BoardModel board,
                             BoardCoordinateMapper mapper,
                             AnimationConfig anim,
                             GameConfig config)
        {
            _board = board;
            _mapper = mapper;
            _anim = anim;
            _config = config;
        }

        /// <summary>
        /// Tıklanan hücreden başlayarak bitişik özel item grubunu bulur ve tipini tayin eder.
        /// Tıklanan hücrede özel item yoksa Type == None ve MemberCount == 0 döner.
        /// </summary>
        public ComboResult Resolve(GridPosition tapped)
        {
            _members.Clear();
            _visited.Clear();
            _frontier.Clear();

            if (!_board.IsInside(tapped) || !(_board[tapped] is SpecialItem root))
                return new ComboResult(ComboType.None, tapped, System.Array.Empty<SpecialItem>());

            // --- 4-komşuluk flood-fill: tür/renk fark etmez, hepsi "özel item" ---
            _visited.Add(tapped);
            _frontier.Enqueue(tapped);
            while (_frontier.Count > 0)
            {
                GridPosition p = _frontier.Dequeue();
                _members.Add((SpecialItem)_board[p]);

                for (int i = 0; i < Neighbours.Length; i++)
                {
                    var n = new GridPosition(p.X + Neighbours[i].X, p.Y + Neighbours[i].Y);
                    if (!_board.IsInside(n) || _visited.Contains(n)) continue;
                    if (!(_board[n] is SpecialItem)) continue;   // küp/engel/boş grubu keser
                    _visited.Add(n);
                    _frontier.Enqueue(n);
                }
            }

            var snapshot = _members.ToArray();

            // Grup boyutu 1 -> combo yok; çağıran tarafta TEKİL patlama çalışır.
            if (snapshot.Length < 2)
                return new ComboResult(ComboType.None, tapped, snapshot);

            return new ComboResult(Classify(snapshot), tapped, snapshot);
        }

        /// <summary>
        /// Combo tipini dokümandaki üç cümlenin kapsam sırasına göre belirler.
        /// 1) "at least 2 TNTs"            -> TntTnt
        /// 2) "1 TNT and 1 or more rockets"-> TntRocket
        /// 3) "only of rockets"            -> RocketRocket
        /// </summary>
        public static ComboType Classify(IReadOnlyList<SpecialItem> members)
        {
            int tntCount = 0;
            int rocketCount = 0;
            for (int i = 0; i < members.Count; i++)
            {
                if (members[i].Kind == SpecialItemKind.Tnt) tntCount++;
                else if (members[i].Kind == SpecialItemKind.Rocket) rocketCount++;
            }

            if (members.Count < 2) return ComboType.None;
            if (tntCount >= 2) return ComboType.TntTnt;                      // [SPEC] "at least 2 TNTs"
            if (tntCount == 1 && rocketCount >= 1) return ComboType.TntRocket; // [SPEC] "1 TNT and 1 or more rockets"
            return ComboType.RocketRocket;                                   // [SPEC] "only of rockets"
        }

        /// <summary>
        /// [SPEC] "All special items should animate to the tapped cell and explode as a single combo"
        /// Tüm üyeler tıklanan hücreye uçar, board'dan sökülür, görselleri yok edilir.
        /// Merkezdeki üye de dahil (o da sökülür; combo patlaması onun yerine geçer).
        /// </summary>
        public IEnumerator PlayComboGather(ComboResult combo)
        {
            var members = combo.Members;
            int n = members.Count;
            if (n == 0) yield break;

            Vector3 targetWorld = _mapper.CellToWorld(combo.Center);
            float dur = _anim.ComboGatherBaseDuration;    // [IMPL] 0.32 sn
            float stagger = _anim.ComboGatherStagger; // [IMPL] 0.030 sn
            float endScale = _anim.ComboGatherEndScale; // [IMPL] 1.15 (küpler kadar küçülmez)

            var starts = new Vector3[n];
            var delay = new float[n];
            for (int i = 0; i < n; i++)
            {
                SpecialItem m = members[i];
                starts[i] = m.transform.position;
                m.ApplySortingBoost(_config.GatherSortingBoost);
                m.MarkConsumed();          // artık zincirde tekrar patlamaz
                _board.Clear(m.Position);  // board'dan hemen sök: gravity yanlış hesaplamasın

                // Merkezden uzak olan biraz daha erken kalksın.
                float dist = Vector3.Distance(starts[i], targetWorld);
                delay[i] = Mathf.Max(0f, (n - 1) * stagger - dist * stagger);
            }

            float total = dur + stagger * (n - 1);
            float t = 0f;
            while (t < total)
            {
                t += Time.deltaTime;
                for (int i = 0; i < n; i++)
                {
                    SpecialItem m = members[i];
                    if (m == null) continue;
                    float k = Mathf.Clamp01((t - delay[i]) / dur);
                    float e = EaseInCubic(k);
                    m.transform.position = Vector3.LerpUnclamped(starts[i], targetWorld, e);
                    m.transform.localScale = Vector3.one * Mathf.Lerp(1f, endScale, e);
                    m.transform.Rotate(0f, 0f, _anim.ComboGatherSpinDegPerSec * Time.deltaTime);
                }
                yield return null;
            }

            // Toplanma bitti: görselleri kaldır. Patlama TEK ve birleşiktir.
            // [SPEC] "Individual explosions of special items are ignored."
            for (int i = 0; i < n; i++)
            {
                SpecialItem m = members[i];
                if (m == null) continue;
                m.transform.position = targetWorld;
                _board.Clear(m.Position);
                Object.Destroy(m.gameObject);
            }

            VfxService.InstanceOrNull?.PlayComboCharge(targetWorld, combo.Type);
        }

        private static float EaseInCubic(float x) => x * x * x;
    }
}
```

### 14.5 Combo akışının özeti (tek ekran)

```
tap(p)
 |
 +-- board[p] küp mü?  -> Bölüm 13 (küp blast + belki özel item üretimi)
 |
 +-- board[p] SpecialItem mı?
        |
        +-- ComboResolver.Resolve(p)
              |
              +-- MemberCount == 1  -> combo YOK
              |      board'dan sök, ExplosionResolver.BuildSingleShape(item, p)
              |      -> Detonate  (zincir açık)
              |
              +-- MemberCount >= 2  -> combo VAR   (Type: RR / TT / TR)
                     PlayComboGather(...)        // hepsi p'ye uçar, hepsi silinir
                     ExplosionResolver.BuildComboShape(Type, p)
                     -> Detonate  (zincir açık; etki alanındaki BAŞKA özel itemler patlar)
```

`[IMPL]` Combo üyeleri toplanma başlarken board'dan **hemen** sökülür (`_board.Clear`). Sebep: aynı
karede gravity/zincir hesapları çalışırsa uçmakta olan item'lar hâlâ hücrelerinde görünmemeli.
Görselleri toplanma bitene kadar sahnede kalır — model ile view arasındaki bu ayrım kasıtlıdır.

`[IMPL]` Combo patlaması **hiç bir üyenin kendi tipini kullanmaz**; sadece `ComboType` kullanılır.
Yani TNT-Rocket combosundaki roketin yatay mı dikey mi olduğunun **hiçbir etkisi yoktur** —
`[SPEC]` cümlesi 3x3 roket dizisini tipten bağımsız tanımlar.

---

## 15. Patlama Çözümleyici (ExplosionResolver)

### 15.1 Tasarım ilkesi: şekil = saf fonksiyon, görselleştirme ayrı

Tüm patlama tipleri önce **etkilenen hücre kümesi** olarak hesaplanır. Bu hesap board içeriğine
bakmaz (küp mü, taş mı, boş mu umursamaz); yalnızca **geometri + board sınırı kırpması** yapar.
Böylece test edilebilir, deterministik ve zincir hesabında yeniden kullanılabilir olur.

`[SPEC]` "Rockets split into 2 parts which move in opposite directions, **damaging cells one by one**
as they pass over them." → hücreler aynı anda değil, **sırayla** hasar alır. Bunu modellemek için her
etkilenen hücreye bir **gecikme (delay)** iliştirilir:

```csharp
// Assets/_Project/Scripts/Gameplay/ExplosionResolver.cs  (yardımcı tipler)
using System.Collections;
using System.Collections.Generic;
using BlastGame.Board;
using BlastGame.Config;
using BlastGame.Items;
using UnityEngine;

namespace BlastGame.Gameplay
{
    /// <summary>Patlamanın DOKUNDUĞU tek bir hücre + o hücreye ne zaman dokunduğu.</summary>
    public readonly struct CellHit
    {
        public readonly GridPosition Cell;
        public readonly float Delay;   // saniye, patlamanın t=0 anına göre
        public CellHit(GridPosition cell, float delay) { Cell = cell; Delay = delay; }
    }

    /// <summary>Uçan roket yarısı üreten bir hat (VFX için).</summary>
    public readonly struct RocketBeam
    {
        public readonly GridPosition Origin;
        public readonly RocketOrientation Orientation;
        public RocketBeam(GridPosition origin, RocketOrientation orientation)
        { Origin = origin; Orientation = orientation; }
    }

    public enum ExplosionVisual
    {
        SingleRocket,
        SingleTnt,
        RocketRocketCombo,
        TntTntCombo,
        TntRocketCombo
    }

    /// <summary>Bir patlamanın tam tanımı. Kural (Cells) ve görsel (Beams/Visual) burada birleşir.</summary>
    public sealed class ExplosionShape
    {
        public GridPosition Center { get; }
        public ExplosionVisual Visual { get; }
        public IReadOnlyList<CellHit> Hits { get; }        // Delay'e göre ARTAN sıralı
        public IReadOnlyList<RocketBeam> Beams { get; }    // boş olabilir (saf TNT patlamaları)
        public HashSet<GridPosition> Cells { get; }        // Hits'in hücre kümesi (saf sonuç)
        public float Duration { get; }

        public ExplosionShape(GridPosition center, ExplosionVisual visual,
                              List<CellHit> hits, List<RocketBeam> beams)
        {
            Center = center;
            Visual = visual;
            hits.Sort((a, b) => a.Delay.CompareTo(b.Delay));
            Hits = hits;
            Beams = beams;
            Cells = new HashSet<GridPosition>();
            float max = 0f;
            for (int i = 0; i < hits.Count; i++)
            {
                Cells.Add(hits[i].Cell);
                if (hits[i].Delay > max) max = hits[i].Delay;
            }
            Duration = max;
        }
    }
}
```

`[IMPL]` Aynı hücreye birden çok hat dokunursa (örn. TNT-Rocket combosunda kesişim hücreleri)
**en küçük delay** tutulur — hücre ilk dokunuşta yok olur, ikinci dokunuş boşluğa gelir.

### 15.2 Tekil Rocket

`[SPEC]` "Rockets split into 2 parts which move in opposite directions, damaging cells one by one as they pass over them."

- **Yatay roket** `(cx, cy)`: bulunduğu **satırın tamamı**, yani `x = 0 … W-1`, `y = cy`.
  Sol parça `cx-1 → -1` yönünde, sağ parça `cx+1 → W` yönünde ilerler.
- **Dikey roket** `(cx, cy)`: bulunduğu **sütunun tamamı**, yani `x = cx`, `y = 0 … H-1`.
  Alt parça `cy-1 → -1`, üst parça `cy+1 → H` yönünde ilerler.
- Merkez hücre (roketin kendisi) her zaman etki alanındadır, delay = 0.

```
Yatay roket, 10 geniş board, merkez (4, 5):

     x= 0   1   2   3   4   5   6   7   8   9
 y=5   X   X   X   X  [R]  X   X   X   X   X       <- TÜM satır
                       ^merkez
 <--- sol parça (horizontal_rocket_part_left.png)
                          sağ parça ---> (horizontal_rocket_part_right.png)

 delay(x) = |x - 4| / RocketSpeedCellsPerSecond
 delay:    4/s 3/s 2/s 1/s  0  1/s 2/s 3/s 4/s 5/s

Dikey roket, 10 yüksek board, merkez (4, 5):

 y=9  ... X ...        ^ üst parça (vertical_rocket_part_top.png)
 y=8  ... X ...
 y=7  ... X ...
 y=6  ... X ...
 y=5  ...[R]...  <- merkez
 y=4  ... X ...
 y=3  ... X ...
 y=2  ... X ...
 y=1  ... X ...
 y=0  ... X ...        v alt parça (vertical_rocket_part_bottom.png)
```

**"one by one" uygulaması** `[IMPL]`:
- `AnimationConfig.RocketSpeedCellsPerSecond` = **22 hücre/saniye** (VFX ile ortak). 10 hücrelik bir board'un
  ucundan ucuna ≈ 0.71 sn — hızlı ama izlenebilir.
- `d` hücre uzaklığındaki hücrenin hasar anı: `delay = d / RocketSpeedCellsPerSecond`.
- Toplam süre (yatay): `max(cx, W-1-cx) / speed` (+ parçanın board'u terk etmesi için
  `RocketPartExitCells = 1` hücrelik ekstra yol; bu ekstra yol **hasar üretmez**, sadece VFX'tir).
- Parçalar board kenarını geçtikten sonra `Destroy` edilir. `[IMG]` `p3_tnt_rocket_combo.png`:
  parçalar board kenarlarına doğru uçarken arkalarında altın **yıldız** (`particle_star.png`) ve
  **duman** (`particle_smoke.png`) izi bırakır; geçtikleri hücreler siyaha (boş) döner.

### 15.3 Tekil TNT — 5x5

`[SPEC]` "TNTs explode in a 5x5 area."

Merkez `(cx, cy)` için `x ∈ [cx-2, cx+2]`, `y ∈ [cy-2, cy+2]` → **25 hücre**, board dışı kırpılır.

```
5x5 (yarıçap 2), merkez T:

        cx-2 cx-1  cx  cx+1 cx+2
 cy+2  [ X ][ X ][ X ][ X ][ X ]
 cy+1  [ X ][ X ][ X ][ X ][ X ]
 cy    [ X ][ X ][ T ][ X ][ X ]
 cy-1  [ X ][ X ][ X ][ X ][ X ]
 cy+.. [ X ][ X ][ X ][ X ][ X ]   (cy-2)

 Kenarda kırpma örneği — merkez (1, 0), 10x10 board:
 x aralığı [-1, 3] -> [0, 3];  y aralığı [-2, 2] -> [0, 2]
 => 4 x 3 = 12 hücre
```

`[IMPL]` Tüm 25 hücre **eşzamanlı** hasar alır (`delay = 0`). Doküman TNT için "one by one" demez;
"one by one" yalnızca roket cümlesindedir.

### 15.4 Rocket-Rocket combo — `+` şekli

`[SPEC]` "If the combo is made up only of rockets, it is a Rocket-Rocket combo. It creates an explosion of 2 perpendicular rockets in a + shape."

İki **dik** roket = 1 yatay + 1 dikey. Merkez hücrenin **TÜM satırı** ∪ **TÜM sütunu**.
Etkilenen hücre sayısı = `W + H - 1`.

```
10x10 board, merkez (4, 5):

     x= 0   1   2   3   4   5   6   7   8   9
 y=9   .   .   .   .   X   .   .   .   .   .
 y=8   .   .   .   .   X   .   .   .   .   .
 y=7   .   .   .   .   X   .   .   .   .   .
 y=6   .   .   .   .   X   .   .   .   .   .
 y=5   X   X   X   X  [+]  X   X   X   X   X
 y=4   .   .   .   .   X   .   .   .   .   .
 y=3   .   .   .   .   X   .   .   .   .   .
 y=2   .   .   .   .   X   .   .   .   .   .
 y=1   .   .   .   .   X   .   .   .   .   .
 y=0   .   .   .   .   X   .   .   .   .   .

 Toplam: 10 + 10 - 1 = 19 hücre.  Beams: 2 (1 yatay + 1 dikey) -> 4 uçan parça.
```

### 15.5 TNT-TNT combo — 7x7

`[SPEC]` "If the combo is made up of at least 2 TNTs, it is a TNT-TNT combo, which explodes in a 7x7 area."

Merkez `(cx, cy)` için `x ∈ [cx-3, cx+3]`, `y ∈ [cy-3, cy+3]` → **49 hücre**, board dışı kırpılır.

```
7x7 (yarıçap 3), merkez TT:

        -3   -2   -1    0   +1   +2   +3
 +3   [ X ][ X ][ X ][ X ][ X ][ X ][ X ]
 +2   [ X ][ X ][ X ][ X ][ X ][ X ][ X ]
 +1   [ X ][ X ][ X ][ X ][ X ][ X ][ X ]
  0   [ X ][ X ][ X ][TT ][ X ][ X ][ X ]
 -1   [ X ][ X ][ X ][ X ][ X ][ X ][ X ]
 -2   [ X ][ X ][ X ][ X ][ X ][ X ][ X ]
 -3   [ X ][ X ][ X ][ X ][ X ][ X ][ X ]
```

`[IMPL]` 7x7, **grup kaç TNT içerirse içersin** sabittir (2 TNT de 5 TNT de 7x7). Doküman büyümeden
bahsetmez.

### 15.6 TNT-Rocket combo — "+ şeklinde 3x3 roket dizisi"

`[SPEC]` "If the combo includes 1 TNT and 1 or more rockets, it is a TNT-Rocket combo. It creates a 3x3 array of exploding rockets in a + shape."

`[IMG]` `Docs/GuideImages/p3_tnt_rocket_combo.png` bu cümlenin **tek doğru okumasını** kanıtlar:
- Görselde **3 komşu satır** boyunca yatay altın ışın izleri, **3 komşu sütun** boyunca dikey ışın
  izleri var; birlikte kalın bir "kafes / #" deseni oluşturuyorlar.
- Board kenarlarına doğru uçan roket yarımları sayılıyor:
  **üstte 3**, **altta 3**, **solda 3**, **sağda 3** = **12 parça**.
  12 parça / 2 parça-per-roket = **6 roket**.
- 6 roket = **3 yatay + 3 dikey**.
- İzler board'un bir kenarından öbür kenarına kadar uzanıyor → her roket **tam satır / tam sütun**.

Dolayısıyla merkez `(cx, cy)` için:

| Roket | Konum | Etkilediği hücreler |
|---|---|---|
| Yatay #1 | `(cx, cy-1)` | `y = cy-1` satırının tamamı |
| Yatay #2 | `(cx, cy)`   | `y = cy` satırının tamamı |
| Yatay #3 | `(cx, cy+1)` | `y = cy+1` satırının tamamı |
| Dikey #1 | `(cx-1, cy)` | `x = cx-1` sütununun tamamı |
| Dikey #2 | `(cx, cy)`   | `x = cx` sütununun tamamı |
| Dikey #3 | `(cx+1, cy)` | `x = cx+1` sütununun tamamı |

Etkilenen hücreler = **3 satır ∪ 3 sütun** birleşimi.
Tam board'da hücre sayısı = `3*W + 3*H - 9`. (10x10 → `30 + 30 - 9 = 51` hücre.)

```
10x10 board, merkez (4, 5) — TNT-Rocket combo etki alanı:

     x= 0   1   2   3   4   5   6   7   8   9
 y=9   .   .   .   X   X   X   .   .   .   .
 y=8   .   .   .   X   X   X   .   .   .   .
 y=7   .   .   .   X   X   X   .   .   .   .
 y=6   X   X   X   X   X   X   X   X   X   X   <- yatay roket #3 (cy+1)
 y=5   X   X   X   X  [C]  X   X   X   X   X   <- yatay roket #2 (cy)   [C] = combo merkezi
 y=4   X   X   X   X   X   X   X   X   X   X   <- yatay roket #1 (cy-1)
 y=3   .   .   .   X   X   X   .   .   .   .
 y=2   .   .   .   X   X   X   .   .   .   .
 y=1   .   .   .   X   X   X   .   .   .   .
 y=0   .   .   .   X   X   X   .   .   .   .
                   ^   ^   ^
              dikey #1  #2  #3   (cx-1, cx, cx+1)

 Uçan parçalar: sola 3, sağa 3, yukarı 3, aşağı 3 = 12  ([IMG] ile birebir)
 "3x3 array ... in a + shape" = merkezdeki 3x3 blokta duran 6 roketin (3 yatay + 3 dikey)
 aynı anda patlaması; ortaya çıkan desen bir "kalın artı"dır.
```

**`[IMPL]` Kenar kırpması — çok önemli:**
`cy-1 < 0` ise **o yatay roket HİÇ YOKTUR** (satır board dışındadır; en alttaki satıra kaymaz).
Aynı şekilde `cy+1 >= H`, `cx-1 < 0`, `cx+1 >= W` için ilgili roket düşer. Yani merkez köşedeyse
6 yerine 4 roket patlar. Gerekçe: doküman kaydırmadan (clamp) bahsetmez; şekiller board'a **kırpılır**
(5x5 ve 7x7 için de aynı prensip). `GameConfig.TntRocketArmSpan` (varsayılan `1`, yani ±1 → 3 hat)
ile ayarlanabilir.

```
Kenar örneği — merkez (0, 0), 10x10 board:
 cx-1 = -1 -> dikey #1 YOK ;  cy-1 = -1 -> yatay #1 YOK
 Kalan: yatay (y=0), yatay (y=1), dikey (x=0), dikey (x=1) = 4 roket, 8 uçan parça.

     x= 0   1   2   3   4   5   6   7   8   9
 y=2   X   X   .   .   .   .   .   .   .   .
 y=1   X   X   X   X   X   X   X   X   X   X
 y=0  [C]  X   X   X   X   X   X   X   X   X
```

### 15.7 Zincirleme patlama

`[SPEC]` "Special items will explode when tapped **or get damaged by another special item**."

Bir patlamanın etki alanına giren **başka** özel item de patlar. Kurallar:

1. Zincirdeki patlama **her zaman tekil**tir (o item'ın kendi tipi: roket → hat, TNT → 5x5).
   Zincir **combo üretmez** — `[SPEC]` combo cümlesi yalnız "**when tapped**" durumunu tarif eder.
2. Aynı item iki kez patlamaz: `HashSet<int> alreadyExploded` (item `GetInstanceID()`).
3. Zincir derinliği **sınırsız**; ziyaret koruması sonlanmayı garanti eder (board'daki özel item
   sayısı sonlu ve her item en fazla bir kez kuyruğa girer).
4. Zincirdeki her patlama **kendi `SourceId`'sini** alır → engeller her halka için ayrı hasar alabilir
   (bkz. Bölüm 16.3).
5. `[IMPL]` Zincir halkaları **sıralı (dalga dalga)** oynatılır; her halka `ChainStepDelay` (0.06 sn)
   sonra tetiklenir. Bu, `[IMG]` `p3_tnt_rocket_combo.png`'deki "tek anlık büyük patlama" hissini
   bozmadan zinciri okunur kılar. Ayarlanabilir; 0 verilirse hepsi aynı karede patlar.
6. Aynı hamlede **doğan** özel item zincire girmez (Bölüm 13.4) — çünkü doğduğunda blast zaten
   bitmiştir; kuyruk kapanmıştır.

### 15.8 `ExplosionResolver` — tam kod

```csharp
// Assets/_Project/Scripts/Gameplay/ExplosionResolver.cs
using System.Collections;
using System.Collections.Generic;
using BlastGame.Board;
using BlastGame.Config;
using BlastGame.Items;
using UnityEngine;

namespace BlastGame.Gameplay
{
    /// <summary>
    /// Tüm patlama şekillerini üretir (saf geometri) ve zincirle birlikte uygular.
    /// PUBLIC API:
    ///   RocketCells / TntCells / RocketRocketComboCells / TntTntComboCells / TntRocketComboCells
    ///       -> saf HashSet&lt;GridPosition&gt;, test edilebilir
    ///   BuildSingleShape(SpecialItem, GridPosition)     -> tekil patlama şekli
    ///   BuildComboShape(ComboType, GridPosition)        -> combo patlama şekli
    ///   Detonate(ExplosionShape, BlastResolver)         -> zincirli uygulama (coroutine)
    /// </summary>
    public sealed class ExplosionResolver
    {
        private readonly BoardModel _board;
        private readonly GameConfig _config;
        private readonly AnimationConfig _anim;
        private readonly VfxService _vfx;

        public ExplosionResolver(BoardModel board, GameConfig config, AnimationConfig anim, VfxService vfx)
        {
            _board = board;
            _config = config;
            _anim = anim;
            _vfx = vfx;
        }

        // ================================================================ SAF ŞEKİL FONKSİYONLARI

        /// <summary>[SPEC] Roket: bulunduğu satırın/sütununun TAMAMI.</summary>
        public HashSet<GridPosition> RocketCells(GridPosition center, RocketOrientation orientation)
        {
            var set = new HashSet<GridPosition>();
            if (orientation == RocketOrientation.Horizontal)
            {
                for (int x = 0; x < _board.Width; x++)
                    set.Add(new GridPosition(x, center.Y));
            }
            else
            {
                for (int y = 0; y < _board.Height; y++)
                    set.Add(new GridPosition(center.X, y));
            }
            return set;
        }

        /// <summary>[SPEC] "TNTs explode in a 5x5 area." -> yarıçap 2.</summary>
        public HashSet<GridPosition> TntCells(GridPosition center)
            => SquareCells(center, _config.TntExplosionRadius);          // 2

        /// <summary>[SPEC] "2 perpendicular rockets in a + shape." -> tam satır + tam sütun.</summary>
        public HashSet<GridPosition> RocketRocketComboCells(GridPosition center)
        {
            var set = RocketCells(center, RocketOrientation.Horizontal);
            set.UnionWith(RocketCells(center, RocketOrientation.Vertical));
            return set;
        }

        /// <summary>[SPEC] "explodes in a 7x7 area." -> yarıçap 3.</summary>
        public HashSet<GridPosition> TntTntComboCells(GridPosition center)
            => SquareCells(center, _config.TntComboExplosionRadius);     // 3

        /// <summary>
        /// [SPEC] "3x3 array of exploding rockets in a + shape."
        /// [IMG] p3_tnt_rocket_combo.png: 12 uçan parça = 6 roket = 3 yatay + 3 dikey.
        /// Board dışına taşan hat KIRPILIR (kaydırılmaz).
        /// </summary>
        public HashSet<GridPosition> TntRocketComboCells(GridPosition center)
        {
            var set = new HashSet<GridPosition>();
            int span = _config.TntRocketArmSpan;                          // 1
            for (int dy = -span; dy <= span; dy++)
            {
                int y = center.Y + dy;
                if (y < 0 || y >= _board.Height) continue;                // hat yok
                for (int x = 0; x < _board.Width; x++) set.Add(new GridPosition(x, y));
            }
            for (int dx = -span; dx <= span; dx++)
            {
                int x = center.X + dx;
                if (x < 0 || x >= _board.Width) continue;                 // hat yok
                for (int y = 0; y < _board.Height; y++) set.Add(new GridPosition(x, y));
            }
            return set;
        }

        private HashSet<GridPosition> SquareCells(GridPosition center, int radius)
        {
            var set = new HashSet<GridPosition>();
            int xMin = Mathf.Max(0, center.X - radius);
            int xMax = Mathf.Min(_board.Width - 1, center.X + radius);
            int yMin = Mathf.Max(0, center.Y - radius);
            int yMax = Mathf.Min(_board.Height - 1, center.Y + radius);
            for (int y = yMin; y <= yMax; y++)
                for (int x = xMin; x <= xMax; x++)
                    set.Add(new GridPosition(x, y));
            return set;
        }

        // ================================================================ ŞEKİL (hit + beam) İNŞASI

        public ExplosionShape BuildSingleShape(SpecialItem item, GridPosition center)
        {
            if (item is RocketItem rocket)
                return BuildRocketShape(center, rocket.Orientation, ExplosionVisual.SingleRocket);

            return BuildRadialShape(center, TntCells(center), ExplosionVisual.SingleTnt);
        }

        public ExplosionShape BuildComboShape(ComboType type, GridPosition center)
        {
            switch (type)
            {
                case ComboType.RocketRocket:
                {
                    var hits = new List<CellHit>();
                    var beams = new List<RocketBeam>();
                    AddRocketLine(hits, beams, center, RocketOrientation.Horizontal);
                    AddRocketLine(hits, beams, center, RocketOrientation.Vertical);
                    return Dedupe(center, ExplosionVisual.RocketRocketCombo, hits, beams);
                }
                case ComboType.TntTnt:
                    return BuildRadialShape(center, TntTntComboCells(center), ExplosionVisual.TntTntCombo);

                case ComboType.TntRocket:
                {
                    var hits = new List<CellHit>();
                    var beams = new List<RocketBeam>();
                    int span = _config.TntRocketArmSpan;
                    for (int dy = -span; dy <= span; dy++)
                    {
                        int y = center.Y + dy;
                        if (y < 0 || y >= _board.Height) continue;
                        AddRocketLine(hits, beams, new GridPosition(center.X, y), RocketOrientation.Horizontal);
                    }
                    for (int dx = -span; dx <= span; dx++)
                    {
                        int x = center.X + dx;
                        if (x < 0 || x >= _board.Width) continue;
                        AddRocketLine(hits, beams, new GridPosition(x, center.Y), RocketOrientation.Vertical);
                    }
                    return Dedupe(center, ExplosionVisual.TntRocketCombo, hits, beams);
                }
                default:
                    return BuildRadialShape(center, new HashSet<GridPosition>(), ExplosionVisual.SingleTnt);
            }
        }

        private ExplosionShape BuildRocketShape(GridPosition center, RocketOrientation o, ExplosionVisual v)
        {
            var hits = new List<CellHit>();
            var beams = new List<RocketBeam>();
            AddRocketLine(hits, beams, center, o);
            return Dedupe(center, v, hits, beams);
        }

        /// <summary>
        /// [SPEC] "damaging cells one by one as they pass over them."
        /// Her hücrenin gecikmesi = merkeze uzaklık / AnimationConfig.RocketSpeedCellsPerSecond.
        /// </summary>
        private void AddRocketLine(List<CellHit> hits, List<RocketBeam> beams,
                                   GridPosition origin, RocketOrientation orientation)
        {
            // TEK kaynak: VFX'teki uçan parça ile AYNI hız (Bölüm 20.7.2). İki ayrı hız olsaydı
            // parça, hasarın önünden ya da arkasından giderdi ve `[SPEC]` "damaging cells one by
            // one as they pass over them" görsel olarak tutmazdı.
            float speed = Mathf.Max(0.01f, _anim.RocketSpeedCellsPerSecond);   // hücre/saniye
            beams.Add(new RocketBeam(origin, orientation));

            if (orientation == RocketOrientation.Horizontal)
            {
                for (int x = 0; x < _board.Width; x++)
                    hits.Add(new CellHit(new GridPosition(x, origin.Y), Mathf.Abs(x - origin.X) / speed));
            }
            else
            {
                for (int y = 0; y < _board.Height; y++)
                    hits.Add(new CellHit(new GridPosition(origin.X, y), Mathf.Abs(y - origin.Y) / speed));
            }
        }

        private ExplosionShape BuildRadialShape(GridPosition center, HashSet<GridPosition> cells, ExplosionVisual v)
        {
            var hits = new List<CellHit>(cells.Count);
            foreach (GridPosition p in cells) hits.Add(new CellHit(p, 0f)); // TNT: eşzamanlı
            return new ExplosionShape(center, v, hits, new List<RocketBeam>());
        }

        /// <summary>Aynı hücreye birden çok hat dokunduysa EN KÜÇÜK delay'i tut.</summary>
        private static ExplosionShape Dedupe(GridPosition center, ExplosionVisual v,
                                             List<CellHit> hits, List<RocketBeam> beams)
        {
            var best = new Dictionary<GridPosition, float>(hits.Count);
            for (int i = 0; i < hits.Count; i++)
            {
                CellHit h = hits[i];
                if (!best.TryGetValue(h.Cell, out float cur) || h.Delay < cur)
                    best[h.Cell] = h.Delay;
            }
            var merged = new List<CellHit>(best.Count);
            foreach (var kv in best) merged.Add(new CellHit(kv.Key, kv.Value));
            return new ExplosionShape(center, v, merged, beams);
        }

        // ================================================================ ZİNCİRLİ UYGULAMA

        /// <summary>
        /// [SPEC] "Special items will explode when tapped or get damaged by another special item."
        /// Kök patlamayı uygular; etki alanına giren BAŞKA özel itemleri kuyruğa alır ve tekil
        /// patlamalarını çalıştırır. Aynı item asla iki kez patlamaz.
        /// </summary>
        public IEnumerator Detonate(ExplosionShape root, BlastResolver blast, IReadOnlyList<SpecialItem> consumedRoots)
        {
            var alreadyExploded = new HashSet<int>();
            if (consumedRoots != null)
                for (int i = 0; i < consumedRoots.Count; i++)
                    if (consumedRoots[i] != null) alreadyExploded.Add(consumedRoots[i].ItemId);

            var queue = new Queue<ExplosionShape>();
            queue.Enqueue(root);

            while (queue.Count > 0)
            {
                ExplosionShape shape = queue.Dequeue();
                int sourceId = blast.NextSourceId();          // her halka AYRI blast sayılır (16.3)

                _vfx?.PlayExplosion(shape);                   // ışın/parça/partikül; kural etkilemez

                // Hücreleri "one by one" işle: Hits zaten delay'e göre sıralı.
                float elapsed = 0f;
                int index = 0;
                var nextWave = new List<SpecialItem>();

                while (index < shape.Hits.Count)
                {
                    while (index < shape.Hits.Count && shape.Hits[index].Delay <= elapsed + 1e-4f)
                    {
                        GridPosition cell = shape.Hits[index].Cell;
                        index++;

                        GridItem occupant = _board[cell];
                        if (occupant == null) continue;

                        if (occupant is SpecialItem si)
                        {
                            // Zincir: patlamamışsa kuyruğa al.
                            if (si.IsConsumed || !alreadyExploded.Add(si.ItemId)) continue;
                            si.MarkConsumed();
                            _board.Clear(cell);
                            nextWave.Add(si);
                            continue;
                        }

                        // Küp / engel: hasar uygula (16.2).
                        blast.ApplyExplosionHit(cell, sourceId);
                    }

                    if (index >= shape.Hits.Count) break;
                    elapsed += Time.deltaTime;
                    yield return null;
                }

                if (nextWave.Count > 0 && _anim.ChainStepDelay > 0f)
                    yield return new WaitForSeconds(_anim.ChainStepDelay);

                for (int i = 0; i < nextWave.Count; i++)
                {
                    SpecialItem si = nextWave[i];
                    GridPosition at = si.Position;
                    queue.Enqueue(BuildSingleShape(si, at));   // ZİNCİRDE TEKİL patlama, combo DEĞİL
                    si.PlayDestroyVfx();
                    Object.Destroy(si.gameObject);
                }
            }
        }
    }
}
```

### 15.9 Patlamanın küplere etkisi

`[SPEC]` (dolaylı) Patlamalar hücrelere hasar verir; `[SPEC]` "The goal is to clear all obstacles by
blasting cubes near them **or using Special Items**."

- Etki alanındaki **her küp koşulsuz yok olur** (küpün "health" kavramı yoktur).
  `CubeItem.PlayDestroyVfx()` → `Cubes/Particles/particle_<renk>.png` burst.
- Etki alanındaki **engeller** Bölüm 16'daki `DamageSourceType.SpecialExplosion` kurallarına göre
  hasar alır (Stone dahil — Stone yalnızca bu kaynaktan hasar alır).
- Etki alanındaki **özel itemler** yok olmaz, **patlar** (15.7 zinciri).
- Boş hücreler atlanır.

### 15.10 Patlama tipi → VFX eşlemesi

| `ExplosionVisual` | Uçan parça sprite'ları | İz / partikül | Ek |
|---|---|---|---|
| `SingleRocket` (yatay) | `horizontal_rocket_part_left.png`, `..._right.png` | `Rocket/Particles/particle_star.png` + `particle_smoke.png` | `RocketTrailVfx` her hücrede 1 burst |
| `SingleRocket` (dikey) | `vertical_rocket_part_top.png`, `..._bottom.png` | aynı | aynı |
| `SingleTnt` | — | `TNT/Particles/particle_tnt_01.png`, `particle_tnt_02.png` | `ScreenShake` küçük |
| `RocketRocketCombo` | 4 parça (2 hat) | roket izi | `ScreenShake` orta |
| `TntTntCombo` | — | TNT partikülleri, büyük ölçek | `ScreenShake` büyük |
| `TntRocketCombo` | **12 parça** (6 hat) `[IMG]` | roket izi (yoğun) | `ScreenShake` büyük |

`[FREE]` Ekran sarsıntısı, ışık patlaması, zamanlama eğrileri serbesttir — `[SPEC]` "Try to make nice
animations as best as you can."

---

## 16. Hasar Sistemi

### 16.1 İki (ve yalnız iki) hasar kaynağı

`DamageSourceType` ARCH_CONTRACT'ta sabittir: `AdjacentBlast | SpecialExplosion`. Üçüncü kaynak yoktur.

| Kaynak | Ne zaman | Hangi hücreler | Kaynak cümle |
|---|---|---|---|
| `AdjacentBlast` | Bir **küp grubu** patladığında | Patlayan hücrelerin **4-komşusu** olan hücreler | `[SPEC]` Vase: "Takes damage from an **adjacent blast**" |
| `SpecialExplosion` | Bir özel item / combo / zincir halkası patladığında | Patlamanın **etki alanındaki** hücreler (komşuluk yok, doğrudan içinde) | `[SPEC]` "…or from a special item explosion" |

**Engel × kaynak matrisi** (`[SPEC]` Sayfa 3):

| Engel | `AdjacentBlast` | `SpecialExplosion` | Kaynak cümle |
|---|---|---|---|
| **Vase** | ✔ hasar alır | ✔ hasar alır | "Takes damage from an adjacent blast, or from a special item explosion." |
| **Stone** | ✘ **HASAR ALMAZ** | ✔ hasar alır | "Takes damage **only** from a special item explosion." |
| **ChaliceBox** | ✔ hasar alır | ✔ hasar alır | "Takes damage from an adjacent blast, or from a special item explosion." |

Kritik: **Stone'un yanında küp patlatmak hiçbir işe yaramaz.** Level 1 ve Level 10 gibi taş ağırlıklı
seviyeler bu yüzden özel item odaklıdır.

`[IMPL]` `AdjacentBlast` yalnız **küp grubu patlaması**ndan doğar. Bir roket hattının geçtiği hücrenin
komşusundaki taşa "adjacent" hasar **verilmez** — özel item patlaması zaten `SpecialExplosion`
kaynağıdır ve yalnız kendi etki alanına etki eder. Aksi halde Stone'un "only from a special item
explosion" kuralı anlamını korurdu ama Vase iki kez hasar alırdı; doküman böyle bir çift etki tarif
etmez.

### 16.2 `DamageInfo` ve `SourceId`

> **TEK DOĞRU KAYNAK — `DamageSourceType`, `DamageInfo`, `IDamageable`.**
> Üçünün de **tam kodu Bölüm 8.5'tedir** (`Items/DamageInfo.cs`, `Items/IDamageable.cs`);
> burada tekrarlanmaz. Bu bölümün dayandığı sözleşme:
>
> | Üye | Anlamı |
> |---|---|
> | `DamageSourceType.AdjacentBlast` | `[SPEC]` "Takes damage from an adjacent blast" — yalnız **küp grubu** patlamasından doğar |
> | `DamageSourceType.SpecialExplosion` | `[SPEC]` "or from a special item explosion" — roket / TNT / combo |
> | `DamageInfo.Amount` | Vase ve Stone bunu **yok sayar** (her zaman 1 sağlık). ChaliceBox chalice fazı **kullanır**: `[SPEC]` "Special item explosions deal damage equal to the number of affected cells. Adjacent blasts deal damage equal to the number of adjacent cubes." |
> | `DamageInfo.SourceId` | `[SPEC]` Vase: "It takes no more than one damage from a single blast." — aynı olay aynı hedefe iki kez yazamaz |
> | `IDamageable.TryTakeDamage(in DamageInfo)` | `true` = hasar gerçekten uygulandı (VFX + goal güncellemesi tetiklenir). `false` üç sebepten olabilir: (a) kaynak tipi bu engele işlemiyor (Stone + `AdjacentBlast`), (b) aynı `SourceId`'den zaten hasar alınmış, (c) engel zaten yok olmuş. |
> | `IDamageable.IsDestroyed` | Hasar sonrası board'dan sökülecek mi? `MoveExecutor`/`GoalTracker` bunu **tip kontrolü yapmadan** sorar |
>
> Kısayol kurucular: `DamageInfo.Blast(amount, sourceId)` ve `DamageInfo.Explosion(amount, sourceId)`.

**`SourceId` üretimi:** Sayaç **tek bir yerdedir**: `BlastResolver.NextSourceId()` (`private int _sourceCounter`).
`MoveExecutor.NextSourceId()` yalnızca ona yönlendirir; ikinci bir sayaç tutulmaz. İki ayrı sayaç
olsaydı farklı olaylar aynı id'yi alır ve `SourceId` filtresi yanlışlıkla hasar bastırırdı.
Yeni id verilen olaylar:

- 1 küp grubu patlaması → **1 id** (tüm komşu engeller aynı id'yi görür).
- 1 tekil özel item patlaması → **1 id**.
- 1 combo patlaması → **1 id** (6 roketli TNT-Rocket combosu bile **tek** olaydır — `[SPEC]`
  "explode as a **single** combo"). Bu sayede combonun 3 satırı bir vazoya çarpsa bile vazo 1 hasar alır.
- Zincirdeki **her halka** → **ayrı id** (halka ayrı bir patlamadır).

`[IMPL]` `SourceId` `int`, level başında 0'dan başlar. Taşma pratikte imkânsız (hamle başına birkaç id).

### 16.3 `AdjacentBlast` komşu sayımı ve "8 komşu" kanıtı

`[SPEC]` ChaliceBox chalice phase: "Adjacent blasts deal damage equal to the number of adjacent cubes.
For example a rocket deals 2 damage, **an adjacent blast with 8 neighbour cubes deals 8 damage**."

ChaliceBox 2x2'dir. Bir 2x2 bloğun **4-komşuluk** dış komşu hücreleri tam olarak **8** tanedir:

```
ChaliceBox hücreleri: (X,Y), (X+1,Y), (X,Y+1), (X+1,Y+1)     [BL, BR, TL, TR]

              .    U1   U2    .            U1 = (X,   Y+2)   üst-sol komşu
              L2  [TL] [TR]  R2            U2 = (X+1, Y+2)   üst-sağ komşu
              L1  [BL] [BR]  R1            R2 = (X+2, Y+1)
              .    D1   D2    .            R1 = (X+2, Y)
                                           D2 = (X+1, Y-1)
   '.' = köşegen; 4-komşu DEĞİL, sayılmaz  D1 = (X,   Y-1)
                                           L1 = (X,-1 , Y)  -> (X-1, Y)
   2 üst + 2 alt + 2 sol + 2 sağ = 8       L2 = (X-1, Y+1)
```

Yani **maksimum komşu sayısı 8**'dir ve dokümandaki "8 neighbour cubes deals 8 damage" örneği tam
olarak "dolabın dört bir yanı küple sarılı ve bu 8 küp aynı blast'ta patladı" durumudur → 8 hasar →
8 kadeh toplanır.

**Sayım kuralı (kesin):**
> `Amount` = patlayan küp grubundaki hücrelerden, ChaliceBox'ın 4 hücresinden **herhangi birine**
> 4-komşu olan **farklı hücre sayısı**.

`[IMPL]` "Farklı hücre" vurgusu gereksiz görünse de bilinçlidir: 2x2 bloğun dışındaki bir hücre en
fazla **1** blok hücresine 4-komşu olabilir (köşegenler komşu sayılmadığı için), dolayısıyla
çifte sayım matematiksel olarak imkânsızdır. Kod yine de `HashSet` ile sayar — böylece kural
ChaliceBox dışı (1x1) engellerde de aynı şekilde çalışır.

### 16.4 "Rocket deals 2 damage" kanıtı

`[SPEC]` "For example **a rocket deals 2 damage**" — bu cümle **chalice phase** ve
**special item explosion** ("damage equal to the number of affected cells") kuralının örneğidir.

```
Yatay roket, y = Y satırından geçiyor. ChaliceBox (X..X+1, Y..Y+1):

  x:    X-2  X-1   X   X+1  X+2  X+3
 Y+1     .    .  [TL] [TR]   .    .        <- roket bu satıra DEĞMEZ
 Y     ==>=  ==  [BL] [BR]  ==   ==>       <- roketin hattı: TÜM Y satırı
                   ^     ^
                   |     +-- affected cell #2
                   +-------- affected cell #1

 Etkilenen ChaliceBox hücresi = 2  ->  Amount = 2  ->  2 hasar  ->  2 kadeh.


Dikey roket, x = X sütunundan geçiyor:

  x:    X-1   X   X+1
 Y+2     .   ||    .
 Y+1     .  [TL] [TR]      <- affected #1
 Y       .  [BL] [BR]      <- affected #2
 Y-1     .   ||    .

 Etkilenen hücre = 2  ->  2 hasar.   (Roket hangi eksende olursa olsun 2x2'nin 2 hücresine değer.)


TNT (5x5) dolabı tamamen kapsarsa:  4 affected cell -> 4 hasar -> 4 kadeh.
TNT-TNT combo (7x7) dolabı kapsarsa: 4 affected cell -> 4 hasar.
TNT-Rocket combosunun 3 satırından 2'si dolaptan geçerse: yine 4 hücre -> 4 hasar (TEK SourceId).
```

Bu, `[SPEC]`'in "rocket deals 2 damage" örneğini **tam olarak** üretir ve `Amount = affected cell
count` kuralının doğru okuma olduğunu kanıtlar.

### 16.5 `BlastResolver` + `DamageDispatcher` — tam kod

`[IMPL]` ARCH_CONTRACT ayrı bir `DamageDispatcher.cs` listelemediği için hasar dağıtımı
`Gameplay/BlastResolver.cs` içindeki `DamageDispatcher` yardımcı sınıfında yaşar (yeni dosya yok).

```csharp
// Assets/_Project/Scripts/Gameplay/BlastResolver.cs
using System.Collections.Generic;
using BlastGame.Board;
using BlastGame.Items;
using UnityEngine;

namespace BlastGame.Gameplay
{
    /// <summary>
    /// Küp gruplarının yok edilmesi + hasarın doğru engellere doğru miktarla dağıtılması.
    /// SourceId üretiminin tek sahibi burasıdır.
    /// </summary>
    public sealed class BlastResolver
    {
        private static readonly GridPosition[] Neighbours =
        {
            new GridPosition( 1,  0), new GridPosition(-1,  0),
            new GridPosition( 0,  1), new GridPosition( 0, -1)
        };

        private readonly BoardModel _board;
        private readonly GoalTracker _goals;
        private int _sourceCounter;

        // Engel başına biriktirilen komşu/etkilenen hücre sayacı (allocate etmemek için alan).
        private readonly Dictionary<ObstacleItem, HashSet<GridPosition>> _accum
            = new Dictionary<ObstacleItem, HashSet<GridPosition>>();

        public BlastResolver(BoardModel board, GoalTracker goals)
        {
            _board = board;
            _goals = goals;
            // VFX bağımlılığı YOKTUR: item'ler kendi `PlayDestroyVfx()`'lerini oynatır ve o
            // çağrılar `VfxService.InstanceOrNull?.` ile null-güvenlidir (Bölüm 4.5).
        }

        /// <summary>Her yeni blast/patlama olayı için benzersiz kimlik.</summary>
        public int NextSourceId() => ++_sourceCounter;

        // ------------------------------------------------------------ KÜP GRUBU (AdjacentBlast)

        /// <summary>
        /// Küp grubunu yok eder ve gruba 4-komşu olan engellere AdjacentBlast hasarı dağıtır.
        /// [SPEC] Vase/ChaliceBox: "Takes damage from an adjacent blast"
        /// [SPEC] Stone: "Takes damage only from a special item explosion"  -> Stone reddeder.
        /// destroyCubes=false ise küpler ÇAĞIRAN tarafından (gather animasyonu) yok edilir.
        /// </summary>
        public void ResolveCubeBlast(IReadOnlyList<CubeItem> group, bool destroyCubes)
        {
            int sourceId = NextSourceId();
            _accum.Clear();

            // 1) Komşu engelleri topla (küpler HÂLÂ board'dayken hesaplanır).
            for (int i = 0; i < group.Count; i++)
            {
                GridPosition c = group[i].Position;
                for (int n = 0; n < Neighbours.Length; n++)
                {
                    var np = new GridPosition(c.X + Neighbours[n].X, c.Y + Neighbours[n].Y);
                    if (!_board.IsInside(np)) continue;
                    if (!(_board[np] is ObstacleItem obstacle)) continue;

                    if (!_accum.TryGetValue(obstacle, out HashSet<GridPosition> cells))
                    {
                        cells = new HashSet<GridPosition>();
                        _accum[obstacle] = cells;
                    }
                    cells.Add(c);   // KOMŞU KÜPÜN hücresi -> "number of adjacent cubes"
                }
            }

            // 2) Küpleri yok et.
            for (int i = 0; i < group.Count; i++)
            {
                CubeItem cube = group[i];
                _board.Clear(cube.Position);
                if (!destroyCubes) continue;
                cube.PlayDestroyVfx();
                Object.Destroy(cube.gameObject);
            }

            // 3) Hasarı dağıt: her engel TEK bir DamageInfo alır (aynı sourceId, birikmiş Amount).
            foreach (KeyValuePair<ObstacleItem, HashSet<GridPosition>> kv in _accum)
                Dispatch(kv.Key, new DamageInfo(DamageSourceType.AdjacentBlast, kv.Value.Count, sourceId));

            _accum.Clear();
        }

        // ------------------------------------------------- PATLAMA ETKİ ALANI (SpecialExplosion)

        /// <summary>
        /// Patlamanın DOKUNDUĞU tek bir hücreyi çözer. ExplosionResolver.Detonate hücre hücre çağırır.
        /// Özel itemler bu metoda GELMEZ (zincir kuyruğuna gider), sadece küp/engel gelir.
        /// </summary>
        public void ApplyExplosionHit(GridPosition cell, int sourceId)
        {
            GridItem item = _board[cell];
            if (item == null) return;

            if (item is CubeItem cube)
            {
                _board.Clear(cell);
                cube.PlayDestroyVfx();
                Object.Destroy(cube.gameObject);
                return;
            }

            if (item is ObstacleItem obstacle)
            {
                // ChaliceBox 2x2: aynı patlamanın 2..4 hücresi de dolaba düşebilir. Her dokunuş
                // AYRI 1 birim hasardır ("damage equal to the number of affected cells") ama
                // Vase için SourceId koruması ikinciyi reddedecektir.
                Dispatch(obstacle, new DamageInfo(DamageSourceType.SpecialExplosion, 1, sourceId));
            }
        }

        // ------------------------------------------------------------------------ ortak dağıtım

        private void Dispatch(ObstacleItem obstacle, in DamageInfo info)
        {
            if (obstacle == null || obstacle.IsDestroyed) return;
            if (info.Amount <= 0) return;

            // TryTakeDamage FALSE ise: kaynak işlemiyor / aynı blast tekrarı / zaten ölü.
            if (!obstacle.TryTakeDamage(info)) return;

            _goals.OnObstacleDamaged(obstacle, info);

            if (obstacle.IsDestroyed)
            {
                foreach (GridPosition p in obstacle.OccupiedCells) _board.Clear(p);
                obstacle.PlayDestroyVfx();
                _goals.OnObstacleCleared(obstacle);
                Object.Destroy(obstacle.gameObject, obstacle.DestroyVfxDelay);
            }
        }
    }
}
```

### 16.6 Hasar uygulama sırası (deterministik)

```
1. Küp grubu patlaması (varsa)
   1.1 Komşu engel listesi TOPLANIR (küpler hâlâ board'da)
   1.2 Küpler board'dan silinir + VFX
   1.3 Her komşu engele TEK DamageInfo(AdjacentBlast, adjacentCubeCount, sourceId)
2. Özel item / combo patlaması (varsa)
   2.1 ExplosionShape üretilir (saf geometri)
   2.2 Hits delay sırasına göre işlenir ("one by one")
        - küp   -> anında yok
        - engel -> DamageInfo(SpecialExplosion, 1, sourceId)   [hücre başına 1 dokunuş]
        - özel  -> zincir kuyruğuna
   2.3 Zincir halkaları: her biri YENİ sourceId ile 2.1'den devam
3. Gravity + refill (Bölüm 11-12)
4. Hint tazeleme
5. Kazanma/kaybetme değerlendirmesi (18.6)
```

`[IMPL]` Adım 1.1'in adım 1.2'den **önce** gelmesi zorunludur; aksi halde küpler silinmiş olur ve
"number of adjacent cubes" 0 çıkar.

---

## 17. Engeller (Obstacles)

`[SPEC]` "Obstacles are goals of levels. Users should clear all obstacles to win the level within a
given move count. There are three types of obstacles."

### 17.0 `ObstacleItem` ortak taban

```csharp
// Assets/_Project/Scripts/Items/Obstacles/ObstacleItem.cs
using System.Collections.Generic;
using BlastGame.Board;
using UnityEngine;

namespace BlastGame.Items
{
    public abstract class ObstacleItem : GridItem, IDamageable
    {
        // NOT: Ayrı bir `_renderer` alanı TANIMLANMAZ — `GridItem` zaten bir `SpriteRenderer`
        // tutar ve `Renderer` ile açar (Bölüm 8.3). İkinci alan, taban sınıfın alanını gölgeler
        // (CS0108) ve Inspector'da biri boş kalırsa sprite ya da sıralama uygulanmaz.
        protected int _health;
        protected int _lastSourceId = int.MinValue;

        public int Health => _health;
        public bool IsDestroyed => _health <= 0;
        public override bool IsObstacleGoal => true;
        public override bool BlocksFall => true;
        public override int  SortingLayerOffset => SortingOffsets.Obstacle;

        // NOT: `OccupiedCells` BURADA YENİDEN TANIMLANMAZ. `GridItem` onu `Footprint`'ten
        // türetir (Bölüm 8.3): 1x1 engeller için 1, ChaliceBox için 4 hücre döner.

        /// <summary>Goal panelinde hangi sayaca yazıldığı.</summary>
        public abstract GoalKind GoalKind { get; }

        /// <summary>Yok olma VFX'i bittikten sonra GameObject silinir.</summary>
        public virtual float DestroyVfxDelay => 0.30f;

        public abstract bool TryTakeDamage(in DamageInfo info);

        /// <summary>
        /// [SPEC] Vase: "It takes no more than one damage from a single blast."
        /// Aynı SourceId ikinci kez gelirse reddedilir.
        /// </summary>
        protected bool ConsumeSource(int sourceId)
        {
            if (_lastSourceId == sourceId) return false;
            _lastSourceId = sourceId;
            return true;
        }
    }

    /// <summary>Goal panelinde gruplanan hedef türü.</summary>
    public enum GoalKind { Vase, Stone, Chalice }
}
```

### 17.1 Vase

`[SPEC]`
- "Takes damage from an adjacent blast, or from a special item explosion."
- "Falls down to empty cells."
- "Can be cleared with two damages. It takes no more than one damage from a single blast."

| Özellik | Değer | Kaynak |
|---|---|---|
| Health | **2** | `[SPEC]` "cleared with two damages" |
| Boyut | 1x1 | level kodu `v` tek hücre |
| `CanFall` | **true** | `[SPEC]` "Falls down to empty cells." |
| `BlocksFall` | true | `[SPEC]` "Cubes cannot fall through … obstacles." |
| AdjacentBlast | ✔ | `[SPEC]` |
| SpecialExplosion | ✔ | `[SPEC]` |
| Tek blast'tan max hasar | **1** | `[SPEC]` "no more than one damage from a single blast" |
| Sprite health=2 | `Obstacles/Vase/vase_01.png` (142x162, sağlam) | asset envanteri |
| Sprite health=1 | `Obstacles/Vase/vase_02.png` (142x162, çatlak) | asset envanteri |
| Yok olma VFX | `Obstacles/Vase/Particles/particle_vase_01/02/03.png` | asset envanteri |
| Goal | `GoalKind.Vase`, kalan adet | `[IMG]` p3_board_with_all_items goal paneli |

```csharp
// Assets/_Project/Scripts/Items/Obstacles/VaseObstacle.cs
using System.Collections.Generic;
using BlastGame.Board;
using BlastGame.Config;
using UnityEngine;

namespace BlastGame.Items
{
    public sealed class VaseObstacle : ObstacleItem
    {
        [SerializeField] private Sprite _intactSprite;   // vase_01.png
        [SerializeField] private Sprite _crackedSprite;  // vase_02.png

        public override bool CanFall => true;                   // [SPEC] "Falls down to empty cells."
        public override GoalKind GoalKind => GoalKind.Vase;

        public void Initialize(GameConfig config, ItemSpriteLibrary sprites)
        {
            _health = config.VaseHealth;                        // 2  [SPEC]
            _intactSprite = sprites.VaseIntact;
            _crackedSprite = sprites.VaseCracked;
            RefreshSprite();
        }

        public override void OnPlaced(BoardModel board, GridPosition p)
        {
            Position = p;
            SetSortingOrder(SortingOffsets.ForRow(board.Height, p.Y, SortingLayerOffset));
        }

        /// <summary>
        /// [SPEC] "Takes damage from an adjacent blast, or from a special item explosion."
        /// [SPEC] "It takes no more than one damage from a single blast." -> SourceId koruması.
        /// Amount YOK SAYILIR: her kabul edilen hasar olayı tam olarak 1 sağlık düşürür.
        /// </summary>
        public override bool TryTakeDamage(in DamageInfo info)
        {
            if (IsDestroyed) return false;
            if (!ConsumeSource(info.SourceId)) return false;    // aynı blast ikinci kez -> RED

            _health--;
            RefreshSprite();
            VfxService.InstanceOrNull?.PlayVaseHit(transform.position, _health);
            return true;
        }

        private void RefreshSprite()
        {
            if (Renderer == null) return;
            Renderer.sprite = _health >= 2 ? _intactSprite : _crackedSprite;
        }

        public override void PlayDestroyVfx()
            => VfxService.InstanceOrNull?.PlayVaseBreak(transform.position);
    }
}
```

`[IMPL]` "no more than one damage from a single blast" kuralı en çok combo'da fark yaratır:
TNT-Rocket combosunun 3 satırı bir vazoya 2-3 kez dokunsa bile **tek** `SourceId` olduğu için vazo
yalnız **1** hasar alır → 2 sağlıklı vazo tek combo ile ölmez. Zincirde ikinci bir özel item patlarsa
**yeni** `SourceId` gelir → vazo ikinci hasarı alabilir.

### 17.2 Stone

`[SPEC]`
- "Takes damage **only** from a special item explosion."
- "Does not fall down to empty cells."
- "Can be cleared with one damage."

| Özellik | Değer | Kaynak |
|---|---|---|
| Health | **1** | `[SPEC]` "cleared with one damage" |
| Boyut | 1x1 | level kodu `s` |
| `CanFall` | **false** | `[SPEC]` "Does not fall down to empty cells." |
| `BlocksFall` | true | `[SPEC]` |
| AdjacentBlast | **✘ RED** | `[SPEC]` "only from a special item explosion" |
| SpecialExplosion | ✔ | `[SPEC]` |
| Sprite | `Obstacles/Stone/stone.png` (142x162) | asset envanteri |
| Yok olma VFX | `Obstacles/Stone/Particles/particle_stone_01/02/03.png` | `[IMG]` p3_tnt_rocket_combo altındaki kırılan taşlar |
| Goal | `GoalKind.Stone`, kalan adet | `[IMG]` goal paneli "taş ikonu + 24" |

```csharp
// Assets/_Project/Scripts/Items/Obstacles/StoneObstacle.cs
using System.Collections.Generic;
using BlastGame.Board;
using BlastGame.Config;
using UnityEngine;

namespace BlastGame.Items
{
    public sealed class StoneObstacle : ObstacleItem
    {
        public override bool CanFall => false;                 // [SPEC] "Does not fall down"
        public override GoalKind GoalKind => GoalKind.Stone;

        public void Initialize(GameConfig config, ItemSpriteLibrary sprites)
        {
            _health = config.StoneHealth;                      // 1  [SPEC]
            if (Renderer != null) Renderer.sprite = sprites.Stone;
        }

        public override void OnPlaced(BoardModel board, GridPosition p)
        {
            Position = p;
            SetSortingOrder(SortingOffsets.ForRow(board.Height, p.Y, SortingLayerOffset));
        }

        /// <summary>[SPEC] "Takes damage only from a special item explosion."</summary>
        public override bool TryTakeDamage(in DamageInfo info)
        {
            if (IsDestroyed) return false;
            if (info.SourceType != DamageSourceType.SpecialExplosion) return false;  // komşu blast -> RED
            if (!ConsumeSource(info.SourceId)) return false;

            _health--;                                          // 1 -> 0, tek hasarda ölür
            return true;
        }

        public override void PlayDestroyVfx()
            => VfxService.InstanceOrNull?.PlayStoneBreak(transform.position);
    }
}
```

### 17.3 ChaliceBox

`[SPEC]`
- "Takes damage from an adjacent blast, or from a special item explosion."
- "It is a **2x2** item and it **does not fall** down to empty cells."
- "**Door phase**: Each damage source deals exactly 1 damage, regardless of how many cells are hit. Destroying the door moves it to the next phase."
- "**Chalice phase**: Special item explosions deal damage equal to the number of affected cells. Adjacent blasts deal damage equal to the number of adjacent cubes. For example a rocket deals 2 damage, an adjacent blast with 8 neighbour cubes deals 8 damage. Each point of damage collects 1 chalice."
- "**Goal: Collect 10 chalices.**"

Level JSON'da 4 hücreyle tanımlanır: `cbBL`, `cbBR`, `cbTL`, `cbTR` (sol-alt, sağ-alt, sol-üst, sağ-üst).

| Özellik | Değer | Kaynak |
|---|---|---|
| Boyut | **2x2** (4 hücre) | `[SPEC]` |
| `CanFall` | **false** | `[SPEC]` "does not fall down" |
| `BlocksFall` | true | `[SPEC]` |
| Faz 1 health (kapı) | **1** `[IMPL]` | aşağıda gerekçe |
| Faz 2 hedef | **10 kadeh** | `[SPEC]` "Collect 10 chalices" |
| Faz 1 sprite | `ChaliceBoxBg.png` (300x300) + üstünde `ChaliceBoxDoors.png` (300x300) | asset envanteri |
| Faz 2 sprite | `ChaliceBoxBg.png` + N adet `Chalice.png` (77x90) | `[IMG]` p3_board_with_all_items |
| Kapı VFX | `Particles/DoorParticles/chalice_box_door_particle_01..10.png` | asset envanteri |
| Bitiş VFX | `Particles/BaseParticles/chalice_box_particle_01..05.png` | asset envanteri |
| Goal | `GoalKind.Chalice`, kalan kadeh | `[IMG]` goal paneli kadeh ikonu + sayı |

#### 17.3.1 `[IMPL]` Kapı health'i neden 1?

Doküman kapının **kaç hasarla** yıkıldığını **söylemez**. Söylediği tek şey:
"Each damage source deals **exactly 1** damage, regardless of how many cells are hit" ve
"**Destroying the door** moves it to the next phase."

Karar: **`chaliceBoxDoorHealth = 1`**. Gerekçe:
1. Doküman "iki hasar" gibi bir sayı yazmışsa (Vase için yazmış: "cleared with two damages")
   yazardı; ChaliceBox kapısı için hiçbir sayı yok → varsayılan en küçük anlamlı değer 1.
2. "Each damage source deals exactly 1 damage" cümlesinin **tek işlevi**, çok hücreye vuran bir
   patlamanın 4 hasar sayılmasını engellemektir. Health 1 seçilirse bu cümle "bir kaynak = kapı
   gider" anlamına gelir; cümle hâlâ anlamlıdır (çünkü aksi halde tek patlama 4 hasar sayılıp
   kapıyı *ve* kadehlerin bir kısmını birlikte götürürdü).
3. Level 3, 4, 7, 9'da 11 kutu var ve hamle sayıları (20/20/24/20) dar; kapı için ek hasar gerekmesi
   hedefi mekanik olarak zorlaştırırdı.

**`GameConfig.ChaliceBoxDoorHealth`** alanı ile ayarlanabilir (varsayılan `1`). Tek yerden
değiştirildiğinde tüm level'lar etkilenir.

`[IMPL]` Kapıyı yıkan hasar **kadeh toplamaz** — kapıyı yıkan olay ile kadeh toplayan olay aynı
`SourceId`'ye sahip olsa bile faz geçişi hasarı **tüketir**. Gerekçe: `[SPEC]` "Destroying the door
**moves it to the next phase**" — geçiş, hasarın sonucudur; artan hasarın taşacağına dair bir cümle yok.

#### 17.3.2 `[IMG]` Kadeh yerleşimi — `p3_board_with_all_items.png`

Görselde dört adet 2x2 kadeh kutusu var. Yakın çekim kanıtı:

```
+-------------------+-------------------+
|  ü: [C][C][C]     |  ü: [C]           |
|  a: [C][C][C]     |  a: [C]           |     ü = üst raf, a = alt raf
|  = 6 kadeh        |  = 2 kadeh        |     [C] = Chalice.png (77x90)
+-------------------+-------------------+
|   ###########     |  ü: [C][C][C][C][C]|
|   # KAPI  ⚜ #     |  a: [C][C][C][C][C]|
|   ###########     |  = 10 kadeh (DOLU) |
|  = Door phase     |                    |
+-------------------+-------------------+
```

Çıkan kural (her raf **en fazla 5** kadeh):

```
N kadeh için:   alt raf = ceil(N / 2),   üst raf = floor(N / 2)

 N=10 -> alt 5, üst 5   (görselde doğrulandı)
 N= 6 -> alt 3, üst 3   (görselde doğrulandı)
 N= 2 -> alt 1, üst 1   (görselde doğrulandı)
 N= 9 -> alt 5, üst 4
 N= 1 -> alt 1, üst 0
 N= 0 -> kutu yok olur
```

Kutuda gösterilen sayı = **kalan** kadeh (`10 - collected`). Dolayısıyla hiç dokunulmamış kutu
**10 kadeh** (dolu) gösterir; her hasar puanı 1 kadeh eksiltir.

`[IMPL]` `Chalice.png` 77x90 px, dolap `ChaliceBoxBg.png` 300x300 px. Kadehler görselde yatayda
hafifçe **üst üste biner** (5 x 77 = 385 > 300). Kaynak sanat pikselinde ölçülen yerleşim:

```
Dolap yerel koordinatı (pivot merkez, birim = kaynak piksel, +y yukarı):

   üst raf merkezi y = +55
   alt raf merkezi y = -62
   yatay adım (step) = 48
   k adet kadeh için i. kadehin x'i:  x_i = (i - (k-1)/2) * 48        i = 0..k-1

   k=5 -> x = -96, -48, 0, +48, +96     (dolabın 300 genişliğine sığar)
   k=3 -> x = -48, 0, +48
   k=1 -> x = 0

   Unity local unit'e çevrim: localPos = new Vector3(x, y, 0) / spriteLibrary.PixelsPerUnit
```

#### 17.3.3 `ChaliceBoxObstacle` — tam kod

```csharp
// Assets/_Project/Scripts/Items/Obstacles/ChaliceBoxObstacle.cs
using System.Collections.Generic;
using BlastGame.Board;
using BlastGame.Config;
using UnityEngine;

namespace BlastGame.Items
{
    public enum ChaliceBoxPhase { Door, Chalice }

    /// <summary>
    /// 2x2 engel. İki fazlı.
    /// [SPEC] "It is a 2x2 item and it does not fall down to empty cells."
    /// </summary>
    public sealed class ChaliceBoxObstacle : ObstacleItem
    {
        [SerializeField] private ChaliceBoxView _view;

        private readonly GridPosition[] _cells = new GridPosition[4];
        private GameConfig _config;

        public ChaliceBoxPhase Phase { get; private set; } = ChaliceBoxPhase.Door;

        /// <summary>[SPEC] "Goal: Collect 10 chalices." -> kalan kadeh.</summary>
        public int ChalicesRemaining { get; private set; }

        /// <summary>
        /// Son `TryTakeDamage` çağrısında GERÇEKTEN toplanan kadeh sayısı.
        /// `GoalTracker` bunu okur — fazı kendisi tahmin ETMEZ (Bölüm 18.3).
        /// Kapıyı kıran hasarda **0**'dır: `[SPEC]` "Destroying the door moves it to the next
        /// phase" — geçiş hasarın sonucudur, artan hasarın taştığına dair bir cümle yoktur.
        /// </summary>
        public int LastCollectedChalices { get; private set; }
        public int ChalicesCollected => _config.ChaliceBoxGoal - ChalicesRemaining;

        /// <summary>Sol-alt hücre (cbBL). 2x2 blok buradan yukarı-sağa uzanır.</summary>
        public GridPosition Origin => _cells[0];

        public override bool CanFall => false;                  // [SPEC] "does not fall down"
        public override GoalKind GoalKind => GoalKind.Chalice;
        /// <summary>[SPEC] "It is a 2x2 item" — `GridItem.OccupiedCells` bunu kullanarak
        /// 4 hücreyi kendisi üretir; `OccupiedCells` override EDİLMEZ.</summary>
        public override Vector2Int Footprint => new Vector2Int(2, 2);
        public override float DestroyVfxDelay => 0.45f;

        public void Initialize(GameConfig config, ItemSpriteLibrary sprites)
        {
            _config = config;
            Phase = ChaliceBoxPhase.Door;
            _health = config.ChaliceBoxDoorHealth;              // [IMPL] 1
            ChalicesRemaining = config.ChaliceBoxGoal;          // [SPEC] 10
            _view.Initialize(sprites);
            _view.ShowDoor();
            _view.SetChaliceCount(ChalicesRemaining);
        }

        /// <summary>Sol-alt hücre verilir; 2x2 blok (bl, br, tl, tr) doldurulur.</summary>
        public void SetOrigin(GridPosition bottomLeft)
        {
            _cells[0] = bottomLeft;
            _cells[1] = new GridPosition(bottomLeft.X + 1, bottomLeft.Y);
            _cells[2] = new GridPosition(bottomLeft.X,     bottomLeft.Y + 1);
            _cells[3] = new GridPosition(bottomLeft.X + 1, bottomLeft.Y + 1);
        }

        public override void OnPlaced(BoardModel board, GridPosition p)
        {
            Position = _cells[0];                                // anchor = sol-alt (cbBL)
            // 2x2 kutu ALT satırını kullanır (Bölüm 7.6).
            SetSortingOrder(SortingOffsets.ForRow(board.Height, Position.Y, SortingOffsets.Obstacle));
            // Kapı/kadeh katmanı gövdenin ÜSTÜNDE kalmalı (Bölüm 7.6).
            if (_view != null) _view.RefreshOverlaySorting();
        }

        /// <summary>
        /// Door phase:    [SPEC] "Each damage source deals exactly 1 damage, regardless of how many
        ///                cells are hit."  -> Amount YOK SAYILIR, sabit 1; SourceId koruması şart.
        /// Chalice phase: [SPEC] "Special item explosions deal damage equal to the number of affected
        ///                cells. Adjacent blasts deal damage equal to the number of adjacent cubes."
        ///                -> Amount KULLANILIR. "Each point of damage collects 1 chalice."
        /// </summary>
        public override bool TryTakeDamage(in DamageInfo info)
        {
            if (IsDestroyed) return false;

            if (Phase == ChaliceBoxPhase.Door)
            {
                // Aynı patlamanın 2..4 hücresi dolaba düşse bile TEK hasar.
                if (!ConsumeSource(info.SourceId)) return false;

                LastCollectedChalices = 0;   // kapıyı kıran hasar KADEH TOPLAMAZ
                _health--;
                if (_health <= 0) EnterChalicePhase();
                return true;
            }

            // Chalice phase: Amount kadar kadeh toplanır. Aynı SourceId birden çok kez gelebilir
            // (SpecialExplosion hücre hücre gelir) -> BURADA SourceId engeli UYGULANMAZ, çünkü
            // kural açıkça "number of affected cells" der; her hücre 1 puandır.
            int points = Mathf.Max(1, info.Amount);
            int applied = Mathf.Min(points, ChalicesRemaining);
            if (applied <= 0) { LastCollectedChalices = 0; return false; }

            ChalicesRemaining -= applied;
            LastCollectedChalices = applied;   // GoalTracker'ın TEK doğruluk kaynağı
            _view.CollectChalices(applied, ChalicesRemaining);

            if (ChalicesRemaining <= 0)
            {
                _health = 0;                                    // kutu tamamen temizlendi
                ChalicesRemaining = 0;
            }
            return true;
        }

        private void EnterChalicePhase()
        {
            Phase = ChaliceBoxPhase.Chalice;
            _health = 1;                                        // kadeh fazında "canlı" kalır
            _view.PlayDoorBreak();                              // DoorParticles/chalice_box_door_particle_01..10
            _view.SetChaliceCount(ChalicesRemaining);
        }

        public override void PlayDestroyVfx() => _view.PlayBoxBreak(); // ChaliceBoxBodyParticles -> BaseParticles/chalice_box_particle_01..05
    }
}
```

`[IMPL]` **Neden chalice fazında `ConsumeSource` yok?** Çünkü `[SPEC]` "Special item explosions deal
damage equal to the number of affected cells" der. `BlastResolver.ApplyExplosionHit` etkilenen her
hücre için ayrı `DamageInfo(SpecialExplosion, 1, sourceId)` gönderir; kutunun 4 hücresinden 2'si
patlamaya girmişse **2 çağrı** olur → 2 kadeh. SourceId engeli konsaydı 1 kadeh olur ve dokümanın
"a rocket deals 2 damage" örneği bozulurdu. `AdjacentBlast` tarafında ise `BlastResolver` zaten
komşu küpleri sayıp **tek** çağrıda `Amount = adjacentCubeCount` gönderir.

Door fazında ise tersi geçerlidir: `[SPEC]` "regardless of how many cells are hit" → `ConsumeSource`
şarttır, `Amount` yok sayılır.

#### 17.3.4 `ChaliceBoxView` — kadeh yerleşimi ve faz animasyonları (AYRI DOSYA)

```csharp
// Assets/_Project/Scripts/Items/Obstacles/ChaliceBoxView.cs
// [IMPL] KENDİ DOSYASINDA olmak ZORUNDA: Unity, bir MonoBehaviour'ı yalnızca dosya adı sınıf
// adıyla eşleşiyorsa bağlar. `ChaliceBoxObstacle.cs` içine konursa bileşenin script referansı
// BOŞ kalır, prefab'daki `_view` bağlantısı kopar ve `Initialize` çalışma anında
// NullReferenceException atar (bu hata gerçekten yaşandı ve buradan düzeltildi).
using System.Collections;
using System.Collections.Generic;
using BlastGame.Config;
using UnityEngine;

namespace BlastGame.Items
{
    /// <summary>2x2 dolabın görsel katmanı: arka plan + kapı + N kadeh.</summary>
    public sealed class ChaliceBoxView : MonoBehaviour
    {
        // [IMG] p3_board_with_all_items.png ölçümleri (kaynak sanat pikseli, 300x300 dolap içinde)
        private const float UpperShelfY =  55f;
        private const float LowerShelfY = -62f;
        private const float ChaliceStepX = 48f;
        private const int   MaxPerShelf  = 5;

        [SerializeField] private SpriteRenderer _background;   // ChaliceBoxBg.png
        [SerializeField] private SpriteRenderer _doors;        // ChaliceBoxDoors.png
        [SerializeField] private Transform _chaliceRoot;
        [SerializeField] private SpriteRenderer _chalicePrefab; // Chalice.png (77x90)

        private readonly List<SpriteRenderer> _chalices = new List<SpriteRenderer>(10);
        private ItemSpriteLibrary _sprites;
        private float _ppu = 100f;

        public void Initialize(ItemSpriteLibrary sprites)
        {
            _sprites = sprites;
            _ppu = sprites.PixelsPerUnit;
            _background.sprite = sprites.ChaliceBoxBackground;
            _doors.sprite = sprites.ChaliceBoxDoors;
        }

        public void ShowDoor() => _doors.enabled = true;

        /// <summary>
        /// Kapı ve kadeh katmanlarını GÖVDENİN sıralamasına göre yeniden konumlandırır.
        /// [IMPL] ZORUNLU: `_doors`/kadeh sprite'larının prefab'daki sabit `sortingOrder`'ı,
        /// `OnPlaced` gövdeye satır tabanlı sıra (`ForRow`, ör. 80) verdiğinde gövdenin ALTINDA
        /// kalır ve kapı GÖRÜNMEZ olur (bu hata gerçekten görüldü). `ChaliceBoxObstacle.OnPlaced`
        /// bunu gövde sırasını ayarladıktan hemen SONRA çağırır.
        /// </summary>
        public void RefreshOverlaySorting()
        {
            if (_background == null) return;
            int overlay = _background.sortingOrder
                        + (SortingOffsets.ObstacleOverlay - SortingOffsets.Obstacle);
            if (_doors != null) _doors.sortingOrder = overlay;
            for (int i = 0; i < _chalices.Count; i++)
                if (_chalices[i] != null) _chalices[i].sortingOrder = overlay + 1 + i;
        }

        /// <summary>
        /// [IMG] Her raf en fazla 5 kadeh. N için: alt raf ceil(N/2), üst raf floor(N/2).
        /// Kadehler yatayda ortalanır ve 48 px adımla dizilir (hafif bindirme).
        /// </summary>
        public void SetChaliceCount(int n)
        {
            n = Mathf.Clamp(n, 0, MaxPerShelf * 2);
            int lower = Mathf.CeilToInt(n / 2f);
            int upper = n - lower;

            EnsurePool(n);

            int index = 0;
            PlaceShelf(ref index, lower, LowerShelfY);
            PlaceShelf(ref index, upper, UpperShelfY);

            for (int i = n; i < _chalices.Count; i++) _chalices[i].enabled = false;
        }

        /// <summary>Toplanan kadehleri uçur, sonra kalan sayıya göre rafları yeniden diz.</summary>
        public void CollectChalices(int amount, int remaining)
        {
            StartCoroutine(CollectRoutine(amount, remaining));
        }

        private IEnumerator CollectRoutine(int amount, int remaining)
        {
            int alive = Mathf.Min(amount, _chalices.Count);
            for (int i = 0; i < alive; i++)
            {
                SpriteRenderer sr = _chalices[i];
                if (sr == null || !sr.enabled) continue;
                VfxService.InstanceOrNull?.PlayChaliceCollect(sr.transform.position);
                sr.enabled = false;
            }
            yield return null;
            SetChaliceCount(remaining);
        }

        private void PlaceShelf(ref int index, int count, float shelfY)
        {
            for (int i = 0; i < count; i++)
            {
                float x = (i - (count - 1) * 0.5f) * ChaliceStepX;
                SpriteRenderer sr = _chalices[index++];
                sr.enabled = true;
                sr.transform.localPosition = new Vector3(x / _ppu, shelfY / _ppu, 0f);
                // Sağdaki kadeh soldakinin üstüne binsin (görseldeki bindirme yönü).
                sr.sortingOrder = _background.sortingOrder + 1 + i;
            }
        }

        private void EnsurePool(int n)
        {
            while (_chalices.Count < n)
            {
                SpriteRenderer sr = Instantiate(_chalicePrefab, _chaliceRoot);
                sr.sprite = _sprites.Chalice;
                _chalices.Add(sr);
            }
        }

        /// <summary>[SPEC] "Destroying the door moves it to the next phase."</summary>
        public void PlayDoorBreak()
        {
            _doors.enabled = false;
            VfxService.InstanceOrNull?.PlayBurst(_sprites.ChaliceBoxDoorParticles, transform.position, 10);
        }

        /// <summary>Kutu tamamen temizlendiğinde dolabın kendisi parçalanır.</summary>
        public void PlayBoxBreak()
        {
            VfxService.InstanceOrNull?.PlayBurst(_sprites.ChaliceBoxBodyParticles, transform.position, 5);
            _background.enabled = false;
            for (int i = 0; i < _chalices.Count; i++) _chalices[i].enabled = false;
        }
    }
}
```

### 17.4 Prefab ve `ItemSpriteLibrary` eşlemesi

| Prefab (`Assets/_Project/Prefabs/Items/`) | Kök bileşen | Hücre kaplama |
|---|---|---|
| `Vase.prefab` | `VaseObstacle` + `SpriteRenderer` | 1x1 |
| `Stone.prefab` | `StoneObstacle` + `SpriteRenderer` | 1x1 |
| `ChaliceBox.prefab` | `ChaliceBoxObstacle` + `ChaliceBoxView` (bg + doors + chaliceRoot) | 2x2 |
| `Rocket.prefab` | `RocketItem` | 1x1 |
| `Tnt.prefab` | `TntItem` | 1x1 |
| `Cube.prefab` | `CubeItem` | 1x1 |

> **TEK DOĞRU KAYNAK — `ItemSpriteLibrary`.**
> Alanların ve erişimcilerin **tam listesi Bölüm 3.8'dedir** (`Config/ItemSpriteLibrary.cs`);
> burada tekrarlanmaz. Bu bölümün kullandığı üyeler:
> `VaseIntact`, `VaseCracked`, `VaseParticles[3]`, `Stone`, `StoneParticles[3]`,
> `ChaliceBoxBackground`, `ChaliceBoxDoors`, `Chalice`, `ChaliceBoxDoorParticles[10]`,
> `ChaliceBoxBodyParticles[5]`, `Tnt`, `TntParticles[2]`, `HorizontalRocket`, `VerticalRocket`,
> `RocketPartLeft/Right/Top/Bottom`, `RocketStarParticle`, `RocketSmokeParticle`, `PixelsPerUnit`.

---

## 18. Hedef Takibi, Hamle Sayacı, Kazanma/Kaybetme

### 18.1 Kaynak cümleler

- `[SPEC]` "Obstacles are goals of levels."
- `[SPEC]` "Users should clear all obstacles to win the level within a given move count."
- `[SPEC]` "The level will be won if all obstacles are cleared within a given move count."
- `[SPEC]` "A move is spent after a valid tap operation."
- `[SPEC]` "Goal: Collect 10 chalices."
- `[SPEC]` Kazanma: "Celebration particles and animation should be shown to the user" / "MainScene should be loaded"
- `[SPEC]` Kaybetme: "A fail popup should be shown to the user, which has options to return to MainScene with a close button and replay the level with a try again button."

### 18.2 Hedef sayım kuralları

`[IMG]` `p3_board_with_all_items.png` goal paneli: sol geniş krem panelde **her engel türü için bir
ikon + sağ altında kalan adet**. Görselde kadeh + `23`, taş + `12`, ve altta vazo ikonu.
`[IMG]` `p3_tnt_rocket_combo.png`: seviyede yalnız taş varsa panelde **tek** giriş (taş + `24`).
`[IMG]` `p1_win_celebration.png`: hedef tamamlanınca ikonun üstüne yeşil tik
(`UI/Gameplay/Top/goal_check.png`) binerek sayı gizlenir.

| Hedef | Başlangıç sayısı | Azalma anı |
|---|---|---|
| `GoalKind.Vase` | Level'daki `v` hücre sayısı | Vase yok olduğunda −1 |
| `GoalKind.Stone` | Level'daki `s` hücre sayısı | Stone yok olduğunda −1 |
| `GoalKind.Chalice` | `ChaliceBox adedi × 10` | Her toplanan kadeh için −1 |

`[IMPL]` Kadeh sayacı **kutu adedi değil, kalan kadeh** sayar. Gerekçe: `[SPEC]` hedefi
"Collect 10 chalices" diye **kadeh cinsinden** ifade eder ve `[IMG]` panelde kadeh ikonunun yanında
onlu bir sayı (23) durur — kutu adedi olsaydı 1–4 arası küçük bir sayı olurdu.
`ChaliceBox` adedi × `GameConfig.ChaliceBoxGoal` (=10) toplam hedeftir; panel kalanı gösterir.
(`[IMG]` mockup'taki 23 sayısı sahnedeki kutu sayısıyla birebir tutarlı değildir — mockup illüstratiftir;
kural yukarıdaki tanımdır.)

`[IMPL]` Door fazındaki bir kutu da **10 kadeh** sayılır (kapı yıkılınca kadehler ortaya çıkar, hedef
değişmez). Kapı yıkımı goal sayacını **değiştirmez**.

### 18.3 `GoalTracker` — tam kod

```csharp
// Assets/_Project/Scripts/Gameplay/GoalTracker.cs
using System;
using System.Collections.Generic;
using BlastGame.Board;
using BlastGame.Config;
using BlastGame.Items;

namespace BlastGame.Gameplay
{
    public sealed class GoalEntry
    {
        public GoalKind Kind { get; }
        public int Total { get; }
        public int Remaining { get; private set; }
        public bool IsCleared => Remaining <= 0;

        public GoalEntry(GoalKind kind, int total) { Kind = kind; Total = total; Remaining = total; }
        internal void Decrease(int amount) { Remaining = Math.Max(0, Remaining - amount); }
    }

    /// <summary>
    /// [SPEC] "Obstacles are goals of levels."
    /// Level başında board'daki engelleri türlerine göre sayar, ilerlemeyi izler.
    /// </summary>
    public sealed class GoalTracker
    {
        private readonly Dictionary<GoalKind, GoalEntry> _entries = new Dictionary<GoalKind, GoalEntry>(3);
        private readonly List<GoalEntry> _ordered = new List<GoalEntry>(3);
        private GameConfig _config;

        /// <summary>(kind, remaining) — TopBarView bunu dinler.</summary>
        public event Action<GoalKind, int> GoalChanged;
        public event Action AllGoalsCleared;

        public IReadOnlyList<GoalEntry> Entries => _ordered;

        public bool AllCleared
        {
            get
            {
                for (int i = 0; i < _ordered.Count; i++)
                    if (!_ordered[i].IsCleared) return false;
                return true;
            }
        }

        /// <summary>Level yüklendikten SONRA, board dolu haldeyken çağrılır.</summary>
        public void BuildFrom(BoardModel board, GameConfig config)
        {
            _config = config;
            _entries.Clear();
            _ordered.Clear();

            int vase = 0, stone = 0, chaliceBoxes = 0;
            var seenBoxes = new HashSet<int>();

            for (int y = 0; y < board.Height; y++)
            for (int x = 0; x < board.Width; x++)
            {
                if (!(board[new GridPosition(x, y)] is ObstacleItem o)) continue;
                switch (o.GoalKind)
                {
                    case GoalKind.Vase:  vase++;  break;
                    case GoalKind.Stone: stone++; break;
                    case GoalKind.Chalice:
                        // 2x2 kutu 4 hücrede görünür -> instance bazında TEK say.
                        if (seenBoxes.Add(o.GetInstanceID())) chaliceBoxes++;
                        break;
                }
            }

            // Panel sırası: kadeh, taş, vazo ([IMG] p3_board_with_all_items dizilimi).
            AddEntry(GoalKind.Chalice, chaliceBoxes * config.ChaliceBoxGoal);   // kutu x 10
            AddEntry(GoalKind.Stone, stone);
            AddEntry(GoalKind.Vase, vase);
        }

        private void AddEntry(GoalKind kind, int total)
        {
            if (total <= 0) return;                 // seviyede yoksa panelde de yok
            var entry = new GoalEntry(kind, total);
            _entries[kind] = entry;
            _ordered.Add(entry);
        }

        /// <summary>
        /// Hasar KABUL edildiğinde çağrılır. Kadeh sayacı burada azalır.
        /// [IMPL] Sayaç, kutunun **gerçekten uyguladığı** miktarı okur (`LastCollectedChalices`);
        /// `info.Amount`'u KULLANMAZ. Aksi halde iki ayrı clamp oluşur: 3 kadehi kalmış bir kutuya
        /// 8 komşu küplü blast gelirse kutu 3, sayaç 8 düşürür → 5 hayalet kadeh.
        /// Kapıyı kıran hasarda `LastCollectedChalices == 0`'dır, dolayısıyla kadeh toplanmaz
        /// (`[SPEC]` "Destroying the door moves it to the next phase").
        /// </summary>
        public void OnObstacleDamaged(ObstacleItem obstacle, in DamageInfo info)
        {
            if (!(obstacle is ChaliceBoxObstacle box)) return;

            // [SPEC] "Each point of damage collects 1 chalice."
            int collected = box.LastCollectedChalices;
            if (collected <= 0) return;
            Decrease(GoalKind.Chalice, collected);
        }

        /// <summary>Engel tamamen yok olduğunda çağrılır. Vase/Stone sayacı burada azalır.</summary>
        public void OnObstacleCleared(ObstacleItem obstacle)
        {
            if (obstacle.GoalKind == GoalKind.Chalice) return;  // kadeh zaten hasar başına sayıldı
            Decrease(obstacle.GoalKind, 1);
        }

        private void Decrease(GoalKind kind, int amount)
        {
            if (!_entries.TryGetValue(kind, out GoalEntry entry)) return;
            entry.Decrease(amount);
            GoalChanged?.Invoke(kind, entry.Remaining);
            if (AllCleared) AllGoalsCleared?.Invoke();
        }
    }
}
```

`[IMPL]` `OnObstacleDamaged` kadeh toplamayı **hasar anında** işler (kutu yok olmadan da sayaç düşer),
`OnObstacleCleared` ise Vase/Stone için **yok olma anında** işler. Bu ayrım `[SPEC]`'ten gelir:
"Each point of damage collects 1 chalice" — kadeh, kutunun ölümünü beklemez.

### 18.4 `LevelSession` — tam kod

```csharp
// Assets/_Project/Scripts/Gameplay/LevelSession.cs
using System;
using BlastGame.Core;
using BlastGame.Data;
using UnityEngine;

namespace BlastGame.Gameplay
{
    public enum LevelOutcome { InProgress, Won, Failed }

    /// <summary>
    /// Bir level oturumunun durumu: veri, kalan hamle, sonuç.
    /// [SPEC] "A move is spent after a valid tap operation."
    /// [SPEC] "The level will be won if all obstacles are cleared within a given move count."
    /// </summary>
    public sealed class LevelSession : MonoSingleton<LevelSession>
    {
        public LevelData Data { get; private set; }
        public int MovesLeft { get; private set; }
        public LevelOutcome Outcome { get; private set; } = LevelOutcome.InProgress;
        public bool IsFinished => Outcome != LevelOutcome.InProgress;

        /// <summary>Kalan hamle değişti (MoveCounterView dinler).</summary>
        public event Action<int> MovesChanged;
        public event Action LevelWon;
        public event Action LevelFailed;

        public void Initialize(LevelData data)
        {
            Data = data;
            MovesLeft = data.move_count;
            Outcome = LevelOutcome.InProgress;
            MovesChanged?.Invoke(MovesLeft);
        }

        /// <summary>
        /// [SPEC] "A move is spent after a valid tap operation."
        /// Geçersiz tap (boş hücre, tek küp, engel) hamle HARCAMAZ -> MoveExecutor çağırmaz.
        /// </summary>
        public void SpendMove()
        {
            if (IsFinished) return;
            MovesLeft = Mathf.Max(0, MovesLeft - 1);
            MovesChanged?.Invoke(MovesLeft);
        }

        /// <summary>
        /// Hamle TAMAMEN oturduktan sonra (gravity + refill + zincirler bitince) çağrılır.
        /// Sıra kritiktir: ÖNCE kazanma, SONRA kaybetme.
        /// </summary>
        public LevelOutcome Evaluate(GoalTracker goals)
        {
            if (IsFinished) return Outcome;

            if (goals.AllCleared)                 // [SPEC] "all obstacles are cleared"
            {
                Outcome = LevelOutcome.Won;
                LevelWon?.Invoke();
                return Outcome;
            }

            if (MovesLeft <= 0)                   // [SPEC] "within a given move count"
            {
                Outcome = LevelOutcome.Failed;
                LevelFailed?.Invoke();
                return Outcome;
            }

            return LevelOutcome.InProgress;
        }
    }
}
```

### 18.5 Kazanma / kaybetme koşulları

| Koşul | Tanım | Kaynak |
|---|---|---|
| **Kazanma** | Tüm `GoalEntry.Remaining == 0` (vazo + taş + **kadeh** hedefleri dahil) | `[SPEC]` "The level will be won if all obstacles are cleared within a given move count." |
| **Kaybetme** | `MovesLeft == 0` **VE** en az bir `GoalEntry.Remaining > 0` | aynı cümlenin olumsuzu |
| **Devam** | Ne kazanma ne kaybetme | — |

`[IMPL]` Engeli olmayan bir level teorik olarak **anında kazanılır** (`AllCleared` başta true).
10 level'ın hepsinde engel var, ama `BoardBuilder` sonrası `Evaluate` ilk kez çağrılırsa bu davranış
doğrudur ve `[SPEC]` ile tutarlıdır.

### 18.6 Değerlendirme anı — SIRA KRİTİK

```
InputRouter.OnTap(cell)
   |
   +-- MoveExecutor.IsBusy ?  -> tap YOK SAYILIR (girdi kilidi)
   |
   +-- MoveExecutor.ResolveTap(cell)  [coroutine]
         1. Geçerlilik kontrolü
              - küp ve grup >= 2   -> geçerli
              - özel item          -> geçerli (tek veya combo)
              - aksi (engel/boş/tek küp) -> GEÇERSİZ: hamle harcanmaz, coroutine biter
         2. LevelSession.SpendMove()                 [SPEC] "A move is spent after a valid tap"
         3. Blast / özel item üretimi / combo toplanması
         4. ExplosionResolver.Detonate  (zincirler dahil, hepsi bitene kadar)
         5. GravitySystem.ApplyGravity()             (düşüş animasyonu biter)
         6. CubeSpawner.Refill()                     (yeni küpler tepeden düşer, biter)
         7. (5-6 tekrar: yeni oluşan boşluk kalmayana kadar)
         8. HintService.Refresh()
         9. ====> LevelSession.Evaluate(goalTracker)   <==== TEK DEĞERLENDİRME NOKTASI
        10. Won   -> girdi kilidi kalıcı; WinCelebrationView.Play()
            Failed-> girdi kilidi kalıcı; FailPopupView.Show()
            devam -> IsBusy = false, girdi açılır
```

**Son hamle kuralı (açık ve kesin):**
> Hamle 0'a düşse bile, **o hamlenin patlaması tüm engelleri temizlerse level KAZANILIR.**

Gerekçe: `[SPEC]` "The level will be won if all obstacles are cleared **within** a given move count."
15 hamlelik bir level'da 15. hamlede engellerin temizlenmesi "within" kapsamındadır.
Bu yüzden `Evaluate` **önce kazanmayı**, sonra kaybetmeyi kontrol eder ve değerlendirme
**board tamamen oturduktan sonra** (adım 9) yapılır — adım 2'de veya patlama ortasında **asla**.

`[IMPL]` Zincir patlamaları ve gravity sırasında ara `Evaluate` çağrısı **yapılmaz**. Aksi halde
zincirin ortasında "kazandın" tetiklenip kalan patlamalar görsel olarak kesilirdi.

### 18.7 Kazanma akışı

```csharp
// LevelSession (Bölüm 7.11 adım 9'da bağlanır) — kazanma dinleyicisi
private void OnLevelWon()
{
    _inputRouter.SetEnabled(false);   // girdi KİLİTLİ kalır
    // [SPEC] "Celebration particles and animation should be shown to the user"
    _winCelebration.Play();           // star.png + additive_particle_star.png,
                                      // "Perfect!" + "Tap To Continue" ([IMG] p1_win_celebration)
}
```

`[IMPL]` **İlerleme ve sahne geçişi burada YAPILMAZ.** İkisi de `WinCelebrationView`'ın
`onContinue` geri çağrısındadır (Bölüm 7.11 adım 9 / Bölüm 19.6.3) ve ancak oyuncu ekrana
dokununca çalışır. Aksi halde level **iki kez** ilerler ve MainScene "Tap To Continue"
beklenmeden yüklenirdi. `WinCelebrationView.Play()` `void`'dir; `yield return` edilmez.

`[IMG]` `p1_win_celebration.png`: tam ekran koyu overlay (~%65 siyah), ortada büyük altın yıldız,
etrafında additive yıldız partikülleri, üstte "Perfect!", altta "Tap To Continue". Board arkada
görünmeye devam eder. HUD'daki tamamlanan hedefin üstünde `goal_check.png` yeşil tik vardır.

`[IMPL]` MainScene'e geçiş "Tap To Continue" dokunuşuyla tetiklenir (`[IMG]` yazı bunu emreder);
otomatik zaman aşımı yoktur.

### 18.8 Kaybetme akışı

```csharp
private void OnLevelFailed()
{
    _inputRouter.SetEnabled(false);                 // girdi KİLİTLİ
    // [SPEC] "A fail popup should be shown to the user, which has options to return to MainScene
    //         with a close button and replay the level with a try again button."
    _failPopup.Show();   // callback'ler Initialize(...) ile verildi (Bölüm 7.11 adım 9 / 19.5.4)
    // İLERLEME ARTMAZ: ProgressService'e HİÇBİR çağrı yapılmaz.
}
```

**Kaybedince `ProgressService.AdvanceLevel()` ÇAĞRILMAZ.** Oyuncu aynı level'da kalır;
`RestartLevel()` aynı `CurrentLevel`'ı yeniden yükler. `[SPEC]` sadece kazanma akışında ilerlemeden
söz eder ("The user's last played level number should be persisted locally").

Popup görselleri: `UI/Gameplay/Popup/popup_base.png` (gövde), `popup_ribbon.png` (başlık kurdelesi),
`close_button.png` (kırmızı X). "Try Again" butonu `UI/Menu/button.png` + `button_frame.png`.

### 18.9 Girdi kilidi

> **TEK DOĞRU KAYNAK — `InputRouter`.** Tam kod **Bölüm 11.1'dedir**
> (`Gameplay/InputRouter.cs`); burada tekrarlanmaz. Kilit üç katmanlıdır ve üçü de
> `Update()` girişindedir:
>
> ```csharp
> if (!_enabled) return;                                                  // (3) kalıcı kilit
> if (_moveExecutor.IsBusy) return;                                       // (1) hamle çözülüyor
> if (LevelSession.Instance != null && LevelSession.Instance.IsFinished)  // (2) çift güvence
>     return;
> ```

Kilit noktaları:
1. `MoveExecutor.IsBusy` — toplanma, patlama, zincir, gravity, refill boyunca **true**.
2. `LevelSession.IsFinished` — `Evaluate` sonuç ürettiği anda **true**, bir daha açılmaz.
3. `InputRouter.SetEnabled(false)` — kazanma/kaybetme dinleyicilerinde çağrılır; kutlama/popup
   sırasında board'a dokunulamaz.

### 18.10 Bu bölümün `GameConfig` / `AnimationConfig` alanları

```csharp
// Assets/_Project/Scripts/Config/GameConfig.cs  (13-18 numaralı bölümlerin kullandığı alanlar)
using UnityEngine;

namespace BlastGame.Config
{
[CreateAssetMenu(menuName = "BlastGame/Game Config")]
public sealed class GameConfig : ScriptableObject
{
    // [IMPL] Grup eşikleri (2 / 4 / 6) BURADA DEĞİL, `MatchFinder` üzerinde `const`'tur
    // (Bölüm 10.1). İki ayrı kaynak olsaydı `GameConfig.asset` düzenlendiğinde ipucu ile
    // üretim ayrışırdı: 4'lü grup roket ikonu gösterip roket üretmeyebilirdi.

    [Header("Special Item")]
    [Range(0f, 1f)] public float HorizontalRocketProbability = 0.5f;   // [IMPL] yatay/dikey dağılımı

    [Header("Explosion Geometry")]
    public int TntExplosionRadius = 2;       // [SPEC] 5x5
    public int TntComboExplosionRadius = 3;  // [SPEC] 7x7
    public int TntRocketArmSpan = 1;         // [SPEC]+[IMG] 3 satır + 3 sütun
    public int RocketPartExitCells = 1;      // [IMPL] parçanın board'u terk mesafesi (hasarsız)

    [Header("Obstacles")]
    public int VaseHealth = 2;               // [SPEC] "cleared with two damages"
    public int StoneHealth = 1;              // [SPEC] "cleared with one damage"
    public int ChaliceBoxDoorHealth = 1;     // [IMPL] doküman sessiz; gerekçe 17.3.1
    public int ChaliceBoxGoal = 10;          // [SPEC] "Collect 10 chalices"

    [Header("Rendering")]
    public int GatherSortingBoost = 200;     // [IMPL] uçan itemler üstte çizilsin
}
}
```

`[IMPL]` `GameConfig` de diğer config'ler gibi `namespace BlastGame.Config` içindedir ve
`using UnityEngine;` gerektirir (`ScriptableObject`, `[Header]`, `[Range]`).

> **TEK DOĞRU KAYNAK — `AnimationConfig`.**
> Tüm animasyon süreleri/parametreleri **tek bir ScriptableObject**'tedir ve **tam alan listesi
> Bölüm 20.3'tedir**; burada tekrarlanmaz. Bölüm 13-18'in kullandığı alanlar (tümü `[FREE]`):
>
> | Alan | Varsayılan | Kullanan |
> |---|---|---|
> | `GatherBaseDuration` | 0.30 | 13.4 küp toplanması (A5) |
> | `GatherPerCellDelay` | 0.010 | 13.4 mesafeye göre gecikme |
> | `GatherMaxExtraDuration` | 0.08 | 13.4 gecikme tavanı |
> | `GatherEndScale` | 0.55 | 13.4 küplerin küçülme hedefi |
> | `SpecialSpawnDuration` | 0.28 | 13.4 özel item pop'u (A6) |
> | `SpecialSpawnOvershoot` | 1.35 | 13.4 `OutBack` aşımı |
> | `ComboGatherBaseDuration` | 0.32 | 14.5 combo toplanması (A15) |
> | `ComboGatherMaxExtraDuration` | 0.10 | 14.5 |
> | `ComboGatherStagger` | 0.030 | 14.5 |
> | `ComboGatherEndScale` | 1.15 | 14.5 |
> | `ComboGatherSpinDegPerSec` | 540 | 14.5 dönerek toplanma |
> | `ChainStepDelay` | 0.06 | 15.7 zincir halkaları arası bekleme |

---


## 19. UI/UX Tasarımı

Bu bölüm, kaynak PDF'in 7 gömülü görselinden **piksel ölçümüyle** çıkarılmış birebir yerleşim
tarifidir. Her ölçü, ölçüldüğü görselin adıyla birlikte `[IMG]` etiketiyle verilir.
Ölçümler **9:16 referans çözünürlük 1080x1920** üzerinden normalize edilmiştir
(kaynak görseller: 1151x2048 → 1.7793, 1039x1847 → 1.7776, 490x868 → 1.7714, 987x1759 → 1.7822;
hepsi 9:16 = 1.7778 civarıdır).

`[SPEC]` "The game should support portrait (9:16) orientation."
`[SPEC]` "The background of the MainScene should be an area image."

---

### 19.1 Renk paleti (asset piksellerinden ölçülmüş hex değerleri)

`[IMG]` Aşağıdaki değerler doğrudan proje asset'lerinden okunmuştur; TMP renkleri, Image tint'leri
ve overlay renkleri **bu tablodan** alınır. Yeni renk uydurulmaz.

| Rol | Hex | Kaynak asset (ölçüm noktası) |
|---|---|---|
| HUD üst şerit moru (koyu) | `#442090` | `UI/Gameplay/Top/top_ui.png` (560,20) |
| HUD sekme dolgusu | `#5402B5` | `top_ui.png` (180,130) |
| HUD ana bant moru | `#5502B3` | `top_ui.png` (560,300) |
| HUD krem panel dolgusu | `#FFEFB4` | `top_ui.png` (175,350) |
| HUD krem panel kenarlığı | `#C7BD94` | `top_ui.png` (60,240) |
| HUD alt turuncu çizgi (üst) | `#ED9D0F` | `top_ui.png` (560,540) |
| HUD alt turuncu çizgi (gölge) | `#AB5C05` | `top_ui.png` (560,565) |
| Buton gövde yeşili | `#8CCA06` | `UI/Menu/button.png` (41,130) |
| Buton gövde koyu kenarı | `#275E00` | `UI/Menu/button.png` (4,130) |
| Buton çerçeve altını | `#FAC61B` | `UI/Menu/button_frame.png` (4,147) |
| Buton çerçeve gölgesi | `#CD6D00` | `UI/Menu/button_frame.png` (41,147) |
| Popup gövde moru | `#610D9D` | `UI/Gameplay/Popup/popup_base.png` (596,700) |
| Popup altın kenar (açık) | `#FFD080` | `popup_base.png` (20,700) |
| Popup altın kenar (koyu) | `#F8BD00` | `popup_base.png` (596,1570) |
| Kurdele moru | `#620E9F` | `UI/Gameplay/Popup/popup_ribbon.png` (480,120) |
| Kurdele altını | `#F3BA0F` | `popup_ribbon.png` (20,150) |
| Yıldız merkez sarısı | `#FED154` | `UI/Gameplay/Celebration/star.png` (111,105) |
| Yıldız üst uç (açık) | `#FEE298` | `star.png` (111,20) |
| Goal tik yeşili | `#95C11A` | `UI/Gameplay/Top/goal_check.png` (23,25) |
| Board zemini (siyah) | `#000000` | `UI/Gameplay/grid_background.png` (33,33) |
| Başlık/aksiyon yazısı (krem) | `#FFF6D8` | `p1_win_celebration.png` "Tap To Continue" dolgusu |
| Başlık yazısı konturu (mor) | `#3E0076` | `p1_win_celebration.png` "Perfect!" konturu |
| Sekme etiketi yazısı | `#FFFFFF` | `p3_tnt_rocket_combo.png` "Goal"/"Move" |
| Hamle sayısı konturu | `#000000` | `p3_tnt_rocket_combo.png` "14" |
| Karartma overlay | `#000000`, A = `0xC7` (0.78) | `p1_win_celebration.png` — krem panel `#FFEFB4` → `#292623` ölçümü |

`[IMPL]` Bu paleti `Config/GameConfig.cs` içinde `UiPalette` adlı `[Serializable]` iç sınıf olarak
tut; TMP ve Image bileşenlerine Inspector'dan elle renk girme, `GameConfig.asset` üzerinden besle.

---

### 19.2 Canvas mimarisi ve CanvasScaler

`[IMPL]` Her iki sahnede de **tek bir root Canvas** yerine sorumluluklarına göre ayrılmış
Canvas'lar kullanılır (sorting sınırlarının netliği ve rebuild maliyetini düşürmek için):

| Canvas | `renderMode` | `sortingOrder` | İçerik |
|---|---|---|---|
| `BackgroundCanvas` | Screen Space - Camera | `-100` | `Menu/background.png` tam ekran |
| `BoardCanvas` yok — board **world space** | — | — | Board `SpriteRenderer` hiyerarşisi (Bölüm 11) |
| `HudCanvas` | **Screen Space - Camera** (Main Camera) | `5000` | `top_ui.png`, Goal paneli, Move paneli |
| `PopupCanvas` | **Screen Space - Camera** (Main Camera) | `6000` | `FailPopupView`, `WinCelebrationView` |

> `[IMPL]` **HUD ve popup canvas'ları neden Overlay DEĞİL?** Kutlama efekti bir `ParticleSystem`'dir
> ve bir `ParticleSystem`, Screen Space - **Overlay** canvas'ının içinde **asla çizilmez** (Overlay
> tüm kameralardan sonra çizilir, partikül ise kamerayla çizilir). Bu yüzden `PopupCanvas` kamera
> uzayına alınır. `HudCanvas` Overlay kalırsa bu kez HUD, kutlamanın karartma katmanının **üstünde**
> kalır ve `[IMG]` `p1_win_celebration.png`'deki "HUD da kararır" görüntüsü bozulur — dolayısıyla
> **ikisi birden** kamera uzayına alınır ve katman sırası yalnızca `sortingOrder` ile kurulur.
>
> Sıralama bütçesi (hepsi `Default` sorting layer'ında): dünya item'leri `0..~110` →
> dünya VFX'i `1000` (`SortingOffsets.Vfx`) → `HudCanvas` `5000` → `PopupCanvas` `6000` →
> kutlama partikülü `6010`. Canvas sıraları dünya VFX'inin **üstünde** olmalıdır, aksi halde roket
> izi/patlama partikülleri HUD bandının önüne geçer.
> `FadeCanvas` ([Bootstrap], Overlay `1000`) sahne perdesi olduğu için en üstte kalır; doğrusu budur.

`[IMPL]` Board **UI değildir**; `SpriteRenderer` ile world space'te çizilir (Bölüm 11
`BoardView`/`BoardCoordinateMapper`). Bu sayede item'lerin `sortingOrder`'ı satır bazlı
ayarlanabilir. `[IMG]` `p3_board_with_all_items.png`: alt satırdaki küpler üst satırdakilerin alt
kenarını örter → `sortingOrder = (Height - y) * 10` kuralı (Bölüm 11).

`[IMPL]` CanvasScaler ayarları (her Canvas için birebir aynı):
- `uiScaleMode = ScaleWithScreenSize`
- `referenceResolution = (1080, 1920)`
- `screenMatchMode = MatchWidthOrHeight`
- `matchWidthOrHeight = 0f` (**genişliğe kilitle**) — 9:16'dan uzun ekranlarda (9:19.5, iPhone
  notch'lu cihazlar) HUD ve buton genişliği sabit kalır, fazla yükseklik arka plana gider.
- `referencePixelsPerUnit = 100`

`[IMPL]` `Menu/background.png` 1736x2893 (oran 1.666) → 9:16'dan **daha geniş**. Tam ekran
kaplaması için `Image.type = Simple`, `preserveAspect = false` KULLANMA; bunun yerine
`AspectRatioFitter` (`aspectMode = EnvelopeParent`, `aspectRatio = 1736f/2893f`) ile kırparak
kapla. Böylece 9:19.5'te de siyah bant oluşmaz.

`[IMPL]` `PlayerSettings`: `defaultInterfaceOrientation = Portrait`,
`allowedAutorotateToLandscapeLeft/Right = false`, `allowedAutorotateToPortraitUpsideDown = false`.

---

### 19.3 MainScene UI

`[SPEC]` "When the user launches the game, s/he will see a LevelButton in the MainScene."
`[SPEC]` "LevelButton displays the user's current level."
`[SPEC]` "When all levels are finished, the LevelButton should display finished text."
`[SPEC]` "The background of the MainScene should be an area image."

#### 19.3.1 Arka plan

`[IMG]` `p1_level_1_button.png` (1151x2048) ve `p1_all_levels_finished.png` piksel piksel aynı
sahnedir; tek fark buton yazısıdır. Sahne = `Menu/background.png` ile **birebir aynı** çiftlik
manzarası (yel değirmeni, mavi traktör, üzüm bağı, fıçılar, piknik masası, taş yol).
=> MainScene arka planı başka hiçbir katman içermez; tek `Image`.

`[IMG]` Ekranda **butondan başka hiçbir UI elemanı yoktur**: ayar, para, ses, profil, seviye
haritası, ilerleme çubuğu YOK. Ekleme.

#### 19.3.2 LevelButton ölçüleri

`[IMG]` `p1_level_1_button.png` üzerinden ölçüm (ekran 1151x2048):

| Ölçü | Piksel (1151x2048) | Oran | 1080x1920 referansı |
|---|---|---|---|
| Çerçeve (`button_frame.png`) genişliği | 502 px | ekran genişliğinin **%43.6**'sı | 471 px |
| Çerçeve yüksekliği | 220 px | çerçeve genişliğinin **%43.8**'i | 206 px |
| Çerçeve sol kenarı | x = 325 | %28.2 | — |
| Çerçeve sağ kenarı | x = 826 | %71.8 | — |
| Yatay merkez | x = 575.5 | **%50.0 — tam ortalı** | — |
| Çerçeve alt kenarı | y = 1884 | ekranın altından **%8.0** yukarıda | alttan 154 px |
| Gövde (`button.png`) genişliği | 438 px | çerçevenin **%87.3**'ü | 411 px |
| Gövde yüksekliği | ~199 px | çerçevenin **%90.5**'i | 186 px |
| Yazı cap-height | 58 px | çerçeve yüksekliğinin **%26.4**'ü | — |

`[IMPL]` Hiyerarşi:

```
MainSceneCanvas (Screen Space - Overlay, sortingOrder 0)
└── SafeArea            (RectTransform, SafeAreaFitter)
    ├── BackgroundImage (Image: Menu/background.png, AspectRatioFitter EnvelopeParent)
    └── LevelButton     (Button, RectTransform)
        anchorMin/Max = (0.5, 0), pivot = (0.5, 0)
        anchoredPosition = (0, 154)   // 1080x1920 referansında
        sizeDelta = (471, 206)
        ├── Frame       (Image: UI/Menu/button_frame.png, 9-slice, raycastTarget = false)
        │                 anchor stretch-all, offset 0
        ├── Body        (Image: UI/Menu/button.png, 9-slice, raycastTarget = false)
        │                 anchor stretch-all, offsetMin = (30, 10), offsetMax = (-30, -10)
        └── Label       (TextMeshProUGUI, raycastTarget = false)
                          anchor stretch-all, offset 0, alignment = Center/Middle
```

`[IMPL]` 9-slice sınırları (Sprite Editor `border` alanı):
- `UI/Menu/button.png` (83x267): `border = (24, 60, 24, 60)` (L,B,R,T) — pah kırılan köşeler korunur.
- `UI/Menu/button_frame.png` (83x295): `border = (24, 66, 24, 66)`.
- İkisinde de `Mesh Type = Full Rect`, `Filter Mode = Bilinear`, `Compression = None`,
  `Max Size = 512`, `Pixels Per Unit = 100`.

`[IMPL]` `Image.type = Sliced`, `fillCenter = true`, `pixelsPerUnitMultiplier = 1`.

#### 19.3.3 LevelButton TMP yazı stili

`[IMG]` `p1_level_1_button.png` / `p1_all_levels_finished.png`: kalın, yuvarlak uçlu, krem-beyaz
harfler; koyu kontur; aşağı doğru yumuşak gölge.

| Özellik | Değer |
|---|---|
| `fontSize` | 76 (1080x1920 referansında) |
| `enableAutoSizing` | `true`, `fontSizeMin = 44`, `fontSizeMax = 76` |
| `color` (Vertex) | `#FFF6D8` |
| `fontStyle` | `Bold` |
| `outlineWidth` (Face → Outline) | `0.22` |
| `outlineColor` | `#2A2A00` (buton üzerindeki koyu zeytin kontur) |
| `Underlay` (shadow) | `offsetX = 0`, `offsetY = -0.35`, `dilate = 0.1`, `softness = 0.2`, renk `#000000` A=0.45 |
| `alignment` | `Center` + `Middle` |
| `textWrappingMode` | `TextWrappingModes.NoWrap` — `[IMPL]` Unity 6'da `enableWordWrapping` **obsolete**'tir |
| `margin` | (16, 8, 16, 8) |

`[SPEC]` Metin içerikleri:
- Tamamlanmamışsa: `"Level {n}"` — `[IMG]` `p1_level_1_button.png`'de birebir **"Level 1"**.
- `[SPEC]` "the LevelButton should display finished text" → `[IMG]` `p1_all_levels_finished.png`'de
  birebir **"Finished"** (tek kelime, baş harf büyük). Başka metin kullanma.

`[IMPL]` `UI/MainSceneUI/LevelButtonView.cs` sorumluluğu **yalnızca görüntüleme + tıklama olayı
yayınlamak**. Sahne yükleme kararı `MainSceneController` → `GameManager.StartCurrentLevel()`
yolundadır (Bölüm 9). Singleton değildir.

> **TEK DOĞRU KAYNAK — `LevelButtonView`.**
> Tam kod **Bölüm 6.6'dadır** (`UI/MainSceneUI/LevelButtonView.cs`, namespace
> `BlastGame.UI.MainSceneUI`); burada tekrarlanmaz. İkinci bir `BlastGame.UI.LevelButtonView`
> **yazılmaz**. Bu alt bölüm yalnızca yukarıdaki **TMP yazı stilini** tanımlar; o değerler
> prefab üzerindeki `TextMeshProUGUI` bileşenine girilir.
>
> Metin sabitleri sınıfın içindedir:
> `LevelButtonView.LevelLabelFormat = "Level {0}"`, `LevelButtonView.FinishedLabel = "Finished"`.
> Basma animasyonu `ITweenRunner.Scale(...)` ile yapılır; `Button.Transition = None`.

`[FREE]` Basma geri bildirimi: `Bölüm 20` tablosundaki `ButtonPress` animasyonu
(`0.06 s` scale 1.0 → 0.94 `OutQuad`, `0.10 s` geri 1.0 `OutBack`). Butonun `Transition`
alanı `None` yapılır; renk tint yerine tween kullanılır.

---

### 19.4 LevelScene HUD

`[IMG]` Kaynaklar: `p3_board_with_all_items.png` (490x868),
`p3_tnt_rocket_combo.png` (1039x1847), `p1_win_celebration.png` (987x1759).

#### 19.4.1 `top_ui.png` sprite anatomisi

`[IMG]` Sprite 1125x650; **yalnızca 0..571 arası satırlar opaktır**, 572..649 tamamen şeffaftır
(alfa = 0). Yapı, yukarıdan aşağıya:

| Bölge | Sprite y aralığı | Sprite x aralığı | Renk | Açıklama |
|---|---|---|---|---|
| Üst koyu mor şerit | 0 – 193 | tam genişlik | `#442090` | Sekmelerin arkasındaki koyu bant |
| Sol "Goal" sekmesi | 85 – 193 | 32 – 327 (g=296) | `#5402B5` | Üst köşeleri yuvarlatılmış, açık mor konturlu |
| Sağ "Move" sekmesi | 85 – 193 | 797 – 1092 (g=296) | `#5402B5` | Simetrik |
| Ana mor bant | 194 – 516 | tam genişlik | `#5502B3` | Panellerin taşıyıcısı |
| Sol krem panel | 238 – 479 (y=242) | 57 – 298 (g=242) | `#FFEFB4` / kenar `#C7BD94` | **Kare 242x242** |
| Sağ krem panel | 238 – 479 (y=242) | 829 – 1070 (g=242) | `#FFEFB4` / kenar `#C7BD94` | **Kare 242x242** |
| Turuncu ayırıcı (üst) | 517 – 550 | tam genişlik | `#ED9D0F` | Parlak altın çizgi |
| Turuncu ayırıcı (gölge) | 551 – 571 | tam genişlik | `#AB5C05` | Koyu alt gölge |
| Şeffaf pay | 572 – 649 | — | alfa 0 | Kullanılmaz, sprite'tan kırpma |

`[IMPL]` **Sprite import ayarı:** `top_ui.png` için Sprite Editor'de tek sprite,
`pivot = Top-Center`, `border = (0, 0, 0, 0)` bırakılmaz — yatayda esneme gerektiği için
`border = (340, 0, 340, 0)` (L,B,R,T) verilir. Böylece sol/sağ 340 px'lik bölgeler
(sekmeler + paneller) sabit kalır, ortadaki mor boşluk yatayda esner.
`Mesh Type = Full Rect`. `Image.type = Sliced`.

`[IMPL]` **Sahnedeki yerleşim:**

```
HudCanvas (Screen Space - Overlay, sortingOrder = 100)
└── SafeArea (SafeAreaFitter — yalnızca ÜST kenarı uygular)
    └── TopBar (RectTransform)
        anchorMin = (0, 1), anchorMax = (1, 1), pivot = (0.5, 1)
        anchoredPosition = (0, 0)
        sizeDelta = (0, 416)          // 1080x1920 referansı; ekran genişliğine yayılır
        ├── BarImage (Image: top_ui.png, type = Sliced, raycastTarget = false)
        │             anchor stretch-all, offset 0
        ├── GoalTab   (Image: sprite yok — sadece TMP taşıyıcı)
        │   └── GoalTabLabel  (TMP: "Goal")
        ├── MoveTab
        │   └── MoveTabLabel  (TMP: "Move")
        ├── GoalPanel (RectTransform + GridLayoutGroup; TopBarView yönetir)
        └── MovePanel (RectTransform + MoveCounterView)
```

`[IMG]` **Ekrandaki gerçek oranlar** — `p3_tnt_rocket_combo.png` (1039x1847) ölçümü:

| Eleman | Piksel | Ekran genişliğine oran | 1080 referansı |
|---|---|---|---|
| Mor bandın alt kenarı | y = 368 | ekran yüksekliğinin %19.9'u | y = 382 |
| Turuncu ayırıcının alt kenarı | y ≈ 400 | %21.7 | y = 416 |
| "Goal" sekmesi | x 100 – 350 (g 251) | %9.6 – %33.7 (g %24.2) | g = 261 |
| "Move" sekmesi | x 689 – 939 (g 251) | %66.3 – %90.4 (g %24.2) | g = 261 |
| Krem paneller | y 155 – 340 (y 186) | yükseklik ekranın %10.1'i | y = 193 |
| Sol krem panel | x ≈ 127 – 319 (g 192) | %12.2 – %30.7 (g %18.5) | g = 200 |
| Sağ krem panel | x ≈ 722 – 914 (g 192) | %69.5 – %88.0 (g %18.5) | g = 200 |

`[IMG]` `p3_board_with_all_items.png` doğrulaması: sol panel x 64–147 (g 84/490 = %17.1),
sağ panel x 344–427 (g 84/490 = %17.1) → **iki panel eşit genişliktedir.** Goal panelinde 3 hedef,
Move panelinde tek rakam olmasına rağmen panel boyutu değişmez; içerik panel içinde küçülür.
Bu kritik: `GoalPanel` **sabit boyutlu kare**dir, hedef sayısına göre büyümez.

`[IMPL]` **Bu değerler ELLE TAHMİN EDİLMEZ — `top_ui.png`'nin içindeki krem panel/sekme
piksellerinden TÜRETİLİR.** Sprite 1125x650, bar 1080x410, 9-slice border L=R=360, T=B=0:

```
yatay:  sprite [0,360)      -> bar [0,360)        1:1  (sol blok, esnemez)
        sprite [360,765)    -> bar [360,720)      x0.889 (orta, esner)
        sprite [765,1125)   -> bar [720,1080)     1:1  (sağ blok, esnemez)
dikey:  border yok          -> düz ölçek 410/650 = 0.6308
```

Sprite'tan ölçülen kutular (Bölüm 19.4.1 tablosu) bu dönüşümden geçirilince:

| Eleman | sprite kutusu | `anchoredPosition` | `sizeDelta` |
|---|---|---|---|
| `GoalTab` | x 32..327, y 85..193 | **(32, -53.6)** | **(295, 68)** |
| `MoveTab` | x 797..1092, y 85..193 | **(752, -53.6)** | **(295, 68)** |
| `GoalPanel` | x 57..298, y 238..479 | **(57, -150.1)** | **(241, 152)** |
| `MovePanel` | x 829..1070, y 238..479 | **(784, -150.1)** | **(241, 152)** |

`[IMPL]` Yaklaşık değer yazmak (ör. `(132, -161)` / `(200, 193)`) paneli krem alanla
**örtüşmez** hale getirir: ikonlar sağa kayar ve panelin alt-sağından taşar. Bu hata gerçekten
görüldü ve buradan düzeltildi. `anchorMin = anchorMax = (0, 1)`, `pivot = (0, 1)`.

`[IMPL]` Sekme etiketleri (`"Goal"`, `"Move"`) TMP stili:
`fontSize = 46`, `Bold`, `color = #FFFFFF`, `outlineWidth = 0.14`, `outlineColor = #2E0060`,
`alignment = Center/Middle`, `raycastTarget = false`.
`[IMG]` `p3_tnt_rocket_combo.png` sekme yazısı ölçümü: saf beyaz `#FFFFFF`, zemin `#5400B5`.

#### 19.4.2 Goal paneli — dinamik yerleşim

`[SPEC]` "Obstacles are goals of levels. Users should clear all obstacles to win the level within a
given move count. There are three types of obstacles."

`[IMG]` `p3_board_with_all_items.png`: Goal panelinde **3 ikon** var — üst satırda kadeh (sağ altında
`23`) ve taş (sağ altında `12`), alt satırda vazo (sağ altında sayısı). 2 satırlı, ilk satırda 2
sütunlu bir dizilim.
`[IMG]` `p3_tnt_rocket_combo.png`: Goal panelinde **tek ikon** var — taş + `24`, panelin tam
merkezinde ve **belirgin biçimde daha büyük**.
`[IMG]` `p1_win_celebration.png`: Goal panelinde tek ikon (taş) var; sayı yerine **yeşil tik**
(`goal_check.png`) ikonun sağ-alt köşesine binmiş.

`[IMPL]` **Yerleşim `GridLayoutGroup` ile YAPILMAZ.** Unity'nin grid'i eksik son satırı
ortalayamaz; üçüncü ikonu sola yaslar ve `[IMG]` `p3_board_with_all_items.png`'deki düzene
aykırı bir **"L" şekli** oluşur (bu hata gerçekten görüldü). `GoalPanelView` diye ayrı bir sınıf
da yoktur — yerleşimi `TopBarView.LayoutEntries` (Bölüm 19.4.7) elle hesaplar:

| `n` | satırlar | `cell` | panel 241x152 içinde |
|---|---|---|---|
| 1 | [1] | **132** | 132 ≤ 152 (üst/alt 10 px pay) |
| 2 | [2] | 72 | 2·72 + 8 = 152 ≤ 241 |
| 3 | [2, 1] | 72 | 2·72 + 6 = **150 ≤ 152** |

`[IMPL]` **Sayı puntosu hücre boyutundan TÜRETİLİR, prefab'da sabit değildir:**
`GoalEntryView.ApplyCellSize(cell)` → `fontSize = round(cell * 0.32)`.
Sabit punto **olamaz**, çünkü yerleşim iki farklı hücre boyutu kullanır (n=1 → 132, n≥2 → 72);
tek bir punto birinde taşar, diğerinde okunmaz kalır. Oran `0.32`,
`[IMG]` `p3_board_with_all_items.png` ölçümünden gelir: sayı yüksekliği ≈ 12 px, ikon
yüksekliği ≈ 38 px → **0.32**. Sonuç: n=1'de 42 pt, n≥2'de 23 pt.
`enableAutoSizing` **kapatılır** — açık kalırsa TMP puntoyu kendi hesabına göre ezer ve
oran bozulur.

Kural: **her satır kendi içinde yatay ortalanır, satır bloğu da dikeyde ortalanır.**
`[IMG]` `p3_board_with_all_items.png`: üst satırda kadeh (28) ve taş (12), alt satırda vazo (7)
ve vazo **tam ortada** — sola yaslı değil.

`[IMPL]` Hedef türü sırası **deterministik** olmalı ki farklı çalıştırmalarda ikonlar yer
değiştirmesin. Sabit sıra: `ChaliceBox → Stone → Vase`.
`[IMG]` `p3_board_with_all_items.png` bu sırayı doğrular (kadeh, taş, sonra vazo).

`[IMPL]` `n` yalnızca **seviyede fiilen bulunan** engel türlerini sayar (`GoalTracker`, Bölüm 15).
Seviyede vazo yoksa vazo ikonu hiç oluşturulmaz.

#### 19.4.3 `GoalEntryView` — ikon + kalan sayı / tik

`[IMG]` Her hedef girdisi: ortada engel ikonu, **sağ-alt köşesine binmiş** küçük sayı.
Sayı ikonun dışına taşmaz, ikonun sağ alt çeyreğine oturur.

`[IMPL]` Girdi hiyerarşisi (cellSize = `S`):

```
GoalEntry (RectTransform, S x S, LayoutElement)
├── Icon       (Image, anchor stretch-all, offset (0,0,0,0), preserveAspect = true,
│               raycastTarget = false)
├── CountLabel (TMP, anchorMin = (0.42, 0.0), anchorMax = (1.0, 0.42), pivot = (1,0),
│               offsetMax = (-2, 0), alignment = Right/Bottom, raycastTarget = false)
└── CheckIcon  (Image: goal_check.png, anchorMin = (0.45, 0.02), anchorMax = (1.0, 0.52),
                preserveAspect = true, başlangıçta GameObject aktif değil)
```

`[IMPL]` `CountLabel` TMP stili: `fontSize = S * 0.30`, `Bold`, `color = #FFFFFF`,
`outlineWidth = 0.20`, `outlineColor = #000000`,
`Underlay offsetY = -0.2`, `softness = 0.1`.
`[IMG]` `p3_tnt_rocket_combo.png`'deki "24" birebir bu görünümdedir (beyaz dolgu + kalın siyah
kontur).

`[SPEC]` Sayı = **kalan** engel adedi ("Users should clear all obstacles"). ChaliceBox için
`[SPEC]` "Goal: Collect 10 chalices." → gösterilen değer, kutu başına 10 kadehin toplamından
toplanan kadeh sayısı çıkarılarak elde edilen **kalan kadeh sayısı**dır.
`[IMG]` `p3_board_with_all_items.png`: 4 kutu var (4 × 10 = 40 hedef), gösterilen `23` → 17 kadeh
toplanmış. Board'daki kutuların durumu (1 kapılı = 0, 2, 6, 10 kadeh → toplam 18) bu okumayla
tutarlıdır (±1 render anı farkı).

`[IMG]` Hedef 0'a ulaştığında: `CountLabel` gizlenir, `CheckIcon` görünür.
Kanıt: `p1_win_celebration.png` — taş ikonunun üzerinde sayı değil `goal_check.png` yeşil tiki var.

```csharp
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using BlastGame.Vfx;

namespace BlastGame.UI
{
    /// <summary>Goal panelindeki tek bir hedef satırı: engel ikonu + kalan sayı,
    /// tamamlanınca sayı yerine yeşil tik.</summary>
    public sealed class GoalEntryView : MonoBehaviour
    {
        [SerializeField] private Image _icon;
        [SerializeField] private TextMeshProUGUI _countLabel;
        [SerializeField] private Image _checkIcon;
        [SerializeField] private RectTransform _iconRect;

        private ITweenRunner _tween;
        private AnimationConfig _config;
        private int _lastShownCount = -1;

        public void Initialize(ITweenRunner tween, AnimationConfig config, Sprite iconSprite)
        {
            _tween = tween;
            _config = config;
            _icon.sprite = iconSprite;
            _checkIcon.gameObject.SetActive(false);
            _countLabel.gameObject.SetActive(true);
        }

        /// <summary>Kalan adedi yazar. Azalma olduysa punch-scale oynatır,
        /// sıfıra düştüyse tik animasyonunu tetikler.</summary>
        public void SetRemaining(int remaining, bool animate)
        {
            remaining = Mathf.Max(0, remaining);
            bool decreased = _lastShownCount >= 0 && remaining < _lastShownCount;
            _lastShownCount = remaining;

            if (remaining > 0)
            {
                _countLabel.gameObject.SetActive(true);
                _checkIcon.gameObject.SetActive(false);
                _countLabel.text = remaining.ToString();
                if (animate && decreased)
                {
                    _tween.PunchScale(_iconRect, _config.GoalPunchAmount, _config.GoalPunchDuration);
                }
                return;
            }

            _countLabel.gameObject.SetActive(false);
            if (_checkIcon.gameObject.activeSelf) return;

            _checkIcon.gameObject.SetActive(true);
            if (!animate)
            {
                _checkIcon.rectTransform.localScale = Vector3.one;
                return;
            }

            _checkIcon.rectTransform.localScale = Vector3.zero;
            _tween.Scale(_checkIcon.rectTransform, Vector3.one,
                         _config.GoalCheckDuration, Ease.OutBack);
        }
    }
}
```

#### 19.4.4 Move paneli

`[SPEC]` "The level will be won if all obstacles are cleared within a given move count."
`[SPEC]` "A move is spent after a valid tap operation."

`[IMG]` Sağ krem panelde tek, büyük rakam: `p3_board_with_all_items.png` → `8`,
`p3_tnt_rocket_combo.png` → `14`, `p1_win_celebration.png` → `5`.
Yazı krem-beyaz dolgulu, **kalın siyah konturlu**, panelin tam ortasında.

`[IMPL]` TMP stili: `fontSize = 118` (1080x1920 referansında; panel 200x193),
`enableAutoSizing = true` (`min 70`, `max 118` — 3 haneli değerler için),
`color = #FFF6D8`, `Bold`, `outlineWidth = 0.28`, `outlineColor = #000000`,
`alignment = Center/Middle`.

```csharp
using TMPro;
using UnityEngine;
using BlastGame.Vfx;

namespace BlastGame.UI
{
    /// <summary>HUD sağ panelindeki kalan hamle sayacı.</summary>
    public sealed class MoveCounterView : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _label;
        [SerializeField] private RectTransform _labelRect;

        private ITweenRunner _tween;
        private AnimationConfig _config;
        private int _shownValue = -1;

        public void Initialize(ITweenRunner tween, AnimationConfig config)
        {
            _tween = tween;
            _config = config;
        }

        public void SetMoves(int movesLeft, bool animate)
        {
            bool decreased = _shownValue >= 0 && movesLeft < _shownValue;
            _shownValue = movesLeft;
            _label.text = movesLeft.ToString();
            if (animate && decreased)
            {
                _tween.PunchScale(_labelRect, _config.MovePunchAmount, _config.MovePunchDuration);
            }
        }
    }
}
```

#### 19.4.5 HUD altı arka plan

`[IMG]` `p3_board_with_all_items.png` ve `p3_tnt_rocket_combo.png`: turuncu ayırıcının hemen
altından ekranın altına kadar **MainScene ile aynı manzara** (yel değirmeni, üzüm bağı, tarla,
taş yol) görünür.
=> LevelScene arka planı da `Menu/background.png`'dir; farklı bir gameplay arka planı YOK.

`[IMPL]` `BackgroundCanvas` (sortingOrder `-100`) içinde MainScene ile **birebir aynı**
`Image` + `AspectRatioFitter` yapılandırması kullanılır. Sahne geçişinde görsel süreklilik
sağlanır.

#### 19.4.6 Board yerleşimi

`[SPEC]` "There is a rectangular grid where each cell can have one item. The grid can have a width
and height of six to ten cells."

`[IMG]` `p3_board_with_all_items.png` (490x868): board çerçevesi x 39–451, y 287–752.
Sol boşluk 39, sağ boşluk 490-451 = 39 → **yatayda tam ortalı**.
Board genişliği 413/490 = ekran genişliğinin **%84.3**'ü.
Board üst kenarı 287/868 = ekran yüksekliğinin **%33.1**'i,
alt kenarı 752/868 = **%86.6**'sı.

`[IMG]` `p3_tnt_rocket_combo.png` (1039x1847) doğrulaması: board x 82–957 (sol 82, sağ 82 →
ortalı), genişlik 876/1039 = **%84.3**; y 615–1599 → üst **%33.3**, alt **%86.6**. İki ölçüm
birebir tutarlıdır.

`[IMPL]` Board'un sığdırılacağı dikdörtgen (`BoardCoordinateMapper`, Bölüm 11 girdisi):

```
availableWidth  = screenWidth  * 0.843
availableHeight = screenHeight * 0.535        // 0.866 - 0.331
centerX         = screenWidth  * 0.5
centerY         = screenHeight * 0.5985       // (0.331 + 0.866) / 2   (aşağıdan ölçülü)
```

`cellSize = min(availableWidth / (Width + 2*framePadding),
                availableHeight / (Height + 2*framePadding))`, `framePadding = 0.16` hücre.
`[SPEC]` 6..10 aralığındaki tüm `Width`/`Height` kombinasyonları bu dikdörtgene sığar; en dar
durum `Width = 10` (yatay kısıt), en yüksek durum `Height = 10` (dikey kısıt).

`[IMG]` `UI/Gameplay/grid_background.png` (66x66): merkez saf siyah `#000000`, kenarlarda altın
çerçeve. **9-slice** kullanılır: `border = (16, 16, 16, 16)`, `pivot = Center`,
`Mesh Type = Full Rect`. Board arkasına `SpriteRenderer` + `drawMode = Sliced`,
`size = (boardWidth + 2*frame, boardHeight + 2*frame)`, `sortingOrder = -10` ile yerleştirilir.

`[IMPL]` Board bir **maskeleme sınırı**dır: yeni küpler board'un üst kenarının üstünde spawn olur
ve içeri düşer. `[SPEC]` "New random cubes should fall from atop the grid."
Board'un üstünde 2 hücre yüksekliğinde bir `SpriteMask` (veya `SortingGroup` + kırpma
dikdörtgeni) ile spawn bölgesi gizlenir, böylece küpler HUD'ın üstüne taşmış görünmez.

---

#### 19.4.7 `TopBarView` — tam kod

`[IMPL]` HUD'ın **tek** kompozisyon noktası. Goal panelini (`GoalEntryView` örnekleri) kurar,
Move panelini (`MoveCounterView`) besler ve iki olaya abone olur:
`LevelSession.MovesChanged` (Bölüm 18.4) ve `GoalTracker.GoalChanged` (Bölüm 18.2).
`LevelSession` dışındaki hiçbir UI sınıfı singleton **değildir**; bağımlılıklar `Initialize(...)`
ile verilir (Bölüm 4.6).

```csharp
// Assets/_Project/Scripts/UI/Gameplay/TopBarView.cs
using System.Collections.Generic;
using BlastGame.Config;
using BlastGame.Gameplay;
using BlastGame.Items;
using BlastGame.Vfx;
using UnityEngine;
using UnityEngine.UI;

namespace BlastGame.UI
{
    /// <summary>
    /// [SPEC] "Obstacles are goals of levels. Users should clear all obstacles to win the level
    /// within a given move count."
    /// Üst HUD bandı: solda hedef paneli, sağda hamle sayacı.
    /// </summary>
    public sealed class TopBarView : MonoBehaviour
    {
        [Header("Goal paneli")]
        [SerializeField] private RectTransform  _goalPanel;
        [SerializeField] private GridLayoutGroup _goalGrid;
        [SerializeField] private GoalEntryView  _goalEntryPrefab;

        [Header("Move paneli")]
        [SerializeField] private MoveCounterView _moveCounter;

        private readonly Dictionary<GoalKind, GoalEntryView> _entries =
            new Dictionary<GoalKind, GoalEntryView>(3);

        private LevelSession _session;
        private GoalTracker _goals;

        /// <summary>
        /// Board kurulduktan ve `GoalTracker` saydıktan SONRA çağrılır (Bölüm 7.11 adım 6).
        /// </summary>
        public void Initialize(LevelSession session, GoalTracker goals,
                               ItemSpriteLibrary sprites, ITweenRunner tween, AnimationConfig config)
        {
            _session = session;
            _goals   = goals;

            _moveCounter.Initialize(tween, config);
            _moveCounter.SetMoves(session.MovesLeft, animate: false);

            BuildGoalEntries(goals, sprites, tween, config);

            _session.MovesChanged += HandleMovesChanged;
            _goals.GoalChanged    += HandleGoalChanged;
        }

        private void OnDestroy()
        {
            if (_session != null) _session.MovesChanged -= HandleMovesChanged;
            if (_goals   != null) _goals.GoalChanged    -= HandleGoalChanged;
        }

        /// <summary>
        /// [IMPL] Yalnız seviyede FİİLEN bulunan engel türleri için satır üretilir
        /// (Bölüm 19.4.2). Sıra deterministiktir: GoalTracker.Entries sırası.
        /// </summary>
        private void BuildGoalEntries(GoalTracker goals, ItemSpriteLibrary sprites,
                                      ITweenRunner tween, AnimationConfig config)
        {
            IReadOnlyList<GoalEntry> ordered = goals.Entries;
            ConfigureGrid(ordered.Count);

            for (int i = 0; i < ordered.Count; i++)
            {
                GoalEntry entry = ordered[i];
                GoalEntryView view = Instantiate(_goalEntryPrefab, _goalPanel);
                view.Initialize(tween, config, IconFor(entry.Kind, sprites));
                view.SetRemaining(entry.Remaining, animate: false);
                _entries[entry.Kind] = view;
            }
        }

        /// <summary>Bölüm 19.4.2 tablosu — n'e göre hücre boyutu ve sütun sayısı.</summary>
        private void ConfigureGrid(int n)
        {
            _goalGrid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            _goalGrid.childAlignment = TextAnchor.MiddleCenter;
            _goalGrid.startCorner = GridLayoutGroup.Corner.UpperLeft;
            _goalGrid.startAxis = GridLayoutGroup.Axis.Horizontal;
            _goalGrid.padding = new RectOffset(12, 12, 12, 12);

            switch (n)
            {
                case 1:
                    _goalGrid.constraintCount = 1;
                    _goalGrid.cellSize = new Vector2(140f, 140f);
                    _goalGrid.spacing  = new Vector2(0f, 0f);
                    break;
                case 2:
                    _goalGrid.constraintCount = 2;
                    _goalGrid.cellSize = new Vector2(84f, 84f);
                    _goalGrid.spacing  = new Vector2(8f, 0f);
                    break;
                default:
                    _goalGrid.constraintCount = 2;
                    _goalGrid.cellSize = new Vector2(84f, 84f);
                    _goalGrid.spacing  = new Vector2(8f, 6f);
                    break;
            }
        }

        /// <summary>Goal ikonları engelin kendi sprite'ıdır (Bölüm 3.8).</summary>
        private static Sprite IconFor(GoalKind kind, ItemSpriteLibrary sprites)
        {
            switch (kind)
            {
                case GoalKind.Vase:    return sprites.VaseIntact;   // vase_01.png
                case GoalKind.Stone:   return sprites.Stone;        // stone.png
                default:               return sprites.Chalice;      // Chalice.png
            }
        }

        private void HandleMovesChanged(int movesLeft)
            => _moveCounter.SetMoves(movesLeft, animate: true);

        private void HandleGoalChanged(GoalKind kind, int remaining)
        {
            if (_entries.TryGetValue(kind, out GoalEntryView view))
                view.SetRemaining(remaining, animate: true);
        }
    }
}
```

`[IMPL]` `GoalEntry.prefab` → `Assets/_Project/Prefabs/UI/GoalEntry.prefab`; kök bileşen
`GoalEntryView`, çocukları Bölüm 19.4.3'teki hiyerarşidir. `TopBarView` bunu `_goalPanel` altına
`Instantiate` eder; `GridLayoutGroup` yerleşimi kendisi yapar.

### 19.5 Fail Popup

`[SPEC]` "When a user loses the level — A fail popup should be shown to the user, which has options
to return to MainScene with a close button and replay the level with a try again button."

Popup **iki** aksiyon içerir ve bunlardan başkasını içermez:
1. **Close (X)** → MainScene'e dön.
2. **Try Again** → aynı seviyeyi yeniden başlat.
Ek buton (ayar, mağaza, ekstra hamle satın alma, reklam) **YOK**.

#### 19.5.1 Asset'ler ve ölçüler

| Asset | Boyut | Kullanım |
|---|---|---|
| `UI/Gameplay/Popup/popup_base.png` | 1193x1594 | Popup gövdesi (mor `#610D9D` + altın çerçeve) |
| `UI/Gameplay/Popup/popup_ribbon.png` | 962x327 | Başlık kurdelesi (mor `#620E9F` + altın `#F3BA0F`) |
| `UI/Gameplay/Popup/close_button.png` | 197x197 | Kırmızı yuvarlak X butonu |
| `UI/Menu/button.png` + `button_frame.png` | 83x267 / 83x295 | "Try Again" butonu (MainScene ile aynı stil) |

`[IMPL]` 1080x1920 referansında ölçüler:

| Eleman | `sizeDelta` | Konum |
|---|---|---|
| Dimmer (karartma) | ekranı tamamen kaplar | anchor stretch-all, offset 0 |
| `PopupBody` | (760, 1016) | ekran merkezinde, `anchoredPosition = (0, 0)` |
| `Ribbon` | (700, 238) | `pivot = (0.5, 0.5)`, gövdenin üst kenarına oturur: `anchoredPosition = (0, 508)` |
| `CloseButton` | (132, 132) | gövdenin sağ-üst köşesine binmiş: `anchoredPosition = (352, 470)` |
| `TryAgainButton` | (471, 206) | `anchoredPosition = (0, -350)` |
| `TitleLabel` (kurdele içinde) | (600, 130) | kurdele merkezinde, y ofseti `+14` |
| `BodyLabel` (gövde ortası) | (620, 300) | `anchoredPosition = (0, 90)` |

`[IMPL]` `popup_base.png` oranı 1193:1594 = 0.748; seçilen 760x1016 = 0.748 → **birebir oran korunur**,
sprite deforme olmaz. `preserveAspect = true`.
`popup_ribbon.png` oranı 962:327 = 2.942; 700x238 = 2.941 → korunur.
`close_button.png` kare (197x197) → 132x132 kare.

`[IMPL]` Karartma (`Dimmer`): `Image`, sprite yok (`sprite = null`, beyaz varsayılan),
`color = #000000` A = `0.78` (`[IMG]` `p1_win_celebration.png` ölçümüyle aynı overlay yoğunluğu),
`raycastTarget = true` — arkadaki board'a tıklamayı engeller.

#### 19.5.2 Metinler

`[SPEC]` PDF popup için başlık metni vermez. `[FREE]` alanı, ama **oyun kuralı eklemeden**
minimum metin kullanılır:
- Kurdele başlığı: `"Level Failed"`
- Gövde metni: `"Out of moves!"`
- Buton metni: `"Try Again"` — `[SPEC]` "replay the level with a **try again** button" cümlesindeki
  adlandırmayı birebir izler.

TMP stilleri: kurdele başlığı `fontSize = 64`, `Bold`, `#FFF6D8`, `outlineWidth = 0.22`,
`outlineColor = #3E0076`. Gövde metni `fontSize = 48`, `#FFF6D8`, `outlineWidth = 0.12`.
"Try Again" etiketi MainScene `LevelButtonView` etiketiyle **aynı stil** (19.3.3).

#### 19.5.3 Hiyerarşi ağacı

```
PopupCanvas (Screen Space - Overlay, sortingOrder = 200)
└── FailPopup (CanvasGroup + FailPopupView + GraphicRaycaster gerektirir)
    ├── Dimmer          (Image, siyah A=0.78, raycastTarget = true, stretch-all)
    └── PopupRoot       (RectTransform, anchor center, sizeDelta (760, 1016))
        ├── Body        (Image: popup_base.png, stretch-all, raycastTarget = false)
        ├── Ribbon      (Image: popup_ribbon.png, (700,238) @ (0, 508), raycastTarget = false)
        │   └── TitleLabel   (TMP "Level Failed")
        ├── BodyLabel   (TMP "Out of moves!", (620,300) @ (0, 90))
        ├── TryAgainButton (Button, (471,206) @ (0, -350))
        │   ├── FrameLeft  (Image: UI/Menu/button_frame.png, Sliced)
        │   ├── FrameRight (Image: button_frame.png, Sliced, localScale.x = -1)
        │   ├── BodyLeft   (Image: UI/Menu/button.png, Sliced, dış kenar inset 18)
        │   ├── BodyRight  (Image: button.png, Sliced, localScale.x = -1, dış kenar inset 18)
        │   └── Label   (TMP "Try Again")
        └── CloseButton (Button, (132,132) @ (352, 470))
            └── Icon    (Image: close_button.png, preserveAspect = true)
```

`[IMG]` `p1_win_celebration.png` ve popup asset'lerinin altın/mor paleti aynı ailedendir; popup
gövdesi ile kurdele **üst üste binerek** tek parça bir çerçeve izlenimi verir (kurdele gövdenin
üst kenarını yarı yarıya örter → `anchoredPosition.y = 508 = 1016/2`).

> `[IMPL]` **"Try Again" butonu MainScene'in LevelButton'ı ile AYNI kompozisyondadır** — tek parça
> `Frame` + `BodyImg` ile **kurulmaz**. Gerekçe Bölüm 3.5/6.4: `button.png` ve `button_frame.png`
> butonun yalnızca **sol yarısıdır** (sağ border = 0, sağ kenar düz kesim). Tek parça esnetilirse
> butonun sağ kenarı yuvarlatılmaz ve buton gözle görülür biçimde **asimetrik** olur (bu hata
> gerçekten üretildi ve buradan düzeltildi). Ortak kurulum `BlastGameSceneBuilder`'daki
> `BuildTwoHalfButton(RectTransform btn, float bodyInset)` yardımcısındadır; hem MainScene'in
> `LevelButton`'ı hem popup'ın `TryAgainButton`'ı **bu tek metodu** çağırır ki ikisi ayrışamasın.

#### 19.5.4 `FailPopupView` — tam kod

Singleton **değildir**; `LevelSession` (Bölüm 7.11) tarafından instantiate edilir,
callback'ler `Initialize` ile enjekte edilir.

```csharp
using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using BlastGame.Config;
using BlastGame.Vfx;

namespace BlastGame.UI
{
    /// <summary>
    /// [SPEC] "A fail popup should be shown to the user, which has options to return to MainScene
    /// with a close button and replay the level with a try again button."
    /// Singleton DEĞİLDİR: sahibi olan controller Initialize() ile bağımlılık ve callback verir.
    /// </summary>
    public sealed class FailPopupView : MonoBehaviour
    {
        [Header("Root")]
        [SerializeField] private CanvasGroup _canvasGroup;
        [SerializeField] private RectTransform _popupRoot;
        [SerializeField] private Image _dimmer;

        [Header("Content")]
        [SerializeField] private TextMeshProUGUI _titleLabel;
        [SerializeField] private TextMeshProUGUI _bodyLabel;

        [Header("Actions")]
        [SerializeField] private Button _closeButton;
        [SerializeField] private Button _tryAgainButton;

        private ITweenRunner _tween;
        private AnimationConfig _config;
        private Action _onClose;
        private Action _onTryAgain;
        private bool _isClosing;
        private bool _isInitialized;

        public bool IsVisible { get; private set; }

        /// <param name="onClose">[SPEC] "return to MainScene with a close button"</param>
        /// <param name="onTryAgain">[SPEC] "replay the level with a try again button"</param>
        public void Initialize(ITweenRunner tween, AnimationConfig config,
                               Action onClose, Action onTryAgain)
        {
            if (tween == null) throw new ArgumentNullException(nameof(tween));
            if (config == null) throw new ArgumentNullException(nameof(config));

            _tween = tween;
            _config = config;
            _onClose = onClose;
            _onTryAgain = onTryAgain;

            _closeButton.onClick.AddListener(HandleClose);
            _tryAgainButton.onClick.AddListener(HandleTryAgain);

            _titleLabel.text = "Level Failed";
            _bodyLabel.text = "Out of moves!";

            _canvasGroup.alpha = 0f;
            _canvasGroup.interactable = false;
            _canvasGroup.blocksRaycasts = false;
            gameObject.SetActive(false);
            _isInitialized = true;
        }

        private void OnDestroy()
        {
            if (!_isInitialized) return;
            _closeButton.onClick.RemoveListener(HandleClose);
            _tryAgainButton.onClick.RemoveListener(HandleTryAgain);
        }

        public void Show()
        {
            if (!_isInitialized) throw new InvalidOperationException("Initialize() çağrılmadı.");
            if (IsVisible) return;

            IsVisible = true;
            _isClosing = false;
            gameObject.SetActive(true);
            StartCoroutine(ShowRoutine());
        }

        private IEnumerator ShowRoutine()
        {
            _canvasGroup.alpha = 0f;
            _canvasGroup.blocksRaycasts = true;
            _popupRoot.localScale = Vector3.one * _config.PopupOpenStartScale;

            ITweenHandle fade = _tween.FadeCanvas(_canvasGroup, 1f,
                                                  _config.PopupFadeDuration, Ease.OutQuad);
            ITweenHandle pop = _tween.Scale(_popupRoot, Vector3.one,
                                            _config.PopupOpenDuration, Ease.OutBack);

            yield return _tween.WaitFor(fade);
            yield return _tween.WaitFor(pop);

            _canvasGroup.interactable = true;
        }

        private void HandleClose()
        {
            if (_isClosing) return;
            StartCoroutine(CloseRoutine(_onClose));
        }

        private void HandleTryAgain()
        {
            if (_isClosing) return;
            StartCoroutine(CloseRoutine(_onTryAgain));
        }

        private IEnumerator CloseRoutine(Action callback)
        {
            _isClosing = true;
            _canvasGroup.interactable = false;

            ITweenHandle shrink = _tween.Scale(_popupRoot,
                                               Vector3.one * _config.PopupCloseEndScale,
                                               _config.PopupCloseDuration, Ease.InBack);
            ITweenHandle fade = _tween.FadeCanvas(_canvasGroup, 0f,
                                                  _config.PopupCloseDuration, Ease.InQuad);

            yield return _tween.WaitFor(shrink);
            yield return _tween.WaitFor(fade);

            _canvasGroup.blocksRaycasts = false;
            IsVisible = false;
            gameObject.SetActive(false);
            callback?.Invoke();
        }
    }
}
```

`[IMPL]` Bağlama örneği (`LevelSession` içinde, Bölüm 7.11 adım 9):

```csharp
_failPopup.Initialize(
    _tweenRunner,
    _animationConfig,
    onClose:    () => GameManager.Instance.GoToMainScene(),
    onTryAgain: () => GameManager.Instance.RestartLevel());

_session.LevelFailed += _failPopup.Show;
```

---

### 19.6 Win Celebration

`[SPEC]` "When a user wins the level" →
`[SPEC]` "Celebration particles and animation should be shown to the user"
`[SPEC]` "MainScene should be loaded"
(PDF'te bir madde ve iki alt maddesi; ikisi de **zorunludur**.)

#### 19.6.1 `p1_win_celebration.png` ölçümleri

`[IMG]` Ekran 987x1759 (9:16). Ölçülen değerler:

| Eleman | Piksel | Oran | 1080x1920 referansı |
|---|---|---|---|
| Karartma overlay | tam ekran | siyah, A ≈ **0.78–0.84** (krem `#FFEFB4` → `#292623`) | A = 0.78 |
| Büyük yıldız — yatay | x 338 – 742 (g 404, halesiyle) | genişliğin %41'i | 443 px |
| Büyük yıldız — dikey | y 668 – 1152 | merkez y = 910 → yüksekliğin **%51.7**'si | — |
| Yıldız merkezi | (540, 910) | (%54.7, %51.7) | (0, +30) ekran merkezinden |
| "Perfect!" satırları | y 311 – 392 | cap-height 81 px = genişliğin %8.2'si | fontSize ≈ 112 |
| "Perfect!" merkezi | y ≈ 351 | yüksekliğin **%20.0**'si | — |
| "Tap To Continue" satırları | y 1539 – 1596 | cap-height 57 px | fontSize ≈ 74 |
| "Tap To Continue" merkezi | y ≈ 1567 | yüksekliğin **%89.1**'i | — |

`[IMG]` Kritik gözlemler:
- **HUD karartılmış ama görünür kalır** — "Goal" paneli (üzerinde `goal_check.png` yeşil tiki),
  "Move" paneli (`5`) ve turuncu ayırıcı okunabilir durumdadır. HUD gizlenmez.
- **Board karartılmış ama görünür kalır** — küpler, altın çerçeve ve siyah zemin seçilebilir.
- Büyük yıldızın çevresine **onlarca küçük altın yıldız partikülü** saçılmıştır
  (`UI/Gameplay/Celebration/Particles/additive_particle_star.png`, additive blend, 4 uçlu parlama).
- "Perfect!" ve "Tap To Continue" aynı krem `#FFF6D8` dolgu + mor `#3E0076` kontur stilindedir.
- Yıldızın alt-orta kısmı board'un üstünde durur, HUD'ın altındadır → yıldız `PopupCanvas`
  içindedir, HUD'dan sonra çizilir.

#### 19.6.2 Hiyerarşi ağacı

```
PopupCanvas (sortingOrder = 200)
└── WinCelebration (CanvasGroup + WinCelebrationView)
    ├── Dimmer        (Image, siyah A = 0.78, raycastTarget = true, stretch-all)
    ├── PerfectLabel  (TMP "Perfect!", anchor (0.5,1), anchoredPosition (0, -384),
    │                  sizeDelta (900, 190))
    ├── StarRoot      (RectTransform, anchor center, anchoredPosition (0, 30),
    │   │              sizeDelta (443, 417))            // 223:210 oranı korunur
    │   ├── StarImage (Image: Celebration/star.png, preserveAspect = true, stretch-all)
    │   └── StarBurst (ParticleSystem, Renderer sortingOrder = 210)
    └── TapToContinue (TMP "Tap To Continue", anchor (0.5,0), anchoredPosition (0, 209),
                       sizeDelta (900, 120), CanvasGroup)
```

`[IMPL]` TMP stilleri:
- `PerfectLabel`: `fontSize = 124`, `Bold`, `#FFF6D8`, `outlineWidth = 0.24`,
  `outlineColor = #3E0076`, `Underlay offsetY = -0.3`, `dilate = 0.15`, `softness = 0.25`,
  renk `#000000` A = 0.5.
- `TapToContinue`: `fontSize = 78`, `Bold`, `#FFF6D8`, `outlineWidth = 0.18`,
  `outlineColor = #3E0076`.

`[IMPL]` `StarBurst` ParticleSystem ayarları Bölüm 20.5'te (`CelebrationStarBurst`).

#### 19.6.3 `WinCelebrationView` — tam kod

```csharp
using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using BlastGame.Config;
using BlastGame.Vfx;

namespace BlastGame.UI
{
    /// <summary>
    /// [SPEC] "Celebration particles and animation should be shown to the user" + "MainScene
    /// should be loaded". [IMG] p1_win_celebration.png: karartma + büyük altın yıldız +
    /// yıldız partikülleri + "Perfect!" + "Tap To Continue"; board ve HUD arkada görünür kalır.
    /// Singleton DEĞİLDİR.
    /// </summary>
    public sealed class WinCelebrationView : MonoBehaviour, IPointerClickHandler
    {
        [Header("Root")]
        [SerializeField] private CanvasGroup _canvasGroup;
        [SerializeField] private Image _dimmer;

        [Header("Star")]
        [SerializeField] private RectTransform _starRoot;
        [SerializeField] private ParticleSystem _starBurst;

        [Header("Labels")]
        [SerializeField] private RectTransform _perfectRect;
        [SerializeField] private TextMeshProUGUI _perfectLabel;
        [SerializeField] private CanvasGroup _tapToContinueGroup;
        [SerializeField] private TextMeshProUGUI _tapToContinueLabel;

        private ITweenRunner _tween;
        private AnimationConfig _config;
        private Action _onContinue;
        private bool _acceptsInput;
        private bool _consumed;
        private bool _isInitialized;

        public void Initialize(ITweenRunner tween, AnimationConfig config, Action onContinue)
        {
            if (tween == null) throw new ArgumentNullException(nameof(tween));
            if (config == null) throw new ArgumentNullException(nameof(config));

            _tween = tween;
            _config = config;
            _onContinue = onContinue;

            _perfectLabel.text = "Perfect!";
            _tapToContinueLabel.text = "Tap To Continue";

            _canvasGroup.alpha = 0f;
            _canvasGroup.blocksRaycasts = false;
            _dimmer.color = new Color(0f, 0f, 0f, 0f);
            gameObject.SetActive(false);
            _isInitialized = true;
        }

        public void Play()
        {
            if (!_isInitialized) throw new InvalidOperationException("Initialize() çağrılmadı.");
            gameObject.SetActive(true);
            StartCoroutine(PlayRoutine());
        }

        private IEnumerator PlayRoutine()
        {
            _acceptsInput = false;
            _consumed = false;
            _canvasGroup.alpha = 1f;
            _canvasGroup.blocksRaycasts = true;

            _starRoot.localScale = Vector3.zero;
            _perfectRect.localScale = Vector3.zero;
            _tapToContinueGroup.alpha = 0f;

            // 1) Karartma
            float targetDim = _config.CelebrationDimAlpha;
            ITweenHandle dim = _tween.Value(0f, targetDim, _config.CelebrationDimDuration,
                Ease.OutQuad, v => _dimmer.color = new Color(0f, 0f, 0f, v));
            yield return _tween.WaitFor(dim);

            // 2) Yıldız büyümesi + partikül patlaması
            ITweenHandle grow = _tween.Scale(_starRoot, Vector3.one,
                                             _config.CelebrationStarGrowDuration, Ease.OutBack);
            _starBurst.Play(true);
            yield return _tween.WaitFor(grow);

            // 3) Hafif nefes alma (idle)
            _tween.Value(0f, 1f, _config.CelebrationStarSettleDuration, Ease.OutQuad,
                t => _starRoot.localScale =
                     Vector3.one * (1f + Mathf.Sin(t * Mathf.PI) * _config.CelebrationStarSettleAmount));

            // 4) "Perfect!" girişi
            ITweenHandle title = _tween.Scale(_perfectRect, Vector3.one,
                                              _config.CelebrationTitleDuration, Ease.OutBack);
            yield return _tween.WaitFor(title);

            // 5) "Tap To Continue" belirir
            yield return _tween.WaitFor(
                _tween.FadeCanvas(_tapToContinueGroup, 1f,
                                  _config.CelebrationTapHintFadeDuration, Ease.OutQuad));

            _acceptsInput = true;
            StartCoroutine(PulseTapHintRoutine());
        }

        private IEnumerator PulseTapHintRoutine()
        {
            while (_acceptsInput && !_consumed)
            {
                yield return _tween.WaitFor(
                    _tween.FadeCanvas(_tapToContinueGroup, 0.45f,
                                      _config.CelebrationTapHintPulseDuration, Ease.InOutQuad));
                if (_consumed) yield break;
                yield return _tween.WaitFor(
                    _tween.FadeCanvas(_tapToContinueGroup, 1f,
                                      _config.CelebrationTapHintPulseDuration, Ease.InOutQuad));
            }
        }

        /// <summary>[IMG] "Tap To Continue" — ekranın herhangi bir yerine dokunmak yeterlidir.</summary>
        public void OnPointerClick(PointerEventData eventData)
        {
            if (!_acceptsInput || _consumed) return;
            _consumed = true;
            _acceptsInput = false;
            StartCoroutine(ContinueRoutine());
        }

        private IEnumerator ContinueRoutine()
        {
            yield return _tween.WaitFor(
                _tween.FadeCanvas(_canvasGroup, 0f,
                                  _config.CelebrationExitFadeDuration, Ease.InQuad));
            _canvasGroup.blocksRaycasts = false;
            gameObject.SetActive(false);
            _onContinue?.Invoke();   // [SPEC] "MainScene should be loaded"
        }
    }
}
```

`[IMPL]` Bağlama:

```csharp
_winCelebration.Initialize(_tweenRunner, _animationConfig,
    onContinue: () =>
    {
        GameManager.Instance.Progress.AdvanceLevel();   // [SPEC] son oynanan seviye kalıcı
        GameManager.Instance.GoToMainScene();           // [SPEC] "MainScene should be loaded"
    });

_session.LevelWon += _winCelebration.Play;
```

`[IMPL]` `AdvanceLevel()` **kutlama bittikten sonra** çağrılır; oyuncu kutlama sırasında uygulamayı
kapatırsa seviye ilerlemez — bu, "last played level" semantiğiyle tutarlıdır.

---

### 19.7 UI/UX ilkeleri

#### 19.7.1 Dokunma hedefleri

`[IMPL]` Minimum dokunma hedefi **48 dp** (1080x1920 referansında ≈ 108 px). Buna göre:
- `LevelButton` 471x206 → fazlasıyla yeterli.
- `CloseButton` 132x132 → yeterli (108'in üstünde).
- `TryAgainButton` 471x206 → yeterli.
- **Board hücresi**: `Width = 10` durumunda hücre ≈ 89 px (1080 referansı) → 108'in altında.
  `[IMPL]` Bu kabul edilebilir çünkü hücreler bitişiktir ve boşluk yoktur; yine de
  `InputRouter` (Bölüm 15) dokunuşu **en yakın hücreye** yuvarlayarak eşler, ölü bölge bırakmaz.

#### 19.7.2 Girdi kilidi ve görsel geri bildirim

`[SPEC]` "A move is spent after a valid tap operation." — Hamle çözümlenirken (`MoveExecutor.IsBusy`)
yeni girdi yok sayılır.

`[IMPL]` Girdi kilidi sırasında görsel geri bildirim kuralları:
- Board **karartılmaz**, blur uygulanmaz — oyuncu zaten hareket eden animasyonu izliyordur.
- `InputRouter`, `IsBusy` iken gelen dokunuşu **sessizce** yutar; hata sesi/uyarı YOK (ses asset'i
  ve ses sistemi yok).
- `IsBusy == false` olduğu an, `HintService` yeniden hesaplanmış hint'leri uygular; bu hint
  değişimi oyuncuya "sıra sende" sinyali verir.
  `[IMG]` `p3_rocket_created_on_clicked_cell.png`: patlamadan sonra **yeni** eligible grup
  (sağdaki 4 sarı küp) hint ikonuna geçmiştir.
- **Geçersiz tap** (tek başına bir küp, engel, boş hücre): `[SPEC]` "A move is spent after a valid
  tap operation." → hamle harcanmaz. Görsel geri bildirim: dokunulan item'e
  `InvalidTapShake` (Bölüm 20: 0.18 s, ±6° z-rotasyon, 2 salınım). Bu bir **oyun kuralı değil**,
  yalnızca geri bildirimdir; board durumunu değiştirmez.

#### 19.7.3 Okunabilirlik ve kontrast

`[IMPL]` Ölçülen kontrast oranları (WCAG relative luminance):
- Move sayacı `#FFF6D8` üzerine panel `#FFEFB4` → **düşük kontrast**; bu yüzden
  `outlineWidth = 0.28` siyah kontur zorunludur. `[IMG]` Kaynak görselde de kalın siyah kontur var.
- Sekme etiketi `#FFFFFF` üzerine `#5402B5` → kontrast oranı ≈ **8.9:1** (AAA).
- "Perfect!" `#FFF6D8` üzerine karartılmış zemin → ≈ **14:1** (AAA).
- Goal sayısı `#FFFFFF` + siyah kontur, ikon üzerinde → kontur olmadan okunmaz; kontur zorunlu.

`[IMPL]` Minimum efektif yazı boyutu **44 px** (1080 referansı ≈ 20 dp). `enableAutoSizing`
kullanılan her TMP'de `fontSizeMin` bu değerin altına düşürülmez; taşma durumunda satır kırmak
yerine boyut küçültülür (`wordWrapping = false`, `overflowMode = Ellipsis` yalnızca `Finished`
metni için gereksizdir — 8 karakter her zaman sığar).

`[IMPL]` TMP font asset'i: `Atlas Resolution = 1024x1024`, `Character Set = ASCII`,
`Render Mode = SDFAA`, `Padding = 8`. Dinamik atlas KAPALI (tüm karakterler statik atlasta:
`0-9`, `A-Z`, `a-z`, boşluk, `!`).

#### 19.7.4 Safe area (notch) desteği

`[IMPL]` `SafeAreaFitter` bileşeni (`UI/SafeAreaFitter.cs`), `Screen.safeArea`'yı `RectTransform`
anchor'larına uygular:

```csharp
using UnityEngine;

namespace BlastGame.UI
{
    /// <summary>Screen.safeArea'yı RectTransform anchor'larına uygular.
    /// Yalnızca seçilen kenarlarda etkilidir; board yerleşimi safe area'dan etkilenmez.</summary>
    [RequireComponent(typeof(RectTransform))]
    [DisallowMultipleComponent]
    public sealed class SafeAreaFitter : MonoBehaviour
    {
        [SerializeField] private bool _applyTop = true;
        [SerializeField] private bool _applyBottom = true;
        [SerializeField] private bool _applyLeft;
        [SerializeField] private bool _applyRight;

        private RectTransform _rect;
        private Rect _lastSafeArea;
        private Vector2Int _lastResolution;

        private void Awake()
        {
            _rect = (RectTransform)transform;
            Apply();
        }

        private void Update()
        {
            var resolution = new Vector2Int(Screen.width, Screen.height);
            if (Screen.safeArea == _lastSafeArea && resolution == _lastResolution) return;
            Apply();
        }

        private void Apply()
        {
            _lastSafeArea = Screen.safeArea;
            _lastResolution = new Vector2Int(Screen.width, Screen.height);
            if (_lastResolution.x <= 0 || _lastResolution.y <= 0) return;

            Vector2 min = _lastSafeArea.position;
            Vector2 max = _lastSafeArea.position + _lastSafeArea.size;
            min.x /= _lastResolution.x;
            min.y /= _lastResolution.y;
            max.x /= _lastResolution.x;
            max.y /= _lastResolution.y;

            _rect.anchorMin = new Vector2(_applyLeft ? min.x : 0f, _applyBottom ? min.y : 0f);
            _rect.anchorMax = new Vector2(_applyRight ? max.x : 1f, _applyTop ? max.y : 1f);
            _rect.offsetMin = Vector2.zero;
            _rect.offsetMax = Vector2.zero;
        }
    }
}
```

`[IMPL]` Uygulama kuralı:
- `HudCanvas/SafeArea`: `_applyTop = true`, diğerleri `false` → HUD notch'un altına iner.
- `MainSceneCanvas/SafeArea`: `_applyTop = true`, `_applyBottom = true` → buton home indicator'ın
  üstünde kalır.
- `BackgroundCanvas`: safe area **uygulanmaz** — arka plan tüm ekranı kaplar.
- `PopupCanvas`: safe area uygulanmaz; popup zaten dikey ortada.

#### 19.7.5 Farklı en-boy oranlarında davranış

`[IMPL]` `matchWidthOrHeight = 0` (genişliğe kilit) ile:

| Cihaz oranı | Örnek | Davranış |
|---|---|---|
| 9:16 (1.778) | iPad'siz referans, 1080x1920 | Birebir tasarım ölçüleri |
| 9:18 (2.000) | Pixel 4a | HUD ve buton aynı; arka plan dikeyde daha çok kırpılır; board'un dikey payı artar → board dikey ortada kalır |
| 9:19.5 (2.167) | iPhone 14/15 | Aynı; safe area üstte ~44 dp, altta ~34 dp uygulanır |
| 3:4 (1.333) — tablet | iPad | Genişliğe kilit sebebiyle HUD çok uzar; **board yükseklik kısıtına takılır**, `cellSize` küçülür ve board yatayda ortalı kalır. Boşluk arka planla dolar. Kabul edilebilir. |

`[IMPL]` Board yerleşimi (19.4.6) **oransal** olduğu için tüm oranlarda `%84.3` genişlik /
`%53.5` yükseklik dikdörtgenine sığdırılır; `cellSize` iki kısıttan küçüğüne göre seçildiğinden
taşma imkânsızdır.

`[IMPL]` Editor'de test için `Game` penceresinde şu çözünürlükler tanımlanır:
`1080x1920 (9:16)`, `1080x2160 (9:18)`, `1170x2532 (9:19.5)`, `1536x2048 (3:4)`.

#### 19.7.6 Erişilebilirlik / okunabilirlik notları

`[IMPL]` Yeni oyun özelliği eklemeden yapılabilecekler (yalnızca sunum katmanı):
- Tüm sayaçlar hem **konum** hem **kontur** ile ayrışır; renk körlüğü olan oyuncu için engel
  ikonları zaten şekil olarak farklıdır (kadeh / taş / vazo siluetleri belirgin biçimde ayrıdır).
- Küp renkleri **şekil ikonlarıyla** desteklenir: `[IMG]` `p3_board_with_all_items.png` —
  kırmızı = alev, yeşil = yaprak, mavi = kalkan, sarı = şimşek. Bu, renk körlüğü için doğal bir
  ikincil kanaldır; asset'ler zaten böyle tasarlanmıştır, ek çalışma gerekmez.
- Hint ikonu (`Cubes/RocketState/*`, `Cubes/TntState/*`) da renkten bağımsız bir şekil sinyalidir.
  `[IMG]` `p3_rocket_hint.png`: 4'lü yeşil grubun **her küpü** roket ikonuna geçer, tek küp değil.
- Animasyon süreleri `AnimationConfig` üzerinden tek noktadan ölçeklenebilir
  (`AnimationConfig.GlobalSpeedMultiplier`), böylece yavaş/hızlı tercih ihtiyacı kod değişmeden
  karşılanabilir. **Bu bir ayar menüsü değildir**; yalnızca geliştirici/QA kolaylığıdır.

---

## 20. Animasyon ve VFX Kataloğu

`[SPEC]` "Try to make nice animations as best as you can."
`[SPEC]` "You can use third-party tween libraries for animations."
`[SPEC]` "You can analyze Royal Match, Royal Kingdom and also similar blast games for animations."
`[SPEC]` "Fall mechanics and animations should be implemented by coding, **not Physics or Unity
animations**."

> **YASAK — TEKRAR:** Düşme (gravity) ve item hareketleri **Rigidbody2D / Collider2D / Physics2D**
> veya **Animator / AnimationClip** ile YAPILAMAZ. Tüm hareket, `ITweenRunner` veya doğrudan
> `Mathf`/`Vector3.Lerp` tabanlı coroutine ile koda gömülür. Bu kural sahnedeki **hiçbir**
> GameObject için istisnasızdır. Kabul testi: Bölüm 22, "Teknik" kategorisi.
> `ParticleSystem` kullanımı serbesttir (Physics değildir, `simulationSpace` ayarıyla çalışır),
> ancak `ParticleSystem.collision` ve `trigger` modülleri **kapalı** tutulur.

---

### 20.1 Animasyon kataloğu (tablo)

Tüm süreler `AnimationConfig.asset` alanlarından okunur; aşağıdaki değerler **varsayılan**dır.
`Etkilenen özellik` sütunu, kod tarafından değiştirilen alanı belirtir.

| # | Ad | Tetikleyici | Süre (s) | Easing | Etkilenen özellik | Kullanılan asset |
|---|---|---|---|---|---|---|
| A1 | `LevelIntroDrop` | LevelScene yüklendi, board kuruldu | 0.42 / item, satır başına **0.035 s stagger** (alttan üste) | `OutQuad` | `Transform.localPosition.y` (board üstü → hedef hücre) | Tüm item sprite'ları |
| A2 | `LevelIntroBoardFade` | A1 ile eşzamanlı | 0.25 | `OutQuad` | `SpriteRenderer.color.a` (grid_background) | `UI/Gameplay/grid_background.png` |
| A3 | `CubeBlastShrink` | Geçerli grup patlaması | 0.16 | `InBack` | `Transform.localScale` 1 → 0 | `Cubes/DefaultState/*.png` |
| A4 | `CubeBlastParticles` | A3 ile eşzamanlı | 0.55 (ömür) | — | ParticleSystem burst | `Cubes/Particles/particle_{red,green,blue,yellow}.png` |
| A5 | `CubeGatherToTap` | Grup sayısı ≥ 4 (`[SPEC]` "cubes need to animate to the clicked cell") | 0.30 + mesafeye göre 0.0–0.08 | `InQuad` | `Transform.position` → tıklanan hücre; `localScale` 1 → 0.55 | Küp sprite'ları |
| A6 | `SpecialSpawnPop` | Özel item oluşumu (A5 bitince) | 0.28 | `OutBack` (overshoot 1.35) | `Transform.localScale` 0 → 1 | `SpecialItems/Rocket/*.png`, `SpecialItems/TNT/TNT.png` |
| A7 | `RocketSplit` | Roket patlaması başlangıcı | 0.10 | `OutQuad` | Bütün roket gizlenir, 2 parça spawn olur, 0.35 hücre ayrılır | `horizontal_rocket_part_left/right.png`, `vertical_rocket_part_top/bottom.png` |
| A8 | `RocketFly` | A7 sonrası | Hız = **22 hücre/sn** (sabit hız, süre mesafeye bağlı) | `Linear` | Parça `Transform.position`; her hücre sınırında hasar | Roket parça sprite'ları |
| A9 | `RocketTrail` | A8 boyunca | Emisyon 60/sn, partikül ömrü 0.40 | — | ParticleSystem (world space) | `SpecialItems/Rocket/Particles/particle_smoke.png`, `particle_star.png` |
| A10 | `RocketPartDespawn` | Parça board kenarını 1 hücre geçince | 0.12 | `InQuad` | `SpriteRenderer.color.a` 1 → 0, sonra pool'a döner | Roket parça sprite'ları |
| A11 | `TntExplode` | TNT patlaması | 0.45 | — | ParticleSystem burst + shockwave halkası | `SpecialItems/TNT/Particles/particle_tnt_01.png`, `particle_tnt_02.png` |
| A12 | `TntShockwave` | A11 ile eşzamanlı | 0.30 | `OutCubic` | Halka `localScale` 0.2 → 5.2 hücre, `alpha` 0.85 → 0 | `additive_particle_star.png` (radyal ölçekli) |
| A13 | `ScreenShakeSmall` | Tek TNT patlaması | 0.18 | `OutQuad` (sönümlü) | Kamera `localPosition` ±0.06 birim | — |
| A14 | `ScreenShakeLarge` | TNT-TNT veya TNT-Rocket combo | 0.30 | `OutQuad` (sönümlü) | Kamera `localPosition` ±0.14 birim | — |
| A15 | `ComboGather` | `[SPEC]` "All special items should animate to the tapped cell" | 0.32 + mesafeye göre 0.0–0.10 | `InBack` | Özel item `Transform.position` → tıklanan hücre; `localScale` 1 → 1.15 (birikme hissi) | Özel item sprite'ları |
| A16 | `ComboChargeUp` | A15 bitince, patlamadan hemen önce | 0.14 | `OutQuad` | Merkez `localScale` 1.15 → 1.45, `additive` parlama alfası 0 → 1 | `additive_particle_star.png` |
| A17 | `ComboRocketRocket` | `[SPEC]` "2 perpendicular rockets in a + shape" | A8 ile aynı hız | `Linear` | 4 roket parçası (yatay 2 + dikey 2) merkezden dışa | Roket parça sprite'ları |
| A18 | `ComboTntTnt` | `[SPEC]` "explodes in a 7x7 area" | 0.55 | — | A11'in **1.4×** ölçekli varyantı + A14 | `particle_tnt_01/02.png` |
| A19 | `ComboTntRocket` | `[SPEC]` "3x3 array of exploding rockets in a + shape" | 6 roket eşzamanlı, 0.03 s stagger | `Linear` | 12 roket parçası (3 satır + 3 sütun × 2 parça) | Roket parça sprite'ları + `particle_star.png` |
| A20 | `FallDrop` | Gravity adımı | Kodla entegre ivme: `v += g·dt`, `g = FallGravity 38` birim/sn², `v₀ = 1.5`, `vmax = 22` (Bölüm 12.4) | ivmeli (kodla yazılmış) | `Transform.position.y` | Tüm düşebilen item'ler |
| A21 | `FallLandSquash` | A20 bitince (`IFallable.OnFallLanded`) | 0.05 (ez) + 0.09 (geri) | `OutBack` benzeri | `localScale` 1 → (1.10, 0.88) → 1 | Aynı item |
| A22 | `FallStagger` | Aynı sütunda birden çok item | Sütun içinde alttan üste **`FallStaggerPerCell` = 0.028 s** gecikme | — | A20 başlangıç zamanı | — |
| A23 | `SpawnFromTop` | `[SPEC]` "New random cubes should fall from atop the grid" | A20 ile aynı; spawn y = boardTop + `SpawnHeightInCells` (1.5) + sıra; stagger `SpawnStaggerPerCell` = 0.035 | ivmeli | `Transform.position` | `Cubes/DefaultState/*.png` |
| A24 | `VaseDamageShake` | Vazo 1. hasarı (health 2 → 1) | 0.22 | sönümlü sinüs | `localPosition.x` ±0.08 hücre, 3 salınım; sprite `vase_01` → `vase_02` | `Obstacles/Vase/vase_01.png` → `vase_02.png` |
| A25 | `VaseBreak` | Vazo 2. hasarı (health 1 → 0) | 0.14 (shrink) + 0.60 (partikül) | `InBack` | `localScale` 1 → 0 + partikül burst | `Obstacles/Vase/Particles/particle_vase_01/02/03.png` |
| A26 | `StoneBreak` | `[SPEC]` "Can be cleared with one damage." | 0.12 (shrink) + 0.55 (partikül) | `InBack` | `localScale` 1 → 0 + partikül burst | `Obstacles/Stone/Particles/particle_stone_01/02/03.png` |
| A27 | `ChaliceBoxDoorHit` | Door phase'de hasar (henüz kırılmadı) | 0.18 | sönümlü sinüs | `localPosition` ±0.06 hücre | `Obstacles/ChaliceBox/ChaliceBoxDoors.png` |
| A28 | `ChaliceBoxDoorBreak` | `[SPEC]` "Destroying the door moves it to the next phase." | 0.20 (kapı fade) + 0.70 (partikül) | `OutQuad` | Kapı `SpriteRenderer.color.a` 1 → 0 | `Obstacles/ChaliceBox/Particles/DoorParticles/chalice_box_door_particle_01..10.png` |
| A29 | `ChalicePop` | `[SPEC]` "Each point of damage collects 1 chalice." — rafa 1 kadeh eklenir | 0.22 / kadeh, 0.05 s stagger | `OutBack` | Kadeh `localScale` 0 → 1, `localPosition.y` +0.15 → 0 | `Obstacles/ChaliceBox/Chalice.png` |
| A30 | `ChaliceBoxComplete` | `[SPEC]` "Goal: Collect 10 chalices." — 10. kadeh toplandı | 0.16 (shrink) + 0.80 (partikül) | `InBack` | Dolap `localScale` 1 → 0 | `Obstacles/ChaliceBox/Particles/BaseParticles/chalice_box_particle_01..05.png` |
| A31 | `GoalCountPunch` | `GoalTracker` kalan sayısı azaldı | 0.22 | özel punch eğrisi | `GoalEntry.Icon` `localScale` ±0.28 | — |
| A32 | `GoalCheckPop` | Hedef 0'a düştü | 0.30 | `OutBack` | `goal_check.png` `localScale` 0 → 1 | `UI/Gameplay/Top/goal_check.png` |
| A33 | `MoveCountPunch` | `[SPEC]` "A move is spent after a valid tap operation." | 0.20 | özel punch eğrisi | Move TMP `localScale` ±0.22 | — |
| A34 | `HintSwap` | Hamle sonrası hint tazeleme | 0.14 | `OutQuad` | Küp `SpriteRenderer.sprite` değişimi + `localScale` 1 → 1.08 → 1 | `Cubes/RocketState/*_rocket.png`, `Cubes/TntState/*_tnt.png` |
| A35 | `InvalidTapShake` | Geçersiz dokunuş (hamle harcanmaz) | 0.18 | sönümlü sinüs | `localRotation.z` ±6°, 2 salınım | — |
| A36 | `CelebrationDim` | `LevelWon` | 0.30 | `OutQuad` | Dimmer `Image.color.a` 0 → 0.78 | — |
| A37 | `CelebrationStarGrow` | A36 bitince | 0.55 | `OutBack` (overshoot 1.22) | `StarRoot.localScale` 0 → 1 | `UI/Gameplay/Celebration/star.png` |
| A38 | `CelebrationStarBurst` | A37 ile eşzamanlı | 1.60 (ömür) | — | ParticleSystem burst 60 partikül | `Celebration/Particles/additive_particle_star.png` |
| A39 | `CelebrationTitleIn` | A37 bitince | 0.35 | `OutBack` | "Perfect!" `localScale` 0 → 1 | — |
| A40 | `CelebrationTapHintIn` | A39 bitince | 0.25 | `OutQuad` | `CanvasGroup.alpha` 0 → 1 | — |
| A41 | `CelebrationTapHintPulse` | A40 sonrası, döngü | 0.70 / yön | `InOutQuad` | `CanvasGroup.alpha` 1 ↔ 0.45 | — |
| A42 | `CelebrationExit` | Ekrana dokunma | 0.28 | `InQuad` | Root `CanvasGroup.alpha` 1 → 0 | — |
| A43 | `FailPopupOpen` | `LevelFailed` | 0.30 (scale) / 0.22 (fade) | `OutBack` / `OutQuad` | `PopupRoot.localScale` 0.72 → 1, `CanvasGroup.alpha` 0 → 1 | `popup_base.png`, `popup_ribbon.png` |
| A44 | `FailPopupClose` | Close veya Try Again | 0.20 | `InBack` / `InQuad` | `localScale` 1 → 0.80, `alpha` 1 → 0 | — |
| A45 | `ButtonPress` | Herhangi bir `Button` basımı | 0.06 (bas) + 0.10 (bırak) | `OutQuad` / `OutBack` | `localScale` 1 → 0.94 → 1 | — |
| A46 | `LevelButtonIdle` | MainScene açık | 2.40 döngü | `InOutQuad` | `localScale` 1 ↔ 1.035 | `UI/Menu/button.png` |

`[IMPL]` Sıralama sözleşmesi (`MoveExecutor.ResolveTap`, Bölüm 13) — animasyonların çalışma sırası:

```
A5 (varsa gather)  →  A3+A4 (blast)  →  A6 (özel item spawn)
                                     ↘  A7..A19 (patlama zinciri)
   →  A24..A30 (engel tepkileri)  →  A31/A33 (sayaç)  →  A20..A23 (gravity + refill)
   →  A34 (hint tazeleme)  →  A32 (hedef bitti) / A36.. veya A43
```

`[IMG]` `p3_rocket_created_on_clicked_cell.png` bu sırayı doğrular: 4 yeşil küp yok olmuş,
tıklanan hücrede yatay roket **oluşmuş**, ama üstteki küpler **henüz düşmemiş** (3 hücre siyah).
=> A6, A20'den **önce** tamamlanır.

---

### 20.2 `ITweenRunner` soyutlaması

`[SPEC]` "You can use third-party tween libraries for animations." — DOTween **kullanılabilir**
ama zorunlu değildir. Proje, DOTween **kurulu olmadan da derlenmeli ve çalışmalıdır**.

`[IMPL]` Çözüm: `ITweenRunner` arayüzü + iki uygulama.
- `CoroutineTweenRunner` — saf Unity, sıfır bağımlılık. **Varsayılan.**
- `DotweenRunner` — `BLASTGAME_DOTWEEN` scripting define symbol'ü tanımlıysa derlenir.

`[IMPL]` DOTween kurulduğunda yapılacak tek işlem:
`Project Settings → Player → Other Settings → Scripting Define Symbols` alanına
`BLASTGAME_DOTWEEN` eklemek. Başka hiçbir kod değişmez (DIP — Bölüm 21).

#### 20.2.1 Arayüzler ve easing

```csharp
using System;
using System.Collections;
using UnityEngine;

namespace BlastGame.Vfx
{
    public enum Ease
    {
        Linear,
        InQuad, OutQuad, InOutQuad,
        InCubic, OutCubic,
        InBack, OutBack,
        OutBounce
    }

    /// <summary>Tek bir tween'in yaşam döngüsü tutamağı.</summary>
    public interface ITweenHandle
    {
        bool IsDone { get; }
        ITweenHandle OnComplete(Action callback);
        void Kill(bool complete);
    }

    /// <summary>
    /// Tween motoru soyutlaması (DIP). Uygulama: CoroutineTweenRunner (varsayılan)
    /// veya DotweenRunner (BLASTGAME_DOTWEEN tanımlıysa).
    /// Oyun kodu ASLA DG.Tweening'e doğrudan referans vermez.
    /// </summary>
    public interface ITweenRunner
    {
        ITweenHandle MoveLocal(Transform target, Vector3 to, float duration, Ease ease);
        ITweenHandle MoveWorld(Transform target, Vector3 to, float duration, Ease ease);
        ITweenHandle Scale(Transform target, Vector3 to, float duration, Ease ease);
        ITweenHandle PunchScale(Transform target, float amount, float duration);
        ITweenHandle ShakePosition(Transform target, float amplitude, float duration, int oscillations);
        ITweenHandle FadeCanvas(CanvasGroup target, float to, float duration, Ease ease);
        ITweenHandle FadeSprite(SpriteRenderer target, float to, float duration, Ease ease);
        ITweenHandle Value(float from, float to, float duration, Ease ease, Action<float> onUpdate);
        ITweenHandle Delay(float duration);

        IEnumerator WaitFor(ITweenHandle handle);
        void KillAll();
    }

    /// <summary>Easing fonksiyonları — her iki runner da bunu kullanır.</summary>
    public static class EaseEvaluator
    {
        private const float BackC1 = 1.70158f;
        private const float BackC3 = BackC1 + 1f;

        public static float Evaluate(Ease ease, float t)
        {
            t = Mathf.Clamp01(t);
            switch (ease)
            {
                case Ease.InQuad:    return t * t;
                case Ease.OutQuad:   return 1f - (1f - t) * (1f - t);
                case Ease.InOutQuad: return t < 0.5f
                                            ? 2f * t * t
                                            : 1f - Mathf.Pow(-2f * t + 2f, 2f) * 0.5f;
                case Ease.InCubic:   return t * t * t;
                case Ease.OutCubic:  return 1f - Mathf.Pow(1f - t, 3f);
                case Ease.InBack:    return BackC3 * t * t * t - BackC1 * t * t;
                case Ease.OutBack:
                {
                    float p = t - 1f;
                    return 1f + BackC3 * p * p * p + BackC1 * p * p;
                }
                case Ease.OutBounce: return OutBounce(t);
                default:             return t;
            }
        }

        private static float OutBounce(float t)
        {
            const float n1 = 7.5625f;
            const float d1 = 2.75f;
            if (t < 1f / d1) return n1 * t * t;
            if (t < 2f / d1) { t -= 1.5f / d1;   return n1 * t * t + 0.75f; }
            if (t < 2.5f / d1) { t -= 2.25f / d1; return n1 * t * t + 0.9375f; }
            t -= 2.625f / d1;
            return n1 * t * t + 0.984375f;
        }
    }
}
```

#### 20.2.2 `CoroutineTweenRunner` — DOTween'siz varsayılan uygulama

```csharp
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BlastGame.Vfx
{
    /// <summary>
    /// Saf coroutine tabanlı tween motoru. Hiçbir üçüncü parti bağımlılığı yoktur;
    /// DOTween kurulu olmasa da proje derlenir ve tüm animasyonlar çalışır.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class CoroutineTweenRunner : MonoBehaviour, ITweenRunner
    {
        private sealed class Handle : ITweenHandle
        {
            private Action _onComplete;

            public bool IsDone { get; private set; }
            public bool IsKilled { get; private set; }

            public ITweenHandle OnComplete(Action callback)
            {
                if (callback == null) return this;
                if (IsDone) callback.Invoke();
                else _onComplete += callback;
                return this;
            }

            public void Kill(bool complete)
            {
                if (IsDone) return;
                IsKilled = true;
                if (complete) Finish();
                else IsDone = true;
            }

            public void Finish()
            {
                if (IsDone) return;
                IsDone = true;
                Action callback = _onComplete;
                _onComplete = null;
                callback?.Invoke();
            }
        }

        [SerializeField] private float _globalSpeedMultiplier = 1f;

        private readonly List<Handle> _active = new List<Handle>(128);

        /// <summary>Üst üste binen punch/shake'lerin tabanını korur (bkz. PunchScale yorumu).</summary>
        private struct PunchState { public ITweenHandle Handle; public Vector3 BaseScale; }
        private readonly Dictionary<Transform, PunchState> _punchBase = new Dictionary<Transform, PunchState>();
        private readonly Dictionary<Transform, PunchState> _shakeBase = new Dictionary<Transform, PunchState>();

        public float GlobalSpeedMultiplier
        {
            get => _globalSpeedMultiplier;
            set => _globalSpeedMultiplier = Mathf.Max(0.05f, value);
        }

        public ITweenHandle MoveLocal(Transform target, Vector3 to, float duration, Ease ease)
        {
            if (target == null) return CompletedHandle();
            Vector3 from = target.localPosition;
            return Run(duration, ease, t =>
            {
                if (target == null) return;
                target.localPosition = Vector3.LerpUnclamped(from, to, t);
            });
        }

        public ITweenHandle MoveWorld(Transform target, Vector3 to, float duration, Ease ease)
        {
            if (target == null) return CompletedHandle();
            Vector3 from = target.position;
            return Run(duration, ease, t =>
            {
                if (target == null) return;
                target.position = Vector3.LerpUnclamped(from, to, t);
            });
        }

        public ITweenHandle Scale(Transform target, Vector3 to, float duration, Ease ease)
        {
            if (target == null) return CompletedHandle();
            Vector3 from = target.localScale;
            return Run(duration, ease, t =>
            {
                if (target == null) return;
                target.localScale = Vector3.LerpUnclamped(from, to, t);
            });
        }

        public ITweenHandle PunchScale(Transform target, float amount, float duration)
        {
            if (target == null) return CompletedHandle();

            // ⚠️ KRİTİK — ÜST ÜSTE BİNEN PUNCH'LAR ÖLÇEĞİ KATLAR.
            // Naif sürüm `baseScale = target.localScale` der. Önceki punch hâlâ sürerken yenisi
            // başlarsa ZATEN büyütülmüş ölçek taban alınır ve her çağrıda ölçek ÇARPIMSAL büyür.
            // Kadeh sayacı gibi bir hamlede birden çok kez değişen hedeflerde ikon ekranı
            // kaplayacak kadar şişer (gerçekten yaşandı: ölçek 1.00 -> 1.88 -> ...).
            // Çözüm iki parçalı:
            //   (1) hedef başına ÖZGÜN taban ölçek sakla; yeni punch öncekini iptal edip
            //       tabanı geri yükle,
            //   (2) iptal edilen tween'in temizliği BİR SONRAKİ karede çalıştığı için,
            //       temizlik yalnız sözlükteki kayıt HÂLÂ KENDİSİNE aitse iş yapsın —
            //       aksi halde eski temizlik yeni kaydı siler ve hata geri gelir.
            if (_punchBase.TryGetValue(target, out PunchState prev))
            {
                prev.Handle?.Kill(false);
                target.localScale = prev.BaseScale;
            }
            Vector3 baseScale = target.localScale;

            ITweenHandle[] self = new ITweenHandle[1];
            ITweenHandle handle = Run(duration, Ease.Linear, t =>
            {
                if (target == null) return;
                float k = Mathf.Sin(t * Mathf.PI) * (1f - t) * amount;
                target.localScale = baseScale * (1f + k);
            }, () =>
            {
                if (target == null) return;
                if (_punchBase.TryGetValue(target, out PunchState cur)
                    && ReferenceEquals(cur.Handle, self[0]))
                {
                    target.localScale = cur.BaseScale;
                    _punchBase.Remove(target);
                }
            });
            self[0] = handle;
            _punchBase[target] = new PunchState { Handle = handle, BaseScale = baseScale };
            return handle;
        }

        public ITweenHandle ShakePosition(Transform target, float amplitude,
                                          float duration, int oscillations)
        {
            if (target == null) return CompletedHandle();
            // PunchScale ile AYNI gerekçe: üst üste binen shake'ler konumu kalıcı kaydırır.
            // `_shakeBase` aynı sahiplik kontrolüyle kullanılır.
            Vector3 basePosition = target.localPosition;
            float waves = Mathf.Max(1, oscillations) * Mathf.PI * 2f;
            return Run(duration, Ease.Linear, t =>
            {
                if (target == null) return;
                float damping = 1f - t;
                float offset = Mathf.Sin(t * waves) * amplitude * damping;
                target.localPosition = basePosition + new Vector3(offset, 0f, 0f);
            }, () =>
            {
                if (target != null) target.localPosition = basePosition;
            });
        }

        public ITweenHandle FadeCanvas(CanvasGroup target, float to, float duration, Ease ease)
        {
            if (target == null) return CompletedHandle();
            float from = target.alpha;
            return Run(duration, ease, t =>
            {
                if (target == null) return;
                target.alpha = Mathf.LerpUnclamped(from, to, t);
            });
        }

        public ITweenHandle FadeSprite(SpriteRenderer target, float to, float duration, Ease ease)
        {
            if (target == null) return CompletedHandle();
            Color from = target.color;
            return Run(duration, ease, t =>
            {
                if (target == null) return;
                Color c = from;
                c.a = Mathf.LerpUnclamped(from.a, to, t);
                target.color = c;
            });
        }

        public ITweenHandle Value(float from, float to, float duration, Ease ease,
                                  Action<float> onUpdate)
        {
            if (onUpdate == null) return CompletedHandle();
            return Run(duration, ease, t => onUpdate(Mathf.LerpUnclamped(from, to, t)));
        }

        public ITweenHandle Delay(float duration)
        {
            return Run(duration, Ease.Linear, null);
        }

        public IEnumerator WaitFor(ITweenHandle handle)
        {
            if (handle == null) yield break;
            while (!handle.IsDone) yield return null;
        }

        public void KillAll()
        {
            for (int i = _active.Count - 1; i >= 0; i--)
            {
                _active[i].Kill(false);
            }
            _active.Clear();
            StopAllCoroutines();
        }

        private void OnDisable()
        {
            KillAll();
        }

        private ITweenHandle CompletedHandle()
        {
            var handle = new Handle();
            handle.Finish();
            return handle;
        }

        private ITweenHandle Run(float duration, Ease ease, Action<float> apply,
                                 Action onFinally = null)
        {
            var handle = new Handle();
            float scaled = duration / Mathf.Max(0.05f, _globalSpeedMultiplier);

            if (scaled <= 0f || !isActiveAndEnabled)
            {
                apply?.Invoke(1f);
                onFinally?.Invoke();
                handle.Finish();
                return handle;
            }

            _active.Add(handle);
            StartCoroutine(RunRoutine(handle, scaled, ease, apply, onFinally));
            return handle;
        }

        private IEnumerator RunRoutine(Handle handle, float duration, Ease ease,
                                       Action<float> apply, Action onFinally)
        {
            float elapsed = 0f;
            while (elapsed < duration && !handle.IsKilled)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                apply?.Invoke(EaseEvaluator.Evaluate(ease, t));
                yield return null;
            }

            if (!handle.IsKilled) apply?.Invoke(1f);
            onFinally?.Invoke();
            _active.Remove(handle);
            handle.Finish();
        }
    }
}
```

#### 20.2.3 `DotweenRunner` — DOTween varsa kullanılan uygulama

`[IMPL]` Bu dosya **tamamen** `#if BLASTGAME_DOTWEEN` bloğu içindedir; define yoksa dosya boş
derlenir ve DOTween olmadan proje sorunsuz derlenir.

```csharp
#if BLASTGAME_DOTWEEN
using System;
using System.Collections;
using DG.Tweening;
using UnityEngine;

namespace BlastGame.Vfx
{
    /// <summary>DOTween tabanlı ITweenRunner uygulaması.
    /// Yalnızca BLASTGAME_DOTWEEN scripting define symbol'ü tanımlıysa derlenir.</summary>
    [DisallowMultipleComponent]
    public sealed class DotweenRunner : MonoBehaviour, ITweenRunner
    {
        private sealed class Handle : ITweenHandle
        {
            private readonly Tween _tween;
            private Action _onComplete;

            public Handle(Tween tween)
            {
                _tween = tween;
                if (_tween == null) { IsDone = true; return; }
                _tween.OnComplete(Finish);
                _tween.OnKill(Finish);
            }

            public bool IsDone { get; private set; }

            public ITweenHandle OnComplete(Action callback)
            {
                if (callback == null) return this;
                if (IsDone) callback.Invoke();
                else _onComplete += callback;
                return this;
            }

            public void Kill(bool complete)
            {
                if (IsDone || _tween == null) return;
                _tween.Kill(complete);
            }

            private void Finish()
            {
                if (IsDone) return;
                IsDone = true;
                Action callback = _onComplete;
                _onComplete = null;
                callback?.Invoke();
            }
        }

        [SerializeField] private float _globalSpeedMultiplier = 1f;

        private void Awake()
        {
            DOTween.Init(recycleAllByDefault: true, useSafeMode: true, LogBehaviour.ErrorsOnly);
            DOTween.SetTweensCapacity(2000, 100);
        }

        public ITweenHandle MoveLocal(Transform target, Vector3 to, float duration, Ease ease)
            => Wrap(target == null ? null
                : target.DOLocalMove(to, Scale(duration)).SetEase(Map(ease)));

        public ITweenHandle MoveWorld(Transform target, Vector3 to, float duration, Ease ease)
            => Wrap(target == null ? null
                : target.DOMove(to, Scale(duration)).SetEase(Map(ease)));

        public ITweenHandle Scale(Transform target, Vector3 to, float duration, Ease ease)
            => Wrap(target == null ? null
                : target.DOScale(to, Scale(duration)).SetEase(Map(ease)));

        public ITweenHandle PunchScale(Transform target, float amount, float duration)
            => Wrap(target == null ? null
                : target.DOPunchScale(Vector3.one * amount, Scale(duration), vibrato: 6, elasticity: 0.6f));

        public ITweenHandle ShakePosition(Transform target, float amplitude,
                                          float duration, int oscillations)
            => Wrap(target == null ? null
                : target.DOShakePosition(Scale(duration), new Vector3(amplitude, 0f, 0f),
                                         vibrato: Mathf.Max(1, oscillations) * 2, randomness: 0f));

        public ITweenHandle FadeCanvas(CanvasGroup target, float to, float duration, Ease ease)
            => Wrap(target == null ? null
                : target.DOFade(to, Scale(duration)).SetEase(Map(ease)));

        public ITweenHandle FadeSprite(SpriteRenderer target, float to, float duration, Ease ease)
            => Wrap(target == null ? null
                : target.DOFade(to, Scale(duration)).SetEase(Map(ease)));

        public ITweenHandle Value(float from, float to, float duration, Ease ease,
                                  Action<float> onUpdate)
            => Wrap(onUpdate == null ? null
                : DOVirtual.Float(from, to, Scale(duration), v => onUpdate(v)).SetEase(Map(ease)));

        public ITweenHandle Delay(float duration)
            => Wrap(DOVirtual.DelayedCall(Scale(duration), null));

        public IEnumerator WaitFor(ITweenHandle handle)
        {
            if (handle == null) yield break;
            while (!handle.IsDone) yield return null;
        }

        public void KillAll() => DOTween.KillAll();

        private float Scale(float duration) => duration / Mathf.Max(0.05f, _globalSpeedMultiplier);

        private static ITweenHandle Wrap(Tween tween) => new Handle(tween);

        private static DG.Tweening.Ease Map(Ease ease)
        {
            switch (ease)
            {
                case BlastGame.Vfx.Ease.InQuad:    return DG.Tweening.Ease.InQuad;
                case BlastGame.Vfx.Ease.OutQuad:   return DG.Tweening.Ease.OutQuad;
                case BlastGame.Vfx.Ease.InOutQuad: return DG.Tweening.Ease.InOutQuad;
                case BlastGame.Vfx.Ease.InCubic:   return DG.Tweening.Ease.InCubic;
                case BlastGame.Vfx.Ease.OutCubic:  return DG.Tweening.Ease.OutCubic;
                case BlastGame.Vfx.Ease.InBack:    return DG.Tweening.Ease.InBack;
                case BlastGame.Vfx.Ease.OutBack:   return DG.Tweening.Ease.OutBack;
                case BlastGame.Vfx.Ease.OutBounce: return DG.Tweening.Ease.OutBounce;
                default:                           return DG.Tweening.Ease.Linear;
            }
        }
    }
}
#endif
```

#### 20.2.4 Fabrika

```csharp
using UnityEngine;

namespace BlastGame.Vfx
{
    /// <summary>Tween motoru seçimi tek noktada yapılır.
    /// BLASTGAME_DOTWEEN tanımlıysa DOTween, değilse saf coroutine motoru döner.</summary>
    public static class TweenRunnerFactory
    {
        public static ITweenRunner Create(GameObject host)
        {
            if (host == null) throw new System.ArgumentNullException(nameof(host));
#if BLASTGAME_DOTWEEN
            return host.AddComponent<DotweenRunner>();
#else
            return host.AddComponent<CoroutineTweenRunner>();
#endif
        }
    }
}
```

`[IMPL]` `GameManager.Awake()` içinde bir kez oluşturulur ve `LevelSession`,
`LevelSession`, `BoardView`, `VfxService` ve tüm UI view'ları `Initialize(...)` ile alır. **Hiçbir sınıf
`FindObjectOfType` ile tween runner aramaz.**

---

### 20.3 `AnimationConfig` ScriptableObject — tam alan listesi

```csharp
using UnityEngine;

namespace BlastGame.Config
{
    /// <summary>Bölüm 20.1 tablosundaki TÜM süre/parametre değerlerinin tek kaynağı.
    /// Kodda hiçbir yerde çıplak süre sabiti (magic number) bulunmaz.</summary>
    [CreateAssetMenu(menuName = "BlastGame/Animation Config", fileName = "AnimationConfig")]
    public sealed class AnimationConfig : ScriptableObject
    {
        [Header("Global")]
        [Range(0.25f, 3f)] public float GlobalSpeedMultiplier = 1f;

        [Header("A1-A2 Level Intro")]
        public float IntroDropDuration = 0.42f;
        public float IntroRowStagger = 0.035f;
        public float IntroDropHeightInCells = 12f;
        public float IntroBoardFadeDuration = 0.25f;

        [Header("A3-A4 Cube Blast")]
        public float CubeBlastShrinkDuration = 0.16f;
        public float CubeBlastParticleLifetime = 0.55f;
        public int   CubeBlastParticleCount = 6;

        [Header("A5 Gather To Tapped Cell")]      // Bölüm 13.4
        public float GatherBaseDuration = 0.30f;
        public float GatherPerCellDelay = 0.010f;
        public float GatherMaxExtraDuration = 0.08f;
        public float GatherEndScale = 0.55f;

        [Header("A6 Special Item Spawn")]         // Bölüm 13.4
        public float SpecialSpawnDuration = 0.28f;
        public float SpecialSpawnOvershoot = 1.35f;

        [Header("A7-A10 Rocket")]
        public float RocketSplitDuration = 0.10f;
        public float RocketSplitOffsetInCells = 0.35f;
        public float RocketSpeedCellsPerSecond = 22f;
        public float RocketTrailParticleLifetime = 0.40f;
        public float RocketTrailEmissionRate = 60f;
        public float RocketPartFadeOutDuration = 0.12f;
        public float RocketOvertravelInCells = 1.0f;

        [Header("A11-A14 TNT & Shake")]
        public float TntExplodeDuration = 0.45f;
        public int   TntParticleCount = 24;
        public float TntShockwaveDuration = 0.30f;
        public float TntShockwaveStartScale = 0.2f;
        public float TntShockwaveEndScaleInCells = 5.2f;
        public float ScreenShakeSmallDuration = 0.18f;
        public float ScreenShakeSmallAmplitude = 0.06f;
        public float ScreenShakeLargeDuration = 0.30f;
        public float ScreenShakeLargeAmplitude = 0.14f;

        [Header("A15-A19 Combo")]                 // Bölüm 14.5
        public float ComboGatherBaseDuration = 0.32f;
        public float ComboGatherMaxExtraDuration = 0.10f;
        public float ComboGatherStagger = 0.030f;
        public float ComboGatherEndScale = 1.15f;
        public float ComboGatherSpinDegPerSec = 540f;
        public float ComboChargeUpDuration = 0.14f;
        public float ComboChargeUpScale = 1.45f;
        public float ComboTntTntDuration = 0.55f;
        public float ComboTntTntScaleMultiplier = 1.4f;
        public float ComboRocketStagger = 0.03f;

        [Header("Zincir (Bölüm 15.7)")]
        public float ChainStepDelay = 0.06f;      // 0 -> tüm zincir aynı karede

        [Header("A20-A23 Gravity & Spawn")]       // Bölüm 12.4 — kodla entegre ivme
        public float FallGravity = 38f;           // birim/sn^2
        public float FallInitialSpeed = 1.5f;     // birim/sn
        public float FallMaxSpeed = 22f;          // birim/sn
        public float FallStaggerPerCell = 0.028f; // sütun içi dalga gecikmesi
        public float SpawnStaggerPerCell = 0.035f;
        public float SpawnHeightInCells = 1.5f;
        public float LandSquashDuration = 0.05f;
        public float LandSquashRecoverDuration = 0.09f;
        public float LandSquashX = 1.10f;
        public float LandSquashY = 0.88f;

        [Header("A24-A26 Vase & Stone")]
        public float VaseDamageShakeDuration = 0.22f;
        public float VaseDamageShakeAmplitudeInCells = 0.08f;
        public int   VaseDamageShakeOscillations = 3;
        public float VaseBreakShrinkDuration = 0.14f;
        public float VaseBreakParticleLifetime = 0.60f;
        public int   VaseBreakParticleCount = 9;
        public float StoneBreakShrinkDuration = 0.12f;
        public float StoneBreakParticleLifetime = 0.55f;
        public int   StoneBreakParticleCount = 8;

        [Header("A27-A30 Chalice Box")]
        public float ChaliceDoorHitShakeDuration = 0.18f;
        public float ChaliceDoorHitAmplitudeInCells = 0.06f;
        public float ChaliceDoorBreakFadeDuration = 0.20f;
        public float ChaliceDoorParticleLifetime = 0.70f;
        public int   ChaliceDoorParticleCount = 10;
        public float ChalicePopDuration = 0.22f;
        public float ChalicePopStagger = 0.05f;
        public float ChalicePopRiseInCells = 0.15f;
        public float ChaliceBoxCompleteShrinkDuration = 0.16f;
        public float ChaliceBoxCompleteParticleLifetime = 0.80f;
        public int   ChaliceBoxCompleteParticleCount = 12;

        [Header("A31-A35 HUD & Hint")]
        public float GoalPunchDuration = 0.22f;
        public float GoalPunchAmount = 0.28f;
        public float GoalCheckDuration = 0.30f;
        public float MovePunchDuration = 0.20f;
        public float MovePunchAmount = 0.22f;
        public float HintSwapDuration = 0.14f;
        public float HintSwapOvershoot = 1.08f;
        public float InvalidTapShakeDuration = 0.18f;
        public float InvalidTapShakeAngle = 6f;
        public int   InvalidTapShakeOscillations = 2;

        [Header("A36-A42 Win Celebration")]
        public float CelebrationDimDuration = 0.30f;
        [Range(0f, 1f)] public float CelebrationDimAlpha = 0.78f;
        public float CelebrationStarGrowDuration = 0.55f;
        public float CelebrationStarSettleDuration = 0.35f;
        public float CelebrationStarSettleAmount = 0.06f;
        public int   CelebrationStarParticleCount = 60;
        public float CelebrationStarParticleLifetime = 1.60f;
        public float CelebrationTitleDuration = 0.35f;
        public float CelebrationTapHintFadeDuration = 0.25f;
        public float CelebrationTapHintPulseDuration = 0.70f;
        public float CelebrationExitFadeDuration = 0.28f;

        [Header("A43-A46 Popup & Buttons")]
        public float PopupFadeDuration = 0.22f;
        public float PopupOpenDuration = 0.30f;
        public float PopupOpenStartScale = 0.72f;
        public float PopupCloseDuration = 0.20f;
        public float PopupCloseEndScale = 0.80f;
        public float ButtonPressDownDuration = 0.06f;
        public float ButtonPressUpDuration = 0.10f;
        public float ButtonPressScale = 0.94f;
        public float LevelButtonIdleDuration = 2.40f;
        public float LevelButtonIdleScale = 1.035f;
    }
}
```

`[IMPL]` **Bu sınıf projedeki TEK `AnimationConfig` tanımıdır.** Bölüm 12, 13, 14, 15, 18, 19 ve 20
yalnızca bu alanları okur; hiçbir bölüm kendi `AnimationConfig`'ini tanımlamaz ve kodda çıplak
süre sabiti (magic number) bulunmaz. Alan adları **PascalCase**'tir.

`[IMPL]` `AnimationConfig.asset` → `Assets/_Project/Settings/AnimationConfig.asset`.    }
}
```

`[IMPL]` `AnimationConfig.asset` → `Assets/_Project/Settings/AnimationConfig.asset`.
`GameManager` bunu `[SerializeField]` ile tutar ve tüm sistemlere `Initialize()` üzerinden geçirir.

---

### 20.4 Physics ve Animator yasağı — uygulama kuralları

`[SPEC]` "Fall mechanics and animations should be implemented by coding, not Physics or Unity
animations."

`[IMPL]` Zorunlu kurallar:
1. Projede **hiçbir** `Rigidbody`, `Rigidbody2D`, `Collider`, `Collider2D`, `Animator`,
   `Animation` bileşeni bulunmaz. Girdi için `Collider2D` de kullanılmaz —
   `InputRouter`, ekran koordinatını `BoardCoordinateMapper.WorldToGrid()` ile **matematiksel
   olarak** hücreye çevirir (Bölüm 11/15). `Physics2D.Raycast` YOK.
2. `ParticleSystem` kullanılır, ancak `Collision` ve `Triggers` modülleri kapalıdır;
   `Simulation Space = World`, `Gravity Modifier` **partikül görselliği için** kullanılabilir
   (bu Unity Physics değil, partikül simülasyonudur ve item hareketini etkilemez).
3. `A20 FallDrop` ivmesi el yazımı bir eğridir; `Rigidbody2D.gravityScale` DEĞİLDİR.
   **TEK DOĞRU KAYNAK — `FallAnimator`.** Düşüş kodunun tamamı **Bölüm 12.4'tedir**
   (`Vfx/FallAnimator.cs`): `v += FallGravity * dt; v = min(v, FallMaxSpeed); y -= v * dt;`
   Burada ikinci bir düşüş yardımcısı (`FallMotion` vb.) **tanımlanmaz**.

4. Kabul testi (Bölüm 22): Editor'de `Edit → Find` yerine şu komut çalıştırılır ve **hiç sonuç
   dönmemelidir**:
   `grep -rn "Rigidbody\|Collider\|Animator\|AnimationClip\|Physics2D\|Physics\." Assets/_Project/Scripts`
   (`ParticleSystem` ve `ParticleSystemRenderer` hariç tutulur.)

---

### 20.5 ParticleSystem ayarları (somut değerlerle)

`[IMPL]` Ortak kurallar:
- **Materyal:** `Sprites-Default` (built-in renderer, `Particles/Standard Unlit` DEĞİL) —
  `[SPEC]` "with Unity's built-in renderer".
  Additive olması gereken setlerde `Particles/Standard Unlit` + `Rendering Mode = Additive`
  yerine, `Legacy Shaders/Particles/Additive` kullanılır (built-in ile uyumlu).
- `Renderer → Render Mode = Billboard`, `Sort Mode = By Distance` kapalı,
  `Sorting Layer = Default` (projede ek sorting layer AÇILMAZ),
  `Order in Layer = SortingOffsets.Vfx` = **1000** (Bölüm 7.6) — tüm VFX board'un üstünde çizilir.
- `Main → Play On Awake = false`, `Looping = false`, `Simulation Space = World`,
  `Scaling Mode = Local`, `Max Particles` = burst sayısının 2 katı.
- `Emission → Rate over Time = 0`, yalnızca `Bursts` kullanılır (istisna: roket izi).
- `Collision` ve `Triggers` modülleri **kapalı** (Physics yasağı).
- **Çok sprite'lı setlerde her kare görünmelidir.** Aşağıdaki tabloda `Texture Sheet (Sprites,
  N kare, Start Frame Random)` yazan satırların amacı budur: her partikül, setten **rastgele bir
  kare** göstermeli.

  `[IMPL]` **Uygulanan yöntem: sprite başına bir `ParticleBurst`.** Setteki PNG'ler ayrı ayrı
  dosyalar ve **farklı boyutlarda** olduğu için gerçek bir Texture Sheet atlası üretmek gerekirdi
  (`SpriteAtlas` + kare ızgarası). Bunun yerine `VfxService.PlayBurst(Sprite[], world, count)`,
  `count` partikülü setteki tüm sprite'lara olabildiğince eşit böler ve **her sprite için havuzdan
  ayrı bir `ParticleBurst`** alır. Görsel sonuç aynıdır, atlas gerekmez.
  Dağılım: `share_i = count / N + (i < count % N ? 1 : 0)` → toplam tam olarak `count`.
  Örnek: TNT `24` → `12` halka + `12` flaş; taş `8` → `3+3+2`; kadeh kapısı `10` → her karede `1`.

  > ⚠️ `ParticleBurst.Play` **tek bir `Sprite`** alır, dizi almaz. Bu bilinçlidir: dizi alsaydı
  > "yalnızca `sprites[0]`'ı kullan" hatasına geri dönmek kolay olurdu. Bu hata gerçekten
  > üretildi — TNT patlaması 24 adet aynı **şok dalgası halkasına** dönüşmüş, patlama flaşı
  > (`particle_tnt_02.png`) hiç görünmemişti; vazo 3 parçadan 1'ini, taş 3'ten 1'ini, kadeh
  > kutusu kapısı 10'dan 1'ini kullanıyordu.

| Set | Sprite(ler) | Materyal | Burst | Start Lifetime | Start Speed | Start Size | Gravity Mod. | Ek modüller |
|---|---|---|---|---|---|---|---|---|
| `CubeBlast_{Color}` | `Cubes/Particles/particle_{color}.png` (1) | `Sprites-Default` | 6 partikül, t=0 | 0.45–0.60 | 2.2–4.0 | 0.32–0.48 hücre | 3.5 | `Shape = Circle` r=0.15, `Rotation over Lifetime` ±180°/s, `Size over Lifetime` 1→0.25 |
| `RocketTrail_Smoke` | `SpecialItems/Rocket/Particles/particle_smoke.png` | `Sprites-Default` | — (Rate over Time = 60) | 0.35–0.45 | 0.2–0.6 | 0.45–0.65 hücre | 0 | `Color over Lifetime` alfa 0.7→0, `Size over Lifetime` 0.6→1.3 |
| `RocketTrail_Star` | `SpecialItems/Rocket/Particles/particle_star.png` | `Legacy/Particles/Additive` | Rate over Time = 45 | 0.30–0.40 | 0.8–2.0 | 0.20–0.34 hücre | 0 | `Shape = Cone` angle 25°, `Color over Lifetime` alfa 1→0 |
| `TntExplosion` | `SpecialItems/TNT/Particles/particle_tnt_01.png`, `particle_tnt_02.png` (2) | `Sprites-Default` | 24 partikül, t=0 | 0.40–0.55 | 5.0–9.0 | 0.55–0.95 hücre | 2.0 | `Shape = Sphere` r=0.25, `Texture Sheet (Sprites, 2 kare, Start Frame Random)`, `Rotation over Lifetime` ±240°/s |
| `TntShockwave` | `Celebration/Particles/additive_particle_star.png` | `Legacy/Particles/Additive` | 1 partikül, t=0 | 0.30 | 0 | 0.4 → 5.2 hücre (`Size over Lifetime`) | 0 | `Color over Lifetime` alfa 0.85→0 |
| `VaseBreak` | `Obstacles/Vase/Particles/particle_vase_01/02/03.png` (3) | `Sprites-Default` | 9 partikül, t=0 | 0.50–0.65 | 3.0–5.5 | 0.40–0.62 hücre | 4.5 | `Texture Sheet (Sprites, 3 kare, Start Frame Random)`, `Rotation over Lifetime` ±200°/s |
| `StoneBreak` | `Obstacles/Stone/Particles/particle_stone_01/02/03.png` (3) | `Sprites-Default` | 8 partikül, t=0 | 0.45–0.60 | 2.8–5.0 | 0.35–0.55 hücre | 5.0 | `Texture Sheet (Sprites, 3 kare, Start Frame Random)`, `Rotation over Lifetime` ±180°/s |
| `ChaliceDoorBreak` | `ChaliceBox/Particles/DoorParticles/chalice_box_door_particle_01..10.png` (10) | `Sprites-Default` | 10 partikül, t=0 | 0.55–0.75 | 3.0–6.0 | 0.35–0.60 hücre | 4.0 | `Texture Sheet (Sprites, 10 kare, Start Frame Random)`, `Shape = Box` (kapı alanı 2x2 hücre) |
| `ChaliceBoxComplete` | `ChaliceBox/Particles/BaseParticles/chalice_box_particle_01..05.png` (5) | `Sprites-Default` | 12 partikül, t=0 | 0.60–0.85 | 3.5–7.0 | 0.45–0.75 hücre | 4.0 | `Texture Sheet (Sprites, 5 kare, Start Frame Random)`, `Shape = Box` 2x2 hücre |
| `CelebrationStarBurst` | `UI/Gameplay/Celebration/Particles/additive_particle_star.png` | `Legacy/Particles/Additive` | 60 partikül, t=0 + 20 partikül, t=0.25 | 1.2–1.6 | 3.0–8.0 | 0.10–0.35 (ekran birimi) | 0.8 | `Shape = Circle` r=0.4, `Color over Lifetime` alfa 1→0, `Size over Lifetime` 1→0.2, `Rotation over Lifetime` ±90°/s |

`[IMG]` `CelebrationStarBurst` ayarlarının kaynağı `p1_win_celebration.png`: büyük yıldızın
etrafında ~50–70 küçük yıldız, farklı boyut ve dönüşlerde, additive parlamayla dağılmış durumda.
`[IMG]` `RocketTrail_Star` yoğunluğunun kaynağı `p3_tnt_rocket_combo.png`: roket izleri boyunca
yoğun altın yıldız kümesi ve iz sonunda siyaha dönmüş hücreler.

`[IMPL]` **Canvas üstü partiküller** (`CelebrationStarBurst`): `ParticleSystem` bir Screen Space -
**Overlay** canvas'ında **asla** çizilmez. `PopupCanvas` ve `HudCanvas` bu yüzden Screen Space -
Camera'dır (Bölüm 19.2'deki tablo ve gerekçesi); partikül sistemi `StarRoot`'un çocuğudur ve
`ParticleSystemRenderer.sortingOrder = 6010` ile `PopupCanvas`'ın (`6000`) üstünde çizilir.

> ### ⚠️ PARTİKÜLLERİ SESSİZCE ÖLDÜREN ÜÇ TUZAK
> Üçü de bu projede gerçekten yaşandı; üçünde de Console'da hata görünmez ya da hata tek satırdır,
> ama **hiçbir partikül görünmez**.
>
> **1. Prefab'a atanan materyal bir ASSET olmalıdır.**
> `renderer.sharedMaterial = new Material(shader)` ile üretilen materyal diskte bir asset
> **değildir**; `PrefabUtility.SaveAsPrefabAsset` sırasında referans sessizce `NULL`'a düşer
> (`m_Materials: - {fileID: 0}`) ve materyalsiz partikül sistemi hiçbir şey çizmez.
> Materyaller `AssetDatabase.CreateAsset` ile `Assets/_Project/Settings/Materials/` altına
> yazılmalıdır (`BlastGameSetup.EnsureParticleMaterial`). **Sahnelerde** durum farklıdır — sahne
> dosyası materyali gömer — ama **prefab'lar gömmez**.
>
> **2. `EmissionModule.SetBurst(0, ...)` boş bir burst dizisinde patlar.**
> Prefabda hiç burst tanımlı değilse (`m_BurstCount: 0`) bu çağrı `IndexOutOfRangeException`
> atar ve `Play()` hiç partikül yaymaz. Daima **`SetBursts(new[]{ ... })`** kullan — dizinin
> tamamını yazdığı için prefabın başlangıç burst sayısından bağımsızdır.
>
> **3. Bir Canvas'ın altındaki partikül sisteminde `ScalingMode` `Shape` olmalıdır.**
> Screen Space - Camera canvas'ının `localScale`'i ~`0.01`'dir. Varsayılan `Local` modda partikül
> **boyu ve hızı** bu ölçekle çarpılır ve partiküller gözle görülemez hale gelir.
> `main.scalingMode = ParticleSystemScalingMode.Shape` ile boyut/hız **dünya biriminde** kalır.
>
> Ayrıca `RocketTrailVfx` yalnızca `Play()`/`Stop()` çağırır; burst **kullanmaz**. İz sistemlerinin
> `rateOverTime` değeri (duman `60`, yıldız `45`) ve materyal dokusu **prefab üretiminde**
> ayarlanmalıdır, aksi halde roket izi de görünmez.

---

### 20.6 Object pooling

`[IMPL]` `Core/ObjectPool.cs` (ARCH_CONTRACT) tüm sık üretilen görselleri havuzlar:

| Havuz | Ön yükleme | Büyüme |
|---|---|---|
| Küp `GridItem` | `10 * 10 + 20 = 120` | 16'şar |
| Roket parçası | 24 (TNT-Rocket combo'da 12 gerekir, 2× pay) | 8'er |
| `CubeBlast_{Color}` (4 renk) | renk başına 12 | 4'er |
| `StoneBreak` / `VaseBreak` | 10 / 8 | 4'er |
| `ChaliceDoorBreak` / `ChaliceBoxComplete` | 4 / 4 | 2'şer |
| `TntExplosion` / `TntShockwave` | 6 / 6 | 2'şer |
| `Chalice` görseli | 40 (4 kutu × 10 kadeh) | 10'ar |

`[IMPL]` Kurallar:
- Havuzdan alınan `ParticleSystem`, `Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear)`
  ile temizlenir, sonra `Play()` edilir.
- Geri iade `ParticleSystem.main.duration + maxLifetime` süresi sonunda **coroutine ile**
  (`WaitForSeconds` yeniden kullanılan bir örnekle) yapılır; `Invoke`/`Destroy` kullanılmaz.
- Havuzlar `VfxService.OnDestroy()` içinde boşaltılır; sahne değişiminde sızıntı olmaz.
- `Update()` içinde **LINQ yok**, **`GetComponent` yok** (referanslar prefab üzerinde
  `[SerializeField]` ile önceden bağlanır).

---

### 20.7 `VfxService` ve yardımcıları — tam kod

`[IMPL]` **Tasarım kuralı:** Oyun mantığı (Bölüm 8–18) VFX'e **bağımlı değildir**. Tüm çağrılar
`VfxService.InstanceOrNull?.X(...)` biçimindedir; sahnede `VfxService` yoksa oyun kuralları
harfiyen aynı çalışır, yalnızca efektler görünmez. Bu, `[SPEC]` "Try to make nice animations as best
as you can." maddesinin `[FREE]` alanını kural katmanından ayırır.

`[IMPL]` `VfxService` `MonoSingleton<VfxService>`'tür (`Persistent => false`): `LevelScene`'deki
`VfxRoot` nesnesine (Bölüm 7.1) bağlıdır ve sahne kapanınca yok olur.

#### 20.7.1 `ParticleBurst` — havuzlanabilir tek atımlık partikül

```csharp
// Assets/_Project/Scripts/Vfx/ParticleBurst.cs
using System.Collections;
using UnityEngine;

namespace BlastGame.Vfx
{
    /// <summary>
    /// Tek atımlık partikül patlaması. Havuzdan alınır, oynatılır, ömrü bitince havuza döner.
    /// Ayarlar Bölüm 20.5 tablosundan gelir; burada yalnızca sprite ve burst sayısı değişir.
    /// </summary>
    [RequireComponent(typeof(ParticleSystem))]
    public sealed class ParticleBurst : MonoBehaviour
    {
        [SerializeField] private ParticleSystem _system;
        [SerializeField] private ParticleSystemRenderer _renderer;

        private ObjectPool<ParticleBurst> _pool;

        private void Reset()
        {
            _system = GetComponent<ParticleSystem>();
            _renderer = GetComponent<ParticleSystemRenderer>();
        }

        public void Bind(ObjectPool<ParticleBurst> pool) => _pool = pool;

        /// <summary>
        /// TEK bir sprite ile `count` partikül yayınlar. Çok sprite'lı setler
        /// (TNT 2, vazo 3, taş 3, kadeh kapısı 10 ...) `VfxService.PlayBurst` tarafından
        /// sprite başına bir `ParticleBurst`'e bölünür — böylece setin her karesi görünür
        /// (Bölüm 20.5). Bu metot bilinçli olarak dizi DEĞİL tek sprite alır.
        /// </summary>
        public void Play(Sprite sprite, Vector3 worldPosition, int count, int sortingOrder)
        {
            transform.position = worldPosition;

            if (sprite != null)
                _renderer.material.mainTexture = sprite.texture;

            _renderer.sortingLayerName = "Default";
            _renderer.sortingOrder = sortingOrder;

            // Havuzdan gelen sistemi TEMİZLE, sonra oynat (Bölüm 20.6).
            _system.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            // [IMPL] `SetBurst(0, ...)` KULLANILMAZ: prefabın emission modülünde hiç burst
            // tanımlı değilse (`burstCount == 0`) IndexOutOfRangeException atar ve partikül
            // HİÇ oynatılmaz. `SetBursts(...)` diziyi baştan yazar, her zaman güvenlidir.
            ParticleSystem.EmissionModule emission = _system.emission;
            emission.enabled = true;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)count) });

            _system.Play();
            StartCoroutine(ReturnWhenDone());
        }

        private IEnumerator ReturnWhenDone()
        {
            ParticleSystem.MainModule main = _system.main;
            float life = main.duration + main.startLifetime.constantMax;
            yield return new WaitForSeconds(life);
            _pool?.Return(this);
        }
    }
}
```

#### 20.7.2 `RocketTrailVfx` — uçan roket parçası ve izi

`[SPEC]` "Rockets split into 2 parts which move in opposite directions, damaging cells one by one
as they pass over them."

`[IMPL]` **Kritik ayrım:** Hasar `ExplosionResolver`'ın `CellHit.Delay` zamanlamasıyla verilir
(Bölüm 15). `RocketTrailVfx` **hiç hasar vermez**; yalnızca parçayı aynı hızda uçurur ki görüntü
ile kural birbirini tutsun. Hız her ikisinde de `AnimationConfig.RocketSpeedCellsPerSecond`'tur.

```csharp
// Assets/_Project/Scripts/Vfx/RocketTrailVfx.cs
using System.Collections;
using BlastGame.Config;
using UnityEngine;

namespace BlastGame.Vfx
{
    /// <summary>Tek bir roket YARISI: sabit hızla uçar, iz bırakır, board'u terk edince kaybolur.</summary>
    public sealed class RocketTrailVfx : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer _renderer;
        [SerializeField] private ParticleSystem _smoke;   // particle_smoke.png
        [SerializeField] private ParticleSystem _stars;   // particle_star.png (additive)

        private ObjectPool<RocketTrailVfx> _pool;

        public void Bind(ObjectPool<RocketTrailVfx> pool) => _pool = pool;

        /// <summary>`direction` birim vektördür: (±1,0) veya (0,±1). Çapraz YOKTUR.</summary>
        public IEnumerator Fly(Sprite partSprite, Vector3 from, Vector3 direction,
                               float distanceInUnits, int sortingOrder, AnimationConfig config)
        {
            _renderer.sprite = partSprite;
            _renderer.sortingOrder = sortingOrder;
            _renderer.color = Color.white;
            transform.position = from;
            transform.right = direction;              // parça uçuş yönüne bakar

            _smoke.Play();
            _stars.Play();

            float speed = config.RocketSpeedCellsPerSecond * BoardCoordinateMapperCellSize;
            float travelled = 0f;

            // [SPEC] "move in opposite directions" — yön sabittir, hız sabittir.
            while (travelled < distanceInUnits)
            {
                float step = speed * Time.deltaTime;
                travelled += step;
                transform.position += direction * step;
                yield return null;
            }

            _smoke.Stop();
            _stars.Stop();

            // A10: board kenarını geçtikten sonra sönerek kaybolur.
            float fade = config.RocketPartFadeOutDuration;
            for (float e = 0f; e < fade; e += Time.deltaTime)
            {
                Color c = _renderer.color;
                c.a = 1f - Mathf.Clamp01(e / fade);
                _renderer.color = c;
                yield return null;
            }

            _pool?.Return(this);
        }

        /// <summary>Hücre adımı 1 dünya birimidir (Bölüm 7.3).</summary>
        private const float BoardCoordinateMapperCellSize = 1f;
    }
}
```

#### 20.7.3 `ScreenShake` — kamera sarsıntısı

```csharp
// Assets/_Project/Scripts/Vfx/ScreenShake.cs
using System.Collections;
using UnityEngine;

namespace BlastGame.Vfx
{
    /// <summary>
    /// Kamerayı sönümlü sinüsle sarsar. Physics YOK, Animator YOK — tamamen kod
    /// (`[SPEC]` "should be implemented by coding, not Physics or Unity animations").
    /// </summary>
    public sealed class ScreenShake : MonoBehaviour
    {
        [SerializeField] private Transform _cameraTransform;

        private Coroutine _running;
        private Vector3 _restPosition;

        private void Awake() => _restPosition = _cameraTransform.localPosition;

        public void Play(float amplitude, float duration)
        {
            if (_running != null) StopCoroutine(_running);
            _running = StartCoroutine(ShakeRoutine(amplitude, duration));
        }

        private IEnumerator ShakeRoutine(float amplitude, float duration)
        {
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float k = 1f - Mathf.Clamp01(elapsed / duration);   // sönüm
                float a = amplitude * k * k;
                _cameraTransform.localPosition = _restPosition + new Vector3(
                    Mathf.Sin(elapsed * 62f) * a,
                    Mathf.Sin(elapsed * 51f) * a,
                    0f);
                yield return null;
            }
            _cameraTransform.localPosition = _restPosition;
            _running = null;
        }
    }
}
```

#### 20.7.4 `VfxService` — tek giriş noktası

```csharp
// Assets/_Project/Scripts/Vfx/VfxService.cs
using System.Collections;
using System.Collections.Generic;
using BlastGame.Board;
using BlastGame.Config;
using BlastGame.Core;
using BlastGame.Gameplay;
using BlastGame.Items;
using UnityEngine;

namespace BlastGame.Vfx
{
    /// <summary>
    /// TÜM görsel efekt taleplerinin tek giriş noktası. Oyun kuralları bu sınıfa bağımlı DEĞİLDİR:
    /// her çağrı `InstanceOrNull?.` ile yapılır, servis yoksa kural aynen işler.
    /// </summary>
    public sealed class VfxService : MonoSingleton<VfxService>
    {
        [Header("Havuz prefabları")]
        [SerializeField] private ParticleBurst  _burstPrefab;
        [SerializeField] private RocketTrailVfx _rocketPartPrefab;
        [SerializeField] private ScreenShake    _screenShake;

        [Header("Config")]
        [SerializeField] private ItemSpriteLibrary _sprites;
        [SerializeField] private AnimationConfig   _config;

        private ObjectPool<ParticleBurst>  _burstPool;
        private ObjectPool<RocketTrailVfx> _rocketPartPool;
        private BoardCoordinateMapper _mapper;

        protected override bool Persistent => false;

        /// <summary>
        /// `Instance` ile aynı değeri döner; adı, çağıranın servisin YOKLUĞUNU tolere ettiğini
        /// belgeler. Kural katmanı her zaman bunu kullanır: `VfxService.InstanceOrNull?.X()`.
        /// </summary>
        public static VfxService InstanceOrNull => Instance;

        public void Initialize(BoardCoordinateMapper mapper)
        {
            _mapper = mapper;
            _burstPool      = new ObjectPool<ParticleBurst>(_burstPrefab, transform, 40);
            _rocketPartPool = new ObjectPool<RocketTrailVfx>(_rocketPartPrefab, transform, 24);
        }

        // ------------------------------------------------------------------ KÜP
        /// <summary>[SPEC] küp grubu patlaması — renk başına partikül seti.</summary>
        public void SpawnCubeBurst(CubeColor color, Vector3 world)
            => PlayBurst(new[] { _sprites.CubeParticle(color) }, world, _config.CubeBlastParticleCount);

        // ------------------------------------------------------------------ ENGELLER
        /// <summary>[SPEC] Vase: "Can be cleared with two damages." — 1. hasarda yalnız sarsıntı.</summary>
        public void PlayVaseHit(Vector3 world, int remainingHealth)
            => StartCoroutine(ShakeAt(world, _config.VaseDamageShakeAmplitudeInCells,
                                            _config.VaseDamageShakeDuration));

        public void PlayVaseBreak(Vector3 world)
            => PlayBurst(_sprites.VaseParticles, world, _config.VaseBreakParticleCount);

        public void PlayStoneBreak(Vector3 world)
            => PlayBurst(_sprites.StoneParticles, world, _config.StoneBreakParticleCount);

        /// <summary>[SPEC] "Each point of damage collects 1 chalice." — rafa düşen kadeh parıltısı.</summary>
        public void PlayChaliceCollect(Vector3 world)
            => PlayBurst(new[] { _sprites.RocketStarParticle }, world, 4);

        // ------------------------------------------------------------------ ÖZEL ITEM
        public void PlaySpecialSpawnFlash(Vector3 world)
            => PlayBurst(new[] { _sprites.CelebrationStarParticle }, world, 8);

        public void PlayTntFlash(Vector3 world)
            => PlayBurst(_sprites.TntParticles, world, _config.TntParticleCount);

        public void PlayComboCharge(Vector3 world, ComboType type)
        {
            int count = type == ComboType.TntTnt ? 24 : 16;
            PlayBurst(new[] { _sprites.CelebrationStarParticle }, world, count);
        }

        // ------------------------------------------------------------------ PATLAMA
        /// <summary>
        /// Bir `ExplosionShape`'in TÜM görselini üretir: roket hatları için uçan parçalar,
        /// TNT alanları için partikül + şok dalgası, ve tipe göre kamera sarsıntısı.
        /// Hasar VERMEZ — hasar `ExplosionResolver`/`BlastResolver` işidir (Bölüm 15-16).
        /// </summary>
        public void PlayExplosion(ExplosionShape shape)
        {
            if (_mapper == null) return;

            // 1) Roket hatları -> uçan parçalar (A7-A10, A17, A19)
            for (int i = 0; i < shape.Beams.Count; i++)
                SpawnBeamParts(shape.Beams[i]);

            // 2) TNT alanları -> merkez partikülü (A11)
            if (shape.Visual == ExplosionVisual.SingleTnt ||
                shape.Visual == ExplosionVisual.TntTntCombo ||
                shape.Visual == ExplosionVisual.TntRocketCombo)
            {
                PlayBurst(_sprites.TntParticles, _mapper.CellToWorld(shape.Center),
                          _config.TntParticleCount);
            }

            // 3) Kamera sarsıntısı: tekil patlama küçük, combo büyük (A13/A14)
            bool large = shape.Visual != ExplosionVisual.SingleRocket
                      && shape.Visual != ExplosionVisual.SingleTnt;
            _screenShake?.Play(
                large ? _config.ScreenShakeLargeAmplitude : _config.ScreenShakeSmallAmplitude,
                large ? _config.ScreenShakeLargeDuration  : _config.ScreenShakeSmallDuration);
        }

        /// <summary>Bir roket hattı = zıt yönlere giden 2 parça. [SPEC] "split into 2 parts".</summary>
        private void SpawnBeamParts(RocketBeam beam)
        {
            Vector3 origin = _mapper.CellToWorld(beam.Origin);
            int order = SortingOffsets.Vfx;

            if (beam.Orientation == RocketOrientation.Horizontal)
            {
                StartCoroutine(FlyPart(_sprites.RocketPartLeft,  origin, Vector3.left,  order));
                StartCoroutine(FlyPart(_sprites.RocketPartRight, origin, Vector3.right, order));
            }
            else
            {
                StartCoroutine(FlyPart(_sprites.RocketPartBottom, origin, Vector3.down, order));
                StartCoroutine(FlyPart(_sprites.RocketPartTop,    origin, Vector3.up,   order));
            }
        }

        private IEnumerator FlyPart(Sprite sprite, Vector3 origin, Vector3 dir, int order)
        {
            RocketTrailVfx part = _rocketPartPool.Rent();
            part.Bind(_rocketPartPool);
            // Parça board'u tamamen geçer + [IMPL] 1 hücre taşar (RocketOvertravelInCells).
            float distance = _mapper.MaxSpanInUnits + _config.RocketOvertravelInCells;
            yield return part.Fly(sprite, origin, dir, distance, order, _config);
        }

        // ------------------------------------------------------------------ ORTAK
        /// <summary>Havuzdan bir `ParticleBurst` alır, oynatır; ömrü bitince kendi geri döner.</summary>
        public void PlayBurst(Sprite[] sprites, Vector3 world, int count)
        {
            if (sprites == null || sprites.Length == 0) return;
            ParticleBurst burst = _burstPool.Rent();
            burst.Bind(_burstPool);
            burst.Play(sprites, world, count, SortingOffsets.Vfx);
        }

        private IEnumerator ShakeAt(Vector3 world, float amplitude, float duration)
        {
            _screenShake?.Play(amplitude, duration);
            yield break;
        }
    }
}
```

`[IMPL]` `VfxService.Initialize(mapper)` çağrısı `LevelSession` kompozisyon kökündedir (Bölüm 7.11
adım 5). `BoardCoordinateMapper.MaxSpanInUnits` = `Mathf.Max(width, height) * CellSize` — roket
parçasının board'u kesin olarak terk etmesi için gereken en büyük mesafedir.

`[IMPL]` **Havuz sözleşmesi:** `ObjectPool<T>(T prefab, Transform root, int prewarmCount = 0)` ve
`Rent(Transform parent = null)` / `Return(T)` / `Clear()` (Bölüm 4.7, `Core/ObjectPool.cs`). Havuz boyutları Bölüm 20.6 tablosundadır.

---

## 21. Kod Kalitesi Geçişi

`[SPEC]` "Your code should follow Object Oriented Programming (OOP) principles such as
encapsulation, inheritance, and polymorphism."
`[SPEC]` "The structure should be well-designed to make new additions and changes easily."
`[SPEC]` "You shouldn't use third-party dependency injection libraries like Zenject."

Bölüm 20 bittikten sonra, **tek satır davranış değiştirmeden** aşağıdaki geçiş yapılır.
Her madde `grep` ile denetlenebilir; hepsi geçmeden Bölüm 22'ye geçilmez.

### 21.1 Encapsulation denetimi

| Kural | Denetim | Beklenen |
|---|---|---|
| `BoardModel`'in `GridItem[,]` dizisi dışarı sızmaz | `grep -rn "GridItem\[,\]" Assets/_Project/Scripts` | yalnız `BoardModel.cs` içinde, `private` |
| Hiçbir `public` alan yoktur (ScriptableObject config'ler hariç) | `grep -rnE "^\s*public [A-Za-z<>\[\]]+ [_a-z]" Assets/_Project/Scripts` | yalnız `GameConfig`/`AnimationConfig` alanları |
| Durum değiştiren her üye ya `private` ya `internal set` | Kod okuması | `GridItem.Position` `internal set` |
| Olay abonelikleri `OnDestroy`'da çözülür | `grep -rn "+=" ... \| grep -c "event"` karşılığı `-=` sayısı | eşit |

### 21.2 Inheritance denetimi

Kalıtım ağacı **tek** ve Bölüm 8.4'teki gibi olmalıdır:

```
GridItem (abstract)
├── CubeItem                 : IFallable
├── SpecialItem (abstract)   : IFallable
│   ├── RocketItem
│   └── TntItem
└── ObstacleItem (abstract)  : IDamageable
    ├── VaseObstacle
    ├── StoneObstacle
    └── ChaliceBoxObstacle
```

`[IMPL]` Denetim: `grep -rn "class .* : GridItem" Assets/_Project/Scripts` üç sonuç vermelidir
(`CubeItem`, `SpecialItem`, `ObstacleItem`). Daha fazlası, ara katmanın atlandığını gösterir.

### 21.3 Polymorphism denetimi — tip kontrolü yasağı

`[IMPL]` `GravitySystem`, `CubeSpawner`, `GoalTracker`, `BlastResolver` içinde
**`is CubeItem` / `is StoneObstacle` / `is VaseObstacle` / `is ChaliceBoxObstacle` gibi somut tip
kontrolü BULUNMAZ**. Bu dört sistem yalnız şu soyut üyeleri kullanır:

| Soyut üye | Kullanan | Somut tipler nasıl farklılaşır |
|---|---|---|
| `CanFall` | `GravitySystem` | Vase `true`, Stone/ChaliceBox `false`, Cube/Special `true` |
| `BlocksFall` | `GravitySystem` | hepsi `true` (`[SPEC]` "cannot fall through other cubes, special items, or obstacles") |
| `Footprint` | `BoardModel`, `GravitySystem`, `BoardCoordinateMapper` | ChaliceBox `(2,2)`, diğerleri `(1,1)` |
| `IsObstacleGoal` | `GoalTracker` | `ObstacleItem` `true`, diğerleri `false` |
| `GoalKind` | `GoalTracker` | `Vase` / `Stone` / `Chalice` |
| `SortingLayerOffset` | `GravitySystem`, `OnPlaced` | Obstacle 0, Cube 4, Special 6 |
| `TryTakeDamage(in DamageInfo)` | `BlastResolver` | Stone `AdjacentBlast`'ı reddeder, Vase kabul eder, ChaliceBox faza göre davranır |
| `PlayDestroyVfx()` | `MoveExecutor` | her tip kendi partikül setini oynatır |

`[IMPL]` **İzin verilen tek tip kontrolleri** (gerekçesiyle birlikte, başka yerde tekrarlanmaz):

| Konum | Kontrol | Neden kaçınılamaz |
|---|---|---|
| `MoveExecutor.Classify` | `is CubeItem` / `is SpecialItem` | Tıklamanın hangi kural yoluna gideceğini seçer; bu bir **girdi sınıflandırması**, davranış dağıtımı değildir |
| `ExplosionResolver.Detonate` | `is SpecialItem si` | `[SPEC]` "get damaged by another special item" — özel item hasar ALMAZ, zincire girer; `IDamageable` yolundan ayrılması bilinçlidir (Bölüm 8.5b) |
| `ExplosionResolver.BuildSingleShape` | `is RocketItem` | Şekil üretimi `Gameplay` katmanının işidir; `Items` katmanı `Gameplay`'e bağımlı olamaz (Bölüm 4.1) |
| `GravitySystem` / `CubeSpawner` | `is IFallable` | Arayüz kontrolü; somut tip kontrolü değildir |

### 21.4 DI kütüphanesi ve gizli global denetimi

| Yasak | Denetim komutu | Beklenen |
|---|---|---|
| Zenject/VContainer/Extenject | `grep -rn "Zenject\|VContainer\|Extenject" Assets/` | **0 sonuç** |
| `ServiceLocator` | `grep -rn "ServiceLocator" Assets/_Project/Scripts` | **0 sonuç** |
| Çalışma zamanı arama | `grep -rn "FindObjectOfType\|FindObjectsOfType\|GameObject.Find" Assets/_Project/Scripts` | **0 sonuç** |
| Singleton sayısı | `grep -rn ": MonoSingleton<" Assets/_Project/Scripts` | **3 sonuç**: `GameManager`, `LevelSession`, `VfxService` |

### 21.5 Genişletilebilirlik kanıtı (`[SPEC]` "new additions and changes easily")

Aşağıdaki üç senaryo, CLAUDE.md'nin tarif ettiği yapıda **kaç dosyaya dokunulacağını** verir.
Sayı büyürse tasarım bozulmuş demektir.

| Senaryo | Dokunulan dosyalar | Sayı |
|---|---|---|
| 5. küp rengi eklemek | `CubeColor.cs` (+1 değer), `ItemSpriteLibrary.cs` (dizi boyu), asset doldurma | **2 kod dosyası** |
| Yeni 1x1 engel eklemek (ör. "Box") | yeni `BoxObstacle.cs`, `LevelItemCode.cs` (+1 kod), `LevelItemCodeParser` (+1 satır), `BoardBuilder.CreateSingleCellItem` (+1 case), `GoalKind` (+1), prefab | **4 kod dosyası** |
| Yeni 3x3 engel eklemek | yukarıdakiler + `Footprint => new Vector2Int(3,3)` override | **4 kod dosyası** (`BoardModel`, `GravitySystem`, `BoardCoordinateMapper` **değişmez**) |
| Yeni özel item tipi eklemek | yeni `XItem.cs`, `SpecialItemKind` (+1), `SpecialItemFactory` (+1 case), `ExplosionResolver.BuildSingleShape` (+1 case), prefab | **4 kod dosyası** |

### 21.6 Magic number ve tekrar denetimi

| Kural | Denetim | Beklenen |
|---|---|---|
| Süre sabiti kodda yok | `grep -rnE "[0-9]+\.[0-9]+f" Assets/_Project/Scripts --include=*.cs \| grep -v Config` | yalnız matematiksel sabitler (0.5f, 397, easing katsayıları) |
| Eşik sabiti kodda yok | `grep -rn " 4\| 5\| 6\|10" ... ` gözle | 4/5/6 eşikleri yalnız `GameConfig`'ten okunur |
| Aynı tip iki kez tanımlı değil | Bölüm 22 T-K3 testi | **0 çift tanım** |

---

## 22. Kabul Testleri

Bu bölüm, `MakeBlastGameGuide.pdf`'in **her cümlesini** tek tek doğrulanabilir bir teste çevirir.
Kaynak numaralandırma `Docs/SPEC_CHECKLIST.md` ile birebir aynıdır (`R01–R100` metin,
`V01–V20` görsel). **Tek bir test kırmızıyken iş bitmiş sayılmaz.**

`[IMPL]` Testlerin çalıştırılma biçimi: `Editor` sütunundaki adımlar Unity Editor'de Play modunda
elle uygulanır; `Kod` sütunundakiler verilen `grep`/kod okumasıyla denetlenir. Test yazılımı
(NUnit) **zorunlu değildir** — doküman böyle bir şey istemez.

### 22.1 Flow testleri (R05–R17)

| # | Test | Nasıl doğrulanır | Karşılayan bölüm |
|---|---|---|---|
| R05 | MainScene açılışta LevelButton görünür | Play → `MainScene` → tek buton ekranda | 6.1, 19.3 |
| R06 | Buton mevcut level'ı yazar | `PlayerPrefs` = 3 iken buton **"Level 3"** | 6.6, 19.3.3 |
| R07 | Tümü bitince "Finished" yazar | `PlayerPrefs` = 11 → buton **"Finished"**, `interactable = false` | 6.6, V01 |
| R08 | MainScene arka planı alan görseli | Sahnede `Menu/background.png` tam ekran | 6.2, 19.2 |
| R09 | Butona basınca doğru level yüklenir | `PlayerPrefs` = 5 → açılan board `level_05.json` ile birebir | 6.7, 9.1 |
| R10 | Kazanınca kutlama partikülü + animasyon | Son engel temizlenince karartma + yıldız + partikül + "Perfect!" | 18.7, 19.6, A36–A42 |
| R11 | Kutlamadan sonra MainScene yüklenir | Ekrana dokun → `MainScene` | 18.7, 19.6 |
| R12 | Kaybedince fail popup | Hamle 0, engel kaldı → popup açılır | 18.8, 19.5 |
| R13 | Popup close → MainScene | Close butonu → `MainScene` | 19.5 |
| R14 | Popup try again → aynı level | Try Again → aynı `level_number` yeniden kurulur | 19.5, 5.5 |
| R15 | Level numarası yerelde kalıcı | Kazan → `PlayerPrefs.GetInt("BlastGame.CurrentLevel")` +1 | 5.5 |
| R16 | Unity yeniden başlatılınca korunur | Editor'ü kapat/aç → buton aynı numarayı gösterir | 5.5 |
| R17 | Editor menü öğesi | `BlastGame > Set Level > Level N` ve `> Custom...` menüleri çalışır | 5.6 |

### 22.2 Mekanik testleri (R18–R29)

| # | Test | Nasıl doğrulanır | Karşılayan bölüm |
|---|---|---|---|
| R19 | Her hücrede tek item | `BoardModel` indexer tek referans döner; ChaliceBox 4 hücrede **aynı** referans | 8.2, 8.8 |
| R20 | 6..10 grid doğrulaması | 10 level yüklenir, hata yok; `grid_width/height` dışı değer → `Debug.LogError` | 5.4 |
| R21 | 4 renk küp | `CubeColor` tam 4 değer | 8.7 |
| R22 | ≥2 komşu küp patlar | 2'li grup tıkla → patlar; tek küp tıkla → **hiçbir şey olmaz, hamle harcanmaz** | 10.1, 11.3 |
| R23 | Yalnız yatay/dikey komşuluk | `GridPosition.NeighbourOffsets.Count == 4`; çapraz test: çapraz aynı renk küpler tek grup olmaz | 8.1, 10.2 |
| R24 | Düşüş yalnız dikey | `GravitySystem` yalnız `Y` değiştirir; `X` sabit | 12.2 |
| R25 | Yeni küpler üstten düşer | Üst satır boşalınca board üstünden yeni küp iner | 12.6 |
| R26 | Physics/Animator yok | `grep -rn "Rigidbody\|Collider\|Animator\|Physics" Assets/_Project/Scripts` → **0** | 20.4 |
| R27 | İçinden geçme yok | Bir taşın üstündeki küp taşın üstünde durur, altına inmez | 12.3 |
| R28 | Geçerli tap = 1 hamle | Geçerli tıklama sonrası sayaç −1; geçersizde değişmez | 11.3, 18.4 |
| R29 | Hamle içinde tüm engeller → kazanç | Son engel temizlenince (hamle > 0) kazanç | 18.6 |

### 22.3 Özel item testleri (R30–R37)

| # | Test | Nasıl doğrulanır | Karşılayan bölüm |
|---|---|---|---|
| R30 | ≥4 grup → toplanma + özel item | 4'lü grup tıkla → küpler tıklanan hücreye uçar, orada item doğar | 13.2, 13.4 |
| R31 | 4 veya 5 → Rocket (rastgele yön) | 20 deneme: hepsi Rocket; yön dağılımı ~%50/%50 | 13.2, 13.3 |
| R32 | ≥6 → TNT | 6'lı ve 9'lu grup → TNT | 13.2 |
| R33 | Tıklanan hücrede oluşur | Grubun ucundaki küpe tıkla → item **o** hücrede | 13.2, V12 |
| R34 | Tıklanınca patlar | Roket/TNT'ye tıkla → patlar, hamle harcanır | 11.3, 15.2 |
| R35 | Özel item hasarıyla patlar | Roket hattı üzerindeki TNT zincirlemeli patlar | 15.7 |
| R36 | Özel item dikey düşer | Altı boşalan roket düşer | 8.5b, 12.2 |
| R37 | Eligible grup hint gösterir | 4'lü grubun **her** küpü `_rocket` sprite'ına döner; 6'lı grup `_tnt` | 10.4, V10, V11 |

### 22.4 Patlama testleri (R38–R49)

| # | Test | Nasıl doğrulanır | Karşılayan bölüm |
|---|---|---|---|
| R38 | Roket 2 parça, zıt yön | Yatay roket → sol + sağ parça | 15.2, 20.7.2 |
| R39 | Hücreler tek tek hasar alır | Parça ilerledikçe hücreler sırayla yok olur (aynı karede hepsi değil) | 15.1 `CellHit.Delay` |
| R40 | TNT 5x5 | Merkezden ±2 hücre; kenarda kırpılır | 15.3 |
| R41 | Bitişik özel item grubu → combo | Yan yana 2 roket → tek combo | 14.2 |
| R42 | Hepsi tıklanan hücreye gider, tek combo | Üyeler uçar, tek patlama, merkez = tıklanan hücre | 14.4, 14.5 |
| R43 | Bireysel patlamalar yok sayılır | Combo'da üye sayısı kadar ayrı patlama **olmaz** | 14.4, 15.8 |
| R44/R45 | Rocket-Rocket = + şekli 2 dik roket | 2 roket combo → tam satır + tam sütun | 14.3, 15.4 |
| R46/R47 | TNT-TNT = 7x7 | 2 TNT combo → merkezden ±3 | 14.3, 15.5 |
| R48/R49 | TNT-Rocket = + şeklinde 3x3 roket dizisi | 1 TNT + 1 roket → **3 satır + 3 sütun = 6 roket = 12 parça** | 14.3, 15.6, V14 |

### 22.5 Engel testleri (R50–R70)

| # | Test | Nasıl doğrulanır | Karşılayan bölüm |
|---|---|---|---|
| R50/R51 | Engeller hedeftir, 3 tür | Goal panelinde yalnız Vase/Stone/Chalice satırları | 18.2 |
| R52 | Vase iki kaynaktan hasar alır | Komşu blast → 1 hasar; roket → 1 hasar | 17.1 |
| R53 | Vase düşer | Altı boşalınca iner | 17.1 `CanFall => true` |
| R54 | Vase 2 hasarla temizlenir | 1. hasarda `vase_02`, 2.'de yok olur | 17.1 |
| R55 | Tek blast'tan en fazla 1 hasar | Vazonun **iki** komşusu aynı grupta → yine 1 hasar (`SourceId`) | 16.2, 17.1 |
| R57 | Stone yalnız özel item patlamasından | Komşu küp grubu patlat → taş **hasar almaz**; roket → yok olur | 17.2 |
| R58 | Stone düşmez | Altı boşalsa da yerinde kalır | 17.2 `CanFall => false` |
| R59 | Stone tek hasarla temizlenir | Roket → anında yok | 17.2 |
| R61 | ChaliceBox iki kaynaktan hasar alır | Komşu blast ve roket ikisi de kapıyı kırar | 17.3 |
| R62 | 2x2 ve düşmez | 4 hücre kaplar, altı boşalsa da kalır | 8.8, 17.3 |
| R63 | Door: kaynak başına tam 1 hasar | TNT kutunun 4 hücresine de değse → **1** hasar, kapı kırılır | 17.3, `ConsumeSource` |
| R64 | Kapı kırılınca faz değişir | `ChaliceBoxPhase.Door → Chalice`, kapı sprite'ı kalkar | 17.3.3 |
| R65 | Chalice: patlama = etkilenen hücre kadar | TNT kutunun 3 hücresine değdi → **3** kadeh | 17.3.3, 16.3 |
| R66/R67 | Chalice: bitişik blast = komşu küp sayısı; roket 2, 8 komşu 8 | Roket kutunun 2 hücresinden geçti → 2 kadeh; 8 komşu küplü grup → 8 kadeh | 16.3 |
| R68 | 1 hasar = 1 kadeh | Kadeh sayısı hasar puanıyla birebir artar | 17.3.3 |
| R69 | Hedef 10 kadeh | 10. kadehte kutu temizlenir, goal −1 | 17.3.3, 18.2 |

### 22.6 Level dosyası testleri (R71–R90)

| # | Test | Nasıl doğrulanır | Karşılayan bölüm |
|---|---|---|---|
| R71 | 10 level projede | `Resources/Levels/` altında `level_01..10.json` | 3.1 |
| R72–R75 | 4 alan okunur | `LevelData` alan adları JSON ile birebir | 5.1 |
| R76 | Sol alttan başlar | `index = y * W + x`, `y=0` en alt; `level_03` ilk 20 eleman doğrulaması | 5.3 |
| R77–R90 | 14 kodun tamamı | `LevelItemCodeParser.Map` 14 giriş; her kodun ürettiği nesne tablosu | 5.2, 9.1 |

### 22.7 Teknik testler (R91–R100)

| # | Test | Nasıl doğrulanır | Karşılayan bölüm |
|---|---|---|---|
| R91 | Unity 6000.3.10f1 + built-in | `ProjectVersion.txt`; `Graphics > Default Render Pipeline = None` | 2.1 |
| R92 | OOP ilkeleri | Bölüm 21.1–21.3 denetimleri yeşil | 21 |
| R93 | Genişletilebilirlik | Bölüm 21.5 tablosundaki dosya sayıları tutuyor | 21.5 |
| R94 | Tween kütüphanesi opsiyonel | DOTween **kurulu değilken** proje derlenir ve oynanır | 20.2 |
| R95 | DI kütüphanesi yok | Bölüm 21.4 denetimleri **0 sonuç** | 21.4 |
| R96 | Portre 9:16 | Game view 1080x1920; board ve HUD taşmaz | 2.2, 19 |
| R97 | Animasyonlar | Bölüm 20.1'deki A1–A46'nın hepsi çalışır | 20 |
| R98 | Referans oyun analizi | `[SPEC]` "You **can** analyze Royal Match, Royal Kingdom…" — **izin**, zorunluluk değil. Animasyon kataloğu (Bölüm 20.1) bu tarzı izler; ayrı bir test gerekmez | 20.1 |
| R99 | Editor'de oynanabilir | `MainScene`'den başlayıp 10 level bitirilebilir | tümü |
| R100 | Private repo paylaşımı | Teslim adımı (kod dışı) | 23 |

### 22.8 Görsel testler (V01–V20)

| # | Test | Nasıl doğrulanır | Karşılayan bölüm |
|---|---|---|---|
| V01 | "Finished" dizesi birebir | `LevelButtonView.FinishedLabel == "Finished"` | 6.6 |
| V02 | MainScene'de tek UI elemanı | Hiyerarşide LevelButton dışında etkileşimli eleman yok | 6.1 |
| V03 | Arka plan `Menu/background.png` | Sahnede atanmış | 6.2 |
| V04 | HUD: mor bant + Goal + Move | `top_ui.png` yerleşimi Bölüm 19.4.1 tablosuyla aynı | 19.4.1 |
| V05 | Goal paneli ikon + kalan sayı | Her engel türü için bir satır | 19.4.2, 19.4.3 |
| V06 | Hedef bitince yeşil tik | `goal_check.png` sayının yerine geçer | 19.4.3, A32 |
| V07 | Move paneli tek büyük sayı | Kalan hamle | 19.4.4 |
| V08 | Board zemini altın çerçeveli siyah | `grid_background.png` 9-slice, yatayda ortalı | 7.9 |
| V09 | LevelScene'de de alan görseli | Arka planda görünür | 7.2 |
| V10 | Hint grubun **her** küpünde | 5'li grubun 5 küpü de `_rocket` sprite'ı | 10.4 |
| V11 | Hint rengi korur | `red_rocket.png` kırmızı kalır | 10.4 |
| V12 | Özel item tıklanan hücrede, komşular boş | Roket doğduğunda üstteki küpler **henüz düşmemiş** | 11.4 sıra, A6 < A20 |
| V13 | Hint hamle sonrası tazelenir | Gravity + refill sonrası `HintService.Refresh()` | 11.4 adım 9 |
| V14 | TNT-Rocket = 6 roket / 12 parça | Sayım | 15.6 |
| V15 | Roket parçaları kenara uçar, iz bırakır | `RocketTrailVfx` | 20.7.2 |
| V16 | Vase iki görsel durum | `vase_01` → `vase_02` | 17.1 |
| V17 | ChaliceBox faz görselleri | Door: `ChaliceBoxDoors.png`; Chalice: dolap + N kadeh | 17.3.4 |
| V18 | 2 raf, raf başına max 5, alt `ceil(N/2)` | 7 kadeh → alt 4, üst 3 | 17.3.4 |
| V19 | Kutlama içeriği | Karartma + yıldız + partikül + "Perfect!" + "Tap To Continue" | 19.6 |
| V20 | Alt satır üstte çizilir | `SortingOffsets.ForRow` | 7.6 |

### 22.8b Test gerektirmeyen gereksinimler (gerekçeli)

`[IMPL]` Aşağıdakiler PDF'te geçer ama **gözlemlenebilir bir oyun davranışı tanımlamaz**; bu yüzden
kabul testi değil, **karşılanma gerekçesi** yazılır. Hiçbiri atlanmış değildir:

| # | Gereksinim | Nasıl karşılanır |
|---|---|---|
| R01 | "simple, level-based mobile game" | 10 level, portre 9:16, dokunmatik girdi (Bölüm 2.2, 11.1) |
| R02 | "Implementation should be done in Unity and C#" | Tüm kod C#, Unity 6000.3.10f1 (Bölüm 2.1) |
| R03 | "The game must be playable on Unity Editor" | Bölüm 23 madde 4 |
| R04 | "you are expected to know how the code works" | Her `[SPEC]` kuralı PDF cümlesine, her `[IMPL]` kararı gerekçeye bağlıdır |
| R18 | "The goal is to clear all obstacles by blasting cubes near them or using Special Items" | Bölüm 16.1 hasar kaynağı matrisinin özeti; R50/R29 ile birlikte test edilir |
| R56 | "See Royal Match Level 51 for reference" (Vase) | Referans; davranış R52–R55'te tanımlı |
| R60 | "See Royal Match Level 61 for reference" (Stone) | Referans; davranış R57–R59'da tanımlı |
| R70 | "See Royal Kingdom Level 21 for reference" (Chalice Box) | Referans; davranış R61–R69'da tanımlı |

### 22.9 Yapısal testler (CLAUDE.md'nin kendi tutarlılığı)

| # | Test | Komut | Beklenen |
|---|---|---|---|
| T-K1 | Her sınıf tam olarak bir dosyada | `grep -rn "^\s*public .*class " Assets/_Project/Scripts \| sort \| uniq -d` | boş |
| T-K2 | Derleme uyarısı yok | Unity Console | 0 hata, 0 uyarı |
| T-K3 | Çift tip tanımı yok | `grep -oE "public (sealed \|abstract \|static \|readonly )*(class\|struct\|interface\|enum) [A-Za-z]+" -r Assets \| awk '{print $NF}' \| sort \| uniq -d` | boş |
| T-K4 | Kullanılmayan `using` yok | Rider/VS analiz | 0 |
| T-K5 | `Update()` içinde alokasyon yok | Profiler → GC Alloc | 0 B/kare (idle) |

### 22.10 Otomatik koşum altyapısı (`EditorTools/`)

`[IMPL]` Bölüm 22'deki testlerin büyük bölümü **elle** tarif edilmiştir. Bunları tekrar tekrar
elle uygulamak hem yavaş hem de güvenilmezdir; bu yüzden `Scripts/EditorTools/` altında beş
adet **batch-mode** koşumu bulunur. Hepsi `-batchmode -nographics -quit -executeMethod` ile
Unity açmadan çalışır ve başarısızlıkta **sıfırdan farklı çıkış kodu** döndürür.

| Dosya | Ne doğrular | Karşılık gelen testler |
|---|---|---|
| `BlastGameRulesTest.cs` | Saf fonksiyonlar: patlama geometrileri, combo sınıflandırma, eşikler, engel canları | R31–R32, R40, R44–R49, R54, R59, R69 |
| `BlastGameValidate.cs` | Import ayarları, `ItemSpriteLibrary` doluluğu, sahne/prefab boş referans taraması, **her MonoBehaviour kendi dosyasında**, build/player ayarları | R91, R96, T-K1, T-K3 |
| `BlastGameMainSceneTest.cs` | `LevelButton` metni ve tıklanabilirliği (`PlayerPrefs` 1..11) | R06, R07, V01 |
| `BlastGameBoardTest.cs` | 10 level'ın board kurulumu; hücre sayısı, kod→nesne eşlemesi, ChaliceBox 2x2 birleştirme | R19–R21, R71–R90 |
| `BlastGameAutoPlay.cs` | Level'ı **sonuna kadar oynar**; her hamlede değişmezleri denetler | R28, R29, R55, R57, R10, R12 |
| `BlastGameFlowTest.cs` | Kazanma ve kaybetme akışlarını **uçtan uca** sürer: kutlamaya dokunur, popup'ın Close/Try Again butonlarına basar, sahne geçişini ve kalıcı ilerlemeyi doğrular | R11, R13, R14, R15 |

`[IMPL]` `BlastGameAutoPlay` her hamleden sonra doğruladığı **değişmezler** (bunlar kabul
testlerinin çalışan karşılığıdır):

1. **Hamle sayacı** — geçerli tıklama sonrası `MovesLeft` tam olarak 1 azalır
   (`[SPEC]` "A move is spent after a valid tap operation.").
2. **Hedef ↔ board tutarlılığı** — `GoalTracker` sayaçları board'daki gerçek engel sayısıyla
   birebir eşleşir. Sapma, hasar dağıtımında çift sayım demektir.
3. **Taş bağışıklığı** — hamlede hiç özel item yer almadıysa (saf küp patlaması) taş sayısı
   **değişmemelidir**. `[SPEC]` Stone: "Takes damage **only** from a special item explosion."
4. **Vazo tek-hasar kuralı** — saf küp patlamasında sağlığı 2 olan bir vazo **yok olamaz**.
   `[SPEC]` "It takes no more than one damage from a single blast."
5. **HUD ölçek tavanı** — hedef ikonlarının `localScale`'i hiçbir an 1.6'yı aşmaz.
   Bu, `PunchScale`'in taban ölçeği katlaması hatasına karşı **regresyon testidir** (Bölüm 20.2.2).

`[IMPL]` `BlastGameFlowTest` üç modda çalışır (`BLAST_FLOW` ortam değişkeni):

| Mod | Zorlanan durum | Doğrulanan `[SPEC]` davranışı |
|---|---|---|
| `win` | `GoalTracker` bitirilir, `Evaluate` çağrılır | Kutlama açılır → "Tap To Continue" → **MainScene yüklenir** → ilerleme `n → n+1` |
| `fail` | Hamleler tüketilir, `Evaluate` çağrılır | Fail popup açılır → **close button** → MainScene yüklenir → ilerleme **artmaz** |
| `retry` | aynı | Fail popup → **try again button** → LevelScene **yeniden** yüklenir → hamle sayacı sıfırlanır |

`[IMPL]` `retry` modunda sahne **adı** kontrolü yetmez: LevelScene'den LevelScene'e dönüldüğü için
ad kontrolü sahne hiç yüklenmese de doğru çıkar (bu yanlış-pozitif gerçekten görüldü). Bu yüzden
tıklamadan önce `LevelSession.Instance.GetInstanceID()` saklanır ve **farklı bir örnek** gelmesi
şart koşulur; ayrıca `MovesLeft == move_count` ile sayacın sıfırlandığı doğrulanır.

`[IMPL]` **Batch-mode'a özgü üç tuzak** (üçü de gerçekten yaşandı):

- **Domain reload.** `EditorApplication.EnterPlaymode()` çağrısı varsayılan olarak domain
  reload tetikler; bu, `EditorApplication.update` aboneliğini düşürür ve koşum **sonsuza kadar
  asılı kalır**. Çözüm: `EditorSettings.enterPlayModeOptionsEnabled = true;` +
  `EditorSettings.enterPlayModeOptions = EnterPlayModeOptions.DisableDomainReload;`
- **Kare süresi.** `-nographics` modunda `Time.deltaTime` ~0.0002 s'dir; süre tabanlı
  animasyonlar (düşüş, toplanma) binlerce kare sürer ve kare sınırına takılır. Çözüm:
  `Time.captureFramerate = 60;` — her kare sabit 1/60 s sayılır, koşum deterministik olur.
- **Zaman aşımını KARE SAYISIYLA koyma.** `-batchmode`'da oyun döngüsü
  `EditorApplication.update`'ten **~80 kat yavaş** atar (ölçüldü: 3000 editör tick'i = **38 oyun
  karesi**). Kare tabanlı bir sınır, kodda hiçbir sorun yokken "kare sınırı" hatası üretir —
  kutlama animasyonu ~1.5 sn = ~90 oyun karesi sürer ve 3000'lik editör bütçesine sığmaz.
  Çözüm: **duvar saati** kullan — `EditorApplication.timeSinceStartup - _t0 > N`.

`[IMPL]` **Ekran görüntüsü alma** (`BlastGameScreenshot.cs`): `-nographics` modunda Canvas'ın
`Screen Space - Overlay` içeriği `RenderTexture`'a **çizilmez**. Doğru görüntü için Canvas'lar
geçici olarak `WorldSpace`'e alınır, `CanvasScaler` devre dışı bırakılır ve rect 1080x1920'ye
sabitlenir; böylece görüntü gerçek 9:16 ekranı temsil eder. Görüntü alındıktan sonra Canvas
ayarları geri yüklenir.

---

## 23. Definition of Done

İş, **aşağıdakilerin hepsi** doğru olduğunda bitmiştir. Kısmi teslim yoktur.

1. Bölüm 22'deki **120 gereksinim testinin tamamı** (R01–R100, V01–V20) yeşildir.
2. Bölüm 21'deki **kod kalitesi denetimlerinin tamamı** yeşildir.
3. Unity Console'da **0 hata, 0 uyarı** vardır.
4. `MainScene`'den başlanıp **10 level'ın tamamı** baştan sona oynanabilir; 10. level bitince
   LevelButton **"Finished"** gösterir.
5. Editor kapatılıp açıldığında level numarası korunur (`PlayerPrefs`).
6. `BlastGame > Set Level > Level N` (ve `> Custom...`) menü öğesi çalışır.
7. Projede **hiçbir** `Rigidbody` / `Collider` / `Animator` / `AnimationClip` bileşeni yoktur.
8. DOTween **kurulu olmadan** proje derlenir ve tüm animasyonlar çalışır.
9. Dokümanda geçmeyen **hiçbir özellik** eklenmemiştir (Bölüm 0.2 yasak listesi).
10. `[SPEC]` etiketli her kural, PDF'ten bir cümleyle gerekçelendirilmiştir; gerekçesiz kural yoktur.
11. `[SPEC]` "You need to submit a Unity project from the editor that is playable." — proje
    Editor'den oynanabilir durumda teslim edilir.
12. `[SPEC]` "You need to share a private GitHub repository with software.engineering.study@dreamgames.com."
    — **private** repo oluşturulur ve bu adresle paylaşılır. (Bu adım kod dışıdır; kullanıcı yapar.)

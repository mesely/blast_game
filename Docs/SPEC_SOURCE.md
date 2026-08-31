# SPEC_SOURCE.md — MakeBlastGameGuide.pdf, %100 birebir çıkarım

> Bu dosya kaynak PDF'in **tam** metnini (4 sayfa, 6643 karakter), **7 gömülü görselin** analizini,
> **10 level JSON**'unun tamamını ve **65 görsel asset**'in envanterini içerir.
> CLAUDE.md yazılırken tek doğruluk kaynağı (single source of truth) budur.
> PDF metadata: Title "Dream Games_Software Engineering_Case Study2026.docx", 4 sayfa, 612x792pt.

---

## BÖLÜM A — PDF METNİ (VERBATIM, satır satır, sayfa/y-koordinatı ile)

### SAYFA 1

```
Dream Games
Software Engineering Study

In this study, you are expected to create a simple, level-based mobile game. Implementation
should be done in Unity and C#. The game must be playable on Unity Editor. You can use AI tools to
code the case, but you are expected to know how the code works.

Flow

  - When the user launches the game, s/he will see a LevelButton in the MainScene.
    LevelButton displays the user's current level. When all levels are finished, the LevelButton
    should display finished text.
  - The background of the MainScene should be an area image.
  - After tapping the LevelButton, LevelScene should be loaded according to the current level.
    (You can find gameplay details in the Gameplay section)
  - When a user wins the level
      - Celebration particles and animation should be shown to the user
      - MainScene should be loaded
  - When a user loses the level
      - A fail popup should be shown to the user, which has options to return to MainScene
        with a close button and replay the level with a try again button.
  - The user's last played level number should be persisted locally. When Unity is restarted, the
    LevelButton should display the persisted level number.
  - A Unity editor menu item should be implemented to set the last played level number.

[GÖRSEL SATIRI — 3 ekran görüntüsü, altlarındaki başlıklar:]
      Level 1              All levels are finished              Win Celebration
```

### SAYFA 2

```
Gameplay

The goal is to clear all obstacles by blasting cubes near them or using Special Items.

Mechanics
  - There is a rectangular grid where each cell can have one item. The grid can have a width
    and height of six to ten cells.
  - There are four types (colors) of Cubes. At least 2 adjacent cubes with the same color can be
    blasted by tapping any cube in the group.
  - Adjacent cubes should be direct neighbors, either horizontally or vertically.
  - All falling objects can fall down to empty cells only in the vertical direction. New random
    cubes should fall from atop the grid. Fall mechanics and animations should be implemented
    by coding, not Physics or Unity animations. Cubes cannot fall through other cubes, special
    items, or obstacles.
  - A move is spent after a valid tap operation.
  - The level will be won if all obstacles are cleared within a given move count.

Special Item
  - When the blasted cube group count is greater than or equal to 4, cubes need to animate to
    the clicked cell and create a Special Item. If the count is equal to 4 or 5 a random
    (Horizontal/Vertical) Rocket will be created, if the count is greater than or equal to 6 a TNT
    will be created.
  - Special items will be created at the location of the tapped cube.
  - Special items will explode when tapped or get damaged by another special item.
  - Special items will fall down to empty cells only in the vertical direction.
  - Cube groups should display a special item logo as a hint on them if they are eligible to create
    one.

Special Item Explosions
  - Rockets split into 2 parts which move in opposite directions, damaging cells one by one as
    they pass over them.
  - TNTs explode in a 5x5 area.
  - Adjacent special item groups create a combo explosion when tapped. All special items
    should animate to the tapped cell and explode as a single combo, centered at that cell,
    according to the type of the combo. Individual explosions of special items are ignored.
  - If the combo is made up only of rockets, it is a Rocket-Rocket combo. It creates an explosion
    of 2 perpendicular rockets in a + shape.
  - If the combo is made up of at least 2 TNTs, it is a TNT-TNT combo, which explodes in a 7x7
    area.
  - If the combo includes 1 TNT and 1 or more rockets, it is a TNT-Rocket combo. It creates a
    3x3 array of exploding rockets in a + shape.
```

### SAYFA 3

```
Obstacles

Obstacles are goals of levels. Users should clear all obstacles to win the level within a given move
count. There are three types of obstacles.

Vase
  - Takes damage from an adjacent blast, or from a special item explosion.
  - Falls down to empty cells.
  - Can be cleared with two damages. It takes no more than one damage from a single blast.
  - See Royal Match Level 51 for reference.

Stone
  - Takes damage only from a special item explosion.
  - Does not fall down to empty cells.
  - Can be cleared with one damage.
  - See Royal Match Level 61 for reference.

Chalice Box
  - Takes damage from an adjacent blast, or from a special item explosion.
  - It is a 2x2 item and it does not fall down to empty cells.
  - Door phase: Each damage source deals exactly 1 damage, regardless of how many cells are
    hit. Destroying the door moves it to the next phase.
  - Chalice phase: Special item explosions deal damage equal to the number of affected cells.
    Adjacent blasts deal damage equal to the number of adjacent cubes. For example a rocket
    deals 2 damage, an adjacent blast with 8 neighbour cubes deals 8 damage. Each point of
    damage collects 1 chalice.
  - Goal: Collect 10 chalices.
  - See Royal Kingdom Level 21 for reference.

[GÖRSEL SATIRI — 4 görsel, başlıkları:]
                                                              Rocket Hint
   Board with all items        TNT-Rocket Combo        Rocket created on the clicked cell
```

### SAYFA 4

```
Levels

All 10 levels should be included in the project to make them available to users for the initial
launch. The level file structure is as follows;

  - level_number: number of the level
  - grid_width: width of the grid
  - grid_height: height of the grid
  - move_count: given move count for the level
  - grid: a list of items starts from the bottom left of the grid and continues horizontally, ends at
    the top right of the grid.
      - r: Red
      - g: Green
      - b: Blue
      - y: Yellow
      - rand: One of random colors(r, g, b, y)
      - vro: Vertical Rocket
      - hro: Horizontal Rocket
      - t: TNT
      - s: Stone
      - v: Vase
      - cbTL: Chalice Box Top Left Corner
      - cbTR: Chalice Box Top Right Corner
      - cbBL: Chalice Box Bottom Left Corner
      - cbBR: Chalice Box Bottom Right Corner

Notes

  - Unity 6000.3.10f1 and C# should be used in the implementation with Unity's built-in
    renderer.
  - Your code should follow Object Oriented Programming (OOP) principles such as
    encapsulation, inheritance, and polymorphism.
  - The structure should be well-designed to make new additions and changes easily.
  - You can use third-party tween libraries for animations.
  - You shouldn't use third-party dependency injection libraries like Zenject.
  - The game should support portrait (9:16) orientation.
  - Try to make nice animations as best as you can.
  - You can analyze Royal Match, Royal Kingdom and also similar blast games for animations.

Submission

You need to submit a Unity project from the editor that is playable. You need to share a private
GitHub repository with software.engineering.study@dreamgames.com.
[link: mailto:software.engineering.study@dreamgames.com]
```

**PDF'de link/annotation:** yalnızca 1 adet — sayfa 4'teki mailto linki. Başka link, not, form, JavaScript yok.

---

## BÖLÜM B — GÖRSEL ANALİZLERİ (7 gömülü görsel, `Docs/GuideImages/` altında)

Tüm görseller PDF'ten kayıpsız çıkarıldı. Ayrıca 4 sayfanın tamamı 200 DPI render edildi:
`page_1_full.png`, `page_2_full.png`, `page_3_full.png`, `page_4_full.png`.

### B1. `Docs/GuideImages/p1_level_1_button.png` (1151x2048) — PDF s.1, başlık "Level 1"
Portre (9:16) ekran. Tüm ekranı kaplayan tarla/çiftlik manzarası (yel değirmeni, mavi traktör, üzüm
bağları, fıçılar, piknik masası, taş yol) — bu görsel **birebir `Menu/background.png`** ile aynıdır.
Ekranın **alt kısmında, yatayda ortalanmış**, yeşil mücevher gövdeli + altın/sarı çerçeveli geniş bir
buton var; üzerinde beyaz, kalın, gölgeli/konturlu yazıyla **"Level 1"** yazıyor.
Buton yaklaşık ekran genişliğinin %52'si kadar geniş, yüksekliği genişliğinin ~%27'si.
Buton dikey konumu: ekranın altından ~%13 yukarıda.
Butondan başka HİÇBİR UI elemanı yok (menü, ayar, para, ses ikonu vs. YOK).

### B2. `Docs/GuideImages/p1_all_levels_finished.png` (1151x2048) — PDF s.1, "All levels are finished"
B1 ile piksel piksel aynı sahne; tek fark butonun üzerindeki yazının **"Finished"** olması.
=> "finished text" tam olarak **`Finished`** dizesidir.

### B3. `Docs/GuideImages/p1_win_celebration.png` (987x1759) — PDF s.1, "Win Celebration"
LevelScene'in kazanma anı:
- Üstte mor HUD bandı: solda "Goal" sekme etiketi + altında krem panel (içinde taş/stone ikonu ve
  üzerinde **yeşil tik** = `UI/Gameplay/Top/goal_check.png`, hedef tamamlandı demek),
  sağda "Move" sekme etiketi + krem panel içinde kalan hamle sayısı **5**.
- Ekranın tamamına koyu (siyah, ~%60-70 opaklık) bir **karartma overlay**'i binmiş; arka plandaki
  manzara ve board karartılmış ama görünür.
- Ortada büyük, parlak **altın yıldız** (`UI/Gameplay/Celebration/star.png`) ve etrafına saçılmış
  onlarca küçük altın yıldız partikülü (`UI/Gameplay/Celebration/Particles/additive_particle_star.png`,
  additive blend).
- Yıldızın üstünde büyük, beyaz-krem, konturlu/gölgeli yazı: **"Perfect!"**
- Ekranın altında beyaz-krem yazı: **"Tap To Continue"**
- Board hâlâ arkada duruyor (küpler, ızgara çerçevesi görünüyor).

### B4. `Docs/GuideImages/p3_board_with_all_items.png` (490x868) — PDF s.3, "Board with all items"
Tam bir LevelScene ekranı. İçerdiği kanıtlar:
- **Üst HUD**: mor bant. Üstte iki "sekme" etiketi: sol **"Goal"**, sağ **"Move"**.
  Altlarında krem/açık sarı yuvarlak köşeli paneller:
  - **Goal paneli** (solda, geniş): içinde birden fazla hedef ikonu grid dizilimiyle:
    üst satırda kadeh (chalice) ikonu + sağ altında küçük sayı **23**, taş (stone) ikonu + sayı **12**;
    alt satırda vazo (vase) ikonu (sayısı ikonun sağ altında).
    => Goal paneli, seviyedeki **her engel türü için bir ikon + kalan adet** gösterir.
    => Kadeh sayacı **kalan kadeh sayısını** (toplam hedeften kalan) gösterir.
  - **Move paneli** (sağda, kare): büyük tek rakam **8** = kalan hamle.
- HUD'ın altında ince turuncu/altın ayırıcı çizgi (`UI/Gameplay/Top/top_ui.png` sprite'ının parçası).
- HUD'ın altında **arka plan olarak MainScene manzarası** (yel değirmeni, tarla, taş yol) görünüyor —
  yani LevelScene arka planı da `Menu/background.png` ile aynı alan görselidir.
- **Board**: altın/turuncu çerçeveli, içi siyah bir dikdörtgen (`UI/Gameplay/grid_background.png`,
  66x66 9-slice: altın kenarlık + siyah dolgu). Board yatayda ortalanmış.
- Grid: **10 sütun x 10 satır** görünür (kanıt: üstten 6 sıra küp, altta 4 sıra engel).
- Küpler 4 renk, her birinin kabartma ikonu var: kırmızı=alev, yeşil=yaprak, mavi=kalkan, sarı=şimşek.
- **İpucu (hint) kanıtı**: bazı yeşil küplerin üzerinde yaprak yerine **yıldız/patlama (TNT) ikonu**,
  bazı kırmızı/sarı küplerin üzerinde **roket ikonu** var => hint, küpün sprite'ını
  `Cubes/RocketState/*_rocket.png` veya `Cubes/TntState/*_tnt.png` ile değiştirerek gösterilir.
- Board üzerinde bir **TNT** (kahverengi fıçı, altın bantlı, yıldızlı) ve bir **dikey roket**
  (mavi-beyaz sarmal gövde, altın koni uçlar) duruyor.
- **Alt bölge — engeller:**
  - Sol altta **2x2 kadeh kutuları (Chalice Box)**: 4 adet 2x2 kutu yan yana/üst üste.
    Her biri yeşil dolaplı, **2 raflı**. Kutuların gösterdiği kadeh sayıları:
    biri **kapılı** (kapalı iki kanatlı kapı + turuncu fleur-de-lis arması) = **Door phase**;
    diğerleri **2 kadeh** (üst rafta 1, alt rafta 1), **6 kadeh** (üst 3, alt 3),
    **10 kadeh** (üst 5, alt 5 — DOLU).
    => Kadeh dizilimi: her raf en fazla **5** kadeh; N kadeh için alt raf `ceil(N/2)`, üst raf `floor(N/2)`.
  - Ortada **vazo (Vase)** sütunları: mor-beyaz kıvrımlı vazolar üst üste yığılı.
  - Sağda **taş (Stone)** blokları: 3x4'lük gri/bej kaya bloğu alanı.
- Engeller board'un en altında, küpler üstte — küpler engellerin üzerine düşmüş durumda.
- **Render sırası kanıtı**: alttaki küpler üstteki küplerin alt kenarını örtüyor
  => alt satır daha üstte (yüksek sortingOrder) çizilir.

### B5. `Docs/GuideImages/p3_rocket_hint.png` (466x310) — PDF s.3, "Rocket Hint"
Board'un 6x4'lük yakın çekimi. 4 adet **yeşil küp** birbirine komşu bir grup oluşturuyor ve
bu 4 küpün hepsinin üzerinde normal yaprak ikonu yerine **roket ikonu** (`green_rocket.png`) var.
Diğer tüm küpler normal ikonlarını (yaprak/alev/kalkan/şimşek) taşıyor.
=> **Hint kuralı kanıtı:** eligible grubun **her bir küpü** hint sprite'ına geçer, sadece biri değil.
=> 4'lü grup → **Rocket** hint (roket ikonu). (TNT hint'i B4'te 6+ gruplarda görülüyor.)

### B6. `Docs/GuideImages/p3_rocket_created_on_clicked_cell.png` (467x312) — PDF s.3,
"Rocket created on the clicked cell"
B5 ile **aynı board**, tıklamadan hemen sonraki kare:
- 4 yeşil küp yok olmuş; **tıklanan hücrede yatay roket** (`horizontal_rocket.png`) duruyor.
- Roketin bulunduğu hücrenin dışında kalan 3 boş hücre **siyah** (board arka planı) görünüyor —
  yani üstteki küpler **henüz düşmemiş**; roket oluşumu düşüşten önce görselleşiyor.
- Sağdaki 4 sarı küp artık **roket hint** ikonu taşıyor (yeni eligible grup oluşmuş).
=> **Sıra kanıtı:** grup yok ol → özel item tıklanan hücrede oluş → sonra gravity/refill → sonra hint tazele.

### B7. `Docs/GuideImages/p3_tnt_rocket_combo.png` (1039x1847) — PDF s.3, "TNT-Rocket Combo"
Tam ekran, patlama anı:
- HUD: Goal panelinde tek hedef — **taş ikonu + 24**; Move paneli **14**.
- Board 10 sütun x ~11 satır. Alt 3 satır tamamen **taş**.
- Ortada **"+ şeklinde 3x3 roket dizisi"** patlaması görselleşmiş:
  **3 komşu satır** boyunca yatay parlak altın/sarı ışın izleri ve **3 komşu sütun** boyunca dikey
  ışın izleri — birlikte kalın bir "artı/kafes" deseni oluşturuyor.
- İzlerin uçlarında, board kenarlarına doğru uçan **roket yarım parçaları**
  (`horizontal_rocket_part_left/right.png`, `vertical_rocket_part_top/bottom.png`) görünüyor:
  üstte 3 adet yukarı uçan parça, altta 3 adet aşağı uçan parça, solda 3 adet sola,
  sağda 3 adet sağa uçan parça = toplam 12 parça (6 roket x 2 parça).
- İzlerin üzerinde bol miktarda altın **yıldız partikülü** (`SpecialItems/Rocket/Particles/particle_star.png`)
  ve duman (`particle_smoke.png`) var; izlerin geçtiği hücreler siyaha (boş) dönmüş.
- Alt kısımda patlamanın değdiği taşlar **kırılma parçacıklarına** dönüşmüş
  (`Obstacles/Stone/Particles/particle_stone_0X.png`).
=> **TNT-Rocket combo kanıtı:** merkez hücre etrafındaki **3 satır** (r-1, r, r+1) ve **3 sütun**
  (c-1, c, c+1) üzerinden toplam **3 yatay + 3 dikey = 6 roket** aynı anda patlar.

---

## BÖLÜM C — ASSET ENVANTERİ (65 PNG + 10 level JSON = 75 dosya, proje kökünde hazır)

| Yol | Boyut (px) | Not |
|---|---|---|
| `Cubes/DefaultState/red.png` | 142x162 | alev ikonlu kırmızı küp |
| `Cubes/DefaultState/green.png` | 142x162 | yaprak ikonlu yeşil küp |
| `Cubes/DefaultState/blue.png` | 142x162 | kalkan ikonlu mavi küp |
| `Cubes/DefaultState/yellow.png` | 142x162 | şimşek ikonlu sarı küp |
| `Cubes/RocketState/{red,green,blue,yellow}_rocket.png` | 140x160 | roket hint küpleri |
| `Cubes/TntState/{red,green,blue,yellow}_tnt.png` | 140x160 | TNT hint küpleri |
| `Cubes/Particles/particle_{red,green,blue,yellow}.png` | 335x286 | küp kırılma parçası |
| `Obstacles/Vase/vase_01.png` | 142x162 | SAĞLAM vazo (health 2) |
| `Obstacles/Vase/vase_02.png` | 142x162 | ÇATLAK vazo (health 1) |
| `Obstacles/Vase/Particles/particle_vase_0{1,2,3}.png` | ~270x230 | vazo kırılma parçaları |
| `Obstacles/Stone/stone.png` | 142x162 | taş |
| `Obstacles/Stone/Particles/particle_stone_0{1,2,3}.png` | ~150x150 | taş kırılma parçaları |
| `Obstacles/ChaliceBox/ChaliceBoxBg.png` | 300x300 | 2 raflı yeşil dolap (2x2 hücre) |
| `Obstacles/ChaliceBox/ChaliceBoxDoors.png` | 300x300 | kapalı kapılar + fleur-de-lis (door phase) |
| `Obstacles/ChaliceBox/Chalice.png` | 77x90 | tek altın kadeh |
| `Obstacles/ChaliceBox/Particles/BaseParticles/chalice_box_particle_0{1..5}.png` | — | dolap kırılma parçaları |
| `Obstacles/ChaliceBox/Particles/DoorParticles/chalice_box_door_particle_0{1..9},10.png` | — | kapı kırılma parçaları |
| `SpecialItems/TNT/TNT.png` | 142x142 | fıçı TNT |
| `SpecialItems/TNT/Particles/particle_tnt_0{1,2}.png` | 320x320 | TNT patlama parçacığı |
| `SpecialItems/Rocket/horizontal_rocket.png` | 140x140 | yatay roket (bütün) |
| `SpecialItems/Rocket/vertical_rocket.png` | 140x140 | dikey roket (bütün) |
| `SpecialItems/Rocket/horizontal_rocket_part_left.png` | 140x140 | sola uçan yarım |
| `SpecialItems/Rocket/horizontal_rocket_part_right.png` | 140x140 | sağa uçan yarım |
| `SpecialItems/Rocket/vertical_rocket_part_top.png` | 140x140 | yukarı uçan yarım |
| `SpecialItems/Rocket/vertical_rocket_part_bottom.png` | 140x140 | aşağı uçan yarım |
| `SpecialItems/Rocket/Particles/particle_smoke.png` | 154x155 | roket izi dumanı |
| `SpecialItems/Rocket/Particles/particle_star.png` | 100x100 | roket izi yıldızı |
| `UI/Gameplay/grid_background.png` | 66x66 | altın çerçeveli siyah board zemini (9-slice) |
| `UI/Gameplay/Top/top_ui.png` | 1125x650 | mor HUD bandı + 2 krem panel + turuncu alt çizgi |
| `UI/Gameplay/Top/goal_check.png` | 47x43 | yeşil tik (hedef tamamlandı) |
| `UI/Gameplay/Popup/popup_base.png` | 1193x1594 | mor + altın çerçeveli popup gövdesi |
| `UI/Gameplay/Popup/popup_ribbon.png` | 962x327 | mor + altın başlık kurdelesi |
| `UI/Gameplay/Popup/close_button.png` | 197x197 | kırmızı yuvarlak X butonu |
| `UI/Gameplay/Celebration/star.png` | 223x210 | büyük altın yıldız |
| `UI/Gameplay/Celebration/Particles/additive_particle_star.png` | 70x70 | küçük yıldız partikülü (additive) |
| `UI/Menu/button.png` | 83x267 | yeşil buton gövdesi (9-slice) |
| `UI/Menu/button_frame.png` | 83x295 | altın buton çerçevesi (9-slice) |
| `Menu/background.png` | 1736x2893 | çiftlik/tarla alan görseli (9:16'ya yakın) |
| `Levels/level_01.json` … `level_10.json` | — | 10 seviye |

**Kritik gözlem:** Küp/vazo/taş sprite'ları **142x162** (kareden yüksek). Hücre adımı (cell pitch)
sprite **genişliğine** göre alınır; fazla yükseklik yukarı taşar (3B üst yüz efekti).
Roket/TNT sprite'ları 142x142 (kare). ChaliceBox 300x300 = 2x2 hücre.

---

## BÖLÜM D — 10 LEVEL JSON (VERBATIM)

> `grid` dizisi **sol alttan** başlar, yatay ilerler, **sağ üstte** biter.
> Aşağıda her level'ın satırları **ilk satır = en alt satır (y=0)** olacak şekilde yazılmıştır.

### Levels/level_01.json
```json
{"level_number":1,"grid_width":10,"grid_height":7,"move_count":15,"grid":[
  "s","s","s","s","s","s","s","s","s","s",
  "s","s","s","s","s","s","s","s","s","s",
  "b","b","b","b","b","b","g","g","g","g",
  "rand","rand","rand","rand","rand","rand","rand","rand","rand","rand",
  "rand","rand","rand","rand","rand","rand","rand","rand","rand","rand",
  "rand","rand","rand","rand","rand","rand","rand","rand","rand","rand",
  "rand","rand","rand","rand","rand","rand","rand","rand","rand","rand"]}
```

### Levels/level_02.json
```json
{"level_number":2,"grid_width":9,"grid_height":8,"move_count":30,"grid":[
  "v","v","v","v","v","v","v","v","v",
  "b","v","v","v","v","v","v","v","y",
  "b","r","v","v","v","v","v","g","y",
  "b","r","r","v","v","v","g","g","y",
  "b","r","r","y","v","b","g","g","y",
  "g","g","r","y","rand","r","g","b","b",
  "rand","g","g","rand","rand","rand","b","b","rand",
  "rand","rand","rand","rand","rand","rand","rand","rand","rand"]}
```

### Levels/level_03.json
```json
{"level_number":3,"grid_width":10,"grid_height":8,"move_count":20,"grid":[
  "cbBL","cbBR","b","cbBL","cbBR","cbBL","cbBR","y","cbBL","cbBR",
  "cbTL","cbTR","r","cbTL","cbTR","cbTL","cbTR","g","cbTL","cbTR",
  "r","r","r","b","b","y","vro","y","t","r",
  "rand","rand","rand","rand","rand","g","rand","b","b","g",
  "rand","rand","rand","rand","rand","rand","rand","rand","rand","rand",
  "rand","rand","rand","rand","rand","rand","rand","rand","rand","rand",
  "rand","rand","rand","rand","rand","rand","rand","rand","rand","rand",
  "rand","rand","rand","rand","rand","rand","rand","rand","rand","rand"]}
```

### Levels/level_04.json
```json
{"level_number":4,"grid_width":7,"grid_height":8,"move_count":20,"grid":[
  "s","s","s","r","y","s","s",
  "s","s","s","r","y","s","s",
  "cbBL","cbBR","s","r","y","v","v",
  "cbTL","cbTR","s","r","y","v","v",
  "rand","rand","b","r","b","s","s",
  "rand","rand","y","r","g","rand","rand",
  "rand","rand","rand","b","rand","rand","rand",
  "rand","rand","rand","r","rand","rand","rand"]}
```

### Levels/level_05.json
```json
{"level_number":5,"grid_width":9,"grid_height":9,"move_count":23,"grid":[
  "rand","rand","hro","v","vro","v","hro","rand","rand",
  "rand","rand","v","v","v","v","v","rand","rand",
  "rand","rand","vro","v","hro","v","vro","rand","rand",
  "rand","rand","v","v","v","v","v","rand","rand",
  "rand","rand","hro","v","vro","v","hro","rand","rand",
  "rand","rand","v","v","v","v","v","rand","rand",
  "rand","rand","vro","v","hro","v","vro","rand","rand",
  "rand","rand","v","v","v","v","v","rand","rand",
  "rand","rand","hro","v","t","v","hro","rand","rand"]}
```

### Levels/level_06.json
```json
{"level_number":6,"grid_width":8,"grid_height":9,"move_count":23,"grid":[
  "t","hro","vro","rand","rand","vro","hro","vro",
  "rand","rand","rand","rand","rand","rand","rand","rand",
  "rand","rand","rand","rand","rand","rand","rand","rand",
  "r","r","b","b","r","r","b","b",
  "g","g","y","y","g","g","y","y",
  "r","r","b","b","r","r","b","b",
  "vro","vro","vro","t","t","vro","vro","vro",
  "v","v","v","v","v","v","v","v",
  "v","v","v","v","v","v","v","v"]}
```

### Levels/level_07.json
```json
{"level_number":7,"grid_width":9,"grid_height":8,"move_count":24,"grid":[
  "cbBL","cbBR","s","s","t","s","s","cbBL","cbBR",
  "cbTL","cbTR","s","rand","rand","rand","s","cbTL","cbTR",
  "s","s","b","rand","rand","rand","g","s","s",
  "s","rand","b","rand","rand","rand","g","rand","s",
  "rand","rand","b","rand","hro","rand","g","rand","rand",
  "rand","rand","b","rand","hro","rand","g","rand","rand",
  "y","y","y","y","v","r","r","r","r",
  "y","y","v","y","v","r","v","r","r"]}
```

### Levels/level_08.json
```json
{"level_number":8,"grid_width":9,"grid_height":7,"move_count":18,"grid":[
  "s","s","s","s","s","s","s","s","s",
  "s","g","t","s","v","s","t","g","s",
  "s","r","y","s","v","s","y","b","s",
  "s","g","t","s","v","s","t","g","s",
  "rand","y","b","s","v","s","r","y","rand",
  "rand","b","g","b","v","r","g","r","rand",
  "rand","rand","rand","rand","rand","rand","rand","rand","rand"]}
```

### Levels/level_09.json
```json
{"level_number":9,"grid_width":8,"grid_height":9,"move_count":20,"grid":[
  "y","y","b","g","y","rand","cbBL","cbBR",
  "y","b","g","b","b","t","cbTL","cbTR",
  "b","b","r","b","y","y","cbBL","cbBR",
  "r","r","b","r","y","y","cbTL","cbTR",
  "g","y","y","g","y","y","g","b",
  "cbBL","cbBR","g","r","rand","rand","rand","rand",
  "cbTL","cbTR","vro","g","b","g","rand","rand",
  "cbBL","cbBR","r","r","r","b","rand","rand",
  "cbTL","cbTR","r","r","r","r","g","rand"]}
```

### Levels/level_10.json
```json
{"level_number":10,"grid_width":10,"grid_height":8,"move_count":10,"grid":[
  "hro","vro","vro","vro","vro","vro","vro","vro","vro","vro",
  "s","s","s","b","b","b","b","s","s","s",
  "s","b","b","s","b","b","s","b","b","s",
  "s","b","b","s","b","b","s","b","s","s",
  "s","b","b","s","b","b","s","b","b","b",
  "s","b","b","s","b","b","s","b","b","s",
  "s","s","s","b","b","b","b","s","s","b",
  "vro","hro","b","b","b","b","b","b","b","b"]}
```

---

## BÖLÜM E — LEVEL İSTATİSTİKLERİ (doğrulama için türetilmiş)

| Level | W | H | W*H | grid uzunluğu | Moves | Vase | Stone | ChaliceBox (2x2 adet) | Rocket(vro/hro) | TNT | rand | sabit renk |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 10 | 7 | 70 | 70 (OK) | 15 | 0 | 20 | 0 | 0 (v:0/h:0) | 0 | 40 | 10 |
| 2 | 9 | 8 | 72 | 72 (OK) | 30 | 25 | 0 | 0 | 0 (v:0/h:0) | 0 | 15 | 32 |
| 3 | 10 | 8 | 80 | 80 (OK) | 20 | 0 | 0 | 4 | 1 (v:1/h:0) | 1 | 46 | 16 |
| 4 | 7 | 8 | 56 | 56 (OK) | 20 | 4 | 14 | 1 | 0 (v:0/h:0) | 0 | 18 | 16 |
| 5 | 9 | 9 | 81 | 81 (OK) | 23 | 30 | 0 | 0 | 14 (v:6/h:8) | 1 | 36 | 0 |
| 6 | 8 | 9 | 72 | 72 (OK) | 23 | 16 | 0 | 0 | 11 (v:9/h:2) | 3 | 18 | 24 |
| 7 | 9 | 8 | 72 | 72 (OK) | 24 | 4 | 12 | 2 | 2 (v:0/h:2) | 1 | 23 | 22 |
| 8 | 9 | 7 | 63 | 63 (OK) | 18 | 5 | 23 | 0 | 0 (v:0/h:0) | 4 | 13 | 18 |
| 9 | 8 | 9 | 72 | 72 (OK) | 20 | 0 | 0 | 4 | 1 (v:1/h:0) | 1 | 10 | 44 |
| 10 | 10 | 8 | 80 | 80 (OK) | 10 | 0 | 27 | 0 | 12 (v:10/h:2) | 0 | 0 | 41 |

**Tüm level'larda geçen kod kümesi:** `b`=91, `cbBL`=11, `cbBR`=11, `cbTL`=11, `cbTR`=11, `g`=41, `hro`=14, `r`=50, `rand`=219, `s`=96, `t`=11, `v`=84, `vro`=27, `y`=41

**Doğrulama:** her level'da `cbTL`=`cbTR`=`cbBL`=`cbBR` adedi eşit olmalı ve her 2x2 blok
sol-alt=`cbBL`, sağ-alt=`cbBR`, sol-üst=`cbTL`, sağ-üst=`cbTR` şeklinde dizilmiş olmalı.
- level_01: chalice box yerleşimi **OK** (0 kutu)
- level_02: chalice box yerleşimi **OK** (0 kutu)
- level_03: chalice box yerleşimi **OK** (4 kutu)
- level_04: chalice box yerleşimi **OK** (1 kutu)
- level_05: chalice box yerleşimi **OK** (0 kutu)
- level_06: chalice box yerleşimi **OK** (0 kutu)
- level_07: chalice box yerleşimi **OK** (2 kutu)
- level_08: chalice box yerleşimi **OK** (0 kutu)
- level_09: chalice box yerleşimi **OK** (4 kutu)
- level_10: chalice box yerleşimi **OK** (0 kutu)

**Grid boyut kuralı doğrulaması (6..10):** tüm level'lar 6..10 aralığında ✔

# SPEC_CHECKLIST.md — PDF'ten çıkarılmış ATOMİK gereksinim listesi

Kaynak: `MakeBlastGameGuide.pdf` (4 sayfa). Her satır, PDF'teki bir cümlenin/maddenin
bölünemez tek bir gereksinimidir. CLAUDE.md kalite kontrolünde **her R-kodu** için
"CLAUDE.md'nin hangi bölümü karşılıyor?" sorusu cevaplanmalıdır. Karşılıksız tek bir R kalmamalı.

## Giriş (Intro)
| # | Gereksinim | PDF alıntısı |
|---|---|---|
| R01 | Basit, **level tabanlı mobil oyun** yapılacak | "create a simple, level-based mobile game" |
| R02 | **Unity ve C#** ile uygulanacak | "Implementation should be done in Unity and C#" |
| R03 | Oyun **Unity Editor'de oynanabilir** olacak | "The game must be playable on Unity Editor" |
| R04 | AI araçları kullanılabilir, ama kodun nasıl çalıştığı bilinmeli | "You can use AI tools to code the case, but you are expected to know how the code works" |

## Flow
| # | Gereksinim | PDF alıntısı |
|---|---|---|
| R05 | Oyun açılınca kullanıcı **MainScene**'de bir **LevelButton** görecek | "When the user launches the game, s/he will see a LevelButton in the MainScene" |
| R06 | LevelButton kullanıcının **mevcut level'ını** gösterecek | "LevelButton displays the user's current level" |
| R07 | Tüm level'lar bitince LevelButton **finished text** gösterecek | "When all levels are finished, the LevelButton should display finished text" |
| R08 | MainScene arka planı bir **alan (area) görseli** olacak | "The background of the MainScene should be an area image" |
| R09 | LevelButton'a basınca **mevcut level'a göre LevelScene** yüklenecek | "After tapping the LevelButton, LevelScene should be loaded according to the current level" |
| R10 | Kazanınca **kutlama partikülleri ve animasyonu** gösterilecek | "Celebration particles and animation should be shown to the user" |
| R11 | Kazanınca **MainScene yüklenecek** | "MainScene should be loaded" |
| R12 | Kaybedince **fail popup** gösterilecek | "A fail popup should be shown to the user" |
| R13 | Fail popup'ta **close button** ile MainScene'e dönüş olacak | "options to return to MainScene with a close button" |
| R14 | Fail popup'ta **try again button** ile level tekrar oynanacak | "replay the level with a try again button" |
| R15 | Kullanıcının **son oynadığı level numarası yerelde kalıcı** olacak | "The user's last played level number should be persisted locally" |
| R16 | Unity yeniden başlatılınca LevelButton **kalıcı numarayı** gösterecek | "When Unity is restarted, the LevelButton should display the persisted level number" |
| R17 | Son oynanan level numarasını ayarlayan bir **Unity editor menu item** olacak | "A Unity editor menu item should be implemented to set the last played level number" |

## Gameplay — genel
| # | Gereksinim | PDF alıntısı |
|---|---|---|
| R18 | Amaç: engelleri yanlarındaki küpleri patlatarak veya özel item kullanarak temizlemek | "The goal is to clear all obstacles by blasting cubes near them or using Special Items" |

## Mechanics
| # | Gereksinim | PDF alıntısı |
|---|---|---|
| R19 | **Dikdörtgen grid**, her hücrede **tek item** | "There is a rectangular grid where each cell can have one item" |
| R20 | Grid genişlik ve yüksekliği **6..10** olabilir | "The grid can have a width and height of six to ten cells" |
| R21 | **4 tür (renk) küp** vardır | "There are four types (colors) of Cubes" |
| R22 | Aynı renkten **en az 2 komşu küp**, gruptaki herhangi bir küpe tıklanarak patlatılır | "At least 2 adjacent cubes with the same color can be blasted by tapping any cube in the group" |
| R23 | Komşuluk **yalnızca yatay/dikey doğrudan komşu** | "Adjacent cubes should be direct neighbors, either horizontally or vertically" |
| R24 | Tüm düşen nesneler **yalnızca dikey yönde** boş hücrelere düşer | "All falling objects can fall down to empty cells only in the vertical direction" |
| R25 | **Yeni rastgele küpler grid'in üstünden** düşer | "New random cubes should fall from atop the grid" |
| R26 | Düşme mekaniği ve animasyonları **kodla** yazılacak, **Physics veya Unity animasyonlarıyla değil** | "Fall mechanics and animations should be implemented by coding, not Physics or Unity animations" |
| R27 | Küpler diğer küplerin, özel itemlerin veya engellerin **içinden geçemez** | "Cubes cannot fall through other cubes, special items, or obstacles" |
| R28 | **Geçerli bir tap işleminden sonra bir hamle harcanır** | "A move is spent after a valid tap operation" |
| R29 | Level, **verilen hamle sayısı içinde tüm engeller temizlenirse** kazanılır | "The level will be won if all obstacles are cleared within a given move count" |

## Special Item
| # | Gereksinim | PDF alıntısı |
|---|---|---|
| R30 | Patlayan küp grubu **>= 4** ise küpler **tıklanan hücreye animasyonla gider** ve **özel item** oluşur | "When the blasted cube group count is greater than or equal to 4, cubes need to animate to the clicked cell and create a Special Item" |
| R31 | Grup **4 veya 5** ise **rastgele (Yatay/Dikey) Rocket** oluşur | "If the count is equal to 4 or 5 a random (Horizontal/Vertical) Rocket will be created" |
| R32 | Grup **>= 6** ise **TNT** oluşur | "if the count is greater than or equal to 6 a TNT will be created" |
| R33 | Özel item **tıklanan küpün konumunda** oluşur | "Special items will be created at the location of the tapped cube" |
| R34 | Özel itemler **tıklanınca** patlar | "Special items will explode when tapped" |
| R35 | Özel itemler **başka bir özel item tarafından hasar alınca** patlar | "or get damaged by another special item" |
| R36 | Özel itemler **yalnızca dikey yönde** boş hücrelere düşer | "Special items will fall down to empty cells only in the vertical direction" |
| R37 | Özel item oluşturmaya **uygun (eligible)** küp grupları, üzerlerinde **özel item logosunu ipucu olarak** gösterir | "Cube groups should display a special item logo as a hint on them if they are eligible to create one" |

## Special Item Explosions
| # | Gereksinim | PDF alıntısı |
|---|---|---|
| R38 | Roketler **2 parçaya ayrılır**, **zıt yönlere** hareket eder | "Rockets split into 2 parts which move in opposite directions" |
| R39 | Roket parçaları geçtikleri hücrelere **tek tek (one by one)** hasar verir | "damaging cells one by one as they pass over them" |
| R40 | TNT **5x5 alanda** patlar | "TNTs explode in a 5x5 area" |
| R41 | **Bitişik özel item grupları** tıklanınca **combo patlaması** yaratır | "Adjacent special item groups create a combo explosion when tapped" |
| R42 | Tüm özel itemler **tıklanan hücreye animasyonla gider** ve **tek bir combo** olarak, **o hücre merkezli**, combo tipine göre patlar | "All special items should animate to the tapped cell and explode as a single combo, centered at that cell, according to the type of the combo" |
| R43 | Özel itemlerin **bireysel patlamaları yok sayılır** | "Individual explosions of special items are ignored" |
| R44 | Combo **yalnızca roketlerden** oluşuyorsa **Rocket-Rocket combo**'dur | "If the combo is made up only of rockets, it is a Rocket-Rocket combo" |
| R45 | Rocket-Rocket combo: **+ şeklinde 2 dik roket** patlaması | "It creates an explosion of 2 perpendicular rockets in a + shape" |
| R46 | Combo **en az 2 TNT** içeriyorsa **TNT-TNT combo**'dur | "If the combo is made up of at least 2 TNTs, it is a TNT-TNT combo" |
| R47 | TNT-TNT combo **7x7 alanda** patlar | "which explodes in a 7x7 area" |
| R48 | Combo **1 TNT + 1 veya daha fazla roket** içeriyorsa **TNT-Rocket combo**'dur | "If the combo includes 1 TNT and 1 or more rockets, it is a TNT-Rocket combo" |
| R49 | TNT-Rocket combo: **+ şeklinde 3x3 patlayan roket dizisi** | "It creates a 3x3 array of exploding rockets in a + shape" |

## Obstacles — genel
| # | Gereksinim | PDF alıntısı |
|---|---|---|
| R50 | **Engeller level'ların hedefidir**; verilen hamle içinde hepsi temizlenmeli | "Obstacles are goals of levels. Users should clear all obstacles to win the level within a given move count" |
| R51 | **Üç tür engel** vardır | "There are three types of obstacles" |

## Vase
| # | Gereksinim | PDF alıntısı |
|---|---|---|
| R52 | **Bitişik patlamadan** veya **özel item patlamasından** hasar alır | "Takes damage from an adjacent blast, or from a special item explosion" |
| R53 | **Boş hücrelere düşer** | "Falls down to empty cells" |
| R54 | **İki hasarla** temizlenir | "Can be cleared with two damages" |
| R55 | **Tek bir blast'tan en fazla bir hasar** alır | "It takes no more than one damage from a single blast" |
| R56 | Referans: Royal Match Level 51 | "See Royal Match Level 51 for reference" |

## Stone
| # | Gereksinim | PDF alıntısı |
|---|---|---|
| R57 | **Yalnızca özel item patlamasından** hasar alır | "Takes damage only from a special item explosion" |
| R58 | **Boş hücrelere düşmez** | "Does not fall down to empty cells" |
| R59 | **Tek hasarla** temizlenir | "Can be cleared with one damage" |
| R60 | Referans: Royal Match Level 61 | "See Royal Match Level 61 for reference" |

## Chalice Box
| # | Gereksinim | PDF alıntısı |
|---|---|---|
| R61 | **Bitişik patlamadan** veya **özel item patlamasından** hasar alır | "Takes damage from an adjacent blast, or from a special item explosion" |
| R62 | **2x2 item**'dır ve **boş hücrelere düşmez** | "It is a 2x2 item and it does not fall down to empty cells" |
| R63 | **Door phase**: her hasar kaynağı, kaç hücreye isabet ettiğinden bağımsız olarak **tam 1 hasar** verir | "Door phase: Each damage source deals exactly 1 damage, regardless of how many cells are hit" |
| R64 | Kapının yok edilmesi **sonraki faza** geçirir | "Destroying the door moves it to the next phase" |
| R65 | **Chalice phase**: özel item patlamaları **etkilenen hücre sayısı kadar** hasar verir | "Chalice phase: Special item explosions deal damage equal to the number of affected cells" |
| R66 | Chalice phase: bitişik patlamalar **komşu küp sayısı kadar** hasar verir | "Adjacent blasts deal damage equal to the number of adjacent cubes" |
| R67 | Örnek: bir **roket 2 hasar**, **8 komşu küplü bitişik patlama 8 hasar** verir | "For example a rocket deals 2 damage, an adjacent blast with 8 neighbour cubes deals 8 damage" |
| R68 | **Her 1 hasar puanı 1 kadeh toplar** | "Each point of damage collects 1 chalice" |
| R69 | Hedef: **10 kadeh topla** | "Goal: Collect 10 chalices" |
| R70 | Referans: Royal Kingdom Level 21 | "See Royal Kingdom Level 21 for reference" |

## Levels
| # | Gereksinim | PDF alıntısı |
|---|---|---|
| R71 | **10 level'ın tamamı** projede bulunacak | "All 10 levels should be included in the project to make them available to users for the initial launch" |
| R72 | `level_number` alanı: level numarası | "level_number: number of the level" |
| R73 | `grid_width` alanı: grid genişliği | "grid_width: width of the grid" |
| R74 | `grid_height` alanı: grid yüksekliği | "grid_height: height of the grid" |
| R75 | `move_count` alanı: level için verilen hamle sayısı | "move_count: given move count for the level" |
| R76 | `grid` dizisi **sol alttan başlar, yatay ilerler, sağ üstte biter** | "a list of items starts from the bottom left of the grid and continues horizontally, ends at the top right of the grid" |
| R77 | `r` = Red | "r: Red" |
| R78 | `g` = Green | "g: Green" |
| R79 | `b` = Blue | "b: Blue" |
| R80 | `y` = Yellow | "y: Yellow" |
| R81 | `rand` = rastgele renklerden biri (r, g, b, y) | "rand: One of random colors(r, g, b, y)" |
| R82 | `vro` = Vertical Rocket | "vro: Vertical Rocket" |
| R83 | `hro` = Horizontal Rocket | "hro: Horizontal Rocket" |
| R84 | `t` = TNT | "t: TNT" |
| R85 | `s` = Stone | "s: Stone" |
| R86 | `v` = Vase | "v: Vase" |
| R87 | `cbTL` = Chalice Box Top Left Corner | "cbTL: Chalice Box Top Left Corner" |
| R88 | `cbTR` = Chalice Box Top Right Corner | "cbTR: Chalice Box Top Right Corner" |
| R89 | `cbBL` = Chalice Box Bottom Left Corner | "cbBL: Chalice Box Bottom Left Corner" |
| R90 | `cbBR` = Chalice Box Bottom Right Corner | "cbBR: Chalice Box Bottom Right Corner" |

## Notes
| # | Gereksinim | PDF alıntısı |
|---|---|---|
| R91 | **Unity 6000.3.10f1** ve C#, **built-in renderer** | "Unity 6000.3.10f1 and C# should be used in the implementation with Unity's built-in renderer" |
| R92 | Kod **OOP ilkelerini** (encapsulation, inheritance, polymorphism) izleyecek | "Your code should follow Object Oriented Programming (OOP) principles such as encapsulation, inheritance, and polymorphism" |
| R93 | Yapı, **yeni ekleme ve değişiklikleri kolaylaştıracak** şekilde iyi tasarlanacak | "The structure should be well-designed to make new additions and changes easily" |
| R94 | Animasyonlar için **üçüncü parti tween kütüphanesi** kullanılabilir | "You can use third-party tween libraries for animations" |
| R95 | **Zenject gibi üçüncü parti DI kütüphaneleri kullanılmayacak** | "You shouldn't use third-party dependency injection libraries like Zenject" |
| R96 | Oyun **portre (9:16)** yönünü destekleyecek | "The game should support portrait (9:16) orientation" |
| R97 | Animasyonlar elden geldiğince **güzel** yapılacak | "Try to make nice animations as best as you can" |
| R98 | Animasyonlar için Royal Match, Royal Kingdom ve benzeri blast oyunları incelenebilir | "You can analyze Royal Match, Royal Kingdom and also similar blast games for animations" |

## Submission
| # | Gereksinim | PDF alıntısı |
|---|---|---|
| R99 | Editor'den **oynanabilir bir Unity projesi** teslim edilecek | "You need to submit a Unity project from the editor that is playable" |
| R100 | **Private GitHub reposu** `software.engineering.study@dreamgames.com` ile paylaşılacak | "You need to share a private GitHub repository with software.engineering.study@dreamgames.com" |

## Görsellerden çıkan gereksinimler
| # | Gereksinim | Kaynak görsel |
|---|---|---|
| V01 | "finished text" tam olarak **`Finished`** dizesidir | `p1_all_levels_finished.png` |
| V02 | MainScene'de LevelButton dışında UI elemanı yoktur; buton alt-orta konumdadır | `p1_level_1_button.png` |
| V03 | MainScene arka planı `Menu/background.png` (çiftlik/tarla alan görseli) | `p1_level_1_button.png` |
| V04 | LevelScene HUD'ı: üstte mor bant, sol **Goal** paneli, sağ **Move** paneli | `p3_board_with_all_items.png` |
| V05 | Goal paneli, her engel türü için ikon + **kalan sayı** gösterir | `p3_board_with_all_items.png` |
| V06 | Hedef tamamlanınca sayı yerine **yeşil tik** (`goal_check.png`) gösterilir | `p1_win_celebration.png` |
| V07 | Move paneli kalan hamleyi büyük tek rakamla gösterir | `p3_board_with_all_items.png`, `p3_tnt_rocket_combo.png` |
| V08 | Board zemini `grid_background.png` ile altın çerçeveli siyah dikdörtgendir, yatayda ortalıdır | `p3_board_with_all_items.png` |
| V09 | LevelScene arka planında da alan görseli görünür | `p3_board_with_all_items.png` |
| V10 | Hint, eligible grubun **her küpüne** uygulanır (tek küpe değil) | `p3_rocket_hint.png` |
| V11 | Hint sprite'ı küpün rengini korur (`{renk}_rocket.png` / `{renk}_tnt.png`) | `p3_rocket_hint.png`, `p3_board_with_all_items.png` |
| V12 | Özel item tıklanan hücrede belirir; komşu hücreler o anda boştur (düşüş sonradan) | `p3_rocket_created_on_clicked_cell.png` |
| V13 | Hint'ler hamle çözümünden sonra tazelenir (yeni gruplar hint kazanır) | `p3_rocket_created_on_clicked_cell.png` |
| V14 | TNT-Rocket combo = merkez etrafında **3 satır + 3 sütun** = **6 roket** (12 uçan parça) | `p3_tnt_rocket_combo.png` |
| V15 | Roket patlamalarında parçalar board kenarına uçar, arkalarında yıldız/duman izi bırakır | `p3_tnt_rocket_combo.png` |
| V16 | Vase iki görsel duruma sahiptir: `vase_01.png` (sağlam), `vase_02.png` (çatlak) | asset + `p3_board_with_all_items.png` |
| V17 | ChaliceBox door fazında `ChaliceBoxDoors.png`, chalice fazında dolap + N kadeh gösterir | `p3_board_with_all_items.png` |
| V18 | ChaliceBox 2 raflıdır, raf başına en fazla 5 kadeh; N için alt raf `ceil(N/2)`, üst raf `floor(N/2)` | `p3_board_with_all_items.png` |
| V19 | Win celebration: karartma + büyük altın yıldız + yıldız partikülleri + "Perfect!" + "Tap To Continue" | `p1_win_celebration.png` |
| V20 | Render sırası: alt satırdaki itemler üst satırdakilerin üzerine çizilir | `p3_board_with_all_items.png` |

<h1 align="center">Blast</h1>

<p align="center">
  <em>A level-based mobile puzzle game built for the Dream Games Software Engineering Case Study.</em>
</p>

<p align="center">
  <img alt="Unity" src="https://img.shields.io/badge/Unity-6000.3.10f1-000?style=flat-square&logo=unity">
  <img alt="C#" src="https://img.shields.io/badge/C%23-.NET%20Standard%202.1-512BD4?style=flat-square">
  <img alt="Pipeline" src="https://img.shields.io/badge/Renderer-Built--in-2ea44f?style=flat-square">
  <img alt="Orientation" src="https://img.shields.io/badge/Portrait-9%3A16-2ea44f?style=flat-square">
  <img alt="Dependencies" src="https://img.shields.io/badge/3rd--party%20runtime%20deps-none-2ea44f?style=flat-square">
</p>

<p align="center">
  <img src="Docs/Screenshots/03_board_with_all_items.png" width="290">
  <img src="Docs/Screenshots/10_tnt_rocket_combo.gif" width="290">
</p>

---

Tap a group of same-coloured cubes and they blast. Blast enough of them at once and the group
collapses into a rocket or a TNT. Chain those together and the board comes apart in one go.
Behind every level is a goal: clear the vases, the stones and the chalice boxes before the moves
run out.

Ten levels ship with the game, all defined by JSON files and loaded at runtime.

---

## Contents

- [The game](#the-game) · [Rules](#the-rules) · [Running it](#running-it)
- [Architecture](#architecture) · [OOP in practice](#oop-in-practice) · [Engineering notes](#engineering-notes)
- [Verification](#verification) · [Project layout](#project-layout)
- [Prompts, and an efficient way to use agentic LLMs](#prompts-and-an-efficient-way-to-use-agentic-llms-on-a-case-like-this)

---

## The game

### Starting out

The game opens on the **MainScene**: one button, showing the level you are on. Your progress is
stored locally, so closing Unity and coming back keeps you where you left off. Once all ten levels
are behind you, the button simply reads **Finished** and stops responding.

<p align="center">
  <img src="Docs/Screenshots/01_main_scene_level_button.png" width="250">
  <img src="Docs/Screenshots/02_main_scene_finished.png" width="250">
</p>

### Blasting

Two adjacent cubes of the same colour are enough. They pop, everything above them falls into the
gap, and fresh cubes drop in from above the grid — all of it hand-written, frame by frame, with no
physics engine and no Animator involved.

<p align="center">
  <img src="Docs/Screenshots/04_cube_blast.gif" width="270">
</p>

### Special items

Blast four or five cubes at once and they fly into the cell you tapped and fuse into a **rocket**.
Six or more, and you get a **TNT**. You never have to guess: any group large enough to produce one
wears the icon of what it will become, right on the cubes.

A rocket splits in two and sweeps its row or column, damaging cells one by one as it passes. A TNT
takes out a 5×5 area. Tap two special items sitting next to each other and they gather into a single
combo — three flavours of it, each with its own blast shape.

<p align="center">
  <img src="Docs/Screenshots/08_tnt_explosion.png" width="250">
  <img src="Docs/Screenshots/05_tnt_rocket_combo.png" width="250">
</p>

### Obstacles

Obstacles are what you are actually playing for. Vases crack before they break and fall into gaps
like cubes do. Stones ignore ordinary blasts entirely — only a special item can shift them. Chalice
boxes take up 2×2 cells, never move, and have to be opened before their ten chalices can be
collected.

### Winning and losing

Clear every obstacle within the move count and the board dims for a celebration. Run out of moves
first and a popup offers a way back to the menu or another attempt.

<p align="center">
  <img src="Docs/Screenshots/09_win_celebration.gif" width="270">
  <img src="Docs/Screenshots/07_fail_popup.png" width="270">
</p>

---

## The rules

**Cube groups.** Neighbours are horizontal and vertical only — never diagonal.

| Group size | Result |
| :-- | :-- |
| 1 | Not a valid tap. No move is spent. |
| 2 – 3 | Blasts in place. |
| 4 – 5 | Cubes gather to the tapped cell → **Rocket** (horizontal or vertical, at random). |
| ≥ 6 | Cubes gather to the tapped cell → **TNT**. |

**Explosions.**

| Trigger | Shape |
| :-- | :-- |
| Rocket | Splits into two halves that sweep the full row or column, damaging cells one by one |
| TNT | 5×5 area |
| Rocket + Rocket | Two perpendicular rockets — a full row *and* a full column |
| TNT + TNT (≥ 2 TNTs) | 7×7 area |
| TNT + Rocket (1 TNT, ≥ 1 rocket) | 3×3 array of rockets — three full rows and three full columns, six rockets in all |

Combos are decided in that order, so two TNTs plus a rocket is a TNT-TNT combo. Individual
explosions are discarded; the group detonates once, centred on the cell you tapped.

**Obstacles.**

| | Vase | Stone | Chalice Box |
| :-- | :-- | :-- | :-- |
| Damaged by adjacent blast | ✅ | ❌ | ✅ |
| Damaged by special explosion | ✅ | ✅ | ✅ |
| Falls into empty cells | ✅ | ❌ | ❌ |
| Size | 1×1 | 1×1 | **2×2** |
| To clear | 2 damage, at most 1 per blast | 1 damage | Break the door, then collect 10 chalices |

In its chalice phase, a box counts damage rather than absorbing it: a special explosion deals as
much damage as the cells it covers, and an adjacent blast deals as much as the cubes touching the
box. A rocket crossing it is worth 2; a blast that surrounds it on all eight sides is worth 8.

---

## Running it

Open the project with **Unity 6000.3.10f1** and press Play. That is the whole setup — the game
starts from `MainScene` regardless of which scene is currently open, and the Game view is pinned to
1080×1920 automatically.

Useful editor menus:

| Menu | What it does |
| :-- | :-- |
| `BlastGame ▸ Set Level ▸ Level 1…10` | Sets the persisted level number |
| `BlastGame ▸ Set Level ▸ Custom…` | Same, with a slider (1–11; 11 means *finished*) |
| `BlastGame ▸ Reset Progress` | Back to level 1 |
| `BlastGame ▸ Play From MainScene` | Toggle — forces Play to start at `MainScene` |
| `BlastGame ▸ Setup ▸ 1) 2) 3)` | Regenerates configs, prefabs, scenes and the Game view size from code |

Every asset in the project — ScriptableObjects, prefabs, both scenes — is **generated by code**
rather than assembled by hand in the Inspector. That keeps the setup reproducible and reviewable:
if a prefab reference goes missing, the fix is a menu click, not an afternoon of dragging objects.

---

## Architecture

Five layers, and dependencies only ever point downwards.

```
Data        LevelData · LevelRepository · ProgressService        (pure C#, no scene knowledge)
   ↓
Model       GridPosition · BoardModel                            (pure C#, no Unity rendering)
   ↓
Gameplay    LevelSession · MoveExecutor · MatchFinder · BlastResolver
            ComboResolver · ExplosionResolver · GravitySystem
            CubeSpawner · GoalTracker · HintService · InputRouter
   ↓
View / UI   BoardView · GridItem hierarchy · TopBarView · popups
   ↓
VFX         VfxService · ParticleBurst · RocketTrailVfx · FallAnimator · ITweenRunner
```

The board model never learns about sprites, the gameplay systems never reach into the UI, and the
VFX layer sits at the very edge — pull it out and every rule still behaves identically, because
effects are requested through `VfxService.InstanceOrNull?.…` and a missing service is simply a
no-op.

**Composition roots.** Objects are wired in exactly two places: `MainSceneController.Start()` and
`LevelSession.Start()`. Nothing else calls `new` on a system, and nothing anywhere calls
`FindObjectOfType`.

**Singletons, sparingly.** Three, each with a stated reason:

| Class | Lifetime | Why |
| :-- | :-- | :-- |
| `GameManager` | Persistent | One application root above the scene lifecycle; keeps progress and level data alive across scene loads |
| `LevelSession` | Per scene | The single anchor a freshly loaded scene's UI can find |
| `VfxService` | Per scene | Effects are requested from inside items themselves; injecting a reference would tie `GridItem` to the VFX layer |

Everything else — twelve gameplay systems, every view — receives its dependencies through a
constructor or an `Initialize(...)` call.

---

## OOP in practice

The case asks for encapsulation, inheritance and polymorphism. Here is where each one actually
earns its place.

### Encapsulation

`BoardModel` owns a `GridItem[,]` and never lets it out. Callers get behaviour, not the array:

```csharp
public GridItem this[GridPosition p] => IsInside(p) ? _cells[p.X, p.Y] : null;
public bool IsEmpty(GridPosition p);
public void Place(GridItem item, GridPosition p);
public void Clear(GridPosition p);
```

`Place` and `Clear` write the *same reference* into every cell an item covers, which is what lets a
2×2 chalice box exist as one object across four cells without a single caller knowing about it.

### Inheritance

One abstract root, two intermediate layers, six concrete types:

```
GridItem  (abstract)
├── CubeItem                          : IFallable
├── SpecialItem  (abstract)           : IFallable
│   ├── RocketItem
│   └── TntItem
└── ObstacleItem (abstract)           : IDamageable
    ├── VaseObstacle
    ├── StoneObstacle
    └── ChaliceBoxObstacle
```

### Polymorphism

This is the part that keeps the systems small. `GravitySystem` moves items without knowing what
they are — it asks:

```csharp
if (!item.CanFall)                       // Stone and ChaliceBox say false
{
    writeY = item.Position.Y + item.Footprint.y;   // barrier: stack on top of it
    continue;
}
```

`Footprint` is why the same three lines handle a 2×2 box and a 1×1 vase. Damage works the same way
— `BlastResolver` hands out a `DamageInfo` and lets the target decide:

```csharp
// StoneObstacle — "Takes damage only from a special item explosion."
if (info.SourceType != DamageSourceType.SpecialExplosion) return false;
```

```csharp
// VaseObstacle — "It takes no more than one damage from a single blast."
if (!ConsumeSource(info.SourceId)) return false;
```

No system contains a chain of `is StoneObstacle` / `is VaseObstacle` checks. The three type checks
that do exist are input classification (`is CubeItem` vs `is SpecialItem` when deciding what a tap
means) and explosion-shape construction, both documented at the point of use.

### Adding something new

The measure of the design is how little you touch. A new 1×1 obstacle needs four code files: the
obstacle class, an enum value, a parser entry, and one line in `BoardBuilder`. `BoardModel`,
`GravitySystem`, `MoveExecutor` and `GoalTracker` stay untouched — the goal panel even picks up the
new type on its own, because it counts anything reporting `IsObstacleGoal`.

A 3×3 obstacle costs exactly one line more: `Footprint => new Vector2Int(3, 3)`.

---

## Engineering notes

**Falling is written by hand.** The case is explicit that fall mechanics must be coded rather than
simulated, so `FallAnimator` integrates gravity itself:

```csharp
velocity += config.FallGravity * Time.deltaTime;
if (velocity > config.FallMaxSpeed) velocity = config.FallMaxSpeed;
pos.y -= velocity * Time.deltaTime;
```

There is no `Rigidbody`, no `Collider`, no `Animator` and no `AnimationClip` anywhere in the runtime
code — not even for input. Taps are resolved arithmetically, by dividing a world position by the
cell size, which is both faster than a raycast and unambiguous on sprites that are taller than their
cell.

**Explosions are pure functions.** Every blast shape is computed as a set of cells before anything
is destroyed:

```csharp
HashSet<GridPosition> RocketCells(GridPosition center, RocketOrientation orientation);
HashSet<GridPosition> TntCells(GridPosition center);              // radius 2 → 5×5
HashSet<GridPosition> TntTntComboCells(GridPosition center);      // radius 3 → 7×7
HashSet<GridPosition> TntRocketComboCells(GridPosition center);   // 3 rows ∪ 3 columns
```

They take no scene state and return no side effects, which makes them directly testable — and they
are, in `BlastGameRulesTest`, without loading a scene.

**Damage carries identity.** Each blast and each link in an explosion chain gets a unique
`SourceId`. That single field is what implements *"no more than one damage from a single blast"*
for vases and *"exactly 1 damage regardless of how many cells are hit"* for a chalice box door,
while still letting a chalice box in its collecting phase count every affected cell separately.

**Animation without a hard dependency.** All motion goes through an `ITweenRunner` interface. The
default implementation is plain coroutines and ships with the project; if DOTween is installed and
`BLASTGAME_DOTWEEN` is defined, a DOTween-backed runner takes over. Nothing else in the codebase
changes, and **the project compiles and plays with no third-party package installed at all.**

**Pooling.** Cubes, particle bursts and flying rocket halves come from `ObjectPool<T>` rather than
being instantiated and destroyed, keeping allocation out of the blast/fall loop.

---

## Verification

The project carries its own automated test suites, all runnable from Unity's batch mode. They are
not a formality — several real defects were caught by them during development.

| Suite | What it checks |
| :-- | :-- |
| `BlastGameValidate` | Texture import settings, all 66 sprite references, scene and prefab wiring, build & player settings, one MonoBehaviour per file |
| `BlastGameRulesTest` | Pure rule functions: blast thresholds, explosion radii, combo classification, obstacle health |
| `BlastGameMainSceneTest` | Level button text across levels 1–11, including the `Finished` state |
| `BlastGameFlowTest` | Win, fail and retry end to end — taps the celebration, presses the popup buttons, asserts the scene actually reloads and that progress advances only on a win |
| `BlastGameAutoPlay` | Plays a level to completion, asserting invariants after every move |
| `BlastGameScreenshot` | Renders 1080×1920 captures of any game state for visual review |

`BlastGameAutoPlay` verifies, on every single move:

- the move counter decreases by exactly one on a valid tap;
- goal counters still match the obstacles actually left on the board;
- **stone count is unchanged** when the move involved no special item — the rule that stones are
  immune to ordinary blasts;
- a full-health vase never dies to a single cube blast;
- no HUD icon has been scaled past its limit by a runaway punch animation.

```bash
UNITY=/Applications/Unity/Hub/Editor/6000.3.10f1/Unity.app/Contents/MacOS/Unity

# Pure rule tests (headless, fast)
"$UNITY" -batchmode -nographics -quit -projectPath . \
  -executeMethod BlastGame.EditorTools.BlastGameRulesTest.Run

# End-to-end win flow (play mode; the suite exits by itself, so no -quit)
BLAST_FLOW=win BLAST_LEVEL=4 "$UNITY" -batchmode -projectPath . \
  -executeMethod BlastGame.EditorTools.BlastGameFlowTest.Run
```

---

## Project layout

```
Assets/_Project/
  Scenes/        MainScene · LevelScene
  Scripts/
    Core/        MonoSingleton · GameManager · SceneLoader · ObjectPool
    Data/        LevelData · LevelItemCode · LevelRepository · ProgressService
    Board/       GridPosition · BoardModel · BoardView · BoardBuilder
                 BoardCoordinateMapper · SortingOffsets
    Items/       GridItem · IDamageable · IFallable · DamageInfo
                 Cubes/ · Specials/ · Obstacles/
    Gameplay/    LevelSession · MoveExecutor · MatchFinder · HintService
                 SpecialItemFactory · ComboResolver · ExplosionResolver
                 BlastResolver · GravitySystem · CubeSpawner · GoalTracker · InputRouter
    UI/          MainSceneUI/ · Gameplay/ · Popups/ · SafeAreaFitter
    Vfx/         VfxService · ParticleBurst · RocketTrailVfx · ScreenShake
                 FallAnimator · ITweenRunner + implementations
    Config/      GameConfig · ItemSpriteLibrary · AnimationConfig
    EditorTools/ Setup, validation, test and capture tooling  (Editor asmdef — never shipped)
  Resources/Levels/   level_01.json … level_10.json
  Settings/           GameConfig · ItemSpriteLibrary · AnimationConfig · Materials
  Prefabs/ · Art/
```

61 runtime scripts, roughly 5,600 lines, split across two assembly definitions so editor tooling can
never leak into a build. Every tunable number — blast thresholds, explosion radii, obstacle health,
every animation duration — lives in one of the three ScriptableObjects rather than scattered through
the code.

---

## Prompts, and an efficient way to use agentic LLMs on a case like this

The brief, the acceptance criteria and the reference screenshots were supplied as input. What
follows is the prompt chain that turned them into this repository — each step showing what was
asked, and what came back.

### 1 · Extract the brief into a single source of truth

> Read `MakeBlastGameGuide.pdf` in full — every line, nothing skipped. Pull out the embedded
> screenshots at native resolution and analyse each one. Put all of it, together with the 10 level
> files and an inventory of the art assets, into one document. Do not summarise; transcribe.

Produced [`Docs/SPEC_SOURCE.md`](Docs/SPEC_SOURCE.md): the 4 pages transcribed verbatim, all 7
screenshots extracted and described, 69 assets inventoried with pixel dimensions. From that point
on the PDF was never read again — every later step reads this file, which is stable and greppable
where a PDF is not.

The screenshots carried rules the text does not: `Finished` as the literal button label, the hint
icon appearing on **every** cube of a group rather than one, and the TNT-Rocket combo being **six**
rockets — counted from the twelve rocket halves flying off-screen.

### 2 · Turn it into a numbered checklist, and demand full coverage

> Turn the brief into numbered atomic requirements — one per sentence, each quoted from the line it
> came from. Cover 100% of what is written, including anything that is only visible in the
> screenshots. Nothing left out.

Produced [`Docs/SPEC_CHECKLIST.md`](Docs/SPEC_CHECKLIST.md): **120 requirements**, R01–R100 from the
text and V01–V20 from the images. This is what makes "done" a question with an answer.

### 3 · Write the implementation spec, with the engineering rules stated up front

> Write the implementation specification from `SPEC_SOURCE.md`.
> Follow OOP principles — encapsulation, inheritance, polymorphism.
> Watch the software patterns: singleton only where it is justified, nowhere else; no third-party
> dependency injection.
> Respect UI/UX rules and modern design principles; take layout, colours and proportions from the
> screenshots rather than inventing them.
> Keep the line count down and no repeated code.
> Never add a feature the brief does not describe.
> Tag every rule with where it came from.
> Split the work across parallel sub-agents on disjoint sections, under a shared naming contract.

Produced [`CLAUDE.md`](CLAUDE.md), the ~490 KB spec the game was then built from. The tagging
requirement is what makes it auditable afterwards:

| Tag | Meaning | Negotiable? |
| :-- | :-- | :-- |
| `[SPEC]` | A sentence from the brief, quoted inline | **No** |
| `[IMG]` | Measured out of a screenshot — names which one | **No** |
| `[IMPL]` | The brief is silent; a decision, with its reasoning | Yes, if the reasoning survives |
| `[FREE]` | The brief explicitly leaves it open (animation style) | Yes |

Where the brief says nothing — the chalice box door's health, the horizontal/vertical split for a
random rocket — the choice is tagged `[IMPL]`, given a reason, and exposed in `GameConfig` rather
than buried in a method.

### 4 · Put a separate sub-agent on it as the controller

> Have a sub-agent act as the controller, not the author.
> Check the spec against every requirement in the checklist: 100% coverage and 100% quality.
> Report anything missing, anything invented that is not in the brief, anything contradicting it,
> and any `[IMPL]` decision left without a reason.
> Report only — do not fix. Repeat until the report comes back empty.

Keeping *find* and *fix* in separate hands is the part that matters. An agent asked to do both will
quietly rewrite a finding into something it can justify.

### 5 · Build from the spec, not from the conversation

> Read `CLAUDE.md` and build the game.

Configs, prefabs and both scenes are generated by editor scripts rather than assembled by hand, so
the whole setup is reproducible from three menu clicks.

### 6 · Fix defects with the same discipline

> Reproduce it headlessly and capture a real frame — do not judge by opinion.
> Find the root cause in the data, not in the symptom.
> Fix the generator rather than the generated file.
> Verify with a fresh capture, and write the trap back into the spec so it cannot return.
> Have a sub-agent check the result against the criteria again.

Missing celebration particles, for instance, turned out to be three separate faults visible in the
scene and prefab files: an emission module with zero bursts, a material reference serialised as
`{fileID: 0}`, and a canvas in Overlay mode where a particle system cannot render at all. Each one
is now a written warning in `CLAUDE.md`.

### Result

| | |
| :-- | :-- |
| Requirements traced to a source sentence | 120 / 120 |
| Features added beyond the brief | 0 — no score, stars, lives, currency, audio, shuffle or dead-end detection |
| Decisions where the brief is silent | Tagged `[IMPL]`, reasoned, and configurable |
| Regression protection | Six batch-mode suites, one command each |

### Co-authorship and disclosure

This project was built with an agentic LLM (Claude) under the brief's explicit allowance, stated
here rather than left to be inferred. Extraction, drafting and mechanical verification were done by
the model; the criteria, the review gates and the decisions about what counts as done were set by
the author.

Prompts like the ones above only work when they are written by someone who already knows the code —
what it requires, where it is incomplete, and which principles it has to obey. That knowledge is
what keeps the chain short and the output usable; without it, the same tools produce far more text
and far less that survives review.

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

The brief allows AI tools and adds one condition: *"you are expected to know how the code works."*
That condition is the whole design problem. An agent that writes 5,000 lines from a chat prompt
produces code nobody can defend in a review. The approach here was built to keep the work
auditable — every rule in the codebase can be traced back to a sentence in the brief, and anything
not in the brief is marked as a decision rather than smuggled in.

The method generalises to any spec-driven project. Six phases, and the ordering matters more than
any individual prompt.

### 1 · Extract the source deterministically before asking for anything

Do not let a model read the PDF ad hoc. It will read it slightly differently every time and you
will never know which details it dropped.

Everything was pulled out mechanically first: the text with per-line coordinates, all **7 embedded
screenshots at native resolution**, 200 DPI page renders, the 10 level files, and an inventory of
all 69 art assets with pixel dimensions. That became
[`Docs/SPEC_SOURCE.md`](Docs/SPEC_SOURCE.md) — one file, 4 pages transcribed verbatim, plus a
written analysis of each screenshot.

This file, not the PDF, is what every later agent reads. It is stable, greppable and diffable.

> Reading the images mattered as much as the text. *"Finished"* being the literal button label,
> the hint icon appearing on **every** cube of a group rather than one, and the TNT-Rocket combo
> being **six** rockets — three rows and three columns, counted from the twelve rocket halves
> flying off-screen — are all facts that exist only in the screenshots.

### 2 · Turn the brief into a numbered acceptance contract

Before any code: **120 atomic requirements**, each quoted from the sentence it came from.
R01–R100 from the text, V01–V20 from the screenshots —
[`Docs/SPEC_CHECKLIST.md`](Docs/SPEC_CHECKLIST.md).

```
| R55 | Takes at most one damage from a single blast | "It takes no more than one damage from a single blast." |
| V14 | TNT-Rocket = 3 rows + 3 columns = 6 rockets   | p3_tnt_rocket_combo.png                                |
```

This is what makes "done" a question with an answer. Every later agent is graded against these
numbers rather than against a vibe.

### 3 · Freeze a shared contract *before* going parallel

Parallel agents that share no vocabulary will invent conflicting names — three spellings of the
same class, four ideas about which layer owns gravity. So the skeleton was fixed first: namespace
tree, folder layout, class names, key method signatures, and the rule that dependencies point one
way.

Alongside it, the tagging convention that ended up doing most of the heavy lifting:

| Tag | Meaning | Negotiable? |
| :-- | :-- | :-- |
| `[SPEC]` | Comes from a sentence in the brief — quoted inline | **No** |
| `[IMG]` | Measured out of a screenshot — names which one | **No** |
| `[IMPL]` | The brief is silent here; this is a decision, with its reasoning | Yes, if reasoning survives |
| `[FREE]` | The brief explicitly leaves it open (animation style) | Yes |

Four tags are why a reviewer can open any line of the implementation spec and immediately see
whether it is a requirement or a choice. Where the brief is silent — the chalice box door's health,
the horizontal/vertical split for a random rocket — the decision is tagged `[IMPL]`, given a
reason, and exposed in `GameConfig` instead of buried in a method.

### 4 · Fan out on disjoint sections, not on the same file

Four sub-agents wrote different section ranges of the implementation spec at the same time. Each
one received the same four things:

```
1. The extracted source dossier      → the only source of truth
2. The shared architecture contract  → names and signatures you may not invent around
3. Exactly which sections to write   → disjoint ranges, no overlap, no merge conflicts
4. The writing rules                 → tag every rule; quote the sentence; never add a game
                                       feature the brief does not describe; real compilable C#,
                                       no TODOs, no placeholders
```

Two details that made the difference: telling each agent to **actually open the screenshots**
rather than trust the written analysis, and requiring a `## OPEN QUESTIONS` section at the end so
disagreements with the contract surfaced as notes instead of silent divergence.

The result is [`CLAUDE.md`](CLAUDE.md) — a ~490 KB implementation specification covering project
setup through acceptance tests, from which the game was then built.

### 5 · Review with a different agent than the one that wrote it

An author checking its own work confirms its own assumptions. Review ran as a separate pass with
its own criteria, against the checklist rather than against the prose:

```
For EVERY requirement R01–R100 and V01–V20:
  - which section implements it?
  - quote the line that does
  - if nothing does, say MISSING

Then, separately:
  - anything stated as a rule that is NOT in the brief?           → flag as INVENTED
  - anything contradicting the brief?                             → flag as CONFLICT
  - any [IMPL] decision without a reason?                         → flag as UNJUSTIFIED

Do not fix anything. Report only.
```

Splitting *find* from *fix* matters. An agent asked to do both will quietly rewrite a finding into
something it can justify. Loop until the report is empty.

### 6 · Debug through data, and fix the generator rather than the artifact

Every asset in this project — configs, prefabs, both scenes — is produced by an editor script. So
when something looked wrong, the loop was:

1. **Reproduce headlessly.** `-batchmode` play-mode runs that force a state and capture a real
   1080×1920 frame, so "is it broken?" is answered by an image, not an opinion.
2. **Find the cause in the data.** Scene and prefab files are YAML; the truth is in there.
   Missing celebration particles turned out to be three separate facts, all visible in the files:
   an emission module with zero bursts, a material reference serialised as `{fileID: 0}`, and a
   canvas in Overlay mode where a particle system cannot render at all.
3. **Fix the generator, not the generated file.** Patching the scene would have survived exactly
   until the next regeneration.
4. **Re-verify with the same capture**, and write the trap into the spec so it cannot come back.

That last step is the one people skip. Several sections of `CLAUDE.md` now carry explicit warnings
that exist only because the mistake was made once — *"`SetBurst(0, …)` throws on an empty burst
array, always use `SetBursts`"*, *"a material created with `new Material()` becomes null when saved
into a prefab"*, *"in batch mode the editor loop ticks ~80× faster than the game loop, so measure
in `Time.frameCount`"*.

### What this bought

| | |
| :-- | :-- |
| Requirements traced to a source sentence | 120 / 120 |
| Game features added beyond the brief | 0 — no score, stars, lives, currency, audio, shuffle or dead-end detection |
| Decisions where the brief is silent | Tagged `[IMPL]`, given a reason, exposed in `GameConfig` |
| Regression protection | Six batch-mode suites, runnable in one command each |

### Co-authorship and disclosure

This project was built with an agentic LLM (Claude) under the brief's explicit allowance, and it is
stated here rather than left to be inferred.

The division of labour is worth being precise about. The model did the extraction, the drafting and
the mechanical verification. The decisions that shaped the result were human: which requirement
survives as `[SPEC]` and which is downgraded to `[IMPL]`, where parallelism helps and where it
creates conflicts, when a report is credible and when it is an agent agreeing with itself, and
when to stop.

The condition in the brief — *knowing how the code works* — is not satisfied by having generated
it. It is satisfied by the checklist, the tags and the test suites, which together make every rule
in this repository answerable: **which sentence required this, and what proves it works?**

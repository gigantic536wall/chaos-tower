# Chaos Tower

**A 2D physics stacking arcade game for web and mobile browsers, built with Unity 6 (URP 2D) for Yandex Games.**

**Play in the browser:** https://gigantic536wall.github.io/chaos-tower/ (desktop and mobile)

<p>
  <img src="docs/screenshot-1.png" width="260" alt="Building the tower">
  <img src="docs/screenshot-2.png" width="260" alt="Higher up">
  <img src="docs/screenshot-3.png" width="260" alt="Results">
</p>

## About the game

The player drops pieces onto a platform and builds a tower as high as possible. A piece follows the finger or the
mouse above the tower, can be rotated by 90 degrees with a button, the mouse wheel or Q and E, and falls when it is
released. Then real physics decides whether the tower stands. Every piece that falls off the platform costs one of
three hearts, and the run ends when the hearts are gone. The line of the personal record is drawn in the world, so
the player always sees how close the next attempt is.

Each turn offers two cards: a safe piece and a risky one. Safe pieces are cubes, bricks and beams. Risky ones, such as
triangles and the L, T and Z shapes, are taller and less stable, but pay three times more coins if they stay on the
tower. The choice between a safe and a greedy move is the core of the game.

The sky changes with height, from the yard through the clouds and the stratosphere into space. From 12 metres the
wind starts to blow and gets stronger at 25 and 40 metres, and the share of awkward pieces grows. Coins buy skins
for the pieces: wood, cubes, candy, stone, neon and gold. A run takes one to four minutes, which makes the game easy
to replay.

**Fair chaos.** A collapse is fun only when the player feels it was their own mistake. The tower is therefore tuned
to be stable: the lower part freezes after a while and only the top stays alive, the wind is shown before the piece
is dropped, and the support under the piece is highlighted. A tower of 30 pieces stands for a minute without jitter.

## Platform features

**Saves and records.** Progress, coins and skins are saved locally and to the Yandex cloud, and the two copies are
merged on start. The best height also goes to the Yandex leaderboard for signed-in players.

**Ads.** A rewarded video revives the player after a collapse, doubles the coins of a run or unlocks the ad skin.
Interstitials are shown only when a new run starts and follow a frequency policy.

**Pause and localization.** The game pauses for ads, a hidden tab or a platform request; physics does not step while
paused. Texts are in Russian and English, picked from the platform language. The main orientation is portrait; on a
PC the play column is centred in a landscape window.

## Architecture

Five runtime assemblies with one-way dependencies, plus editor tools and two test assemblies. `AssemblyBoundaryTests`
checks both the asmdef files and the compiled references against the dependency table.

| Assembly | Responsibility |
|---|---|
| `ChaosTower.Core` | Interfaces, tick runner, pause service, physics stepper, prefab pool, seeded random, platform factory |
| `ChaosTower.Gameplay` | Pieces, tower, wind, cards, aiming, the run, economy, records, skins, saves, ads logic, data classes |
| `ChaosTower.UI` | HUD, cards, screens, popups, localization |
| `ChaosTower.Platform` | Editor platform that simulates ads, cloud saves and the leaderboard |
| `ChaosTower.App` | `GameBootstrap`, the composition root |
| `PlatformYandex` | The Yandex Games adapter; the only code that knows about the SDK |

**Physics under control.** Unity physics runs in script mode, and only `PhysicsStepper` advances it, from zero to four
fixed steps per frame. Forces such as wind are applied only right before a step. Nothing changes `Time.timeScale` or
the fixed time step, so the physics behaves the same at any frame rate.

**Deterministic runs.** All randomness in gameplay, from the card choice to the wind, comes from the run's
`SeededRandom`. `UnityEngine.Random` and unseeded `System.Random` are not used, which makes runs reproducible in tests
and in the balance simulator.

**Same rules as a larger project.** There are no singletons, `Find` calls or `SendMessage` in runtime code;
dependencies come through constructors or `Init(GameContext)`. Every balance and physics number is a ScriptableObject
setting. The saved state lives only in `GameProgress`, coins change only through `EconomyService` and the record only
through `RecordService`. Owners report changes with C# events, such as `TowerService.HeightChanged` or
`RecordService.NewRecord`.

**No allocations during play.** Pieces and effects come from pools, pieces have no `Update()` and run through
`ITickable`, and the tick path has no LINQ, string building, closures or allocating physics queries. The target is
60 FPS on a PC and at least 30 FPS on a mid-range Android phone at a height of 100 metres.

**Graphics and sound from code.** Every sprite (pieces, skins, the platform, the sky, clouds, stars, dust and UI
icons) and every sound and music track is generated by the project's own editor tools (`Tools > Setup > Rebuild
Skins / Rebuild Audio / Rebuild Scene`). The game uses no third-party images or sounds.

## Testing and tooling

**192 tests** in 36 files. EditMode tests cover the logic without a scene: cards and their odds, the run state, the
economy, records, skins, saves and their migration, the ads policy, localization and assembly boundaries. PlayMode
tests run the real physics: tower stability, freezing of the lower part, falling pieces and the wind.

Editor tools: Apply Project Settings, Validate Data, Balance Simulation, a screenshot and promo tool for store images,
and Build WebGL with the Yandex Games archive checks. `Tools/serve-webgl.mjs` serves a build locally.

## Tech stack

Unity 6 (6000.6) · C# · URP 2D · Physics 2D · WebGL · Input System · uGUI and TextMesh Pro · Unity Test Framework ·
Yandex Games SDK through PluginYG2

## Running the project

Open the folder in Unity 6000.6 (Unity Hub, Add project from disk), open `Assets/_Project/Scenes/Main.unity` and press
Play. The platform is simulated in the editor, so ads and saves work without the Yandex SDK. To build for the web,
use `Tools > Build WebGL > Release`; the result is written to `Builds/WebGL_Release`.

## Credits

Fonts: Russo One, Rubik and Liberation Sans (SIL Open Font License 1.1).
Yandex Games integration: [PluginYG2](https://github.com/JustPlay-Max/Unity-PluginYG-2) (CC0).

## License

© 2026 gigantic536wall. The source code is published for review; all rights reserved. Third-party fonts and the
plugin keep their own licences.

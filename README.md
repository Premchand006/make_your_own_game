# The World Between Answers

A Unity game built from the narrative and world-design bible in [game.docx](game.docx): an original
mythology about the Measure, a system that tries to save the world by forcing it into a single
account of events, and five people whose virtues are also their weaknesses.

All geometry is greybox built from primitives, and all audio is synthesised, so the project has no
imported assets. Every module is laid out so that authored modular art can replace it later.

## What is in the game

- **Five protagonists**, each with an ability that comes from their history:
  - **Veyra**, the Witness of Absence. Absence Reading reveals what the Measure removed.
  - **Orren**, the Oathwright. Binding holds a broken structure in place under a conditional vow.
  - **Kest**, the Borrower of Faces. Borrowed Patterns copies a creature's movement for a while.
  - **Nhal**, the Keeper of Last Sounds. Echo Reconstruction shows what used to be here, though some of it is misremembered.
  - **Iven**, the Unchosen. Probability Sight shows how likely things are to hold. Iven joins once the story learns what the Quiet is.
- **Six domains plus the Convergence**, each with a law, a dilemma, its own visual grammar and a signature mechanic:
  - **Bell Forest:** kept promises ring clear and broken ones ring in discord.
  - **House of Second Doors:** first-person rooms of avoided decisions.
  - **City That Borrows Dawn:** turn relay mirrors to carry the light to the next tower.
  - **Orchard of Almosts:** walking one branch prunes the other.
  - **Salt Archive:** a tidal causeway where you wait out high tide on salt refuges.
  - **Stair-Sea:** drifting islands under light gravity.
  - **The Convergence:** where the Measure was made.
- **Nine mission structures:** seven regular expeditions plus Act IV (*The Place Where Worlds Agree*) and
  Act V (*A World That Can Disagree*), a final confrontation with three endings.
- **The main storyboard, Acts I–V, plus a post-game epilogue:**
  1. Witness the Quiet.
  2. Learn what it is.
  3. Learn what the Measure got right.
  4. Change three domains, then cross their echoes to the Convergence.
  5. Set your Counterproofs before the Measure and decide how the domains hold together.
- **A companion** follows you and speaks at key moments. Trust is tracked between every pair of
  characters. As a companion, Iven tries to forbid the riskiest choice; you can overrule him at a
  cost. As a protagonist, Iven sees projected outcomes for each choice.
- **A Narrative Compiler and level validator** make every seed produce a different expedition that
  is still coherent, reachable and in story order. **Seed replay** reproduces any run.
- **Title screen** (pick a protagonist, domain or seed, or let the story choose), **pause menu**,
  **settings** (mouse sensitivity, invert Y, volume), an **ending with epilogue and credits**, and
  story progress that is saved between sessions.

## Opening the project

1. Install **Unity 6 (6000.0 LTS)** through Unity Hub. Unity 2022.3 LTS should also work: the code
   switches APIs with `#if UNITY_6000_0_OR_NEWER`.
2. In Unity Hub choose **Add → Add project from disk** and select this folder.
   If Hub reports that the exact editor version is missing, pick any installed 6000.0.x.
3. On first open the editor creates `Assets/WorldBetweenAnswers/Scenes/TestScene.unity` and adds it
   to the build settings. You can rebuild it at any time from **World Between Answers → Build Test Scene**.
4. Press **Play**. The title screen appears.

If the console says you are reading input with `UnityEngine.Input` while the Input System package is
active, open **Edit → Project Settings → Player → Active Input Handling** and choose **Both**.

To ship a build: **File → Build Profiles** (or **Build Settings**), make sure TestScene is in the
list, choose your platform and build.

## Controls

| Key | Action |
| --- | --- |
| WASD / arrows | Move (camera-relative; left/right only in 2.5D) |
| Mouse | Look (click the Game view to capture the mouse) |
| Space | Jump (and, with a borrowed pattern, jump again in mid-air) |
| E | Interact, or continue dialogue |
| F | Protagonist ability |
| C | Toggle first/third person, where the current module allows it |
| 1 / 2 / 3 | Choose |
| Esc | Pause |
| R | Replay this seed exactly |
| N | New expedition (new seed, story progress carried over) |
| F1 | Narrative compiler and level validator report |
| F9 | Reset story progress to Act I |
| H | Controls help |

## How to finish the story

Each completed expedition saves its result. The first one reveals what the Quiet is, which also
unlocks Iven. The second reveals what the Measure got right. Then change three different domains
(complete an expedition in each); the next expedition leads to the Convergence (Act IV), and the one
after that to the Measure itself (Act V). After an ending, expeditions continue in the post-game.

## Testing options

Select the **Game** object in the test scene:

- **Skip Title Screen**: start an expedition at once with the settings below.
- **Seed**: 0 rolls a new seed each Play. Any other value always produces the same expedition.
- **Replay Last Run**: rebuild the latest run exactly, from its run record.
- **Reset Story On Start**: ignore saved progress.
- **Force Protagonist / Force Domain**: constrain the compiler.

Run records are saved as JSON under `Application.persistentDataPath/runs` (menu: **World Between
Answers → Open Run Records Folder**). Story progress is `story.json` in the same folder, and
**World Between Answers → Reset Story Progress** deletes it.

## Architecture

```
Assets/WorldBetweenAnswers/
  Scripts/
    Core/          GameBootstrap (title and run lifecycle), DeterministicRandom, RunRecord + SeedReplay,
                   MaterialPalette, ProceduralAudio, AmbientScore, RigidbodyCompat
    Narrative/     Definitions (characters, domains, principles), StoryCanon (story types),
                   StoryState, NarrativeCompiler
      Canon/       RevelationCanon, Templates.Slice, Templates.Domains, Templates.Finale, CharacterVoices
    World/         WorldGenerator, ModuleRecipes (+ .Gap, .Domains, .Finale), RouteValidator,
                   LevelModule, Checkpoint, Geo
    Player/        PlayerController (Rigidbody), PlayerAbilities, PlayerInteractor
    CameraSystem/  CameraDirector, CameraZone
    Gameplay/      MissionRuntime, CompanionFollower, Clue, ClueAbilityLock, Bell, BindableBridge,
                   AbsenceTrace, PatternCreature, ProbabilityTile, LightMirror, DawnBeam, BranchPruner,
                   TideWater, MovingPlatform, GravityZone, QuietField, ArenaDirector,
                   CounterproofSocket, CounterproofAltar, ImpossibleDoor, Billboard, Interfaces
    UI/            HUD (IMGUI), GameSettings
  Editor/          TestSceneBuilder (scene creation and menu)
```

### A run, from seed to world

1. **GameBootstrap** builds a `LaunchRequest` (seed, overrides, starting story state).
2. **NarrativeCompiler** enumerates every valid template × domain × protagonist combination. If a
   main-story beat is reachable, only that beat is offered. It picks one with the seed, chooses a
   companion (usually the protagonist's rival), and fills in the six elements of the mission formula.
   It enforces the bible's rules:
   - a revelation is never offered before its prerequisites can be learned;
   - a conflict must touch the protagonist's own arc;
   - a gameplay verb must be supported by both the domain and the protagonist.
3. **WorldGenerator** composes a route of authored modules: the mission's beats, with domain fillers
   between them, and on the Convergence route an echo of every domain you changed. It then places the
   evidence, gating one piece behind the protagonist's ability.
4. **RouteValidator** proves the route is reachable with the controller's real jump limits and that
   every ability crossing belongs to this protagonist. It also checks the camera grammar and that the
   revelation cannot arrive out of order. A failed layout is rebuilt from the next sub-seed; the F1
   report shows the rejections.
5. **MissionRuntime** tracks evidence, the Counterproof, the companion, the choice, the revelation
   and, in the finale, the reckoning and the ending. It then saves story progress and the run record.

## Replacing the greybox

Every module is assembled in the `ModuleRecipes` files through `Geo` helpers. Each declares its
entry, exit, safe point, supported camera modes, hops and evidence spots. To bring in authored art,
build a prefab per module kind with the same footprint and data, and instantiate it in place of the
primitive calls. The validator and the narrative layer will not need to change.

## Not yet done

- The game has not been opened in the Unity editor. Expect a round of compile fixes and gameplay tuning on first open.
- Combat and stealth encounters (the bible mentions them as possible variations) are not implemented.
- An optional language-model layer for dialogue variants is not included. The bible says it should never decide the story, puzzle solvability or motivations.

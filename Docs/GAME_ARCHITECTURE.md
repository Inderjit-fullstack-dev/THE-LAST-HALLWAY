# THE LAST HALLWAY — Game Architecture

## 1. Technical baseline (verified on Day 1)

| Item | Value |
|---|---|
| Unity Editor | **6000.6.8f1** (Unity 6.6) |
| Render pipeline | **URP 17.6.0**, 2D Renderer: `Assets/Settings/UniversalRP.asset`, `Assets/Settings/Renderer2D.asset` |
| Input | **Input System 1.20.1**, Active Input Handling = Input System only; actions in `Assets/Settings/InputSystem_Actions.inputactions` |
| Physics | Legacy 2D physics (Rigidbody2D / Collider2D). The Physics Core 2D module is also installed but not used. |
| Resolution | 1920×1080 by default |
| Notable packages | 2D Animation 16, Aseprite Importer 6, PSD Importer 15, SpriteShape 16, Tilemap and Tilemap Extras 9, Timeline 6.6, uGUI 2.6, Test Framework 1.8, Unity Pipeline 1.0.1 (agent/CLI control) |
| Unused / candidates to remove | Visual Scripting, Learn IET Framework (template Welcome page), Collab Proxy |
| Not installed yet | Cinemachine, TextMeshPro (comes with uGUI 2.x), Localization |

## 2. Folder layout

```
Assets/_Project/
  Animations/      Player, Enemies, NPCs, Environment, UI
  Art/             Characters, Environments, Props, Backgrounds, Tilesets, VFX, Sprites, UI
  Audio/           Music, Ambient, SFX, Voice, Mixers
  Fonts/
  Materials/
  Prefabs/         Characters, Environment, Gameplay, Interactables, UI, VFX
  Resources/       Keep minimal; prefer serialized references
  Scenes/          Core, MainMenu, Chapters/Chapter0X_*, Testing
  ScriptableObjects/ Audio, Chapters, Dialogue, Enemies, Items, Puzzles
  Scripts/         Core, Player, Enemies, Gameplay, Horror, Story, UI, Audio, Environment, Input, Camera, Data, Editor
  Settings/        Input, Quality, Rendering
  UI/              Icons, Panels, Sprites, Themes
Docs/              Project documentation (outside Assets, not imported)
```

Third-party assets go in `Assets/ThirdParty/<Vendor>/`, never inside `_Project`.

## 3. Code conventions

- **Namespaces:** `TheLastHallway.<Area>`, for example `TheLastHallway.Player`, `TheLastHallway.Horror`, `TheLastHallway.CameraSystem`, `TheLastHallway.EditorTools`.
- **Fields:** `[SerializeField] private`, plus public properties when other code needs access. Don't expose public fields.
- **Physics** in `FixedUpdate`, **input** in `Update`, **camera** in `LateUpdate`.
- **No `Find*` at runtime** in gameplay code. Wire references in the Inspector or through a bootstrap.
- **Data in ScriptableObjects:** enemy stats, items, dialogue, chapter definitions.
- **Assembly definitions** are added in Phase 2 (`TheLastHallway.Runtime`, `TheLastHallway.Editor`, `TheLastHallway.Tests`) once the code base is big enough for compile times to matter.

## 4. Runtime architecture (planned)

```
Bootstrap scene (Core)
 └─ GameManager (persistent)        game state: Boot / Menu / Playing / Paused / Cutscene / GameOver
     ├─ SceneLoader                 additive chapter loading, fade transitions
     ├─ SaveSystem                  JSON in persistentDataPath; checkpoint + chapter + inventory + flags
     ├─ AudioManager                AudioMixer groups: Master / Music / Ambient / SFX / Voice
     ├─ InputService                wraps Input System actions; action maps Player / UI
     └─ EventBus                    lightweight typed events (or ScriptableObject event channels)

Chapter scene
 ├─ Player        PlayerMovement, PlayerInteractor, Flashlight, PlayerHiding, PlayerNoise
 ├─ Enemies       HollowAI (State machine: Idle → Patrol → Investigate → Chase → Search)
 ├─ Horror        HallucinationDirector, JumpscareTrigger, FearController → URP Volume
 ├─ Story         StoryTrigger, DialogueRunner, JournalEntry pickups
 └─ Gameplay      Interactable (base), Door, KeyItem, Puzzle (base), Checkpoint, HidingSpot
```

**Communication rule:** systems talk through events or interfaces (`IInteractable`, `IHideable`, `IDamageable` if it's ever needed), not through direct singleton calls across layers. The singletons are only `GameManager` and the services it owns.

## 5. Physics layers and tags (configured on Day 1)

| # | Layer | Used for |
|---|---|---|
| 8 | Ground | Walkable surfaces (player ground check) |
| 9 | Player | Player body |
| 10 | Enemy | The Hollow and other threats |
| 11 | Interactable | Doors, items, notes, switches |
| 12 | Trigger | Story/scare/checkpoint volumes |
| 13 | HidingSpot | Lockers, under beds, closets |
| 14 | Hazard | Kill zones, damaging volumes |

Tags: `Player`, `MainCamera` (built-in), `Interactable`, `Enemy`, `Checkpoint`, `HidingSpot`.

> **TODO (Phase 1):** set up the Physics2D layer collision matrix. For example, Trigger should only interact with Player, and Interactable shouldn't block movement.

## 6. Sorting layers (back to front)

`Background` → `Environment` → `Default` → `Props` → `Characters` → `Enemies` → `Foreground` → `VFX` → `UI`

URP 2D lights must list every sorting layer they affect. The builder sets the global light to target all of them. **When you add a new sorting layer, update the existing Light2D target layers.**

## 7. Rendering and atmosphere

- URP 2D Renderer, with 2D Lights: Global (dim) plus Spot/Point for the flashlight, lamps and emergency lights.
- Shadow Caster 2D on walls and props for flashlight occlusion (Phase 1 evaluation).
- A post-processing Volume (`DefaultVolumeProfile`) provides vignette, film grain, chromatic aberration and color adjustments, driven at runtime by the FearController.
- The camera is currently a simple `CameraFollow2D` (SmoothDamp plus horizontal clamp). Evaluate **Cinemachine 3** in Phase 1 for confiner, noise (shake) and blending.

## 8. Scenes

| Scene | Purpose |
|---|---|
| `Scenes/Testing/TestScene_Foundation.unity` | Day 1 greybox: player placeholder, ground, walls, camera follow, global light. Generated by `TestSceneBuilder`. |
| `Scenes/Testing/Level01.unity` | Earlier prototype scene (player, ground, camera). Kept for reference; candidate for deletion. |
| `Scenes/Core/Bootstrap.unity` | *(Phase 2)* |
| `Scenes/MainMenu/MainMenu.unity` | *(Phase 6)* |
| `Scenes/Chapters/Chapter0X_*/` | *(Phase 4–5)* |

## 9. Editor tooling

- **The Last Hallway → Testing → Build Foundation Test Scene**: rebuilds the greybox scene from code.
- **The Last Hallway → Testing → Validate Foundation Test Scene**: checks references and runs an edit-mode physics drop test.
- Batch mode:
  ```
  Unity.exe -batchmode -nographics -projectPath "<project>" -executeMethod TheLastHallway.EditorTools.TestSceneBuilder.BuildAndValidateBatch -logFile build.log
  ```

## 10. Known technical debt

- `PlayerMovement` is in the global namespace and reads `Keyboard.current` directly. Move it to `TheLastHallway.Player` and the Input Action asset in Phase 1.
- The template `Assets/Welcome` folder and the IET framework package can be removed.
- `companyName` is still `DefaultCompany` in Player Settings.
- Version control: Git + LFS (set up on Day 1). Unity SmartMerge is configured per clone; see CLAUDE_INSTRUCTIONS.md.

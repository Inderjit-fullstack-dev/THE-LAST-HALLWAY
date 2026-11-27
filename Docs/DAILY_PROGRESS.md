# THE LAST HALLWAY — Daily Progress Log

Newest entries go at the top. Each entry records: goals, what was done, verification, blockers, and the next steps.

---

## Day 1 — 2026-11-27 — Project foundation and initialization

**Phase:** 0, Foundation (Days 1–3)

### Goals
Inspect the project, set up the folder structure, write the documentation, configure layers and sorting layers, and create a test scene with a placeholder player, ground and camera, then verify it.

### Findings
- Unity **6000.6.8f1**, URP **17.6.0** with the 2D Renderer, Input System 1.20.1 (Input System only).
- Earlier setup work already existed: most of the `Assets/_Project/` tree, `Scenes/Testing/Level01.unity` (square player, ground, camera) and `Scripts/Player/Movement/PlayerMovement.cs` (A/D, arrow keys, Space to jump, box ground check).
- Every folder required by the Day 1 spec already existed. Nothing was added or removed.
- The only physics layer was `Ground`; the only sorting layer was `Default`; there were no custom tags.

### Done
- **Layers** (`ProjectSettings/TagManager.asset`): Player 9, Enemy 10, Interactable 11, Trigger 12, HidingSpot 13, Hazard 14 (Ground 8 was kept).
- **Tags:** Interactable, Enemy, Checkpoint, HidingSpot.
- **Sorting layers:** Background, Environment, Default, Props, Characters, Enemies, Foreground, VFX, UI.
- **New scene:** `Scenes/Testing/TestScene_Foundation.unity`, added to Build Settings.
  - Player placeholder (body and head shapes), Rigidbody2D (rotation frozen, interpolated, continuous collision, gravity ×3), CapsuleCollider2D 0.7×1.8, and `PlayerMovement` wired to the Ground layer.
  - Ground platform 40 units long, end walls, a dark back wall.
  - Dim cool Global Light 2D targeting all sorting layers.
  - Orthographic camera (size 5.5, near-black background) with `CameraFollow2D` clamped to the hallway.
- **New scripts:**
  - `Scripts/Camera/CameraFollow2D.cs`
  - `Scripts/Editor/TestSceneBuilder.cs` (menu items plus a batch-mode build and validate entry point)
- **Docs:** all 7 files in `Docs/`.

### Verification
- Batch-mode run of `TestSceneBuilder.BuildAndValidateBatch` exited with code 0 and no compile errors.
- Edit-mode physics drop test: the player was dropped from 2 units above its spawn point and came to rest at y = −1.595 (expected −1.600). The ground check overlaps the Ground layer. **Validation PASSED.**
- Offscreen camera render confirmed the visible layout (player standing on the ground, lit, camera framed).
- **Not yet verified by hand in Play Mode** (keyboard movement and feel). See next steps.

### Blockers / notes
- Git + LFS initialized on Day 1 (branch `main`, initial commit). No remote yet.
- Unity's TagManager parser needs the trailing space in empty `- ` entries when the file is edited by hand.

### Next (Day 2)
1. Press Play in `TestScene_Foundation` and check A/D, arrow keys and Space.
2. Add a remote (GitHub or another host) and push.
3. Move player input to the Input Actions asset and add the `TheLastHallway.Player` namespace.
4. Set up the Physics2D layer collision matrix.
5. Decide on Cinemachine versus a custom camera.

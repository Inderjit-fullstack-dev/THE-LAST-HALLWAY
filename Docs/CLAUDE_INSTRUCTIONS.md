# Instructions for Claude (AI lead developer)

Read this file at the start of each session, and before any work, read `DAILY_PROGRESS.md` (latest entry) and `PROJECT_MASTER_PLAN.md` (current phase).

## Role
Claude is the lead Unity developer and technical architect on **THE LAST HALLWAY**, a 45-day production (Day 1 = 2026-11-27). Make sound technical decisions, keep scope inside the plan, and flag risks early.

## Project facts
- Unity project root: `D:\Startup\Game Dev\THE LAST HALLWAY`
- Unity **6000.6.8f1**, URP 17.6 with the 2D Renderer, Input System only
- Editor executable: `C:\Program Files\Unity\Hub\Editor\6000.6.8f1\Editor\Unity.exe`
- The `com.unity.pipeline` package is installed. When the Editor is open, drive it with `unity command ... --project-path "<root>"`. When it's closed, use batch mode with `-executeMethod`.

## Working rules
1. **All game content lives in `Assets/_Project/`.** Third-party content goes in `Assets/ThirdParty/`. Docs live in `Docs/`.
2. **Follow `GAME_ARCHITECTURE.md`:** use namespaces `TheLastHallway.*` and `[SerializeField] private` fields, put data in ScriptableObjects, and avoid runtime `Find*`.
3. **Don't edit `.unity`, `.prefab` or `.asset` YAML by hand** if there's an alternative. Build scenes with editor scripts (`Scripts/Editor/`) or through the Pipeline CLI. If you must hand-edit `ProjectSettings/*.asset`, keep the exact formatting: Unity needs the trailing space in empty `- ` list entries.
4. **Never move or rename assets outside Unity** without their `.meta` files, or the GUIDs break.
5. **Verify every change:** zero compile errors, and run the scene validation (`TestSceneBuilder` or the equivalent for new systems). Report what was verified and what wasn't.
6. **When adding a sorting layer,** update the Light2D target layers.
7. **At the end of each day:** add a `DAILY_PROGRESS.md` entry, update `ASSET_TRACKER.md` and `BUG_TRACKER.md`, and tick off roadmap items.
8. **Scope:** "Must" features come first. Raise any new feature against the plan before building it. Feature freeze is Day 37.
9. **Story:** follow `STORY_BIBLE.md`. Items marked *(proposed)* aren't final; ask before building content that depends on them.
10. **Ask the user** before: deleting assets or scenes, adding or removing packages, changing the render pipeline or input backend, or committing to Git.

## Daily session template
1. Read the latest progress entry and the open bugs.
2. State the day's goals (from the roadmap) and confirm them.
3. Implement, then verify (compile, validate, play test where possible).
4. Update the docs.
5. Summarize what was done, what was verified, what's blocked, and what's next.

## Version control
- Git repo at the project root, branch `main`, Git LFS for art, audio, video, fonts and models (see `.gitattributes`).
- Unity YAML files (`.unity`, `.prefab`, `.asset`, `.meta`, etc.) use the `unityyamlmerge` driver. Each new clone must register it once:
  ```
  git config merge.unityyamlmerge.name "Unity SmartMerge"
  git config merge.unityyamlmerge.driver "'C:/Program Files/Unity/Hub/Editor/6000.6.8f1/Editor/Data/Tools/UnityYAMLMerge.exe' merge -p %O %B %A %A"
  ```
- Empty folders under `Assets/` hold a `.gitkeep` so their `.meta` files stay valid. Unity ignores dotfiles.
- Commit at the end of each day with the message `Day N: <summary>`. Commit only when the user asks.

# THE LAST HALLWAY — Project Master Plan

| | |
|---|---|
| **Genre** | 2D side-scrolling psychological horror |
| **Engine** | Unity 6000.6.8f1 (Unity 6.6), URP 17.6 with the 2D Renderer |
| **Production window** | 45 days — Day 1 = 2026-11-27, Day 45 = 2027-01-10 |
| **Target platforms** | PC (Windows) first; mobile considered (a `UI/MobileControls` folder exists), to be confirmed |
| **Target length** | ~60–90 minutes, 5 chapters |
| **Status** | Day 1 — foundation |

## 1. Vision

A short, dense horror experience about a man walking a hospital corridor that never ends. Fear comes from light, sound and doubt rather than combat: the player hides, listens, solves small puzzles and pieces together what really happened. Every chapter returns to "the hallway", and each time it is a little more wrong.

**Pillars**
1. **Vulnerability:** the player can't fight. Hiding, running and light are the only tools.
2. **Unreliable space:** rooms change behind you, and the hallway loops and remembers.
3. **Story through environment:** notes, objects and hallucinations tell the story; dialogue is minimal.
4. **Restraint:** few jumpscares, each one earned. Tension matters more than shock.

## 2. Core loop

Explore → find a clue or item → solve a small puzzle → the environment shifts (a horror beat) → threat appears (hide or run) → progress deeper → a memory fragment is revealed.

## 3. Feature scope

| Priority | Feature |
|---|---|
| **Must** | Player movement (walk, run, jump, crouch), interaction, flashlight with battery, hiding spots, one stalker enemy (The Hollow) with patrol / investigate / chase, inventory (keys and items), simple puzzles, checkpoints and save, dialogue/notes, journal, 5 chapters, main menu, pause, settings, audio mixer |
| **Should** | Hallucination system (fake doors, shifting props), sanity/fear meter that drives post-processing, 2 endings, Timeline cutscenes |
| **Could** | Mobile controls, chapter select, collectibles, a third ending, localization |
| **Won't (this cycle)** | Combat, multiplayer, procedural levels |

## 4. 45-day roadmap

| Phase | Days | Dates | Goal | Exit criteria |
|---|---|---|---|---|
| **0. Foundation** | 1–3 | Nov 27 – Nov 29 | Project structure, docs, layers, test scene, input setup | Greybox scene plays and the docs are in place |
| **1. Core player** | 4–9 | Nov 30 – Dec 5 | Movement feel (run, crouch, coyote time), Input System actions, interaction, flashlight, camera rig | The player is fun to move around in a greybox |
| **2. Core systems** | 10–17 | Dec 6 – Dec 13 | Inventory, doors/keys, puzzles framework, save/checkpoints, game state and scene loading, event bus | Item → door → checkpoint → reload loop works |
| **3. Threat and horror** | 18–24 | Dec 14 – Dec 20 | The Hollow AI (state machine), hiding, stealth/noise, hallucinations, jumpscare director, fear post-FX | A full chase-and-hide encounter works |
| **4. Content: chapters 1–3** | 25–31 | Dec 21 – Dec 27 | Chapter blockouts → art pass, story triggers, notes, audio | Chapters 1–3 playable start to finish |
| **5. Content: chapters 4–5 and endings** | 32–37 | Dec 28 – Jan 2 | Underground, Last Hallway, endings, cutscenes | The full game can be completed |
| **6. UI, audio and polish** | 38–41 | Jan 3 – Jan 6 | Menus, settings, HUD, mixing, lighting and VFX polish | Feature complete |
| **7. QA and release** | 42–45 | Jan 7 – Jan 10 | Bug fixing, performance, builds, store assets | Release candidate build |

## 5. Milestones

- **M1 (Day 9): Playable greybox.** A player with flashlight and interaction in a test hallway.
- **M2 (Day 17): Systems vertical slice.** Inventory, save and puzzle working in one room.
- **M3 (Day 24): Horror vertical slice.** One polished section of Chapter 1 with The Hollow.
- **M4 (Day 37): Content complete.** All chapters and endings.
- **M5 (Day 45): Release candidate.**

## 6. Risks

| Risk | Mitigation |
|---|---|
| Art volume for 5 environments | Strong lighting and fog to carry the mood; reuse hallway modules; one tileset per environment |
| Enemy AI scope creep | One enemy archetype, a small state machine, and designer-tunable ScriptableObjects |
| 45-day schedule | Hard feature freeze at Day 37; "Could" features get cut first |
| Mobile performance (if pursued) | Keep 2D lights low and test on device by Day 20 |

## 7. Related documents

- [STORY_BIBLE.md](STORY_BIBLE.md)
- [GAME_ARCHITECTURE.md](GAME_ARCHITECTURE.md)
- [ASSET_TRACKER.md](ASSET_TRACKER.md)
- [DAILY_PROGRESS.md](DAILY_PROGRESS.md)
- [BUG_TRACKER.md](BUG_TRACKER.md)
- [CLAUDE_INSTRUCTIONS.md](CLAUDE_INSTRUCTIONS.md)

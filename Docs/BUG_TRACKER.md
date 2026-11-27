# THE LAST HALLWAY — Bug Tracker

Severity: **S1** crash or blocker · **S2** major (breaks a feature or progression) · **S3** minor · **S4** cosmetic
Status: Open · In Progress · Fixed (needs verify) · Closed · Won't Fix

## Open

| ID | Sev | Title | Area | Repro steps | Found | Status | Notes |
|---|---|---|---|---|---|---|---|
| — | | | | | | | |

## Known issues / tech debt (not bugs yet)

| ID | Title | Area | Notes |
|---|---|---|---|
| TD-001 | `PlayerMovement` reads `Keyboard.current` directly | Player/Input | No gamepad or rebinding. Move to Input Actions (Phase 1). |
| TD-002 | `PlayerMovement` has no namespace | Code | Move to `TheLastHallway.Player`. |
| TD-003 | Physics2D collision matrix not configured | Physics | Every layer collides with every other layer. |
| TD-004 | ~~No version control~~ | Process | Resolved on Day 1: Git + LFS initialized. |

## Closed

| ID | Sev | Title | Fixed on | Fix |
|---|---|---|---|---|
| BUG-001 | S2 | TagManager failed to parse after a hand edit, so new layers weren't loaded | Day 1 | Restored the trailing spaces on empty `- ` layer entries (Unity's YAML parser needs them). |

## Template

```
| BUG-XXX | S? | <short title> | <area> | 1. ... 2. ... 3. Expected / Actual | Day N | Open | <build, scene, logs> |
```

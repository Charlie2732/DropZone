# Data Model: Touch Gestures on Phones

## GestureController

| Field | Meaning |
|-------|---------|
| Session | The `GameSession` the actions go to |
| CellWidth | Points a finger travels per column; 24 until measured; values below 8 or not finite are ignored |
| Touches | Pointer id → Touch |
| Steering | The one pointer that may move or speed up; none until a touch leaves the slop |

## Touch

| Field | Meaning |
|-------|---------|
| Purpose | Fixed at touch down: Play (running), Resume (paused), Restart (over, lock passed), None |
| Start point, start time | For the tap |
| Moved | Has been farther than the slop from the start |
| Anchor | Point the next column step and faster fall are measured from |
| Lowest | Lowest point while faster fall is on |
| SoftDrop | This touch has turned faster fall on |
| BlockNumber | The block the touch is working on |

## Constants (points and time)

| Name | Value |
|------|-------|
| Slop | 10 |
| TapLimit | 300 ms |
| SoftDropDistance | 24 down from the anchor, more down than sideways |
| SoftDropReturn | 12 back up from the lowest point |
| RestartLock | 1 s after game over (`GameSession`) |

## What a touch does

| Purpose | While moving | On release |
|---------|--------------|------------|
| Play | Column steps, faster fall (steering touch only) | Not moved and within TapLimit → rotate |
| Resume | – | Tap → resume |
| Restart | – | Tap → new game |
| None | – | – |

A cancelled touch only ends its own faster fall.

## GameSession additions

| Field | Meaning |
|-------|---------|
| CanTapRestart | Game screen, over for at least RestartLock |
| GuideOpen | The gesture panel is shown; Start, Restart and TogglePause do nothing |

## FallingBlockGame additions

| Member | Meaning |
|--------|---------|
| Move(direction) | One column, without holding |
| BlockNumber | Increases by one for every block that appears, never reset |

## Stored on the device

`localStorage["dropzone.gestures-seen"] = "1"`. Read as seen only if present.

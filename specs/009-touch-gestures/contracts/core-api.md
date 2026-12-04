# Core Contract: Touch Gestures

Guarantees C55–C64. Points are CSS pixels; time is given by the caller.

| Id | Guarantee |
|----|-----------|
| C55 | A Play touch released within TapLimit without leaving the slop rotates once. A longer or moved touch does not rotate. |
| C56 | A steering touch moves one column per CellWidth travelled from its anchor, in both directions, never holding. A refused step re-anchors at the finger. |
| C57 | A steering touch SoftDropDistance below its anchor, more down than sideways, turns faster fall on; moving SoftDropReturn back up, releasing or cancelling turns it off. |
| C58 | No movement, however quick, places or locks a block; releasing only ends the faster fall. |
| C59 | When the block changes during a touch, the touch re-anchors, and gives the new block no faster fall without new movement. |
| C60 | Only one touch steers; another may tap. A cancelled touch neither rotates, resumes nor restarts. `ReleaseAll` forgets every touch. |
| C61 | Paused: a tap resumes, drags do nothing. Over: a tap begun after RestartLock restarts; one begun earlier or before the end does nothing. Outside the game screen, or with a panel open, touches do nothing. |
| C62 | `Move` shifts a running game's block one column if it fits, without hold. `BlockNumber` rises with every new block. |
| C63 | Removed with the instant drop (2026-12-04). |
| C64 | `OpenGuide` on the game screen pauses a running game; `CloseGuide` resumes only what it paused. While open, `Start`, `Restart`, `TogglePause` and `OpenHelp` do nothing. |

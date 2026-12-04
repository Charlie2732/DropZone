# Contract: Game page (feature 004 changes)

[The 003 UI contract](../../003-nes-retro-style/contracts/ui.md) still holds unless changed
here. All new text uses `PixelText`; all colors come from the palette.

## Screens

The root `data-testid="game"` container stays and keeps focus on every screen.

| Screen | Elements |
|--------|----------|
| Splash | `data-testid="splash"`: "DUTCH GAME" / "STUDIOS" / "presents", centered. Nothing else. |
| Title | `data-testid="title-screen"`: "DropZone" as the largest text, button `data-testid="start"` labeled "Start", footer `data-testid="copyright"` "© 2026 DUTCH GAME STUDIOS" at the bottom. Fades in over 1 s in 8 steps. |
| Game | The 003 page, plus the elements below. |

## New on the game screen

| Element | Identifier | Content / behavior |
|---------|------------|--------------------|
| Pause button | `data-testid="pause"` | "Paus", or "Fortsätt" while paused. Click toggles pause, then focus returns to the container. No effect at game over. |
| Pause overlay | `data-testid="pause-overlay"` | Present only while paused: "PAUS" centered over the play area on a solid ink panel. Announced politely to screen readers. |
| Hint | `data-testid="hint"` | Adds `P paus`. |

## Input

| Input | Splash | Title | Game |
|-------|--------|-------|------|
| `Enter` | – | Start (when ready) | – |
| `P` / `p` | – | – | Toggle pause |
| `M` / `m` | Mute | Mute | Mute |
| `R` / `r` | – | – | Restart |
| Arrows | – | – | As before; ignored while paused |

Repeated keydown events are ignored. Pointer presses no longer start the music.

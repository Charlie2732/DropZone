# Contract: Game page (player-facing UI, feature 003)

This contract is [the 002 UI contract](../../002-playable-game/contracts/ui.md) plus the changes
below. Every element, `data-testid`, input and timing rule from 002 still holds unless it is
changed here.

## Visual rules (binding)

- **Text**: all visible text is drawn with `PixelText` in the pixel font
  ([core-api.md](./core-api.md) `PixelFont`).
  - This covers the title, the labels and values, the status, the buttons and the hint.
  - Each `PixelText` also contains the plain text in a visually hidden span. The `data-testid`
    elements therefore keep their 002 text content, for example `"Spelet är slut! Slutpoäng:
    1300"`, for screen readers and checks.
- **Colors**: only the 16 palette colors from
  [research.md R11](../research.md#r11-palette-fr-003-fr-004), as CSS custom properties in
  `wwwroot/css/palette.css`.
- **Pixel unit**: the cell size is a whole multiple of 8 CSS pixels, at least 8 CSS pixels, and `--px` = cell / 8.
- **Blocks**:
  - Base color, a 1 px-unit highlight on the top and left (paper), a 1 px-unit shadow on the
    bottom and right (the group's dark color), and an ink outline.
  - No rounded corners, gradients, blur or glow.
  - The cell classes stay the same as in 002: `block shape-{kind}` and `falling`.
- **Grid**: every cell edge is drawn 1 px-unit wide in `grid` on `board`.
- **Frame**: brick tiles from `wwwroot/img/frame.svg` on all four sides of the play area, with
  `image-rendering: pixelated`.

## New and changed elements

| Element | Identifier | Content / behavior |
|---------|------------|--------------------|
| Sound button | `data-testid="sound"` | `aria-pressed="true"` when sound is off. The label is `"LJUD: PÅ"` or `"LJUD: AV"` with a pixel speaker icon. A click calls `ToggleMute()` and then returns focus to the game container (FR-020). |
| Controls hint | `data-testid="hint"` | The 002 lines plus `M ljud`. |
| Title, stats, status, restart | unchanged testids | Drawn in the pixel font. The panels and buttons are square with a pixel bevel. |

## Input additions (game container focused)

| Input | Effect | Repeat events |
|-------|--------|---------------|
| `M` / `m` keydown | `SoundDirector.ToggleMute()`, then send the commands to the audio module | Ignored |
| Any keydown or pointer down in the game | `SoundDirector.OnInteraction(gameOver)` (it only acts the first time) | n/a |

`M` works in every state, including game over. Held arrow keys are not affected by `M`.

## Audio wiring (in the page; no rules here)

- **After the first render**:
  1. `init()`.
  2. Render and `loadEffect` both effects.
  3. Stream the music chunks with `appendMusic`.
  4. If `init()` returned `false`, skip all of this and send nothing more.
- **After each `Advance` and after each input that can lock a block**: pass
  `TakeLockEvents()` to `SoundDirector.OnLocks`.
- **When `IsGameOver` turns true**: call `OnGameOver()`.
- **On restart**: call `OnRestart()`.
- **Every command**: map it to the matching JS export.

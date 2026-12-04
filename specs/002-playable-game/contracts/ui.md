# Contract: Game page (player-facing UI, feature 002)

The single page at `/`. Visual styling is free within FR-003/FR-021; the behavior below is
binding. This replaces the 001 UI contract.

## Elements

| Element | Identifier | Content / behavior |
|---------|------------|--------------------|
| Game container | `data-testid="game"` | Focusable (`tabindex="0"`), focused on first render. Receives key presses. Losing focus releases all held keys. |
| Play area | `data-testid="play-area"` | An 11 × 21 grid with visible side walls and floor (FR-001). |
| Cell | `data-testid="cell"`, `data-col`, `data-row` | One per grid position. An occupied cell has class `block shape-{kind}`, with kind in kebab case: `shape-line`, `shape-square`, `shape-tee`, `shape-left-hook`, `shape-right-hook`, `shape-left-step`, `shape-right-step`. Cells of the falling block also have class `falling`. |
| Score | `data-testid="score"` | Label "Poäng" + current score. |
| Rows | `data-testid="rows"` | Label "Rader" + cleared rows. |
| Level | `data-testid="level"` | Label "Nivå" + current level. |
| Status message | `data-testid="status"` | Empty while running. On game over: `"Spelet är slut!"` plus the final score, e.g. `"Spelet är slut! Slutpoäng: 1300"`. |
| Restart button | `data-testid="restart"` | `"Starta om"`. Calls `Restart()` and returns focus to the container. |
| Controls hint | `data-testid="hint"` | Short Swedish text: ← → flytta, ↑ rotera, ↓ snabbare, R starta om. |

## Input (game container focused)

| Input | Effect | Repeat events (`Repeat == true`) |
|-------|--------|----------------------------------|
| ArrowLeft / ArrowRight keydown | `PressHorizontal(Left/Right)` | Ignored (the core does hold-repeat) |
| ArrowLeft / ArrowRight keyup | `ReleaseHorizontal(...)` | n/a |
| ArrowUp keydown | `Rotate()` | Ignored (one turn per press) |
| ArrowDown keydown | `SetSoftDrop(true)` | Ignored, so a key held through a lock stays at normal speed |
| ArrowDown keyup | `SetSoftDrop(false)` | n/a |
| `R` / `r` keydown | `Restart()` | Ignored |
| Focus leaves the container | `ReleaseAllInput()` | n/a |
| Any other key | No effect | |

After game over, only restart has an effect (FR-017).

## Timing and layout

- The game starts automatically on load (SC-001); there is no start button.
- Driver tick is 20 ms. Real elapsed time is passed to `Advance`, and gaps over 250 ms are
  discarded (pause while hidden).
- The page always fits the viewport and never scrolls, so arrow keys cannot scroll it (FR-011).

# Contract: Game page (player-facing UI)

The single page at `/` that a player sees. Visual styling is free; the behavior below is binding.

## Elements

| Element | Identifier | Content / behavior |
|---------|------------|--------------------|
| Game container | `data-testid="game"` | Focusable (`tabindex="0"`), focused on first render; receives key presses. |
| Play area | `data-testid="play-area"` | 7 × 11 grid of cells with visible floor and side walls (FR-001). |
| Cell | `data-testid="cell"`, `data-col`, `data-row` | One per grid position. |
| Block | cell with class `block` | Exactly one cell. Gets additional class `landed` once landed (FR-007). |
| Status message | `data-testid="status"` | `"Blocket faller…"` while falling, `"Blocket har landat!"` once landed. |
| Restart button | `data-testid="restart"` | Label `"Starta om"`. Calls `Restart()` (FR-009). |

## Input

| Input | Effect |
|-------|--------|
| `R` / `r` key (game container focused) | Restart (FR-009). |
| Restart button click | Restart (FR-009). |
| Any other key or click | No effect (FR-010). |

## Timing

- The fall starts automatically when the page has loaded (SC-001); no start button.
- While the tab is hidden the block does not move; it resumes from the same cell (edge case).

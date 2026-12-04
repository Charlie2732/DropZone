# Contract: Game page (feature 006 changes)

[The 005 UI contract](../../005-mobile/contracts/ui.md) and earlier ones still hold.

## Play area cells

| Cell | Classes | Look |
|------|---------|------|
| Falling block | `cell block shape-… falling` | As before |
| Landed block | `cell block shape-…` | As before |
| Shadow | `cell ghost shape-…` | Thin outline in the shape color, about half see-through; board and grid show through |
| Empty | `cell` | As before |

A cell in both the falling block and the landing position is a falling block. A shadow cell never
has the class `block` or `falling`. No shadow at game over.

## Next panel

| Item | Content |
|------|---------|
| Element | `data-testid="next"`, accessible name "Nästa", `data-touch-surface` |
| Shape | `data-shape` holds the shape class (for example `shape-tee`); absent at game over |
| Cells | Four elements `data-testid="next-cell"` with `block` and the shape class; none at game over |
| Box | Fixed size of 4 × 2 cells; the shape is centered; same size when empty |

## Computer (and touch in landscape)

The panel is first in the side panel, with the visible label "Nästa" above the box. Box cells are
as large as play area cells.

## Phone (`pointer: coarse` and portrait)

Status row, left to right:

`POÄNG`/value · `RADER`/value · `NIVÅ`/value · next box (no visible label) · speaker

- Each value is under its label.
- The row is 32 points high as before; play area cells and controller are unchanged.
- Nothing in the row overlaps or is cut off at 360 points wide with a six-digit score.

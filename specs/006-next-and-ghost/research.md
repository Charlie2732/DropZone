# Research: Next Block and Landing Shadow

No open unknowns. Decisions:

## R1 — Choosing one shape ahead

- **Decision**: `FallingBlockGame` keeps one queued shape. A spawn takes the queued shape (or
  draws one if there is none) and, if it fits, draws the next. If it does not fit, the game is
  over and nothing is queued. `Restart` keeps a queued shape.
- **Rationale**: For the same shape source the blocks appear in exactly the same order as before
  (FR-017), so no shape is thrown away and existing tests keep their meaning. Randomness is
  unchanged.
- **Effect**: Restarting a running or paused game starts with the block that was in the box.
- **Alternative**: Clear the queue on restart. It discards a drawn shape and shifts the order for
  every injected sequence.

## R2 — Landing position

- **Decision**: A read-only property that moves a copy of the current piece down while
  `BlockStack.Fits`. Computed when asked; nothing is cached.
- **Rationale**: It uses the same rule as a fall step, so it cannot disagree with where the block
  locks (SC-001). Always current after any move, rotation, spawn or row clear.
- **Alternative**: Cache and update on every change. More state to keep right, for no gain.

## R3 — Look of the shadow

- **Decision** (owner, 2026-12-04): a thin outline in the shape's color, about half see-through,
  one art pixel wide and inside the grid line. Empty center, no ink edge, no bevel.
- **How**: class `ghost` plus the shape class; `outline` with a negative offset and `opacity`.
- **Rationale**: Differs from real blocks in form, not only brightness (FR-003). Opacity keeps
  the stylesheet within the palette test (C22), which forbids new color values.
- **Alternatives**: Checkerboard pattern; faint solid fill. Both were offered to the owner.

## R4 — Next box on a computer

- **Decision**: A panel at the top of the side panel: "Nästa" over a box of 4 × 2 cells at the
  play area's cell size, styled like the score panels. The block is centered in it. At game over
  the box stays, empty, so nothing moves.
- **Rationale**: Every shape in its spawn orientation fits in 4 × 2. The side panel is 7 cells
  wide, so the layout's width budget holds.

## R5 — Phone status row

- **Decision** (owner, 2026-12-04): score, rows and level show the value under the label. To
  their right the next box without a label, then the speaker. Box cells are 8, 12 and 32/3
  points at 1×, 2× and 3× pixel density (whole art pixels), so the box is at most 28 high.
- **Rationale**: Two lines of text are about 23 points and fit the existing 32-point row, so
  `--cell` is unchanged (FR-013). At 360 points wide, with a six-digit score, labels, values,
  box and speaker need about 200 points.
- The box keeps its accessible name "Nästa" where the visible label is hidden.

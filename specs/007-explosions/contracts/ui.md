# Contract: Page (feature 007 additions)

Earlier page contracts (001–006) still hold. Applies to the computer and touch layouts.

## Play area cells

While `Clearing` is set, the cells of its rows also get class `clearing`, and `flash` while the
effect is lit. A flashing cell is a block in `--c-paper` with `--c-mist` shade, bevel kept.

With reduced motion, `flash` changes nothing; `clearing` cells fade with `RowOpacity` instead.

## Particle layer

- One layer per active clear whose burst has begun: `data-testid="burst"`, inside the play field,
  over cells and frame, clipped, `pointer-events: none`, `aria-hidden="true"`.
- Per particle one square of 2 × 2 art pixels in its shape's color, moved from its start by the
  formula in data-model.md, snapped to whole art pixels.
- The layer fades with `ParticleOpacity`.
- With reduced motion: not shown.

## Four rows

- The play field (cells, frame and what lies on them) is moved sideways by `ShakeOffset` cells.
  Status row, side panel, next box and controller do not move. Not with reduced motion.
- `data-testid="boom"`: "BOOM!" in the pixel font, 2 art pixels per font pixel, `--c-amber` with an
  edge of one art pixel in `--c-ink`, centered over the play area. Still, with and without
  reduced motion (it moves only with the shake).

## Order from bottom to top

cells → particles → "BOOM!" → "PAUS" → game-over panel (touch).

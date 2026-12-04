# Data Model: Next Block and Landing Shadow

No stored data. State exists only in memory.

## FallingBlockGame (additions)

| Member | Kind | Meaning |
|--------|------|---------|
| `NextShape` | `ShapeKind?` | The shape that appears after the current one. `null` only at game over |
| `Landing` | `FallingPiece?` | The current piece at the lowest position straight below it. `null` when there is no current piece |

`Landing` is derived from `Current` and `Stack`; it is never stored in the stack.

## Next shape through a game

| Event | `Current` | `NextShape` |
|-------|-----------|-------------|
| New game object | first draw | second draw |
| Block locks, next one fits | old `NextShape` | new draw |
| Block locks, next one does not fit | `null` (game over) | `null` |
| Move, rotate, fall step, pause, resume | – | unchanged |
| Restart while running or paused | old `NextShape` | new draw |
| Restart after game over | new draw | new draw |

## ShapePreview

A shape in spawn orientation (rotation 0), moved so that its leftmost column and top row are 0.

| Field | Meaning |
|-------|---------|
| `Width` | Columns used, 2–4 |
| `Height` | Rows used, 1–2 |
| `Cells` | The four cells |

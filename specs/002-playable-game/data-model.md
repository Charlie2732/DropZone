# Data Model: Playable Game

**Feature**: [spec.md](./spec.md) | **Plan**: [plan.md](./plan.md)

All types live in `DropZone.Core` and are in-memory only. Coordinates: column 0 is the left
edge, row 0 is the top row. Nothing is persisted.

## PlayArea (existing, default changed)

| Field | Type | Rule |
|-------|------|------|
| Columns | int | Positive, odd. Default **11** (was 7). |
| Rows | int | ≥ 4 (room for the 4-long shape). Default **21** (was 11). |
| CenterColumn | int | `Columns / 2` |
| BottomRow | int | `Rows − 1` |
| Contains(GridPosition) | bool | `0 ≤ col < Columns` and `0 ≤ row < Rows` |

## GridPosition (existing)

`(int Column, int Row)`: a value type.

## ShapeKind (new)

An enum with 7 values: `Line, Square, Tee, LeftHook, RightHook, LeftStep, RightStep`. These are
internal names; the UI maps each one to a CSS color class (research R11).

## Shapes (new, static)

| Member | Meaning |
|--------|---------|
| `All` | The 7 kinds, in a fixed order. |
| `BoxSize(kind)` | 2 for Square, 4 for Line, 3 for the others. |
| `Cells(kind, rotation)` | The 4 cell offsets inside the box for rotation 0–3. Rotation 0 has its top cells in box row 0. Each next rotation is a clockwise quarter turn: `(c, r) → (n−1−r, c)`. |

Rotation-0 layouts (`#` = cell, box rows top to bottom):

```text
Line (4×4)   Square (2×2)  Tee (3×3)  LeftHook (3×3)  RightHook (3×3)  LeftStep (3×3)  RightStep (3×3)
####         ##            ###        #..             ..#              ##.             .##
....         ##            .#.        ###             ###              .##             ##.
....                       ...        ...             ...              ...             ...
....
```

Validation: each rotation has exactly 4 distinct cells inside the box. The cells are joined edge
to edge. The 7 kinds are pairwise different, even after rotation (FR-002).

## FallingPiece (new, value type)

| Field | Type | Rule |
|-------|------|------|
| Shape | ShapeKind | |
| Rotation | int | 0–3 |
| Origin | GridPosition | Top-left of the box. It may be partly outside the area; only `Cells` must be inside. |
| Cells | IReadOnlyList\<GridPosition> | `Origin + Shapes.Cells(Shape, Rotation)` |

Operations return a new piece: `Moved(dc, dr)` and `RotatedClockwise()`. The game checks if the
result fits before accepting it.

## BlockStack (new)

The landed cells. A grid of `ShapeKind?` sized to the `PlayArea`.

| Member | Meaning |
|--------|---------|
| `this[col, row]` / `At(GridPosition)` | `ShapeKind?`; `null` = empty. |
| `IsFree(GridPosition)` | Inside the area and empty. |
| `Fits(FallingPiece)` | All 4 cells are free. |
| `Lock(FallingPiece)` | Writes the piece's shape into its 4 cells. |
| `ClearFullRows()` → int | Removes every full row and shifts rows above down. Returns the count (0–4). |
| `Clear()` | Empties all cells (restart). |

Rule: no cell ever holds two blocks. `Lock` is only called with a piece that `Fits`.

## Scoring (new, static rules)

| Rule | Formula | Spec |
|------|---------|------|
| `PointsFor(n)` | `100 × n²` (n = 0..4 → 0, 100, 400, 900, 1600) | FR-014 |
| `LevelFor(clearedRows)` | `1 + clearedRows / 10` | FR-016 |
| `StepIntervalFor(level)` | `500 ms − 45 ms × (min(level, 10) − 1)`; L1 = 500 ms, L10+ = 95 ms | FR-016 |
| `SoftDropInterval(normal)` | `normal / 10` | FR-009 |

## GameStatus (new, replaces BlockState)

`Running` | `GameOver`

## FallingBlockGame (existing, extended)

| State | Type | Notes |
|-------|------|-------|
| PlayArea | PlayArea | |
| Stack | BlockStack | |
| Current | FallingPiece? | `null` only when `GameOver`. |
| Status | GameStatus | |
| Score | int | ≥ 0 |
| ClearedRows | int | ≥ 0 |
| Level | int | `Scoring.LevelFor(ClearedRows)` |
| StepInterval | TimeSpan | Normal interval for the current level. |
| IsSoftDropping | bool | |
| HeldDirection | HorizontalDirection? | `Left` / `Right` / none |
| *(private)* fall timer, repeat timer | TimeSpan | Time accumulated toward the next step / repeat. |

`HorizontalDirection` (new enum): `Left`, `Right`.

### State transitions

```text
          Restart()                           spawn cells free
 any ───────────────► Running (new block) ◄──────────────────┐
                         │                                    │
                         │ fall step, cannot move down        │
                         ▼                                    │
                     lock → clear rows → score/level ─────────┤
                                                              │ spawn cells occupied
                                                              ▼
                                                          GameOver ── (input ignored except Restart)
```

- **Running → Running (new block)**: lock, clear full rows, add points, recompute level, turn
  soft drop off, spawn the next block.
- **Running → GameOver**: the next block's spawn cells are not all free. `Current` becomes
  `null`, held input is cleared, and `Advance` changes nothing.
- **Any → Running**: `Restart()`. The stack is emptied, score, rows and timers go to 0, level
  goes to 1, and a new block spawns.

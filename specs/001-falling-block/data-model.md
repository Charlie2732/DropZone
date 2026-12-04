# Data Model: Falling Block

**Feature**: [spec.md](./spec.md) | **Date**: 2026-12-03

All entities live in `DropZone.Core` and are pure in-memory C# types. Nothing is persisted.

## PlayArea

The bounded grid the block moves in.

| Field | Type | Rules |
|-------|------|-------|
| Columns | int | > 0 and odd (FR-002). Default 7. |
| Rows | int | ≥ 2. Default 11. |
| CenterColumn | int (derived) | `Columns / 2` → 3 for 7 columns. |
| BottomRow | int (derived) | `Rows - 1` → 10 for 11 rows. |

Validation: constructing a `PlayArea` with an even or non-positive column count, or fewer than 2
rows, throws `ArgumentOutOfRangeException`.

## GridPosition

| Field | Type | Rules |
|-------|------|-------|
| Column | int | `0 ≤ Column < PlayArea.Columns` |
| Row | int | `0 ≤ Row < PlayArea.Rows`; row 0 is the top |

Immutable value (record struct).

## Block

A single-cell piece.

| Field | Type | Rules |
|-------|------|-------|
| Position | GridPosition | Always inside the play area (FR-006). |
| State | BlockState | `Falling` or `Landed`. |

## BlockState

```text
Falling ──(step while Row == BottomRow)──▶ Landed
   ▲                                          │
   └────────────── Restart() ◀────────────────┘
Falling ──(Restart())──▶ Falling (back at spawn)
```

- Spawn: `Position = (CenterColumn, 0)`, `State = Falling` (FR-003).
- Step while `Falling` and `Row < BottomRow`: `Row += 1` (FR-004).
- Step while `Falling` and `Row == BottomRow`: `State = Landed`, position unchanged (scenario 3).
- `Landed` is terminal until `Restart()` (FR-007); no new block appears.

## FallingBlockGame (game state)

The simulation that owns the play area and the block.

| Field | Type | Rules |
|-------|------|-------|
| PlayArea | PlayArea | Fixed for the game's lifetime. |
| Block | Block | See above. |
| StepInterval | TimeSpan | > 0. Default 500 ms (10 steps × 500 ms = 5 s, FR-005). |
| Accumulated | TimeSpan | Time carried over toward the next step; `0 ≤ Accumulated < StepInterval`. |
| IsLanded | bool (derived) | `Block.State == Landed`. |

Behavior:

- `Advance(elapsed)`: if landed, does nothing. Otherwise adds `elapsed` to `Accumulated` and
  performs one step per whole `StepInterval`, keeping the remainder. Negative `elapsed` throws.
  Returns whether anything changed (so the UI only re-renders when needed).
- `Restart()`: block back to spawn, `State = Falling`, `Accumulated = 0` (FR-009).

Determinism (FR-008): for the same total elapsed time, the resulting position is identical no
matter how that time is split across `Advance` calls.

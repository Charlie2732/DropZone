# Data Model: Row Explosions and Fair Shape Order

Nothing is saved. All state lives for one visit.

## ShapeBag

| Field | Type | Rules |
|-------|------|-------|
| remaining | shapes left in the round | 0–7, no shape twice. Refilled and shuffled when a draw finds it empty. Emptied by reset. |

## RowClear (one clearing lock)

| Field | Type | Rules |
|-------|------|-------|
| Rows | row numbers before removal | 1–4, ascending, not necessarily adjacent |
| Cells | `ClearedCell(Position, Shape)` | every cell of those rows (11 per row), including those of the block just locked |

## ActiveClear (a clear whose effect is showing)

| Field | Type | Rules |
|-------|------|-------|
| Id | int | unique within a game visit; identifies the particle layer |
| Clear | `RowClear` | |
| Age | time since the lock | in steps of 50 ms; below 900 ms |
| Flashes | int | 0–2 (research R5) |

## FallingBlockGame (added)

| Field | Type | Rules |
|-------|------|-------|
| Clearing | `RowClear?` | set from a clearing lock until 300 ms of running time have passed |
| Effects | list of `ActiveClear` | oldest first; empty after restart |

### States

```text
Falling ──lock, no full row──▶ Falling (next block)
Falling ──lock, full rows────▶ Clearing (Current = null, rows still in the stack)
Clearing ──300 ms───────────▶ rows removed ──▶ Falling, or GameOver if the block does not fit
Falling / Clearing ◀──pause / resume──▶ Paused   (clear timer and effects stand still)
any ──restart──▶ Falling (empty stack, new round, no effects)
```

Effects keep ageing after game over until they end.

## Timeline of one clear

| Age | Shown |
|-----|-------|
| 0–100 ms | rows lit (flash 1) |
| 100–200 ms | rows in their own colors |
| 200–300 ms | rows lit (flash 2) |
| 300 ms | rows removed, stack falls, next block appears, particles start |
| 300–600 ms | particles; four rows: shake and "BOOM!" |
| 600–900 ms | particles fading; four rows: "BOOM!" |
| 900 ms | nothing left |

## Particle

| Field | Unit | Rules |
|-------|------|-------|
| X, Y | cells from the top left of the cells | start, inside its cleared block |
| VelocityX | cells per second | −8 to 8 |
| VelocityY | cells per second | −10 to 2 (negative is up) |
| Shape | `ShapeKind` | of the cleared block; gives the color |

Position `t` seconds after the burst: `x = X + VelocityX·t`, `y = Y + VelocityY·t + 12·t²`.

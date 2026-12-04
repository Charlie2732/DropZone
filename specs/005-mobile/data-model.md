# Data Model: Mobile Play in Portrait

No stored data. State exists only in memory.

## TouchButton

`None`, `Left`, `Right`, `Down`, `Rotate` (A), `Start`, `Select`.

## TouchController

| Field | Meaning |
|-------|---------|
| Active pointers | Pointer id → the button it is on now (`None` while off the pad) |
| Session | The `GameSession` the actions go to |

Derived: `IsPressed(button)` is true while at least one pointer is on it.

## Pointer lifecycle

| Event | Effect |
|-------|--------|
| Down on a button | Pointer is added; the button's action is pressed |
| Move to another pad button | Old action released, new one pressed |
| Move off the pad | Action released; the pointer stays, on `None` |
| Up, cancel, lost capture | Pointer removed; action released if no other pointer is on it |
| Release all | Every pointer removed and every touch-held action released |

## Actions

| Button | On press | On release |
|--------|----------|------------|
| Left, Right | `PressHorizontal` | `ReleaseHorizontal` |
| Down | `SetSoftDrop(true)` | `SetSoftDrop(false)` |
| Rotate | `Rotate` | – |
| Start | `GameSession.PressStart` | – |
| Select | `GameSession.ToggleMute` | – |

Actions apply only on the game screen. The game itself ignores movement while paused or over.

## START by game state

| State | PressStart |
|-------|-----------|
| Running | Pause |
| Paused | Resume |
| Game over | New game |
| Splash or title | Nothing |

## Pad geometry

144 wide × 132 high, a grid of three columns (48) and three rows (44):

| Zone | Button |
|------|--------|
| Left column, middle and bottom rows | Left |
| Right column, middle and bottom rows | Right |
| Middle column, middle and bottom rows | Down |
| Top row, or outside the pad | None |

Each zone is at least 44 × 44 (FR-014). The bottom corners extend left and right so a thumb that
drifts low still moves the block. The middle column's middle row counts as Down, so there is no
dead spot at the center.

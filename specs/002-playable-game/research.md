# Research: Playable Game

**Feature**: [spec.md](./spec.md) | **Plan**: [plan.md](./plan.md) | **Date**: 2026-12-04

The stack is fixed by the owner: build on the existing **Blazor WebAssembly + C# (.NET 10) + xUnit**
solution from feature 001 (input to `/speckit-plan`). The items below resolve the remaining design
unknowns within that stack. Nothing here adds a dependency.

## R1. Evolve the 001 code or start over

- **Decision**: Evolve. Keep `PlayArea` and `GridPosition`. Turn `FallingBlockGame` into the full
  game: it now holds the stack, the falling block, score and level. Remove `BlockState`
  (Falling/Landed); it is replaced by `GameStatus` (Running/GameOver). The 001 tests that
  describe the single-cell block are rewritten for the new rules. `PlayAreaTests` is updated for
  the new default size.
- **Rationale**: The spec says 001's single-cell block and its "no input except restart" rule are
  replaced. The time-driven `Advance(elapsed)` design and the UI loop carry over unchanged.
- **Alternatives considered**: A new `Game` class next to the old one leaves dead code
  (Constitution III).

## R2. Grid size (FR-001, FR-021)

- **Decision**: **11 columns × 21 rows**. Odd column count is kept from 001.
- **Rationale**: 11 columns give every shape room to move and rotate when the area is empty, with
  a center column. 21 rows give a long enough game. The size is DropZone's own and deliberately
  not the 10 × 20 of well-known games (Constitution VI).
- **Alternatives considered**: 9 × 19 is cramped for the 4-long shape. 13 × 25 makes cells small
  on laptop screens.

## R3. Shapes, rotation and spawn (FR-002, FR-005, FR-008)

- **Decision**:
  - Seven shapes, each defined as 4 cells inside a square box. The box is 2 × 2 for the square,
    4 × 4 for the straight line and 3 × 3 for the other five.
  - Internal names describe the shape: `Line`, `Square`, `Tee`, `LeftHook`, `RightHook`,
    `LeftStep`, `RightStep`. They are never shown to players.
  - Rotation is clockwise inside the box: cell `(c, r)` → `(n − 1 − r, c)`, where `n` is the box
    size. Rotation index 0–3.
  - A rotation is applied only if every resulting cell is inside the area and free. There is no
    wall kick.
  - Every rotation-0 shape has its top cells in box row 0.
  - Spawn origin is `((Columns − n) / 2, 0)`, so the block appears centered (as far as the shape
    allows) with its top cells in row 0.
- **Rationale**: One formula covers all shapes. The square rotates onto itself (edge case). The
  rules are deterministic and easy to unit-test.
- **Alternatives considered**: Hard-coded tables for all 28 orientations are more data with no
  benefit. A standard rotation system with kicks is out of scope (spec assumption) and is
  identified with a specific existing game (Constitution VI).

## R4. Randomness (FR-004)

- **Decision**: Each new block's shape is drawn uniformly from the 7 shapes. The draw comes from an
  injectable `Func<ShapeKind>`; the default uses `Random.Shared`. Tests pass a fixed sequence.
- **Rationale**: This meets "every shape can appear at any time". Injection keeps the rules
  deterministic in tests (Constitution I).
- **Alternatives considered**: A "bag" of all 7 shuffled is fairer, but it limits which shape can
  come next (conflicts with FR-004 wording) and is extra logic.

## R5. Fall speed per level (FR-016, FR-009)

- **Decision**:
  - Normal step interval = `500 ms − 45 ms × (min(level, 10) − 1)`. Level 1 is 500 ms (same as
    001), level 10 and above is 95 ms (≈ 5.3 × faster).
  - Level = `1 + clearedRows / 10` (integer division).
  - Soft-drop interval = normal interval / 10.
- **Rationale**: Each level up to 10 is strictly faster, the cap satisfies "at least 5 ×", and
  soft drop is always exactly 10 × normal (FR-009). A linear formula is easy to test and tune.
- **Alternatives considered**: A geometric curve feels smoother at high levels, but its numbers
  are less obvious in tests. It can be tuned later without changing the API.

## R6. Locking and scoring (FR-013, FR-014)

- **Decision**:
  - On a fall step, if the block cannot move down it locks: its cells go into the stack with
    their shape.
  - Then all full rows are removed in one pass. Rows above drop by the number of removed rows
    below them.
  - Then: score += `100 × n²`, cleared rows += n, level is recomputed, and the next block spawns.
  - If any spawn cell is occupied, the status becomes `GameOver` and no block is placed (FR-017).
- **Rationale**: Matches spec assumption "locks on the first fall step where it cannot move down"
  and scenarios US2-1, US2-3, US3-1/2.
- **Alternatives considered**: A lock delay (grace time) is explicitly excluded by the spec.

## R7. Holding left/right (FR-007) and key repeat

- **Decision**: The core library handles hold-to-repeat in game time, not with the browser's key
  auto-repeat.
  - The UI ignores keydown events with `Repeat == true`.
  - Arrow press → `PressHorizontal(dir)`: move once immediately and remember `dir` as held. The
    most recent press wins.
  - Arrow keyup → `ReleaseHorizontal(dir)`.
  - While held, `Advance` repeats the move after an initial **170 ms**, then every **50 ms**.
  - Fall steps and repeat moves are processed in time order inside `Advance`, so splitting the
    elapsed time differently gives the same result.
- **Rationale**: Browser/OS auto-repeat delay and rate vary per machine and cannot be
  unit-tested. Core-side timing is deterministic and testable (Constitution I). It also solves
  "left and right at once: most recent wins".
- **Alternatives considered**: Relying on OS key repeat needs no code, but is untestable and
  inconsistent across machines.

## R8. Soft drop and the "held through lock" edge case

- **Decision**:
  - ArrowDown keydown (not a repeat) → `SetSoftDrop(true)`. ArrowDown keyup → `SetSoftDrop(false)`.
  - When a block locks, soft drop is switched off in the core. Because the UI ignores repeat
    events, a key still held does not switch it back on. The player must press down again.
  - ArrowUp also ignores repeats: one rotation per press.
- **Rationale**: Directly implements the spec edge case and avoids accidental fast drops.

## R9. Focus loss and hidden tab

- **Decision**:
  - Keep 001's driver rule: a timer gap > 250 ms is discarded, so the game pauses while the tab
    is hidden.
  - Add `@onfocusout` on the game container → `ReleaseAllInput()`. This clears held direction
    and soft drop, so a keyup lost while unfocused cannot leave a key "stuck".
  - The UI tick becomes **20 ms** (was 50 ms) so held-key repeats (50 ms) and soft drop render
    smoothly.
- **Rationale**: No JavaScript is needed. The 20 ms tick still costs nothing measurable, because
  rendering only happens when `Advance` reports a change.

## R10. Stop arrow keys scrolling the page (FR-011)

- **Decision**: The page is sized to always fit the viewport, and `html, body` get
  `overflow: hidden`. With nothing to scroll, arrow keys cannot scroll. Cell size is
  `min(4vh, 7vw)` so 21 rows plus the HUD fit.
- **Rationale**: Blazor's `@onkeydown:preventDefault` is fixed at render time. It would block
  every key, including browser shortcuts, unless JavaScript interop is added. A CSS-only fix
  meets FR-011 with no JS (Constitution III).
- **Alternatives considered**: A small JS keydown listener that prevents default for arrows only
  is exact, but it adds JS interop. Revisit only if the page ever needs to scroll.

## R11. Colors (FR-003, FR-021)

- **Decision**: An own palette, mapped differently from the common convention of well-known
  games. The colors are bright on the dark play area (`#1c1f2b`). They are defined only in CSS
  (`.shape-line`, …); the core library knows only `ShapeKind`.

  | Shape | Color |
  |-------|-------|
  | Line | coral `#ff6f61` |
  | Square | teal `#2ec4b6` |
  | Tee | amber `#f2a93b` (DropZone accent) |
  | LeftHook | lilac `#b48ef0` |
  | RightHook | lime `#a8d65a` |
  | LeftStep | pink `#ff7eb6` |
  | RightStep | sky blue `#5b8def` |

- **Rationale**: Seven distinct hues that differ clearly in brightness on dark grey. No shape uses
  its "classic" color (Constitution VI).

## R12. Testing strategy

- **Decision**:
  - The xUnit tests in `DropZone.Core.Tests` cover every guarantee in
    [contracts/core-api.md](./contracts/core-api.md). These are written before the code
    (Constitution I).
  - Stack and scoring tests build boards with a helper that sets cells directly.
  - UI checks are manual via [quickstart.md](./quickstart.md).
- **Rationale**: Same approach as 001. bUnit is still not added, because that would need owner
  approval (Constitution IV).

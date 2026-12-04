# Feature Specification: Falling Block

**Feature Branch**: `001-falling-block`

**Created**: 2026-12-03

**Status**: Draft

**Input**: User description: "Ett block faller ner och landar på botten" (A block falls down and lands on the bottom)

## Clarifications

### Session 2026-12-03

- Q: Is player control (steering the block) in scope? → A: No. This feature covers only the
  fall and landing; control becomes a separate later feature.
- Q: What happens after the block lands? → A: The game stops with the landed block shown; the
  player can restart.
- Q: Smooth or stepwise fall? → A: Stepwise, one grid cell at a time.

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Watch a block fall and land (Priority: P1)

A player opens the game in the browser. A single block appears in the top row of a bounded,
grid-based play area and falls downward one cell at a time, at an even rhythm, until it
reaches the bottom row, where it stops and stays. The game then shows that the block has
landed, and the player can restart to watch it fall again.

**Why this priority**: This is the core motion of DropZone. Everything later (control, more
blocks, stacking, scoring) builds on a block that falls and lands correctly.

**Independent Test**: Open the game URL, observe the block appear in the top row, step down
one cell at a time, and come to rest in the bottom row; then restart and see the same thing
happen again.

**Acceptance Scenarios**:

1. **Given** the game has just loaded, **When** play starts, **Then** one block appears in the
   top row of the play area, in the center column.
2. **Given** a block is falling, **When** each step interval passes, **Then** the block moves
   down exactly one cell and never moves upward or sideways.
3. **Given** the block is in the bottom row, **When** the next step interval passes, **Then**
   the block does not move further and its state becomes landed.
4. **Given** the block has landed, **When** further time passes, **Then** the block remains in
   the bottom row, the game shows that it has landed, and nothing else happens until the
   player restarts.
5. **Given** the block has landed, **When** the player restarts, **Then** the block returns to
   the top row and falls again exactly as before.

---

### Edge Cases

- The browser tab is hidden or loses focus mid-fall: the fall pauses (it does not skip ahead)
  and resumes from the same cell when the player returns.
- The browser window is resized during the fall: the block stays in the same grid cell and
  still lands in the bottom row.
- Slow device / low frame rate: the block still moves exactly one cell per step, never skips a
  cell visually more than necessary, and always ends in the bottom row.
- The player restarts while the block is still falling: the block returns to the top row and
  the fall starts over.

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: The game MUST show a rectangular play area divided into a grid of equal-sized
  cells, with a visible floor and side walls.
- **FR-002**: The play area MUST have an odd number of columns so there is a single center
  column.
- **FR-003**: When play starts, the game MUST place exactly one single-cell block in the top
  row, center column.
- **FR-004**: The block MUST fall stepwise: at each fixed step interval it moves down exactly
  one row; there is no in-between position.
- **FR-005**: The step interval MUST be chosen so the block takes about 5 seconds to go from
  the top row to the bottom row.
- **FR-006**: The block MUST stop in the bottom row; it MUST never be shown below the bottom
  row or outside the play area.
- **FR-007**: Once landed, the block MUST stay in place, the game MUST give a visible
  indication that it has landed (e.g., a change in the block's appearance and a short
  message), and no new block appears.
- **FR-008**: The block's sequence of positions and its landing cell MUST be the same on every
  run, regardless of the device's frame rate; total fall time varies by no more than 10%.
- **FR-009**: The player MUST be able to restart at any time (via a visible button and a
  keyboard key), which returns the block to the top row and starts the fall again.
- **FR-010**: The block MUST NOT respond to any player input other than restart.
- **FR-011**: The game MUST start without installation, sign-in or account (Constitution V).
- **FR-012**: All visuals for the block and play area MUST be original (Constitution VI).

### Key Entities

- **Play Area**: The bounded grid the block moves in; has a number of columns (odd), a number
  of rows, a floor (bottom row) and two side walls.
- **Block**: A single-cell piece with a grid position (column, row) and a state: falling or
  landed.
- **Game State**: Whether the game is running (block falling) or finished (block landed), and
  the time until the next step.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: A first-time player sees the block start falling within 3 seconds of opening the
  game URL, with no installation or sign-in.
- **SC-002**: In 100% of test runs the block comes to rest in the bottom row, center column,
  never below it and never stopping early.
- **SC-003**: The fall from top row to bottom row takes 5 seconds ± 10% on both a mid-range
  laptop and a throttled (low frame rate) device.
- **SC-004**: An observer sees the block move down one cell at a time at an even rhythm, with
  no skipped or repeated steps on a mid-range laptop.
- **SC-005**: 9 out of 10 test players can say, without explanation, that the block "fell and
  landed" when asked what happened, and can restart it on their first try.

## Assumptions

- Only one block exists in this feature. Player control, stacking, new blocks after landing,
  clearing rows, scoring, sound and levels are out of scope and will be separate features.
- The block is a single grid cell; multi-cell shapes are out of scope.
- Exact grid size (columns and rows) is a visual choice made during planning, within the
  rule that the number of columns is odd.
- Desktop browser with keyboard and mouse is the target; touch control is out of scope
  (Constitution platform constraints).
- No data is saved between sessions and no personal data is collected.
- The ~5 second fall time is a starting default that can be tuned later without changing the
  spec's intent.
- This is an original falling-block game; it does not reproduce the pieces, rules, names,
  grid dimensions or look of any existing game (Constitution VI).

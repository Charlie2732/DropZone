# Feature Specification: Playable Game

**Feature Branch**: `002-playable-game`

**Created**: 2026-12-04

**Status**: Draft

**Input**: User description: "Gör DropZone spelbart som ett klassiskt fallande-block-spel. Spelaren styr blocket med vänster- och högerpil, roterar med uppåtpil och får det att falla snabbare med nedåtpil. Blocket kan inte gå utanför spelplanen. Det finns sju olika blockformer med egna färger. När ett block landar kommer ett nytt uppifrån och blocken staplas. Fulla rader försvinner och ger poäng. Spelet tar slut när blocken når toppen."
(Make DropZone playable as a classic falling-block game. The player moves the block with the
left and right arrows, rotates it with the up arrow and makes it fall faster with the down
arrow. The block cannot leave the play area. There are seven block shapes, each with its own
color. When a block lands, a new one comes from the top and the blocks stack. Full rows
disappear and give points. The game ends when the blocks reach the top.)

## Clarifications

### Session 2026-12-04

- Q: How are points awarded for cleared rows? → A: A bonus for several rows at once:
  points = 100 × (rows cleared at once)², i.e. 1→100, 2→400, 3→900, 4→1600.
- Q: Should the game speed up over time? → A: Yes. The level goes up by one for every 10
  cleared rows; each level falls faster, up to a set maximum; the level is shown.

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Steer and rotate the falling block (Priority: P1)

A player opens the game. A block made of four cells, in one of seven shapes with its own
color, appears at the top of the play area and falls one row at a time. The player moves it
left and right with the arrow keys, rotates it with the up arrow and speeds up its fall with
the down arrow. The block never leaves the play area and never overlaps a wall or the floor.

**Why this priority**: Control is what turns the falling block from feature 001 into a game.
Without it, stacking, rows and scoring have no meaning.

**Independent Test**: Start the game, press left, right, up and down while a block falls, and
check that the block responds to each key, stops at the walls and the floor, and that
blocked rotations or moves do nothing.

**Acceptance Scenarios**:

1. **Given** a block is falling with free space to its left, **When** the player presses the
   left arrow, **Then** the block moves exactly one column to the left.
2. **Given** a block is falling with free space to its right, **When** the player presses the
   right arrow, **Then** the block moves exactly one column to the right.
3. **Given** a block touches the left wall, **When** the player presses the left arrow,
   **Then** the block does not move (same for the right wall and the right arrow).
4. **Given** a block is falling and its rotated position is free, **When** the player presses
   the up arrow, **Then** the block turns a quarter turn clockwise in place.
5. **Given** a rotation would put any part of the block outside the play area or on top of a
   landed block, **When** the player presses the up arrow, **Then** the block does not rotate
   and stays where it was.
6. **Given** a block is falling, **When** the player holds the down arrow, **Then** the block
   falls clearly faster than normal; **When** the player releases it, **Then** it returns to
   the normal speed.
7. **Given** a block is falling, **When** the player holds the left or right arrow, **Then**
   the block keeps moving in that direction, one column at a time, until it is blocked or the
   key is released.

---

### User Story 2 - Blocks land, stack and keep coming (Priority: P2)

When the falling block can no longer move down, because it reached the floor or rests on
another block, it locks in place and keeps its color. A new block of a randomly chosen shape
appears at the top and the player controls it. Blocks stack on top of each other.

**Why this priority**: A continuous stream of blocks that pile up is the core loop of the
game; it is needed before rows can be filled.

**Independent Test**: Let several blocks land without clearing any rows and check that each
one locks where it stopped, keeps its color, and that a new block appears at the top right
after each landing.

**Acceptance Scenarios**:

1. **Given** a block is directly above the floor or a landed block, **When** the next fall
   step comes, **Then** the block locks in place and a new block appears at the top.
2. **Given** a block has locked, **When** the player presses any arrow key, **Then** the
   locked block does not move; only the new block responds.
3. **Given** a block is resting on a landed block but has not yet locked, **When** the
   player moves it sideways to a free column, **Then** it moves and continues falling if
   there is space below.
4. **Given** many blocks have landed, **When** the player watches the play area, **Then** each
   landed cell keeps the color of the shape it came from.
5. **Given** a long game, **When** blocks are generated, **Then** all seven shapes appear and
   none of them is impossible to get.

---

### User Story 3 - Clear full rows and score points (Priority: P3)

When a landed block fills every cell of one or more rows, those rows disappear, everything
above them moves down by the number of rows removed, and the player's score goes up. The
score is always visible.

**Why this priority**: Clearing rows gives the player a goal and a reason to place blocks
carefully; it is also what keeps the stack from reaching the top.

**Independent Test**: Build a row with only one gap, drop a block into the gap, and check
that the row disappears, the cells above drop by one row, and the score increases by the
expected amount.

**Acceptance Scenarios**:

1. **Given** a row has exactly one empty cell, **When** a block locks and fills it, **Then**
   that row is removed, every landed cell above it moves down one row, and the score
   increases.
2. **Given** a block locks and fills several rows at once (not necessarily adjacent), **When**
   the rows are cleared, **Then** all of them disappear at the same time, the cells above
   drop by the right number of rows, and the score increases according to
   FR-014.
3. **Given** a block locks without filling any row, **When** it locks, **Then** no row is
   removed and the score does not change.
4. **Given** the game is running, **When** the player looks at the screen, **Then** the
   current score, the number of cleared rows and the level are visible at all times.

---

### User Story 4 - Game over and restart (Priority: P4)

When a new block cannot be placed at the top because landed blocks are in the way, the game
ends. The player sees that the game is over and their final score, and can start a new game.

**Why this priority**: An ending makes the game a game; it depends on stacking (P2) to be
reachable.

**Independent Test**: Stack blocks without clearing rows until they reach the top and check
that the game stops, shows "game over" with the final score, ignores arrow keys, and that
restart gives an empty play area and a score of zero.

**Acceptance Scenarios**:

1. **Given** landed blocks occupy any cell where the next block would appear, **When** the
   next block should appear, **Then** the game ends and shows a game-over message with the
   final score.
2. **Given** the game is over, **When** the player presses arrow keys, **Then** nothing
   changes.
3. **Given** the game is over or running, **When** the player restarts, **Then** the play area
   is emptied, the score and row count are reset to zero, the level is reset to 1 and a new block appears at the top.

---

### Edge Cases

- Rotation next to a wall or another block that would cause overlap: the rotation is refused
  and the block stays as it was (no automatic shifting to make room).
- The square-shaped block is rotated: it looks the same after rotation and stays in place.
- A block is moved sideways into a gap under an overhang: allowed as long as every cell it
  passes through is free.
- Left and right are pressed at the same time: the block does not move in both directions in
  one step; the most recently pressed key wins.
- The down arrow is held when a block locks: the new block starts at normal speed until the
  player presses down again, so it does not shoot down by accident.
- Four rows are cleared at once (the maximum possible with a four-cell block): all are removed
  in a single step and scored together.
- Rows are completed that are not next to each other: each full row is removed and the rows
  between them drop correctly.
- A block locks partly above the visible top of the play area: the game ends.
- The browser tab is hidden or loses focus: the game pauses and resumes where it was when the
  player returns (as in feature 001); key presses while hidden are ignored.
- The player holds a key when the game ends: no further movement happens.
- Keys other than the arrows and restart are pressed: they are ignored. Arrow keys MUST NOT
  scroll the page while the game is in focus.

## Requirements *(mandatory)*

### Functional Requirements

**Play area and blocks**

- **FR-001**: The game MUST show a rectangular, grid-based play area with visible walls and
  floor, large enough that every shape can be rotated and moved freely when the area is
  empty.
- **FR-002**: The game MUST have exactly seven block shapes: every distinct shape that can be
  made of four cells joined edge to edge (counting mirror images as different shapes and
  rotations as the same shape).
- **FR-003**: Each shape MUST have its own color, and all seven colors MUST be easy to tell
  apart from each other and from the empty play area.
- **FR-004**: Each new block MUST be chosen at random among the seven shapes, so that every
  shape can appear at any time.
- **FR-005**: A new block MUST appear horizontally centered (as close as the shape allows) at
  the top of the play area.

**Player control**

- **FR-006**: The left and right arrow keys MUST move the falling block one column left or
  right if all its cells would be free and inside the play area; otherwise nothing happens.
- **FR-007**: Holding the left or right arrow MUST repeat the move at a steady rate after a
  short initial delay, so the player can cross the play area quickly.
- **FR-008**: The up arrow MUST rotate the falling block a quarter turn clockwise if every
  cell of the rotated block would be free and inside the play area; otherwise nothing
  happens.
- **FR-009**: While the down arrow is held, the falling block MUST fall at least 10 times
  faster than its normal speed; releasing it MUST return the block to normal speed.
- **FR-010**: A falling block MUST never occupy a cell outside the play area or a cell
  occupied by a landed block, regardless of input.
- **FR-011**: The game MUST stop arrow keys from scrolling the page while the game is in
  focus.

**Falling, landing and stacking**

- **FR-012**: The falling block MUST fall stepwise, one row per step, as in feature 001.
- **FR-013**: When a fall step comes and the block cannot move down, it MUST lock in place;
  its cells become part of the stack and keep the shape's color, and a new block MUST
  appear.

**Rows and score**

- **FR-014**: After a block locks, every completely filled row MUST be removed, all landed
  cells above each removed row MUST move down one row per removed row below them, and the
  score MUST increase by 100 × n², where n is the number of rows removed by that one lock
  (1 row → 100, 2 → 400, 3 → 900, 4 → 1600). Points are awarded only for cleared rows.
- **FR-015**: The current score, the total number of cleared rows and the current level MUST be visible at all
  times during play and on the game-over screen.
- **FR-016**: The game MUST start at level 1, whose normal fall speed equals feature 001's
  speed. The level MUST be 1 + (cleared rows ÷ 10, rounded down), so it goes up by one for
  every 10 cleared rows. Each level up to level 10 MUST fall faster than the one before;
  from level 10 on the speed stays the same, with blocks falling at least 5 times as fast as
  at level 1. The down-arrow fast fall (FR-009) is never slower than the normal speed.

**Game over and restart**

- **FR-017**: If any cell where a new block should appear is already occupied, the game MUST
  end: no new block appears, all input except restart is ignored, and a game-over message
  with the final score is shown.
- **FR-018**: The player MUST be able to restart at any time with the existing restart button
  and keyboard key; restart empties the play area, resets score and row count to zero, resets
  the level to 1 and
  starts with a new block.

**Platform and content**

- **FR-019**: Game rules (movement, rotation, locking, row clearing, scoring, game over) MUST
  behave the same regardless of the device's frame rate (as FR-008 in feature 001).
- **FR-020**: The game MUST start without installation, sign-in or account (Constitution V).
- **FR-021**: The shapes' colors, the play area's look and all names MUST be original to
  DropZone and MUST NOT copy the color scheme, names or look of an existing falling-block
  game (Constitution VI).

### Key Entities

- **Play Area**: The bounded grid; has columns, rows, walls and a floor, and holds which cells
  are occupied by landed blocks and their colors.
- **Shape**: One of seven fixed four-cell patterns, each with its own color and its rotations.
- **Falling Block**: The one block the player controls; has a shape, a rotation and a
  position in the grid.
- **Stack**: The landed cells in the play area, each with the color of the shape it came from.
- **Score**: The player's points, rows cleared and current level in the current game; the
  level sets the normal fall speed.
- **Game State**: Running, paused (tab hidden) or game over.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: A first-time player can start playing within 3 seconds of opening the game URL,
  with no installation or sign-in.
- **SC-002**: Every arrow-key press is visibly answered (move, rotation or faster fall) within
  one tenth of a second on a mid-range laptop.
- **SC-003**: In 100% of automated test runs, no falling or landed block is ever outside the
  play area or overlapping another block, whatever the sequence of inputs.
- **SC-004**: In 100% of automated test runs, every full row is removed and the score and
  level match FR-014 and FR-016 exactly.
- **SC-007**: Test players who reach level 5 can tell, without being told, that blocks fall
  faster than at level 1.
- **SC-005**: 9 out of 10 test players, without instructions, can move, rotate and speed up a
  block and clear at least one row within their first 2 minutes of play.
- **SC-006**: 9 out of 10 test players can tell from the screen alone when the game is over
  and what their final score was.

## Assumptions

- This feature builds on feature 001 (falling block): stepwise fall, restart button and key,
  and pausing when the tab is hidden are kept. Feature 001's single-cell block and its "no
  input except restart" rule are replaced by this feature.
- Rotation is clockwise only; a counter-clockwise key is out of scope.
- Blocked rotations simply fail; no automatic "push away from the wall" behavior.
- A block locks on the first fall step where it cannot move down; there is no extra grace
  time after it touches down.
- Instant drop (dropping the block all the way in one key press), a preview of the next
  block, holding a block for later, pause on demand, sound and music are out of scope and
  can be separate features.
- The score is not saved between sessions; there is no high-score list and no personal data
  is collected.
- The exact grid size and colors are visual choices made during planning, within FR-001,
  FR-003 and FR-021; the current 7-column grid from feature 001 is expected to grow.
- Desktop browser with a keyboard is the target; touch control is out of scope (Constitution
  platform constraints).
- "Classic falling-block game" refers to the genre and its general mechanics only; DropZone
  does not reproduce the name, look, colors, music or exact rules of any existing game
  (Constitution VI).

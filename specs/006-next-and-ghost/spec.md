# Feature Specification: Next Block and Landing Shadow

**Feature Branch**: `006-next-and-ghost`

**Created**: 2026-12-04

**Status**: Draft

**Input**: User description: "Visa nästa block i en liten ruta bredvid spelplanen, och ett skuggblock som visar var det fallande blocket kommer att landa. Skuggblocket ska vara svagt och genomskinligt så att det inte förväxlas med riktiga block. Det ska fungera både på dator och i mobilen, och i mobilen ska nästa-rutan få plats utan att spelplanen blir mindre."
(Show the next block in a small box beside the play area, and a shadow block that shows where the falling block will land. The shadow block must be faint and see-through so it is not mistaken for real blocks. It must work on both computer and phone, and on the phone the next box must fit without making the play area smaller.)

## User Scenarios & Testing *(mandatory)*

### User Story 1 - See where the block will land (Priority: P1)

While a block falls, the player sees a faint, see-through shadow of it at the place where it
would come to rest if it were left to fall straight down. The shadow follows every move and
rotation, so the player can aim before the block arrives.

**Why this priority**: It changes how the game is played the most: placing a block becomes a
matter of looking, not counting. It needs no new room on the screen.

**Independent Test**: Start a game, move and rotate the falling block over an uneven stack and
check that the block lands exactly where the shadow was.

**Acceptance Scenarios**:

1. **Given** a block is falling with free space below it, **When** the player looks at the play
   area, **Then** a shadow with the same shape and orientation is shown in the same columns, at
   the lowest position reachable by falling straight down.
2. **Given** a shadow is shown, **When** the block moves sideways or rotates, **Then** the
   shadow is updated at the same moment as the block.
3. **Given** a shadow is shown, **When** the block is left alone until it locks, **Then** it
   occupies exactly the cells the shadow showed.
4. **Given** the stack has a gap under an overhang, **When** the block is above the overhang,
   **Then** the shadow rests on top of the overhang, not in the gap below.
5. **Given** the block is so close to its landing place that block and shadow share cells,
   **When** the player looks at those cells, **Then** they show the real block; the rest of the
   shadow stays visible.
6. **Given** a shadow and landed blocks next to each other, **When** the player looks at them,
   **Then** the shadow is clearly fainter, shows the play area through it and cannot be taken
   for a real block.

---

### User Story 2 - See which block comes next on a computer (Priority: P2)

A small box beside the play area, marked "Nästa", shows the block that will appear after the one
now falling, so the player can plan two blocks ahead.

**Why this priority**: Valuable for planning, but the game is fully playable without it.

**Independent Test**: On a computer, start a game, note the block in the box and check over
several locks that it is always the next block to appear.

**Acceptance Scenarios**:

1. **Given** a new game begins, **When** the player looks beside the play area, **Then** the box
   shows a block, in its shape's color and the orientation in which it will appear.
2. **Given** the box shows a block, **When** the falling block locks, **Then** the block from the
   box appears at the top of the play area and the box shows a new next block.
3. **Given** the game is paused, **When** the player looks at the box, **Then** it still shows
   the same block, and it is unchanged after resuming.
4. **Given** a game is restarted, **When** the new game begins, **Then** the box shows the next
   block of the new game.
5. **Given** the game is over, **When** the player looks at the box, **Then** it is empty.

---

### User Story 3 - The next block on a phone, with an equally large play area (Priority: P3)

On a phone held upright the player sees the next block too. The play area keeps exactly the size
it had before this feature, and the controller is as before.

**Why this priority**: It brings US2 to the phone; US1 and US2 already deliver value without it.

**Independent Test**: On several phone sizes, compare the size of the play area before and after
the feature and check that the next block is visible and readable.

**Acceptance Scenarios**:

1. **Given** a game is running on a phone in portrait, **When** the player looks at the screen,
   **Then** the next block is visible in the row above the play area, without scrolling, and its
   shape can be told apart.
2. **Given** the same screen size, **When** the play area is measured, **Then** its cells are
   exactly as large as before this feature.
3. **Given** a long score and a high number of rows, **When** the screen is shown on the
   narrowest supported phone, **Then** the next block, score, rows, level and sound state are all
   fully visible and do not overlap.

---

### Edge Cases

- The falling block already rests on the floor or the stack: shadow and block coincide, so only
  the real block is seen.
- A block that has just appeared with the stack close below: the shadow may be only partly
  visible or hidden behind the block.
- The same shape comes twice in a row: the box keeps showing that shape; the new block appearing
  at the top shows that it advanced.
- The next block would not fit when it appears: the game ends as before; the box is then empty
  and no shadow is shown.
- Game over: no shadow is shown.
- Rows are cleared when a block locks: the next block's shadow reflects the stack after the rows
  are gone.
- The game is paused: block, shadow and next box stay as they were; "PAUS" may cover part of the
  shadow.
- The widest next block (four cells in a line) fits inside the box.
- The window is small or the phone is turned: the box never covers play area cells.

## Requirements *(mandatory)*

### Functional Requirements

**Landing shadow**

- **FR-001**: While a block is falling, the system MUST show its shadow at the lowest position it
  can reach by falling straight down from where it is, in its current orientation.
- **FR-002**: The shadow MUST be updated together with the block on every move, rotation, fall
  step and appearance of a new block.
- **FR-003**: The shadow MUST be faint and see-through, with the play area visible through it,
  and MUST differ from real blocks in more than brightness alone (it lacks their solid fill and
  bevel).
- **FR-004**: Where shadow and falling block share a cell, the real block MUST be shown.
- **FR-005**: The shadow MUST NOT affect the game: it does not block movement or rotation, does
  not count toward full rows and gives no points.
- **FR-006**: No shadow MUST be shown when the game is over or on the splash and title screens.

**Next block**

- **FR-007**: The game screen MUST show the next block in a small box outside the play area
  cells.
- **FR-008**: The block shown MUST always be the one that appears after the current block locks.
- **FR-009**: The box MUST show the block centered, with the color and orientation it will have
  when it appears.
- **FR-010**: The box MUST be empty when the game is over.
- **FR-011**: On a computer, the box MUST be placed beside the play area and be labelled
  "Nästa".

**Phone**

- **FR-012**: In the touch portrait layout, the next block MUST be shown in the status row above
  the play area, together with score, rows, level and sound state, at the same place on every
  screen size. The row MAY be packed more tightly (for example each label above its value) to
  make room, as long as FR-013 holds and all values stay readable. The "Nästa" label MAY be left
  out there if it does not fit.
- **FR-013**: In the touch portrait layout, the play area cells MUST be exactly as large as
  before this feature at every screen size.
- **FR-014**: The rules of feature 005 MUST still hold: everything fits without scrolling, the
  controller takes at most 25 % of the visible height, and nothing is hidden by notches, rounded
  corners or toolbars.
- **FR-015**: The shadow MUST be shown in the touch layout in the same way as on a computer.

**Style and compatibility**

- **FR-016**: The box and shadow MUST use the pixel style and palette of feature 003, with
  original artwork (Constitution VI).
- **FR-017**: Controls, scoring, timing, speed, sound and the way blocks are chosen from features
  001–005 MUST NOT change.

### Key Entities

- **Next block**: The shape that has already been chosen to appear after the current one. Exists
  while a game is running or paused.
- **Landing shadow**: The cells the falling block would occupy if it fell straight down. Derived
  from the block and the stack; not part of the stack.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: In 100 % of cases, a block left to fall without further input locks in the cells
  its shadow showed.
- **SC-002**: In 100 % of locks, the block that appears is the one the box showed.
- **SC-003**: Shown a still picture with falling, landed and shadow blocks, 5 of 5 first-time
  viewers point out the shadow as not being a real block.
- **SC-004**: At every tested phone size from 360 × 550 to 430 × 930 points, the play area is
  the same size as before the feature, and the whole game screen fits without scrolling.
- **SC-005**: A player can tell which of the seven shapes comes next with a glance, on both
  computer and phone.
- **SC-006**: Gameplay holds the same steady frame rate as before.
- **SC-007**: All acceptance scenarios of features 001–005 still pass.

## Assumptions

- Only one next block is shown.
- On a phone, "beside the play area" is met by the status row above it, since tall phones have
  only a few points free at the sides (decided by the owner, 2026-12-04).
- Shadow and next box are always on; there is no setting to turn them off.
- The shadow takes a hint of the falling block's color; exact look is settled during planning
  and approved by the owner (Constitution IV).
- A "hard drop" (dropping the block straight to its shadow), holding a block for later and
  showing statistics of shapes are out of scope.
- Landscape on a touch screen keeps the desktop layout, as in feature 005, and so gets the
  desktop box.
- No new sounds are added.
- No personal data is collected and nothing is saved between sessions.

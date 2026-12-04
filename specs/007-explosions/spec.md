# Feature Specification: Row Explosions and Fair Shape Order

**Feature Branch**: `007-explosions`

**Created**: 2026-12-04

**Status**: Draft

**Input**: User description: "Två ändringar: 1) När rader försvinner blinkar de kort och exploderar sedan i små pixelpartiklar i blockens färger som flyger iväg och tonar bort. Vid fyra rader samtidigt skakar spelplanen kort och texten "BOOM!" visas i pixeltypsnitt. Effekterna ska vara korta, under en sekund, inte störa spelet och fungera både på dator och i mobilen. 2) Gör slumpen rättvisare: alla sju former ska komma en gång var i blandad ordning innan någon upprepas, så att samma form aldrig kommer många gånger i rad."
(Two changes: 1) When rows disappear they blink briefly and then explode into small pixel particles in the blocks' colors that fly away and fade out. When four rows go at once the play area shakes briefly and the text "BOOM!" is shown in the pixel font. The effects must be short, under a second, not disturb the game and work on both computer and phone. 2) Make the randomness fairer: all seven shapes must come once each in shuffled order before any is repeated, so the same shape never comes many times in a row.)

## Clarifications

### Session 2026-12-04

- Q: What happens to the game while the rows blink and explode? → A: The game stops for a short
  moment, about 0.3 seconds, while the rows blink. Then they explode, the stack falls together
  and the next block appears. The particles keep flying while the player plays on.

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Cleared rows blink and explode (Priority: P1)

When a locked block completes one or more rows, those rows blink briefly and then burst into
small square pixel particles in the colors of the blocks that were there. The particles fly
away from the rows and fade out, so clearing rows feels like an achievement.

**Why this priority**: It is the core of the visual reward and is seen at every row clear.

**Independent Test**: Clear one row and then several rows at once and watch that exactly those
rows blink, burst into particles of their own colors and that everything is gone within a
second.

**Acceptance Scenarios**:

1. **Given** a locking block completes one row, **When** it locks, **Then** the game stops for
   about 0.3 seconds while that row blinks in its place, and the row then bursts into pixel
   particles.
2. **Given** a row with blocks of several colors is cleared, **When** it explodes, **Then** the
   particles have the colors of the blocks in that row, starting from where those blocks were.
3. **Given** two or three rows are cleared at once, also rows that are not next to each other,
   **When** they are cleared, **Then** all of them, and no other row, blink and explode at the
   same time.
4. **Given** particles are flying, **When** time passes, **Then** they move away from their
   starting place and fade out, and nothing of the effect remains 1 second after the lock.
5. **Given** a block locks without completing a row, **When** it locks, **Then** no blink or
   particles are shown.
6. **Given** rows are cleared, **When** the effect is over, **Then** the stack, score, rows and
   level are the same as they would have been without the effect.
7. **Given** the rows have blinked, **When** they explode, **Then** the stack falls together, the
   next block appears and can be controlled at once, while the particles are still flying.
8. **Given** rows are blinking, **When** the player uses the movement, rotation or fall keys or
   buttons, **Then** nothing moves and no presses are saved up for the next block; a direction or
   fall that is still held down when the block appears takes effect as for any new block.

---

### User Story 2 - A fair order of shapes (Priority: P2)

The shapes come in rounds of seven: each round holds every shape exactly once, in shuffled
order. The player never gets a long run of one shape and never waits very long for another.

**Why this priority**: It changes how fair every game feels, but is independent of the effects.

**Independent Test**: Record the shapes of many blocks in a row, split them into groups of
seven from the first block of the game and check that every group holds all seven shapes.

**Acceptance Scenarios**:

1. **Given** a new game, **When** the first seven blocks appear, **Then** each of the seven
   shapes appears exactly once.
2. **Given** a round of seven is used up, **When** the next block is chosen, **Then** a new
   round with all seven shapes in a newly shuffled order begins.
3. **Given** any stretch of a game, **When** the shapes are listed, **Then** the same shape
   never appears more than twice in a row, and at most 12 other blocks come between two
   appearances of a shape.
4. **Given** the next-block box, **When** the falling block locks, **Then** the shape from the
   box appears, also across the border between two rounds.
5. **Given** a game is restarted in the middle of a round, **When** the new game begins,
   **Then** it starts with a new, full round.
6. **Given** many new games, **When** their openings are compared, **Then** the order differs
   from game to game.

---

### User Story 3 - "BOOM!" for four rows at once (Priority: P3)

Clearing four rows at once, the best possible clear, gets an extra celebration: the play area
shakes briefly and the text "BOOM!" appears over it in the pixel font.

**Why this priority**: A highlight on top of US1; it happens rarely and needs US1's effects to
make sense.

**Independent Test**: Build a stack with a one-column well, drop the long block into it and
check the shake and the text; then clear three rows and check that neither appears.

**Acceptance Scenarios**:

1. **Given** a locking block completes four rows, **When** it locks, **Then** the rows blink and
   explode, the play area shakes briefly and "BOOM!" is shown over the play area in the pixel
   font.
2. **Given** "BOOM!" is shown, **When** 1 second has passed since the lock, **Then** the text is
   gone and the play area is still and exactly in its normal place.
3. **Given** one, two or three rows are cleared, **When** the block locks, **Then** there is no
   shake and no "BOOM!".
4. **Given** the play area shakes on a phone, **When** the player uses the controller, **Then**
   the controller and status row stand still, all buttons respond as usual and nothing starts
   scrolling.

---

### Edge Cases

- The player pauses or restarts while rows are blinking: pause freezes the blinking and resume
  continues it; restart drops it and begins a new game at once.
- Rows are cleared again while an earlier effect is still visible: the new effect plays in full
  and no effect lasts longer than its own limit.
- The game is paused during an effect: the effect stands still with the rest of the game and
  finishes after resuming.
- The game is restarted or left during an effect: the effect disappears at once.
- The block that appears after a clear does not fit: the game ends as before, and the effect
  does not hide the game-over message after it has finished.
- The cleared rows are at the very top or bottom of the play area, or particles fly past its
  edge: nothing makes the page scroll or moves other parts of the screen.
- Sound is off: the effects are shown as usual.
- The player has asked their device for reduced motion: rows disappear with a calm fade, with no
  blinking, flying particles or shaking; "BOOM!" is still shown, without movement.
- The browser tab is hidden during an effect: it is handled like a pause.
- The window is resized or the phone is turned during an effect: nothing is left behind in the
  wrong place.

## Requirements *(mandatory)*

### Functional Requirements

**Row explosions**

- **FR-001**: When a locking block completes one or more rows, exactly those rows MUST blink
  briefly and then explode into small square pixel particles.
- **FR-002**: The particles MUST start where the cleared blocks were, have their colors, fly away
  from there and fade out.
- **FR-003**: The whole effect of one row clear, including blink, particles, shake and text, MUST
  be over within 1 second of the lock.
- **FR-004**: Blinking MUST NOT flash more than three times in any second.

**Four rows at once**

- **FR-005**: When four rows are cleared at once, the play area MUST also shake briefly and then
  return exactly to its normal place.
- **FR-006**: When four rows are cleared at once, the text "BOOM!" MUST be shown over the play
  area in the pixel font, large enough to read at a glance.
- **FR-007**: Shake and "BOOM!" MUST NOT occur for fewer than four rows.

**Not disturbing the game**

- **FR-008**: Effects MUST NOT change what is cleared, scoring, rows, level, fall speed or the
  order of shapes. The only change to timing is the short stop of FR-010.
- **FR-009**: Effects MUST NOT take input or cover controls; the next-block box, score and
  controller stay still and usable.
- **FR-010**: While the rows blink, about 0.3 seconds, the game MUST stand still: no block falls
  or can be moved, and the rows stay in their places. When they explode, the stack MUST fall
  together and the next block appear, and play MUST go on while the particles fly. Pause, sound
  control and restart MUST work also during the blinking.
- **FR-011**: Effects MUST stand still while the game is paused and be removed at restart or
  when the game screen is left.
- **FR-012**: For players who have asked their device for reduced motion, blinking, flying
  particles and shaking MUST be replaced by a calm fade; "BOOM!" is shown without movement.

**Fair order of shapes**

- **FR-013**: Shapes MUST be dealt in rounds of seven, each round holding each of the seven
  shapes exactly once.
- **FR-014**: The order within each round MUST be shuffled at random, with every order equally
  likely and independent of earlier rounds.
- **FR-015**: Every new game MUST start with a new, full round.
- **FR-016**: The next-block box MUST keep showing the shape that really appears next, also
  between rounds. This feature replaces the free random choice of shapes in feature 002.

**Style and compatibility**

- **FR-017**: Effects MUST work in the computer layout and in the touch layout, and MUST NOT make
  the play area smaller or cause scrolling.
- **FR-018**: Particles and text MUST use the pixel style and palette of feature 003, with
  original artwork (Constitution VI).
- **FR-019**: Apart from what this specification states, behavior from features 001–006 MUST NOT
  change; the existing sounds are kept and no new ones are added.

### Key Entities

- **Row-clear effect**: The short visual show for one clear: which rows, the colors of their
  cells, how far the effect has come, and whether it is a four-row clear. It is not part of the
  stack.
- **Particle**: A small square in one block color with a position, a direction and a remaining
  life.
- **Shape round**: The seven shapes in a shuffled order, dealt one at a time until empty.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: 100 % of row clears show the effect on exactly the cleared rows.
- **SC-002**: Nothing of any effect is visible later than 1 second after its lock (not counting
  time paused).
- **SC-003**: Gameplay, including a four-row explosion, holds the same steady frame rate as
  before on a mid-range laptop and a mid-range phone.
- **SC-004**: In 100 % of complete rounds, over at least 1 000 dealt blocks, each shape appears
  exactly once.
- **SC-005**: The same shape never appears more than twice in a row.
- **SC-006**: Shown a four-row clear and a smaller clear, 5 of 5 viewers can tell which was the
  four-row one.
- **SC-007**: On every phone size supported since feature 005, the screen shows no scrolling and
  the play area has the same size as before, also during effects.
- **SC-008**: All acceptance scenarios of features 001–006 still pass, except the free random
  choice of shapes that this feature replaces.

## Assumptions

- The effects are purely visual and always on; there is no setting to turn them off beyond the
  device's reduced-motion setting.
- The existing row-clear sound is enough and plays when the block locks, as before; a separate
  "boom" sound is out of scope.
- While the rows blink, no falling block or landing shadow is shown; the next-block box keeps
  showing the block that is about to appear.
- The shadow and next-block box of feature 006 work as before.
- Exact blink rhythm, particle amount and strength of the shake are settled during planning.
- Holding a block, seeing more than one next block and level-up or game-over effects are out of
  scope.
- No personal data is collected and nothing is saved between sessions.

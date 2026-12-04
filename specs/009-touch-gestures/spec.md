# Feature Specification: Touch Gestures on Phones

**Feature Branch**: `009-touch-gestures`

**Created**: 2026-12-04

**Status**: Draft

**Input**: User description: "Styr spelet med gester i mobilen i stället för knappar. Tryck på skärmen roterar blocket. Dra i sidled flyttar blocket så att det följer fingret, en kolumn i taget. Dra nedåt och håll ger snabbare fall. Ett snabbt svep nedåt släpper blocket direkt till botten (bara i mobilen). Styrkorset, A, START och SELECT tas bort och spelplanen blir så stor som skärmen tillåter. En liten pausknapp i pixelstil läggs i översta raden bredvid ljud- och fullskärmsknappen, och ett tryck på spelplanen fortsätter spelet. När spelet är slut startar ett tryck en ny omgång, efter en kort spärr så att man inte startar om av misstag. En kort instruktion om gesterna visas första gången. Datorversionen ska fungera precis som förut."
(Control the game with gestures on the phone instead of buttons. A tap rotates the block. Dragging sideways moves the block so that it follows the finger, one column at a time. Dragging down and holding makes it fall faster. A quick swipe down drops it straight to the bottom, on phones only. The directional pad, A, START and SELECT are removed and the play area becomes as large as the screen allows. A small pixel-style pause button goes in the top row next to the sound and fullscreen buttons, and a tap on the play area resumes. When the game is over a tap starts a new one, after a short lock so that nobody restarts by accident. A short explanation of the gestures is shown the first time. The desktop version must work exactly as before.)

**Change after phone test (owner, 2026-12-04)**: the instant drop by a quick swipe is removed. A
quick downward drag made the block fall too far. The input above is kept as it was written.

## User Scenarios & Testing *(mandatory)*

In this document, **phone layout** means what feature 005 defines: a device whose main pointer
is a touch screen, held in portrait. **Gesture area** means the whole game screen except its
buttons.

### User Story 1 - Steer the block with a finger (Priority: P1)

A player on a phone plays with gestures anywhere on the game screen: a tap rotates the block,
dragging sideways carries it along column by column, and dragging down and holding makes it
fall faster.

**Why this priority**: These three gestures replace the controller. With them alone the game
is playable.

**Independent Test**: On a phone, start a game and clear several rows using only taps and
drags.

**Acceptance Scenarios**:

1. **Given** a game is running, **When** the player taps the gesture area, **Then** the block
   rotates once.
2. **Given** a game is running, **When** the player drags sideways by the width of three play
   area cells, **Then** the block moves three columns in that direction.
3. **Given** a finger is dragging sideways, **When** it turns back without lifting, **Then**
   the block follows it back.
4. **Given** a finger is dragging sideways, **When** it stops and stays down, **Then** the
   block stays in its column; it does not keep moving.
5. **Given** the block is against a wall or the stack, **When** the finger continues that way
   and then turns back, **Then** the block starts moving back as soon as the finger has gone
   one column the other way.
6. **Given** a game is running, **When** the player drags down and keeps the finger there,
   **Then** the block falls faster until the finger lifts or the block lands.
7. **Given** a drag has moved the block, **When** the finger lifts, **Then** the block does not
   rotate.

---

### User Story 2 - A bigger play area, pause and new game without a controller (Priority: P2)

The directional pad and the A, START and SELECT buttons are gone, and the play area uses the
room they took. A small pause button sits in the top row next to sound and fullscreen. A tap
on the play area resumes. After game over a tap starts a new game.

**Why this priority**: Delivers the larger play area and replaces the two functions that only
the removed buttons provided. Gestures can be tried before the layout changes.

**Independent Test**: On a phone, check that no controller is shown, pause and resume, then
play until game over and start again by tapping.

**Acceptance Scenarios**:

1. **Given** the game screen in the phone layout, **When** the player looks at it, **Then**
   there is a top row and the play area, no controller, and everything fits without scrolling.
2. **Given** a game is running, **When** the player taps the pause button, **Then** the game
   pauses, "PAUS" is shown over the play area, and the block does not rotate.
3. **Given** the game is paused, **When** the player taps the gesture area (the play area included) or the pause button,
   **Then** the game resumes from the same state and that tap does not rotate the block.
4. **Given** the game is paused, **When** the player drags, **Then** nothing changes.
5. **Given** the game has just ended, **When** the player taps within the first second,
   **Then** nothing happens.
6. **Given** the game has been over for at least a second, **When** the player taps the
   gesture area, **Then** a new, running game begins.
7. **Given** the game is over, **When** the player looks at the screen, **Then** the game-over
   message, the final score and that a tap starts a new game are shown.

---

### User Story 3 - Removed

The instant drop was removed after the owner's phone test (2026-12-04). The numbers of the other
stories are kept.

---

### User Story 4 - Learn the gestures (Priority: P4)

The first time a player starts a game in the phone layout, a short pixel-style panel explains
the gestures. A tap closes it and the game begins.

**Why this priority**: Gestures are invisible. It matters for new players, but those who know
the gestures can play without it.

**Independent Test**: Open the game on a phone that has not played before, start a game, close
the panel, reload and start again.

**Acceptance Scenarios**:

1. **Given** a player who has not seen the panel, **When** they start a game in the phone
   layout, **Then** the panel shows tap, drag sideways and drag down, and the game
   stands still behind it.
2. **Given** the panel is shown, **When** the player taps it away, **Then** the game starts
   running and that tap does not rotate the block.
3. **Given** the player has closed the panel once, **When** they start games later, also after
   reloading, **Then** it is not shown.

---

### Edge Cases

- A finger rests without moving for a long time and lifts: nothing happens.
- A small wobble during a tap: it still counts as a tap.
- A block locks while a finger is still dragging: the same touch does not steer or speed up the
  next block until the finger has made a new movement; a new block never inherits faster fall.
- A second finger taps while the first is dragging: the block rotates and the drag continues.
- Gestures while rows are blinking (no block): nothing is rotated or moved.
- A touch is cancelled by the system or the app is switched: the touch is forgotten and does not count as a tap.
- A touch that begins on a button (pause, sound, fullscreen) is only that button press.
- A touch that began before the game ended does not start a new game.
- The home screen help panel or the gesture panel is open: gestures do not reach the game.
- Swipes from the screen edges that belong to the phone's system cannot be taken over by the
  game.
- The browser cannot remember that the panel was seen (for example private browsing): it is
  shown at most once per visit, and the game works normally.
- A touch device with a keyboard attached: the keys keep working.
- The phone is turned to landscape: not designed for, as before; the game state is kept.

## Requirements *(mandatory)*

### Functional Requirements

**Gestures**

- **FR-001**: In the phone layout the game MUST be controlled by gestures that can begin
  anywhere in the gesture area.
- **FR-002**: A tap (a short touch that hardly moves) MUST rotate the block once, when the
  finger lifts.
- **FR-003**: A sideways drag MUST move the block one column for each cell width the finger
  travels, in either direction, measured from where the finger is, not from the block.
- **FR-004**: A sideways drag MUST NOT repeat by itself, and MUST NOT move the block through
  walls or the stack.
- **FR-005**: A downward drag that is held MUST speed up the fall, at the same rate as the
  down arrow key, until the finger lifts, moves back up, or the block lands.
- **FR-006**: No gesture, however quick, MUST place or lock the block at once. A quick downward
  drag only speeds up the fall while the finger is down.
- **FR-007**: Gestures MUST be told apart reliably: one touch MUST NOT both rotate and move the
  block.
- **FR-008**: A cancelled touch MUST have no further effect and MUST end any faster fall.

**Layout and buttons**

- **FR-009**: The phone layout MUST NOT show the directional pad or the A, START and SELECT
  buttons.
- **FR-010**: The play area MUST be as large as the visible screen below the top row allows,
  with square cells, fully visible and clear of notches, rounded corners, home indicators and
  browser toolbars.
- **FR-011**: The top row MUST keep score, rows, level, the next block, the sound button and,
  where offered, the fullscreen button, and MUST gain a pause button.
- **FR-012**: The pause button MUST be original pixel art, show whether it pauses or resumes,
  have a touch target of at least 44 × 44 points that overlaps no other target, and be drawn
  in the same row and height as the other buttons, without covering the play area's frame.
- **FR-013**: While paused, a tap on the play area, or anywhere else in the gesture area, MUST
  resume.
- **FR-014**: After game over, a tap on the gesture area that begins at least one second after
  the game ended MUST start a new game. Earlier taps MUST do nothing.
- **FR-015**: The game-over text MUST say that a tap starts a new game.

**Instruction**

- **FR-016**: The first game started in the phone layout MUST begin behind a panel explaining
  the three gestures; a tap MUST close it.
- **FR-017**: The game MUST remember on the device that the panel has been closed. Nothing else
  is stored, and nothing leaves the device (owner approved, 2026-12-04).

**Page and compatibility**

- **FR-018**: Gestures MUST NOT scroll, zoom, pull-to-reload, select text or open a menu.
- **FR-019**: On devices whose main pointer is not touch, look, controls and behavior MUST be
  the same as before, with no pause button added, and no panel.
- **FR-020**: Rules, scoring, timing and sound MUST NOT change.
- **FR-021**: This feature replaces the controller requirements of feature 005 (FR-003,
  FR-007 to FR-017 and FR-019) and the START hint at game over.
- **FR-022**: All new drawings and texts MUST use the pixel style and palette of feature 003
  and be original (Constitution VI).

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: On visible sizes from 360 × 550 to 430 × 930 points in portrait, the game screen
  fits without scrolling, and the play area is larger than before on every tested size where
  its height, not the width, limited it.
- **SC-002**: A sideways drag is followed on screen within one tenth of a second.
- **SC-003**: In 5 minutes of play on a real phone, fewer than 1 in 50 intended gestures are read as another gesture.
- **SC-004**: After reading the panel, a first-time player rotates, moves and speeds up a block
  within 20 seconds.
- **SC-005**: In the same 5 minutes the page scrolls, zooms or selects text zero times.
- **SC-006**: All earlier acceptance scenarios for computers still pass.

## Assumptions

- The owner chose gestures without buttons, a held faster fall and a pause button in the top
  row.
- The lock time after game over is one second.
- Gestures apply in the phone layout only. Touch devices in landscape stay not designed for.
- Distances and times that separate tap and drag are tuned during planning and testing
  on a real phone.
- There is no setting to bring the controller back or to show the panel again.
- Sound, music, fullscreen, home screen use and the title screen work as before.

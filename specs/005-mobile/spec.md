# Feature Specification: Mobile Play in Portrait

**Feature Branch**: `005-mobile`

**Created**: 2026-12-04

**Status**: Draft

**Input**: User description: "Gör DropZone spelbart i mobilen i stående läge. På pekskärm visas en kompakt kontroll i NES-stil under spelplanen: ett styrkors till vänster (vänster, höger, snabbare fall), en A-knapp för att rotera och små knappar START för paus och SELECT för ljud av/på. Kontrollen får ta högst en fjärdedel av skärmens höjd, så att spelplanen är det som dominerar. Knapparna ska ändå vara lätta att träffa med tummen. Startskärmens Start-knapp ska gå att trycka på. Poäng, rader och nivå visas i en kompakt rad ovanför spelplanen. Sidan ska inte gå att scrolla eller zooma under spel. Datorversionen ska fungera precis som förut."
(Make DropZone playable on a phone in portrait. On touch screens a compact NES-style controller is shown below the play area: a directional pad on the left (left, right, faster fall), an A button to rotate, and small START (pause) and SELECT (sound off/on) buttons. The controller may take at most a quarter of the screen height, so the play area dominates, yet the buttons must be easy to hit with a thumb. The title screen's Start button must be tappable. Score, rows and level are shown in a compact row above the play area. The page must not scroll or zoom during play. The desktop version must work exactly as before.)

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Play a game with the thumbs (Priority: P1)

A player opens DropZone on a phone held upright, taps Start on the title screen and plays: the
left thumb moves the block and speeds up its fall on a directional pad, the right thumb rotates
it with the A button. The controller sits below the play area.

**Why this priority**: Without touch controls the game cannot be played on a phone at all.

**Independent Test**: On a phone, open the game, tap Start and play until several rows are
cleared, using only the screen.

**Acceptance Scenarios**:

1. **Given** the title screen is shown on a touch screen, **When** the player taps Start,
   **Then** a new game begins, the controller is shown below the play area and the music starts.
2. **Given** a game is running, **When** the player taps left or right on the directional pad,
   **Then** the block moves one column, as with one press of the arrow key.
3. **Given** a game is running, **When** the player holds left or right, **Then** the block
   keeps moving with the same delay and repeat rate as a held arrow key, and stops on release.
4. **Given** a game is running, **When** the player holds down on the directional pad,
   **Then** the block falls faster until the thumb is lifted.
5. **Given** a game is running, **When** the player taps A, **Then** the block rotates once;
   holding A does not rotate it again.
6. **Given** the player is holding a direction, **When** they tap A with the other thumb,
   **Then** the block rotates and the held direction continues.
7. **Given** the player is holding left, **When** they slide the thumb to right without
   lifting it, **Then** the block stops moving left and starts moving right.

---

### User Story 2 - A screen that fits and stays put (Priority: P2)

On the phone the whole game fits on one screen: a compact row with score, rows and level at the
top, a large play area in the middle and the controller at the bottom. Fast, repeated or
dragging touches never scroll, zoom or select anything.

**Why this priority**: It makes play comfortable and readable. A page that scrolls or zooms
under the thumbs ruins a game, but the controls of P1 can be tried without the final layout.

**Independent Test**: On several phone sizes, start a game and check that everything is visible
at once, then double-tap, pinch, swipe and long-press all over the screen.

**Acceptance Scenarios**:

1. **Given** a game is running on a phone in portrait, **When** the player looks at the screen,
   **Then** score, rows and level are in one compact row above the play area, the whole play
   area is visible, and the controller is below it, without any scrolling.
2. **Given** the same screen, **When** its parts are measured, **Then** the controller takes at
   most a quarter of the visible height and the play area is the largest part.
3. **Given** a game is running, **When** the player swipes, drags, pinches, double-taps or
   long-presses anywhere, **Then** the page does not scroll, zoom, reload, select text or open
   a menu.
4. **Given** a button on the controller is touched, **When** the thumb is down, **Then** the
   button visibly looks pressed.
5. **Given** a phone with a notch, rounded corners or a home indicator, **When** the game is
   shown, **Then** no text, play area cell or button is hidden by them.

---

### User Story 3 - Pause, sound and a new game by touch (Priority: P3)

During play the player taps START to pause and again to resume, and SELECT to turn sound off or
on. When the game is over, START begins a new game.

**Why this priority**: Comfort functions; a single game can be played without them.

**Independent Test**: Start a game on a phone, pause and resume with START, toggle sound with
SELECT, play until game over and start again with START.

**Acceptance Scenarios**:

1. **Given** a game is running, **When** the player taps START, **Then** the game pauses and
   "PAUS" is shown over the play area, as in feature 004.
2. **Given** the game is paused, **When** the player taps START, **Then** it resumes from the
   same state; **When** they instead touch the directional pad or A, **Then** nothing changes.
3. **Given** any screen where the controller is shown, **When** the player taps SELECT,
   **Then** sound is turned off or on, and the screen shows which it now is.
4. **Given** the game is over, **When** the player looks at the screen, **Then** the game-over
   message and final score are shown and it says that START begins a new game.
5. **Given** the game is over, **When** the player taps START, **Then** a new, running game
   begins.

---

### Edge Cases

- A touch is cancelled by the system (incoming call, notification pull-down, switching app):
  all held buttons count as released.
- The thumb slides off a button before lifting: the action stops when it leaves the button.
- The player switches app or locks the phone during play: the game pauses and resumes on return
  as before (features 001–004); a game the player had paused is still paused.
- The browser's address bar or toolbars take part of the screen, or appear or disappear: the
  layout fits the height that is actually visible, and no button ends up behind them.
- The phone is turned to landscape: landscape is not designed for; turning back to portrait
  gives the normal layout with the game state intact.
- The phone's own silent mode may keep the game quiet; that is not treated as a fault.
- A touch screen device with a keyboard attached: the keys keep working alongside the
  controller.
- A computer with both a mouse and a touch screen, where the mouse is the main pointer: the
  desktop version is shown.
- A finger rests on the play area or the score row: nothing happens.
- Game over happens while a direction is held: the held input does not carry over to the next
  game.
- The player presses START repeatedly right as the game ends: a tap that began before the game
  was over does not start a new game.

## Requirements *(mandatory)*

### Functional Requirements

**Touch layout**

- **FR-001**: On devices whose main pointer is a touch screen, held in portrait, the game screen
  MUST show, from top to bottom: a compact status row, the play area and the controller.
- **FR-002**: The status row MUST show score, rows and level on one line, and whether sound is
  off or on.
- **FR-003**: The controller MUST take at most 25 % of the visible screen height.
- **FR-004**: The play area MUST be as large as the remaining space allows while keeping all its
  cells square and fully visible.
- **FR-005**: The whole game screen MUST fit the visible screen without scrolling, and MUST keep
  clear of notches, rounded corners, home indicators and browser toolbars.
- **FR-006**: The desktop version's side panel, its Paus, Starta om and Ljud buttons and its key
  hints MUST NOT be shown in the touch layout.

**Controller**

- **FR-007**: The controller MUST have, in NES style: a directional pad on the left with left,
  right and down; a round A button on the right; and two small buttons labelled START and
  SELECT between them.
- **FR-008**: Left and right MUST behave like the left and right arrow keys, including delay
  and repeat while held.
- **FR-009**: Down MUST speed up the fall for as long as it is held.
- **FR-010**: A MUST rotate the block once per touch.
- **FR-011**: The controller MUST accept at least two touches at the same time.
- **FR-012**: A direction MUST follow the thumb: sliding between pad directions switches
  action without lifting, and leaving the pad releases it.
- **FR-013**: Every controller button MUST react when the thumb touches it, not when it is
  lifted, and MUST look pressed while held.
- **FR-014**: Every controller button MUST have a touch target of at least 44 × 44 points, also
  where its drawing is smaller, and targets MUST NOT overlap.
- **FR-015**: START MUST pause a running game and resume a paused one. When the game is over,
  START MUST begin a new game.
- **FR-016**: SELECT MUST toggle sound off and on.
- **FR-017**: When the game is over, the touch layout MUST show the game-over message, the final
  score and that START begins a new game, without hiding the controller.

**Splash and title screens**

- **FR-018**: On a touch screen in portrait, the splash and title screens MUST fit the visible
  screen, and the title screen's Start button MUST start a game when tapped.
- **FR-019**: The controller MUST NOT be shown on the splash or title screen.

**Page behavior**

- **FR-020**: On touch devices, touching the game MUST NOT scroll, zoom, pull-to-reload, select
  text, open a menu or leave a tap highlight.

**Sound**

- **FR-021**: On a phone, music and sound effects MUST play after the player has tapped Start,
  following the rules of features 003 and 004.

**Style and compatibility**

- **FR-022**: The controller and status row MUST use the pixel style and palette of feature 003,
  with original artwork and no third-party logos or trademarks (Constitution VI).
- **FR-023**: On devices whose main pointer is not touch, the look and behavior MUST be the same
  as before this feature.
- **FR-024**: Rules, scoring, timing and sound content from features 001–004 MUST NOT change.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: On visible screen sizes from 360 × 550 to 430 × 930 points in portrait, the whole
  game screen is visible without scrolling in 100 % of tested sizes.
- **SC-002**: At those sizes the controller takes at most 25 % and the play area at least 60 %
  of the visible height.
- **SC-003**: A button press is seen on screen within one tenth of a second.
- **SC-004**: A first-time player on a phone starts a game and moves and rotates a block within
  15 seconds of the title screen appearing, without instructions.
- **SC-005**: In 5 minutes of play on a real phone, fewer than 1 in 50 intended button presses
  are missed or trigger the wrong button.
- **SC-006**: In the same 5 minutes the page scrolls, zooms or selects text zero times.
- **SC-007**: Gameplay holds a steady frame rate on a mid-range phone, with no visible stutter.
- **SC-008**: All acceptance scenarios of features 001–004 still pass on a computer.

## Assumptions

- "Touch screen" means that the device's main pointer is touch. Phones are the target; tablets
  in portrait get the same layout.
- START doubling as "new game" after game over is the replacement for the desktop's restart
  button and R key. Restarting in the middle of a game is not possible by touch.
- The directional pad is drawn as a full cross; its up arm does nothing, since rotation is on A.
- The large "DropZone" heading is left out of the touch game screen to give the play area room.
- Zoom is blocked on the splash and title screens too, not only during play.
- Switching app keeps the existing automatic pause and resume; it does not show "PAUS".
- Target browsers are current Safari on iOS and Chrome on Android.
- Landscape layout, vibration, swipe gestures on the play area, a B button, adjustable controls,
  fullscreen, installing as an app and offline play are out of scope.
- No personal data is collected and nothing is saved between sessions.

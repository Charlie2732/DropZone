# Feature Specification: Splash Screen, Title Screen and Pause

**Feature Branch**: `004-start-screen`

**Created**: 2026-12-04

**Status**: Draft

**Input**: User description: "När sidan öppnas visas först en splash-skärm i några sekunder med texten \"DUTCH GAME STUDIOS presents\" i pixeltypsnitt. Sedan tonar titelskärmen fram med DROPZONE stort, en Start-knapp i pixelstil och längst ner \"© 2026 DUTCH GAME STUDIOS\". Spelet börjar först när man klickar på Start-knappen eller trycker Enter. Under spelet kan man pausa och fortsätta med P eller en Paus-knapp, och då visas \"PAUS\" över spelplanen."
(When the page opens, a splash screen is first shown for a few seconds with the text "DUTCH GAME STUDIOS presents" in a pixel font. Then the title screen fades in with DROPZONE in large letters, a pixel-style Start button and, at the bottom, "© 2026 DUTCH GAME STUDIOS". The game does not begin until the player clicks Start or presses Enter. During play the game can be paused and resumed with P or a pause button, and "PAUS" is then shown over the play area.)

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Title screen with Start (Priority: P1)

A player opens DropZone and gets a title screen: the game's name in large pixel letters, a
pixel-style Start button and the studio's copyright line at the bottom. Nothing falls until the
player clicks Start or presses Enter.

**Why this priority**: It gives the player control over when play begins, which is the main
change in behavior. It is useful even without the splash screen or pause.

**Independent Test**: Open the game, wait a minute on the title screen, check that no game has
started, then start once with the button and (after a reload) once with Enter.

**Acceptance Scenarios**:

1. **Given** the title screen is shown, **When** the player looks at it, **Then** it shows
   "DROPZONE" as the largest text, a pixel-style button labeled "Start" and, at the bottom,
   "© 2026 DUTCH GAME STUDIOS", all in the pixel font and the game's palette.
2. **Given** the title screen is shown, **When** the player waits or presses keys other than
   Enter and M, **Then** no game starts and nothing falls.
3. **Given** the title screen is shown, **When** the player clicks Start, **Then** a new game
   begins with an empty play area, zero score and zero rows, and the music starts.
4. **Given** the title screen is shown, **When** the player presses Enter, **Then** the game
   begins in the same way.
5. **Given** the game was started with a mouse click on Start, **When** the player then presses
   an arrow key, **Then** the falling block responds without any extra click.

---

### User Story 2 - Pause and resume (Priority: P2)

During play, the player presses P or clicks the pause button. Everything freezes and "PAUS"
appears over the play area. Pressing P or clicking the button again continues the game exactly
where it was.

**Why this priority**: Pausing is a core comfort in play, but the game is playable without it.

**Independent Test**: Start a game, pause while a block is mid-fall, wait, resume, and check
that block, stack, score and level are unchanged.

**Acceptance Scenarios**:

1. **Given** a game is running, **When** the player presses P or clicks the pause button,
   **Then** the block stops falling, the music stops and "PAUS" is shown over the play area.
2. **Given** the game is paused, **When** any amount of time passes or the player presses the
   arrow keys, **Then** the block, stack, score, row count and level do not change.
3. **Given** the game is paused, **When** the player presses P or clicks the button again,
   **Then** "PAUS" disappears, the music continues from where it stopped and the game goes on
   from the same state, with no jump in the block's position.
4. **Given** the game is paused, **When** the player restarts (R or the restart button),
   **Then** a new, running game begins and "PAUS" disappears.
5. **Given** the game is over, **When** the player presses P or clicks the pause button,
   **Then** nothing happens.
6. **Given** the player paused with the mouse, **When** they then press P or, after resuming,
   arrow keys, **Then** the game responds (the button does not steal keyboard control).

---

### User Story 3 - Studio splash screen (Priority: P3)

When the page opens, the player first sees "DUTCH GAME STUDIOS presents" in the pixel font for
a few seconds. The title screen then fades in.

**Why this priority**: It is presentation and studio identity; it adds nothing to play and
depends on the title screen from P1.

**Independent Test**: Open or reload the page and watch the sequence from splash to title
screen without touching anything.

**Acceptance Scenarios**:

1. **Given** the player opens the page, **When** the game appears, **Then** the first screen
   shows "DUTCH GAME STUDIOS presents" in the pixel font, and no play area or buttons.
2. **Given** the splash screen is shown, **When** about 3 seconds have passed, **Then** the
   title screen fades in on its own over about 1 second.
3. **Given** the splash screen is shown or the title screen is still fading in, **When** the
   player presses Enter or clicks, **Then** no game starts.

---

### Edge Cases

- Enter is held down, or was pressed during the splash and is still held when the title screen
  is ready: the repeated key does not start a game; a new press is needed.
- Enter is pressed during play or pause: it does not restart, pause or resume the game, also
  if the pause or restart button was the last thing clicked.
- The browser tab is hidden during play: the game pauses and resumes on return as before
  (features 001–003), without showing "PAUS".
- The browser tab is hidden while the player has paused: the game is still paused, with "PAUS"
  shown and no music, when the player returns.
- An arrow key is held when the game is paused: the block does not keep moving after resume
  unless the key is pressed again.
- P is held down: the game toggles only once.
- M is pressed on the splash, title or pause screen: the sound setting toggles and applies when
  sound is next played; unmuting while paused does not make the music play.
- The game ends: the existing game-over message and restart behavior apply; restart begins a
  new game directly, without the splash or title screen.
- The page is reloaded: the splash screen is shown again.
- The window is small: the splash text and title screen remain fully visible and readable.

## Requirements *(mandatory)*

### Functional Requirements

**Splash screen**

- **FR-001**: When the page opens, the game MUST first show a splash screen with the text
  "DUTCH GAME STUDIOS presents" in the pixel font.
- **FR-002**: The splash screen MUST be shown for 3 seconds and then give way to the title
  screen without any action from the player.
- **FR-003**: The title screen MUST fade in over about 1 second.

**Title screen**

- **FR-004**: The title screen MUST show "DROPZONE" as its largest text, a pixel-style Start
  button and, at the bottom of the screen, "© 2026 DUTCH GAME STUDIOS".
- **FR-005**: A game MUST begin only when the player clicks the Start button or presses Enter
  on the fully shown title screen. Until then no block appears or falls.
- **FR-006**: Starting MUST give a new game (empty play area, zero score and rows, starting
  level) that immediately accepts keyboard input.

**Pause**

- **FR-007**: While a game is running, the P key and a pause button on the game screen MUST
  pause it; the same key or button MUST resume it.
- **FR-008**: While paused, "PAUS" MUST be shown in the pixel font over the play area, clearly
  readable against any stack.
- **FR-009**: While paused, the game state (falling block, stack, score, rows, level and
  timing) MUST NOT change, and movement and rotation input MUST be ignored.
- **FR-010**: Resuming MUST continue from the same state; time spent paused MUST NOT count.
- **FR-011**: The pause button MUST show whether pressing it will pause or resume, and using it
  with the mouse MUST NOT stop the game from receiving keys afterwards.
- **FR-012**: Restart MUST work while paused and MUST give a running, unpaused game. Pausing
  MUST have no effect when the game is over.
- **FR-013**: The on-screen key hints MUST include P for pause.

**Sound**

- **FR-014**: The splash and title screens MUST be silent. The music MUST start when the game
  is started (this replaces "first interaction" in feature 003's FR-012).
- **FR-015**: Pausing MUST stop the music and resuming MUST continue it from where it stopped.
- **FR-016**: The M key MUST toggle sound on every screen.

**Style and compatibility**

- **FR-017**: The splash screen, title screen, new buttons and pause text MUST follow the pixel
  style and palette of feature 003, including sharp pixels at any window size or zoom.
- **FR-018**: Apart from what is stated above, rules, controls, scoring, timing, sound and the
  tab-hidden pause from features 001–003 MUST NOT change.

### Key Entities

- **Screen**: Which view the player is on: splash, title or game; moves only forward in that
  order until the page is reloaded.
- **Game State**: Running, paused by the player, or game over (the existing tab-hidden pause is
  kept alongside).

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: The title screen is ready for input within 5 seconds of the splash screen first
  appearing.
- **SC-002**: In 20 page loads left untouched for 60 seconds, a game starts in none of them.
- **SC-003**: 9 out of 10 first-time players start a game within 5 seconds of the title screen
  appearing, without instructions.
- **SC-004**: Pausing and resuming take effect within one tenth of a second.
- **SC-005**: After a pause of any length, 100% of the game state matches the state at the
  moment of pausing.
- **SC-006**: Gameplay keeps the same steady frame rate and input response as before this
  feature.

## Assumptions

- "A few seconds" means 3 seconds. The splash cannot be skipped; skipping is out of scope.
- The splash text may be broken into several lines to fit; the wording and capitals are as
  given.
- "DUTCH GAME STUDIOS" is the project owner's own studio name and is theirs to use
  (Constitution VI).
- The copyright year is the fixed text "2026".
- The new buttons are labeled "Start", "Paus" and, while paused, "Fortsätt", in Swedish like the
  rest of the game.
- The title screen has no sound button, menu or settings; M covers sound there.
- There is no way back to the title screen during or after a game other than reloading.
- Title music, splash sounds, high scores and automatically turning the tab-hidden pause into a
  "PAUS" pause are out of scope.
- No personal data is collected and nothing is saved between sessions.

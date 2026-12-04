# Feature Specification: Fullscreen and Centered Heading

**Feature Branch**: `008-fullscreen`

**Created**: 2026-12-04

**Status**: Draft

**Input**: User description: "Två ändringar: 1) Rubriken DROPZONE ska stå centrerad ovanför spelplanen, inte över hela layouten. 2) Lägg till en fullskärmsknapp i pixelstil, på dator och i mobilen. I fullskärm döljs webbläsarens adressfält och spelplanen blir så stor som skärmen tillåter. Tangenten F slår på och av fullskärm på datorn, och Esc eller knappen igen lämnar fullskärm. På iPhone ska spelet gå att lägga till på hemskärmen och då öppnas i helskärm."
(Two changes: 1) The DROPZONE heading is to be centered above the play area, not above the whole layout. 2) Add a pixel-style fullscreen button, on computers and on phones. In fullscreen the browser's address bar is hidden and the play area becomes as large as the screen allows. The F key turns fullscreen on and off on a computer, and Esc or the button again leaves fullscreen. On iPhone it must be possible to add the game to the home screen, and it then opens without browser bars.)

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Play in fullscreen (Priority: P1)

A player presses the fullscreen button, or F on a computer. The browser's address bar and
toolbars disappear and the game grows to use the screen, with the play area as large as it can
be. The player leaves fullscreen again with the button, F or Esc.

**Why this priority**: It is the main request: a bigger play area without browser clutter.

**Independent Test**: On a computer and on an Android phone, enter fullscreen during a game,
play a few blocks and leave again.

**Acceptance Scenarios**:

1. **Given** the game is shown in a browser window, **When** the player clicks or taps the
   fullscreen button, **Then** the game fills the whole screen without address bar or toolbars.
2. **Given** the same on a computer, **When** the player presses F, **Then** the same happens.
3. **Given** fullscreen is on, **When** the player presses the button again, presses F, or uses
   the browser's own way out (Esc, or the system back gesture on a phone), **Then** the game
   returns to the browser window.
4. **Given** fullscreen has just been entered or left, in any way, **When** the player looks at
   the button, **Then** it shows what pressing it will now do.
5. **Given** a game is running, **When** fullscreen is entered or left, **Then** the game goes
   on from the same state: blocks, score, pause and sound setting are unchanged.
6. **Given** fullscreen is on, **When** the game screen is shown, **Then** the play area is as
   large as the screen allows with square cells, and nothing needs scrolling.
7. **Given** the player has clicked the fullscreen button, **When** they then use the game
   keys, **Then** the keys work without clicking the game first.

---

### User Story 2 - A heading that belongs to the play area (Priority: P2)

On a computer the DROPZONE heading stands centered over the play area, instead of over the play
area and side panel together.

**Why this priority**: A visible but small layout fix, independent of fullscreen.

**Independent Test**: Start a game on a computer at several window sizes and compare the middle
of the heading with the middle of the play area.

**Acceptance Scenarios**:

1. **Given** the game screen on a computer, **When** it is shown in a window or in fullscreen,
   **Then** the middle of the heading is in line with the middle of the play area, and the
   heading is above it.
2. **Given** the window is resized, **When** the layout adjusts, **Then** the heading stays
   centered over the play area.

---

### User Story 3 - The game on the iPhone home screen (Priority: P3)

An iPhone player uses Safari's "Add to Home Screen". DropZone gets its own icon and name there,
and opening it starts the game without Safari's address bar and toolbars.

**Why this priority**: It is the only way to get rid of the browser bars on an iPhone, but it
serves one platform and takes a step from the player.

**Independent Test**: On an iPhone, add the game to the home screen, open it from the icon and
play a game.

**Acceptance Scenarios**:

1. **Given** the game is open in Safari on an iPhone, **When** the player adds it to the home
   screen, **Then** it gets an original DropZone icon and the name "DropZone".
2. **Given** that icon, **When** the player opens it, **Then** the game starts without address
   bar or toolbars, and plays with touch and sound as in feature 005.
3. **Given** the game runs from the home screen, **When** it is shown, **Then** no text, play
   area cell or button is hidden by the notch, status bar, rounded corners or home indicator.
4. **Given** the game runs from the home screen, **When** the player looks for the fullscreen
   button, **Then** it is not shown, since there is nothing more to hide.
5. **Given** the game is open in Safari on an iPhone, **When** the player taps the fullscreen
   button, **Then** a panel explains how to add the game to the home screen, and a running game
   is paused.
6. **Given** that panel, **When** the player closes it, **Then** the previous screen is shown
   again, and a game that was running before the panel opened goes on.

---

### Edge Cases

- The browser or device cannot make a page fullscreen (other than Safari on iPhone): no button
  is shown, F does nothing and no error appears.
- The browser refuses a request to enter fullscreen: the game stays as it was and the button
  still shows "enter fullscreen".
- Fullscreen ends without the player using the game's button (Esc, back gesture, switching
  app): the button and layout follow.
- F is held down so that it repeats: fullscreen toggles once.
- F is pressed together with Ctrl, Alt or the system key (such as the browser's search): the
  browser handles it and fullscreen does not change.
- Esc outside fullscreen: nothing happens.
- A direction is held while fullscreen is entered or left: no block is left moving by itself.
- An older home screen copy is opened after a new version of the game is published: it shows the
  new version, not a mix of old and new files.

## Requirements *(mandatory)*

### Functional Requirements

**Heading**

- **FR-001**: On the desktop game screen, the DROPZONE heading MUST be horizontally centered
  over the play area (frame included), not over the whole layout.
- **FR-002**: The phone layout, which has no game screen heading, and the title screen's logo
  MUST stay as they are.

**Fullscreen**

- **FR-003**: A fullscreen button MUST be available on the title screen and the game screen,
  both on computers and in the phone layout, wherever the browser can make a page fullscreen,
  and in Safari on iPhone as described in FR-012. Elsewhere it MUST NOT be shown.
- **FR-004**: Pressing the button MUST toggle fullscreen, and its icon and accessible name MUST
  show whether pressing it will enter or leave fullscreen.
- **FR-005**: On a computer, F MUST toggle fullscreen on every screen. Held repeats and
  combinations with Ctrl, Alt or the system key MUST be ignored.
- **FR-006**: Esc and other ways of leaving fullscreen that the browser or device provides MUST
  work, and the button and layout MUST follow.
- **FR-007**: In fullscreen the browser's address bar and toolbars MUST be hidden.
- **FR-008**: In fullscreen on a computer the layout MUST stay the same as in the window
  (heading, play area, side panel with its buttons and key hints), scaled up as a whole. The
  play area MUST be as large as that layout allows on the screen, with square, fully visible
  cells.
- **FR-009**: Entering or leaving fullscreen MUST NOT change the game state, pause state or
  sound setting, and MUST leave the keys working.
- **FR-010**: The desktop key hints MUST include F for fullscreen, wherever key hints are shown.
- **FR-011**: In the phone layout the button MUST have a touch target of at least 44 × 44
  points that overlaps no other target, MUST NOT make the controller taller, and MUST NOT
  push anything off the screen.
- **FR-012**: In Safari on iPhone, which cannot make a page fullscreen, the button MUST still
  be shown. Pressing it MUST open a short panel in pixel style that tells how to add the game
  to the home screen (Share, then "Add to Home Screen"). The panel MUST be closable, and MUST
  pause a running game while it is open.

**iPhone home screen**

- **FR-013**: The game MUST be possible to add to the iPhone home screen with its own icon and
  the name "DropZone".
- **FR-014**: Opened from the home screen, the game MUST start without address bar or toolbars,
  keeping clear of the status bar, notch, rounded corners and home indicator.
- **FR-015**: Opened from the home screen, the fullscreen button MUST NOT be shown.

**Style and compatibility**

- **FR-016**: The button and icon MUST be original pixel art in the palette of feature 003
  (Constitution VI).
- **FR-017**: Apart from what this feature states, look, rules, controls and sound from features
  001–007 MUST NOT change.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: At every tested desktop window size, the middle of the heading is within 2 pixels
  of the middle of the play area.
- **SC-002**: A player enters fullscreen with one click, tap or key press, and leaves it the
  same way.
- **SC-003**: The new layout is in place within 1 second of entering or leaving fullscreen.
- **SC-004**: On a 1920 × 1080 screen, the play area is larger in fullscreen than in a browser
  window on the same screen with its bars visible.
- **SC-005**: In 20 switches in and out of fullscreen during a game, the game state is lost or
  changed zero times.
- **SC-006**: An iPhone player who has added the game to the home screen sees no browser bars
  in 100 % of launches from the icon.

## Assumptions

- This feature replaces feature 005's exclusion of fullscreen and installing as an app.
- Fullscreen is never entered without the player asking, and the choice is not saved between
  visits.
- The splash screen has no button; F works there on a computer.
- Fullscreen is targeted at current desktop Chromium, Firefox and Safari, and Chrome on Android.
- Adding to the home screen is verified on iPhone. Other devices may offer it too, but that is
  not a goal.
- Offline play from the home screen is out of scope: the game needs the same connection as in
  the browser.
- The home screen instructions appear only when the player presses the button; the game never
  prompts on its own.
- A game the player had paused before opening the instructions stays paused after closing them.
- In fullscreen on a computer, "as large as the screen allows" means within the unchanged layout
  (owner's choice, 2026-12-04).
- Landscape layout on phones remains out of scope.
- No personal data is collected and nothing is saved between sessions.

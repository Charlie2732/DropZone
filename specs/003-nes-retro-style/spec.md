# Feature Specification: NES-Style Retro Look and Sound

**Feature Branch**: `003-nes-retro-style`

**Created**: 2026-12-04

**Status**: Draft

**Input**: User description: "Ge DropZone retrokänsla i NES-stil. Design: pixeltypsnitt, block med pixelkanter och skuggor, en begränsad egen färgpalett i 8-bitarsstil, tydligare rutnät på spelplanen och en ram runt spelplanen i pixelstil. Musik: egen bakgrundsmusik i NES-stil med snabbt tempo i moll, två fyrkantsvågor för melodi, triangelvåg för bas och brus som trummor, inspirerad av känslan i actionspel som Mega Man 2 men med en helt egen melodi som inte liknar någon känd spellåt. Musiken loopar, och det finns en knapp och en tangent för att stänga av ljudet. Korta ljudeffekter när ett block landar och när rader försvinner."
(Give DropZone a retro feel in the style of 8-bit home consoles. Design: pixel font, blocks
with pixel edges and shadows, a limited, original 8-bit-style color palette, a clearer grid on
the play area and a pixel-style frame around the play area. Music: original background music in
8-bit console style with a fast tempo in a minor key, two square waves for the melody, a
triangle wave for the bass and noise as drums, inspired by the energetic feel of 8-bit action
games but with a completely original melody that does not resemble any known game tune. The
music loops, and there is a button and a key to turn the sound off. Short sound effects when a
block lands and when rows disappear.)

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Retro pixel look (Priority: P1)

A player opens DropZone and immediately sees an 8-bit-era game: all text (score, rows, level,
game-over message, buttons) is in a blocky pixel font, every block cell is drawn with crisp
pixel edges, a lighter highlight and a darker shadow so it looks raised, the play area has a
clearly visible grid, and a chunky pixel-style frame surrounds the play area. Every color on
screen comes from one small, fixed palette.

**Why this priority**: The look is visible in every second of play and works without sound
(many players play muted). It delivers the retro feel on its own.

**Independent Test**: Open the game with sound off, play until a few blocks have landed and a
row has cleared, then let the game end; check every screen element against the visual
requirements (font, block style, grid, frame, palette).

**Acceptance Scenarios**:

1. **Given** the game is open, **When** the player looks at any text on the game screen,
   **Then** it is shown in a pixel font with hard, unsmoothed edges.
2. **Given** a block is falling or has landed, **When** the player looks at one of its cells,
   **Then** the cell shows a lighter edge on two sides and a darker shadow edge on the other
   two, in the shape's color family, with hard pixel edges and no blur or gradient.
3. **Given** the play area is empty or partly filled, **When** the player looks at it, **Then**
   every empty cell's boundaries are visible as a grid, yet the grid is clearly fainter than
   the blocks.
4. **Given** the game is open, **When** the player looks at the play area, **Then** it is
   surrounded on all sides by a frame drawn in a pixel style (stepped edges or tiled bricks,
   not a smooth line).
5. **Given** any moment of play, **When** all colors on screen are counted, **Then** each one
   belongs to the game's fixed palette.
6. **Given** the browser window is resized or zoomed, **When** the game is redrawn, **Then**
   pixels stay sharp and square (no blurry scaling).

---

### User Story 2 - Looping 8-bit background music (Priority: P2)

Once the player starts interacting with the game, original background music in an 8-bit
console style plays: fast and driving, in a minor key, with two square-wave voices on melody
and harmony, a triangle-wave bass line and noise-based drums. When the piece ends it loops
back seamlessly.

**Why this priority**: Music gives the strongest emotional retro feel, but the game is fully
playable without it.

**Independent Test**: Start a game, listen for at least two full loops, and check the voices,
tempo, key, seamless loop and the pause/game-over behavior.

**Acceptance Scenarios**:

1. **Given** the game page has just opened and the player has not interacted with it,
   **When** the page loads, **Then** no sound plays and nothing breaks (browsers do not allow
   sound before interaction).
2. **Given** sound is on, **When** the player presses a game key or clicks in the game for the
   first time, **Then** the background music starts within half a second.
3. **Given** the music is playing, **When** the player listens, **Then** they hear four
   distinct voices: two square-wave tones for melody/harmony, a triangle-wave bass and
   noise-based percussion, with a fast tempo and a minor-key mood.
4. **Given** the music reaches the end of the piece, **When** it loops, **Then** it restarts
   from the beginning with no audible gap, click or tempo hiccup.
5. **Given** the music is playing, **When** the browser tab is hidden, **Then** the music
   pauses, and **When** the player returns, **Then** it resumes together with the game.
6. **Given** the music is playing, **When** the game ends, **Then** the music stops; **When**
   the player restarts, **Then** the music starts again from the beginning.

---

### User Story 3 - Mute button and key (Priority: P3)

The player can turn all sound (music and effects) off and back on with an on-screen button or
a single keyboard key. The button shows whether sound is currently on or off.

**Why this priority**: Required as soon as there is sound; players must be able to silence it
instantly, e.g. in an office or shared room.

**Independent Test**: With music playing, press the mute key, check silence and the button's
state; press it again and check that sound returns; repeat with the button.

**Acceptance Scenarios**:

1. **Given** sound is on, **When** the player presses the mute key (M) or clicks the sound
   button, **Then** music and effects go silent within a tenth of a second and the button
   shows the "sound off" state.
2. **Given** sound is off, **When** the player presses M or clicks the button again, **Then**
   sound comes back (music continues playing in time with the game) and the button shows
   the "sound on" state.
3. **Given** sound is off, **When** a block lands or rows clear, **Then** no sound effect is
   heard.
4. **Given** the game is over, **When** the player presses M or clicks the button, **Then**
   the sound setting still toggles and the change applies to the next game.
5. **Given** the player clicks the sound button with the mouse, **When** they then press arrow
   keys, **Then** the game still responds to the arrow keys (the button does not steal
   keyboard control).

---

### User Story 4 - Landing and row-clear sound effects (Priority: P4)

Short 8-bit-style sound effects play when a block lands and when rows disappear, layered on
top of the music.

**Why this priority**: Effects add feedback and polish but rely on the sound system from P2 and
the mute control from P3.

**Independent Test**: With sound on, drop blocks that land without clearing, then clear one
and several rows, and check which sounds play and how long they last.

**Acceptance Scenarios**:

1. **Given** sound is on, **When** a block locks without clearing a row, **Then** a short
   landing sound plays.
2. **Given** sound is on, **When** a block locks and clears one or more rows, **Then** a
   distinct row-clear sound plays, clearly different from the landing sound.
3. **Given** a sound effect plays, **When** the music is also playing, **Then** both are heard
   and the music keeps its tempo.
4. **Given** blocks land in quick succession (e.g. holding the down arrow), **When** each one
   lands, **Then** each landing gives its own sound without effects piling up into noise or
   lagging behind the game.

---

### Edge Cases

- The browser blocks or does not support audio: the game runs normally and silently, with no
  error shown to the player; the sound button still toggles its displayed state.
- The player mutes before any interaction: the music still starts silently on the first
  interaction, and can be heard from wherever it has reached when sound is turned back on (as
  in US3-2).
- The mute key is pressed while a key such as an arrow is held: the held key keeps working.
- The mute key and the sound button are used alternately: they always control the same
  setting and stay in sync.
- Several rows clear at once: one row-clear sound plays (not one per row).
- The window is very small: the pixel font and frame stay readable and the grid stays visible;
  layout follows feature 002's existing screen layout.
- The player reloads the page: sound starts in the default "on" state (the setting is not
  saved between sessions).

## Requirements *(mandatory)*

### Functional Requirements

**Visual style**

- **FR-001**: All text in the game (score, rows, level, game-over message, button labels) MUST
  be drawn in a pixel font with hard edges and no smoothing.
- **FR-002**: Every block cell (falling and landed) MUST be drawn with hard pixel edges, a
  lighter highlight on its top and left edges and a darker shadow on its bottom and right
  edges, using colors from the palette that belong with the shape's base color.
- **FR-003**: The game MUST use one fixed, original color palette of at most 16 colors in an
  8-bit style (flat, saturated colors), and every color shown on the game screen MUST come
  from that palette.
- **FR-004**: The seven shape colors MUST still be easy to tell apart from each other and from
  the empty play area (as FR-003 in feature 002) when drawn from the limited palette.
- **FR-005**: The play area MUST show a grid in which every cell boundary is visible, with
  clearly lower contrast than the blocks so it never makes blocks harder to read.
- **FR-006**: A frame drawn in a pixel style MUST surround the play area on all four sides.
- **FR-007**: The game MUST be drawn so that pixels stay sharp and square at any supported
  window size or browser zoom (no blurry upscaling).

**Music**

- **FR-008**: The game MUST play an original background music piece made of exactly four
  voices: two square-wave voices for melody and harmony, one triangle-wave voice for bass and
  one noise voice for percussion.
- **FR-009**: The piece MUST be in a minor key and have a fast tempo of at least 150 beats per
  minute.
- **FR-010**: The piece MUST be at least 30 seconds long before it repeats, and MUST loop
  seamlessly without gaps, clicks or tempo changes at the loop point.
- **FR-011**: The melody MUST be composed for DropZone and MUST NOT copy or closely resemble
  the melody of any existing game or other known piece of music (Constitution VI). Its origin
  MUST be documented in the project's asset/credits record.
- **FR-012**: Music MUST start on the player's first interaction with the game (key press or
  click) when sound is on, pause while the game is paused (tab hidden), stop at game over and
  start again from the beginning on restart.

**Sound effects**

- **FR-013**: When a block locks without clearing rows, a short landing sound (no longer than
  0.3 seconds) MUST play.
- **FR-014**: When a block locks and clears one or more rows, a single row-clear sound (no
  longer than 1 second), clearly different from the landing sound, MUST play instead of the
  landing sound.
- **FR-015**: Sound effects MUST use the same 8-bit-style sound character as the music and
  MUST play on top of the music without interrupting or delaying it.

**Sound control**

- **FR-016**: The game MUST show a sound button that turns all sound (music and effects) off
  and on, and whose look clearly shows the current state.
- **FR-017**: Pressing the M key MUST toggle sound in the same way as the button; both MUST
  always control and show the same setting.
- **FR-018**: Toggling sound MUST take effect within a tenth of a second and MUST NOT pause,
  restart or otherwise change the game.
- **FR-019**: Sound MUST be on by default when the game opens; the setting is not saved
  between sessions.
- **FR-020**: Using the sound button with the mouse MUST NOT stop the game from receiving
  arrow keys and the restart key afterwards.

**Platform and content**

- **FR-021**: If sound cannot be played in the browser, the game MUST still be fully playable
  and show no error.
- **FR-022**: Game rules, controls, scoring and timing from features 001 and 002 MUST NOT
  change; this feature only changes look and sound.
- **FR-023**: The pixel font, palette, frame, music and sound effects MUST be original to
  DropZone or come from a source whose license permits this use, with origin and license
  recorded in the repository; nothing may copy the look, music or sounds of an existing game
  (Constitution VI).
- **FR-024**: The game MUST still start without installation, sign-in or account, and MUST
  NOT need any plugin to play sound (Constitution V).

### Key Entities

- **Palette**: The fixed set of at most 16 colors that every on-screen element uses; each
  shape has a base color plus highlight and shadow colors drawn from it.
- **Music Track**: The original looping piece; has a tempo, a minor key, a length and four
  voices (two square, one triangle, one noise).
- **Sound Effect**: A short sound tied to a game event (block landed, rows cleared).
- **Sound Setting**: Whether sound is on or off for the current session; shared by the button
  and the M key.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: 9 out of 10 test players, shown the game without being told about it, describe
  its look or sound as "retro", "8-bit", "pixel" or similar.
- **SC-002**: A count of distinct colors in screenshots of the game (playing, row clearing and
  game over) finds no more than 16 colors.
- **SC-003**: In a listening test, none of at least 5 listeners familiar with classic 8-bit
  games identify the background music as an existing game tune or say it closely resembles
  one.
- **SC-004**: The background music loops at least 10 times in a row without an audible gap,
  click or tempo change.
- **SC-005**: 9 out of 10 test players find and use the sound control (button or M key)
  within 10 seconds of being asked to turn the sound off.
- **SC-006**: Sound effects are heard within one tenth of a second of the block landing or
  the rows disappearing on a mid-range laptop.
- **SC-007**: Gameplay keeps the same steady frame rate and input response as before this
  feature (feature 002's SC-002) while music and effects play.
- **SC-008**: All existing automated tests from features 001 and 002 still pass unchanged.

## Assumptions

- "NES style" and the input's reference to a well-known 8-bit action game describe a general era and mood (8-bit console look, four
  classic sound-chip voices, energetic minor-key action music) only; DropZone does not copy
  the name, look, palette, music or sounds of any specific console game (Constitution VI).
- The sound is generated so that it sounds like an 8-bit sound chip; exact emulation of a
  specific console's hardware limits is not required.
- The M key is the mute key; it is not used for anything else in the game.
- The mute control covers all sound (music and effects); separate volume or music/effects
  sliders are out of scope.
- Sound starts "on" by default but the music only begins after the player's first
  interaction, because browsers block sound before that.
- Music stops at game over; a separate game-over jingle, a title screen, level-up sounds,
  sounds for moving/rotating and multiple music tracks are out of scope.
- The palette size limit (16) is a guideline in the spirit of 8-bit consoles, not an exact
  copy of any console's palette; the exact colors are chosen during planning.
- The exact pixel font, frame style and grid contrast are visual choices made during
  planning within FR-001 to FR-007.
- The existing screen layout (play area, score/rows/level display, restart button) from
  feature 002 is kept; the sound button is added to it.
- No personal data is collected; the sound setting lives only for the current session.

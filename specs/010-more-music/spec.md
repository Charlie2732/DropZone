# Feature Specification: More Music

**Feature Branch**: `010-more-music`

**Created**: 2026-12-05

**Status**: Draft

**Input**: User description: "Mer musik: två nya egna låtar i samma 8-bitarsstil som \"DropZone Theme\", var och en lite snabbare och mer intensiv än den förra. Spelet börjar med dagens låt, byter till den andra på nivå 3 och den tredje på nivå 5, och fortsätter sedan att byta vartannat nivåsteg i samma ordning. En ny omgång börjar alltid med första låten. Ljud av/på och paus fungerar som förut, både på dator och i mobilen."
(More music: two new original songs in the same 8-bit style as "DropZone Theme", each a little faster and more intense than the one before. The game starts with today's song, changes to the second at level 3 and the third at level 5, and then keeps changing every second level in the same order. A new game always starts with the first song. Sound on/off and pause work as before, on computers and phones.)

## User Scenarios & Testing *(mandatory)*

### User Story 1 - A new song as a reward (Priority: P1)

A player who reaches level 3 hears the music change to a new, faster song.

**Why this priority**: It is the point of the feature: more music, and a sense of getting
further. One new song already delivers it.

**Independent Test**: Play until level 3 and hear the second song begin.

**Acceptance Scenarios**:

1. **Given** a new game, **When** it starts, **Then** "DropZone Theme" plays, as today.
2. **Given** a game on level 2, **When** the rows cleared take it to level 3, **Then** the
   first song stops and the second song starts from its beginning.
3. **Given** the second song is playing, **When** the level goes from 3 to 4, **Then** the song
   goes on without a break.

---

### User Story 2 - Three songs that keep coming back (Priority: P2)

At level 5 a third, most intense song begins. From level 7 the three songs come round again in
the same order, two levels each.

**Why this priority**: Gives long games variety; the change itself works with two songs.

**Independent Test**: Play, or set up a game, at levels 5 and 7 and hear the third and then
the first song begin.

**Acceptance Scenarios**:

1. **Given** a game on level 4, **When** it reaches level 5, **Then** the third song starts.
2. **Given** a game on level 6, **When** it reaches level 7, **Then** the first song starts
   again.
3. **Given** any level, **When** the player listens, **Then** levels 1–2 have the first song,
   3–4 the second, 5–6 the third, 7–8 the first, and so on.

---

### User Story 3 - Pause, sound and new games as before (Priority: P3)

Whatever song is playing, pause stops it and resume continues it, sound off silences it, and a
new game begins with the first song.

**Why this priority**: Keeps today's behavior true with more than one song.

**Independent Test**: On level 3 or higher, pause and resume, toggle sound and start a new
game.

**Acceptance Scenarios**:

1. **Given** the second or third song is playing, **When** the player pauses and resumes,
   **Then** that song continues from where it stopped.
2. **Given** sound is off, **When** the level passes a change, **Then** nothing is heard, and
   when sound is turned on the song of the current level is playing.
3. **Given** a game on level 5, **When** the player starts a new game, **Then** the first song
   starts from its beginning.
4. **Given** the game ends, **When** the game-over message shows, **Then** the music stops.

---

### Edge Cases

- The level changes with the same block that ends the game: the music stops; no new song
  starts.
- The new song is not yet ready when its level is reached (a slow device): the current song
  goes on, and the new one starts as soon as it is ready. The game never waits.
- The level changes while rows are still blinking: the song changes with the level, and the
  row-clear sound is still heard.
- The player pauses before a late song becomes ready: it starts silent in pause and is heard on
  resume.
- Sound is not available in the browser: the game is fully playable, as before.

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: The game MUST have three songs: "DropZone Theme", unchanged, and two new ones.
- **FR-002**: The new songs MUST use the same kinds of voices and 8-bit sound character as the
  first, be in a minor key, last at least 30 seconds and loop without an audible gap.
- **FR-003**: The second song MUST be faster than the first, and the third faster than the
  second.
- **FR-004**: The new songs MUST be composed for DropZone and MUST NOT copy or closely resemble
  any existing tune (Constitution VI). Their origin MUST be recorded in the credits.
- **FR-005**: The song MUST follow the level: two levels per song, in the order first, second,
  third, repeating.
- **FR-006**: A change of song MUST happen when the level changes, and the new song MUST start
  from its beginning.
- **FR-007**: A level change that keeps the same song MUST NOT interrupt it.
- **FR-008**: A new game MUST start with the first song.
- **FR-009**: Pause, resume, sound off and on, and game over MUST work as in features 003 and
  004 for every song.
- **FR-010**: Preparing the songs MUST NOT noticeably delay the start of the game or disturb
  play.
- **FR-011**: Nothing visible, no rules, scoring, timing or sound effects MUST change.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: A change of song is heard within half a second of the level changing, once the
  song is ready.
- **SC-002**: The first game's music starts as quickly as today.
- **SC-003**: No visible stutter while songs are prepared or changed on a mid-range phone.
- **SC-004**: The game's download grows by less than 10 KB.
- **SC-005**: The owner has listened to both new songs and accepted them.

## Assumptions

- The owner chose two new songs, a change by level and the same style with rising intensity
  (2026-12-05).
- The change is immediate, without fading.
- There is no way to choose a song and nothing about music is saved.
- Tempo, melody and mood of the new songs are proposed during implementation and adjusted
  after the owner has listened.

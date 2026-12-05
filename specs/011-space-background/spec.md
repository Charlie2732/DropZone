# Feature Specification: Space Background

**Feature Branch**: `011-space-background`

**Created**: 2026-12-05

**Status**: Draft

**Input**: The owner asked for nicer graphics, chose a new background and new colors at each change of level, saw three sketches and chose B, "space".

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Playing in space (Priority: P1)

Behind the game there is a starry sky with a ringed planet and a small moon, in the game's pixel style.

**Independent Test**: Open the game on a computer and a phone and look.

**Acceptance Scenarios**:

1. **Given** any screen, **When** it is shown, **Then** stars, haze and planet are behind its contents.
2. **Given** a computer, **When** blocks fall, **Then** the play area looks as before.
4. **Given** a touch screen, **Then** there are stars, also inside the play area, and no planet or moon.
3. **Given** a few seconds, **When** the player watches, **Then** some stars twinkle, unless the device asks for reduced motion.

### User Story 2 - Colors follow the music (Priority: P2)

When the song changes, the sky, the planet, the moon and the frame of the play area change color.

**Acceptance Scenarios**:

1. **Given** levels 1–2, **Then** the colors are blue; 3–4 violet; 5–6 red; then the same again.
2. **Given** a new game or the title screen, **Then** the colors are blue.

### Edge Cases

- In fullscreen on a phone the play area covers nearly everything; the stars inside it remain.
- Text over the background stays readable.

## Requirements *(mandatory)*

- **FR-001**: Every screen MUST have the space background.
- **FR-002**: All art MUST be original, pixel style and only in the palette's colors; its origin is recorded in the credits.
- **FR-003**: The color theme MUST change exactly when the song changes.
- **FR-004**: Twinkling MUST stop when reduced motion is asked for.
- **FR-005**: Layout, rules, controls and sound MUST NOT change.

## Success Criteria *(mandatory)*

- **SC-001**: The download grows by less than 20 KB compressed.
- **SC-002**: No visible stutter on a mid-range phone.
- **SC-003**: The owner has seen all three themes and accepted them.

## Assumptions

- The title and splash screens use the first theme.
- After seeing it on a phone the owner chose stars without planet on touch screens (2026-12-05).

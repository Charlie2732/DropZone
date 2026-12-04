# Research: Touch Gestures on Phones

## R1 — Where the fingers are read

- **Decision**: One unseen element over the whole game screen, `display: none` except under
  `(pointer: coarse) and (orientation: portrait)`. Buttons lie above it. It uses Blazor pointer
  events and `ClientX`/`ClientY`, and `pointerdown` prevents the default so the game container
  keeps the focus (005 R1).
- **Rationale**: CSS already decides the phone layout (005 R2). A touch pointer stays captured
  by the element it started on, so moves keep arriving. On a computer the element does not
  exist for the pointer, so desktop behavior cannot change.
- **Alternatives**: Handlers on the game container (would react to desktop touch screens and
  to button presses). Reading gestures in JavaScript (rules outside tests).

## R2 — Reading gestures

- **Decision**: `GestureController` in Core. The page passes pointer id, position and the time
  from its own clock.
- **Rationale**: Testable without a browser. Blazor's pointer events carry no time stamp; the
  delay between event and handler is small in WebAssembly.
- **No swipe**: an instant drop by a quick swipe was built and then removed after the owner's
  phone test (2026-12-04).
- **Sideways**: the controller keeps an anchor and takes one step for each cell width from it.
  A refused step moves the anchor to the finger, so turning back answers at once.

## R3 — Cell width and phone layout

- **Decision**: `touch.js` gains `readScreen()` (phone layout, play area cell width in points),
  `guideSeen()` and `rememberGuide()`. The page reads the screen when a game starts and at each
  new touch. Until the first answer a cell counts as 24 points.
- **Rationale**: Blazor cannot measure an element or evaluate a media query by itself. Reading
  at each touch follows rotation, fullscreen and toolbar changes without observers.
- **Alternatives**: A fixed distance per column (does not match the finger on all phones).
- **Storage**: `localStorage` key `dropzone.gestures-seen`. Failures are swallowed; the
  wrapper also remembers for the visit.

## R4 — Removed

It described the sound of the instant drop.

## R5 — Layout without the controller

- **Decision**: Cell = largest that fits 13 columns wide and 23 rows high in the visible height
  less the status row, gaps and both safe areas, in whole art pixels (005 R4). The bottom safe
  area becomes padding.
- **Expected**: 360 × 550 goes from 16 to 20 points. Phones limited by width keep their cell.

## R6 — Pause button

- **Decision**: A third button in the status row, styled and sized as the sound and fullscreen
  buttons (008 R5), before them. Its pixel icon shows two bars, or a triangle while paused.
- It is only displayed in the phone layout; the desktop Paus button is unchanged.

## R7 — Guide panel

- **Decision**: A full screen panel like the home screen help (008), closed by a tap anywhere
  on it. `GameSession` pauses while it is open and resumes when it closes.
- It closes on `click`, so the finger's lift cannot reach the game behind it.

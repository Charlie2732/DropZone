# Research: Splash Screen, Title Screen and Pause

There were no open "NEEDS CLARIFICATION" items; these are the design choices.

## R1. Where the new rules live

- **Decision**: A pure `GameSession` in `DropZone.Core` owns the current screen, the
  `FallingBlockGame` and the `SoundDirector`. The page forwards input and time to it and sends
  the returned audio commands.
- **Rationale**: The rules that are easy to get wrong are combinations (Start only on a ready
  title, no pause at game over, restart while paused must also resume audio). Constitution I
  needs them testable without a browser.
- **Alternatives**: Keep the logic in `Game.razor` (untestable). A separate screen-flow class
  with the glue left in the page (the combinations stay untested).

## R2. How to pause the game

- **Decision**: Add `GameStatus.Paused`. `Advance` and movement input do nothing unless the
  status is `Running`. `Pause` releases held input and keeps the fall timer.
- **Rationale**: The game guards itself, so no caller can move a paused block. The kept timer
  gives FR-010 exactly.
- **Alternatives**: The page stops calling `Advance` (rotate and move would still work).

## R3. How to pause the music

- **Decision**: `audio.js` suspends the `AudioContext` and sets a `paused` flag; resume clears
  it and resumes the context. The `visibilitychange` and first-gesture handlers resume only when
  not paused.
- **Rationale**: A suspended context freezes its clock, so the song position, the looping source
  and the head-to-loop handover all survive with no bookkeeping.
- **Alternatives**: Stop the source and restart at a computed offset (position math across head
  and loop). A separate music gain at zero (the music would run on, against FR-015).

## R4. Splash timing and fade

- **Decision**: `GameSession.Advance` counts 3 s of splash, then 1 s of fade, after which the
  title accepts Start. The fade is a CSS opacity animation with `steps(8)`. The page adds each
  tick's gap to the splash clock, capped at 250 ms.
- **Rationale**: One testable clock decides both the screen and when input counts. Capping
  rather than discarding means one slow tick cannot stall the splash, while a hidden tab (rare,
  throttled ticks) barely uses it up. Stepped fading suits the 8-bit look.
- **Alternatives**: CSS-only timing with `animationend` events (not testable). `Task.Delay`
  (same problem).

## R5. Enter and keyboard focus

- **Decision**: Focus stays on the game container on all screens; every button hands focus back
  after a click. Repeated keydown events are already ignored, which covers a held Enter or P.
  `Enter` calls `Start`, which does nothing outside a ready title.
- **Rationale**: With focus on the container, Enter during play cannot trigger a button. A
  player who tabs to a button on purpose still gets the normal browser activation, and `Start`
  is safe to call twice.

## R6. The © character

- **Decision**: Draw a new 5 × 7 `©` glyph in `PixelFont`.
- **Alternatives**: Writing "(C)" (the spec gives the © text).

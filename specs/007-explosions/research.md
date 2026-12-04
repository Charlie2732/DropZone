# Research: Row Explosions and Fair Shape Order

No open unknowns. Decisions:

## R1 — Dealing shapes in rounds

- **Decision**: A `ShapeBag` holds the shapes left in the round. When empty it is refilled with all
  seven and shuffled (Fisher–Yates, from a supplied `Random`). `FallingBlockGame` uses it when no
  shape source is injected. `Restart` empties the bag and drops the queued next shape.
- **Rationale**: Every order is equally likely (FR-014); a seeded `Random` makes tests repeatable;
  injected sources keep working for all other tests.
- **Replaces**: 006 R1 / C35, where a restart kept the queued shape. That would put a shape of the
  old round into the new one (FR-015).
- **Alternative**: Redraw when a shape repeats. Reduces repeats but guarantees nothing.

## R2 — The stop while rows blink

- **Decision**: A clearing lock records the full rows, scores at once, and leaves the rows in the
  stack with no current block. After 300 ms of game time the rows are removed and the next block
  spawns with a fresh fall timer. Movement presses are remembered only as "held"; rotation is
  ignored.
- **Rationale**: The rule lives in the deterministic game clock, so pause, restart and tests need
  nothing special. A direction held through the stop repeats after the remaining delay, as it does
  across any lock.
- **Alternative**: Let the page stop calling `Advance`. The rule would be untested and in the web
  project (Constitution I).

## R3 — What drives the animation

- **Decision**: The game keeps each clear's age; pure functions map age to what is shown. The age
  moves what is shown in steps of 50 ms, and `Advance` reports a change when a step passes. CSS
  places each particle from its fixed start and speed and one shared time value.
- **Rationale**: Pause and a hidden tab freeze the effect exactly; the timing (FR-003, FR-004) is
  unit-tested; only two style values change per step.
- **Alternatives**: CSS keyframe animations (smoother, but they run on wall-clock time and go on in
  a hidden tab, and their timing is untested); a canvas with a new JavaScript module (needs owner
  approval, more code).

## R4 — Where the particles are drawn

- **Decision**: An absolutely placed layer over the cells and frame, clipped, ignoring pointers.
  One component per clear that renders its particles once.
- **Rationale**: Cannot cover the next box, score or controller (FR-009) or cause scrolling.

## R5 — Safe blinking

- **Decision**: Two flashes: lit 0–100 ms and 200–300 ms. The timeline counts flashes begun in the
  last second and gives a new clear only as many as keep the total at three or less.
- **Rationale**: FR-004 also when clears follow each other quickly.

## R6 — Particle spread

- **Decision**: Four per cleared block, starting in its four quarters. Speed is computed from
  column, row and quarter (no random numbers): sideways away from the block and the middle of the
  play area, mostly upward, then pulled down.
- **Rationale**: Looks irregular, yet is the same on every redraw and can be tested.

## R7 — Reduced motion

- **Decision**: `@media (prefers-reduced-motion: reduce)` hides particles and shake and replaces
  the flash with a fade of the cleared cells over the 300 ms. "BOOM!" stays, still.
- **Rationale**: Platform setting, no JavaScript, follows a change of the setting at once.

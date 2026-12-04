# Research: Falling Block

**Feature**: [spec.md](./spec.md) | **Plan**: [plan.md](./plan.md) | **Date**: 2026-12-03

The tech stack was chosen by the project owner as input to `/speckit-plan`: **Blazor WebAssembly,
C#, xUnit**. This satisfies Constitution IV (owner decides the stack). The items below resolve the
remaining technical unknowns within that choice.

## R1. .NET version

- **Decision**: .NET 10 (`net10.0`), SDK 10.0.x (already installed: 10.0.103).
- **Rationale**: Current LTS release; best WebAssembly size and startup performance; installed
  locally so no extra setup.
- **Alternatives considered**: .NET 9 (SDK also installed) — shorter support window, no benefit.

## R2. Hosting model

- **Decision**: Standalone Blazor WebAssembly app (`blazorwasm` template), published as static
  files.
- **Rationale**: Constitution V requires zero install and static deployment unless a server is
  approved. Standalone WASM needs no server code.
- **Alternatives considered**: Blazor Web App with server/interactive-auto render modes — needs a
  running ASP.NET server; rejected (Constitution III and V).

## R3. Rendering

- **Decision**: Render the grid as plain HTML elements laid out with CSS Grid; the block is one
  styled cell. No canvas and no JavaScript interop.
- **Rationale**: Stepwise, single-cell movement means at most one cell changes per step — DOM
  rendering is trivially fast and fully expressible in Razor + CSS (Constitution III: prefer the
  platform, no extra libraries).
- **Alternatives considered**: HTML canvas via JS interop or a canvas library — adds JS and a
  dependency for no benefit at this scale; revisit only if a later feature needs many moving
  objects.

## R4. Game loop and frame-rate independence (FR-008, SC-003)

- **Decision**: Core logic is a pure, deterministic simulation advanced with
  `Advance(TimeSpan elapsed)`. It accumulates elapsed time and performs one step per full step
  interval, keeping the remainder. The UI drives it with a `PeriodicTimer` (~50 ms) and measures
  real elapsed time with a `Stopwatch`.
- **Rationale**: Positions depend only on accumulated time, never on how often the timer fires, so
  the step sequence and landing cell are identical on every device; total timing error is bounded
  by one timer tick (~50 ms ≪ 10% of 5 s). No clock inside Core → unit tests pass exact
  `TimeSpan` values (Constitution I).
- **Alternatives considered**: `requestAnimationFrame` via JS interop — smoother for continuous
  animation but unnecessary for stepwise movement and adds JS; `System.Timers.Timer` — callbacks
  outside the Blazor sync context, more error-prone.

## R5. Pausing when the tab is hidden (edge case)

- **Decision**: The UI driver treats any gap between timer ticks larger than 250 ms as a pause:
  that elapsed time is discarded instead of passed to `Advance`.
- **Rationale**: Browsers throttle timers in hidden tabs to ≥ 1 s, so every tick while hidden is
  discarded → the block stays in its cell and resumes from there. Also protects against resizes or
  GC stalls causing skipped cells. Needs no JavaScript.
- **Alternatives considered**: Listening to `visibilitychange` via JS interop — exact, but adds JS
  for the same observable result. Trade-off: on an extremely slow device (ticks > 250 ms apart)
  the fall would slow down; acceptable since the target is ≥ 60 fps-capable hardware.

## R6. Grid size and timing (FR-002, FR-005)

- **Decision**: 7 columns × 11 rows. Block spawns at column 3 (0-based center), row 0. It takes
  10 steps to reach row 10, at a 500 ms step interval → 5.0 s total fall.
- **Rationale**: Odd column count gives a single center column (FR-002); 10 steps × 500 ms hits
  the 5 s target exactly; dimensions are DropZone's own, not those of any existing game
  (Constitution VI).
- **Alternatives considered**: Larger grids — no need while there is only one block.

## R7. Restart input (FR-009)

- **Decision**: A visible "Starta om" button and the `R` key. Keyboard input is captured by an
  `@onkeydown` handler on the focusable game container, focused on first render via Blazor's
  `ElementReference.FocusAsync()`.
- **Rationale**: Built-in Blazor features only, no JS. All other keys are ignored (FR-010).
- **Alternatives considered**: Global document key listener via JS interop — not needed.

## R8. Testing strategy

- **Decision**: xUnit test project for `DropZone.Core` covering all game rules (spawn, stepping,
  landing, restart, frame-rate independence, pause handling). UI behavior is verified manually
  with the scenarios in [quickstart.md](./quickstart.md).
- **Rationale**: Owner chose xUnit. Keeping all rules in Core makes them fully testable without a
  browser (Constitution I). The UI is a thin rendering layer.
- **Alternatives considered**: bUnit for Razor component tests — useful later, but it is an extra
  dependency and needs owner approval (Constitution IV); not required for this feature.

## R9. Download size and load time (SC-001)

- **Decision**: Release publish with default IL trimming, `InvariantGlobalization=true` and
  Brotli-compressed static assets.
- **Rationale**: Invariant globalization removes ICU data (no culture-specific formatting is
  needed). Keeps the first load small enough to start within 3 s on a normal broadband
  connection.
- **Alternatives considered**: AOT compilation — larger download, slower first load; not needed
  for this workload.

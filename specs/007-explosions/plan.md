# Implementation Plan: Row Explosions and Fair Shape Order

**Branch**: `007-explosions` | **Date**: 2026-12-04 | **Spec**: [spec.md](./spec.md)

**Input**: Feature specification from `/specs/007-explosions/spec.md`

## Summary

Cleared rows blink, explode into pixel particles and, for four rows, shake the play area under a
"BOOM!". Shapes are dealt in shuffled rounds of seven.

- Core, rules: a new `ShapeBag` deals the rounds. A lock that fills rows now starts a 0.3 s stop
  (`FallingBlockGame.Clearing`); then the rows are removed and the next block appears.
- Core, effect: the game keeps the clears of the last 0.9 s with their age, advanced by the same
  clock as the game, so pause and restart apply to them. Pure functions in `Presentation` turn an
  age into blink, particle, shake and text states. All unit-tested first.
- Web: `Game.razor` draws these states with CSS: a flash class on the rows, a clipped particle
  layer over the play area, an offset on the play field and "BOOM!" in the pixel font. Reduced
  motion is a CSS media query. No JavaScript.
- Look (approved by the owner 2026-12-04): two white flashes; 4 particles per block that fly a
  few cells, fall a little and fade; a clear shake of half a cell for 0.3 s; a large amber
  "BOOM!" with a dark edge over the middle of the play area for 0.6 s.

## Technical Context

**Language/Version**: C# 14 / .NET 10 (`net10.0`) and CSS. No JavaScript changes.

**Primary Dependencies**: Blazor WebAssembly. No new packages.

**Storage**: N/A.

**Testing**: xUnit (`DropZone.Core.Tests`). Manual checks in a browser and on phones via
[quickstart.md](./quickstart.md).

**Target Platform**: Evergreen desktop browsers; current Safari on iOS and Chrome on Android.

**Project Type**: Browser game (Blazor WASM single page + class library)

**Performance Goals**: steady 60 fps in normal play, as before. During an effect the picture
advances in steps of 50 ms (20 per second); each step must render in well under 50 ms, with no
dropped or late input, also with 176 particles on a mid-range phone (SC-003).

**Constraints**: nothing of an effect after 900 ms (FR-003); download growth under 10 KB; no new
asset files or colors; phone play area cells unchanged; no scrolling.

**Scale/Scope**: about 5 new Core types, 3 changed Core classes, 2 new and 2 changed web files.

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

| Principle | Check | Pre-research | Post-design |
|-----------|-------|--------------|-------------|
| I. Test-First | Shape rounds, the stop, effect timing, flashes, particles and shake are in Core (C39–C48), tests first. Markup and CSS get manual checks (V1–V10), as before. | ✅ | ✅ |
| II. Security & Privacy | No input, network, data or persistence is added. | ✅ | ✅ |
| III. Simplicity | No effect engine, canvas, setting or new dependency; one shared timeline and CSS. | ✅ | ✅ |
| IV. Ask Before Major Decisions | The owner chose the stop during blinking (spec) and the look of blink, particles, shake and text (2026-12-04). No push or deploy without approval. | ✅ | ✅ |
| V. Browser-Native, Zero Install | Unchanged; static files. | ✅ | ✅ |
| VI. Original Content Only | Drawn with the existing palette and own pixel font; no new assets. | ✅ | ✅ |
| Platform: mobile/touch scope | Required by this spec. | ✅ | ✅ |
| Platform: tech stack and JS rule | No stack or JavaScript change. | ✅ | ✅ |
| Platform: performance targets stated | Yes (above). | ✅ | ✅ |

**Result**: PASS, no violations.

## Project Structure

### Documentation (this feature)

```text
specs/007-explosions/
├── plan.md
├── research.md          # R1–R7
├── data-model.md
├── quickstart.md
├── contracts/
│   ├── core-api.md      # guarantees C39–C48
│   └── ui.md
├── checklists/requirements.md
└── tasks.md             # /speckit-tasks, not created here
```

### Source Code (repository root)

```text
src/
├── DropZone.Core/
│   ├── ShapeBag.cs                  # new
│   ├── RowClear.cs                  # new: RowClear, ClearedCell
│   ├── RowClearTimeline.cs          # new: active clears and their age
│   ├── BlockStack.cs                # changed: read the full rows before removing them
│   ├── FallingBlockGame.cs          # changed: bag, stop, effects
│   └── Presentation/
│       └── RowClearAnimation.cs     # new: blink, particles, shake, text
└── DropZone.Web/
    ├── Components/RowClearParticles.razor      # new
    ├── Components/ShapeStyle.cs                # new: shape color class
    ├── Components/RowClearParticles.razor.css  # new
    ├── Pages/Game.razor                        # changed
    └── Pages/Game.razor.css                    # changed
tests/DropZone.Core.Tests/
├── ShapeBagTests.cs                  # new (C39, C40)
├── RowClearStopTests.cs              # new (C41–C44)
├── RowClearTimelineTests.cs          # new (C45)
├── Presentation/RowClearAnimationTests.cs  # new (C46–C48)
├── NextShapeTests.cs                 # changed: restart draws a new shape (C40)
├── RowClearingGameTests.cs, others   # changed: wait out the stop
└── GameTestHelpers.cs                # changed: helper that finishes a clear
```

**Structure Decision**: Keep the three existing projects.

## Design Notes

- **Order of work** follows the spec priorities: stop, blink and particles (US1), shape rounds
  (US2), shake and "BOOM!" (US3).
- Score, rows, level and the row-clear sound still change at the lock. Only the removal of the
  rows and the next spawn wait for the stop.
- While stopped, `Current` is `null` although the game is running. Until now `null` meant game
  over; every user of `Current` is checked for this.
- Existing tests that expect the next block right after a clearing lock must wait out the stop.
  Their expected stacks and scores stay the same.

## Risks

- Redrawing 20 times a second with many particles may stutter in the interpreter on an old
  phone. Particles are in their own component that renders once; only two style values change
  per step. Measured on real phones (V10); fewer particles would need the owner's approval.
- The stop is felt at high levels. It was chosen by the owner; its length is one constant.
- A shake of half a cell on a narrow phone cuts a sliver off the frame at one side for a moment.

## Measured during implementation (2026-12-04)

Headless Chrome with graphics acceleration on the development laptop (Intel HD Graphics 520),
published build, four-row clears.

| Measure | Full speed | CPU slowed 4× |
|---------|-----------|----------------|
| Effect gone after the lock | 878–922 ms | 854–1248 ms |
| Longest single task | 106 ms | 261 ms |

- The target "each step well under 50 ms" is **not met** for four rows: single tasks reach
  about 100 ms at full speed. On a slow device the effect can last beyond 1 s (SC-002, SC-003).
  Real phones (V10) decide whether this is acceptable.
- Particles measure in `em`, set to one cell on their layer. This halved style recalculation
  compared with repeating `var(--cell)` in each particle.
- Download grew by 6.7 KB (Brotli), within the 10 KB limit.

## Decisions for owner review (minor, reversible; Constitution IV)

- The effect moves in 20 steps a second, which suits the pixel style (R3).
- Particles are clipped at the frame of the play area and never fly over the side panel (R4).
- If rows are cleared several times within one second, later blinks show fewer flashes, so there
  are never more than three (R5).
- Restarting no longer begins with the block that was in the box (R1); the spec requires a new
  round (FR-015).

## Complexity Tracking

No violations.

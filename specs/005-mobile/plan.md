# Implementation Plan: Mobile Play in Portrait

**Branch**: `005-mobile` | **Date**: 2026-12-04 | **Spec**: [spec.md](./spec.md)

**Input**: Feature specification from `/specs/005-mobile/spec.md`

## Summary

DropZone becomes playable on a phone held upright: a compact status row, a large play area and
an NES-style controller.

- Touch input is mapped in Core. A new pure class, `TouchController`, tracks each finger and
  turns it into the game actions the keyboard already uses; `GameSession` gains one method for
  START. Both are unit-tested.
- A new component, `TouchControls.razor`, draws the controller and passes Blazor pointer events
  to Core. Fixed control sizes make hit testing possible without measuring the page in JavaScript.
- The touch layout is CSS only, selected by `(pointer: coarse) and (orientation: portrait)`, so
  computers keep today's page.
- The existing `audio.js` is fixed so that sound can be unlocked by a touch.
- A new, small module, `touch.js`, stops iOS Safari from zooming or scrolling where CSS is not
  enough (approved by the owner 2026-12-04).

## Technical Context

**Language/Version**: C# 14 / .NET 10 (`net10.0`), CSS, and two project-owned ES modules: the
existing `wwwroot/js/audio.js` and the new `wwwroot/js/touch.js`.

**Primary Dependencies**: Blazor WebAssembly and Web Audio. No new packages; one new JS module without dependencies.

**Storage**: N/A.

**Testing**: xUnit (`DropZone.Core.Tests`). Manual checks in a browser's phone emulation and on
real phones, via [quickstart.md](./quickstart.md).

**Target Platform**: Current Safari on iOS and Chrome on Android in portrait, besides the
evergreen desktop browsers.

**Project Type**: Browser game (Blazor WASM single page + class library)

**Performance Goals**: a press is visible within 100 ms (SC-003); steady 60 fps on a mid-range
phone (SC-007); moving a finger without changing button does not re-render the play area.

**Constraints**: download growth at most about 10 KB; no new asset files; visible screen from
360 × 550 points; controller at most 25 % and play area at least 60 % of the visible height.

**Scale/Scope**: 2 new Core types, 1 changed Core class, 1 new component, 1 new JS module, 5 changed web files.

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

| Principle | Check | Pre-research | Post-design |
|-----------|-------|--------------|-------------|
| I. Test-First | Hit testing, finger tracking and START are in Core (C29–C33), tests first. The audio unlock fix, `touch.js` and CSS have no automated harness; they get reproducible manual checks (V9, V12, V13). | ⚠️ | ⚠️ see Complexity Tracking |
| II. Security & Privacy | No network, data or persistence. Pointer coordinates are range-checked; unknown pointers are ignored. | ✅ | ✅ |
| III. Simplicity | No new dependency or project. One new JS module, for what CSS cannot guarantee on iOS (R5). The desktop markup is restyled for touch rather than duplicated. | ✅ | ✅ |
| IV. Ask Before Major Decisions | Touch play is the owner's request, and the owner approved the zoom guard in JavaScript (2026-12-04). The defaults are listed below for review. No push or deploy without approval. | ✅ | ✅ |
| V. Browser-Native, Zero Install | Unchanged; static files. | ✅ | ✅ |
| VI. Original Content Only | The controller is drawn for DropZone in its own palette; no console logos or trademarks. "NES style" guides layout only. Recorded in `CREDITS.md`. | ✅ | ✅ |
| Platform: mobile/touch scope | Required by this spec. | ✅ | ✅ |
| Platform: tech stack and JS rule | `audio.js` changes only how it unlocks audio. `touch.js` is new, owner-approved, and only cancels browser gestures. Neither holds game rules. | ✅ | ✅ |
| Platform: performance targets stated | Yes (above). | ✅ | ✅ |

**Result**: PASS, with one justified limit on Test-First.

## Project Structure

### Documentation (this feature)

```text
specs/005-mobile/
├── plan.md
├── research.md          # R1–R8
├── data-model.md
├── quickstart.md
├── contracts/
│   ├── core-api.md      # guarantees C29–C33
│   └── ui.md
├── checklists/requirements.md
└── tasks.md             # /speckit-tasks, not created here
```

### Source Code (repository root)

```text
src/
├── DropZone.Core/
│   ├── Input/TouchButton.cs      # new enum
│   ├── Input/TouchController.cs  # new: hit testing and finger tracking
│   └── GameSession.cs            # changed: PressStart()
└── DropZone.Web/
    ├── Components/TouchControls.razor      # new
    ├── Components/TouchControls.razor.css  # new
    ├── Pages/Game.razor          # changed: controller, sound indicator, game-over hint
    ├── Pages/Game.razor.css      # changed: touch portrait layout
    ├── wwwroot/css/app.css       # changed: no scroll/zoom/select on touch
    ├── wwwroot/index.html        # changed: viewport-fit=cover, loads touch.js
    ├── wwwroot/js/touch.js       # new: zoom and scroll guard
    └── wwwroot/js/audio.js       # changed: unlock by touch
tests/DropZone.Core.Tests/
├── Input/TouchControllerTests.cs # new (C29–C32)
├── GameSessionTests.cs           # changed (C33)
└── Presentation/PixelFontTests.cs # changed: new UI strings
CREDITS.md                        # changed: controller artwork
```

**Structure Decision**: Keep the three existing projects.

## Design Notes

- **Order of work** follows the spec priorities: controller and input (US1, with the audio
  unlock), layout and page behavior (US2), START, SELECT and game over (US3).
- The keyboard path in `Game.razor` is not touched.
- A real phone is needed before merge. It can load the dev server over the local network
  (quickstart), so nothing has to be published to test.

## Risks

- iOS keeps some system gestures to itself (swiping from the screen edge, the bottom bar, and at
  times a pinch to the tab overview). A web page cannot block them (R5).
- The guard can only be confirmed on a real iPhone (V9).
- Cells may be slightly uneven on screens with a fractional pixel ratio (R4).

## Decisions for owner review (minor, reversible; Constitution IV)

- The constitution's tech stack names `audio.js` as the current JS module. `touch.js` is covered
  by the owner's approval, but the list should be updated with `/speckit-constitution`.
- START begins a new game at game over (spec assumption).
- Landscape on a touch device shows the desktop layout (R2).
- Cells on high-density phones are sized in steps of 8 device pixels, not 8 points, so the play
  area can fill the screen (R4).
- Two fingers on opposite directions: the latest wins, as with the arrow keys (R3).

## Complexity Tracking

| Violation | Why Needed | Simpler Alternative Rejected Because |
|-----------|------------|-------------------------------------|
| Audio unlock fix has no failing automated test first (I) | It is browser autoplay behavior inside `audio.js`; the project has no JS or browser test harness. | Adding one means a new toolchain for a few lines. A manual regression check on a phone (V12, V13) covers it. |
| `touch.js` has no automated test (I) | It only cancels gestures of real touch browsers. | A harness could not show whether iOS Safari zooms. Checked on an iPhone (V9). |

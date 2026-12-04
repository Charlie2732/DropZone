# Implementation Plan: Touch Gestures on Phones

**Branch**: `009-touch-gestures` | **Date**: 2026-12-04 | **Spec**: [spec.md](./spec.md)

**Input**: Feature specification from `/specs/009-touch-gestures/spec.md`

## Summary

In the phone layout the controller is replaced by gestures on the whole game screen, the play
area grows, a pause button joins the top row and a panel explains the gestures once.

- Core: `GestureController` turns fingers (position and time) into game actions. The game gains
  a one-column move without hold and a block counter; the session gains a lock time after game over and the guide panel state. All unit-tested first.
- Web: an unseen layer, shown only in the phone layout by CSS, reports pointer events. The
  existing `js/touch.js` gains three small functions (owner approved 2026-12-04): is this the
  phone layout and how wide is a cell, has the guide been seen, remember that it has.
- The controller and its Core class are removed.

## Technical Context

**Language/Version**: C# 14 / .NET 10 (`net10.0`), CSS and one existing ES module.

**Primary Dependencies**: Blazor WebAssembly. No new packages.

**Storage**: one `localStorage` entry on the player's device: the guide has been closed.

**Testing**: xUnit (`DropZone.Core.Tests`), including checks of markup, styles and the module
from the repository. Browser checks in headless Chrome and on a phone via
[quickstart.md](./quickstart.md).

**Target Platform**: current Safari on iOS and Chrome on Android, portrait; desktop unchanged.

**Project Type**: Browser game (Blazor WASM single page + class library)

**Performance Goals**: steady 60 fps; a drag is shown within 100 ms (SC-002); a finger move
that changes nothing renders nothing.

**Constraints**: download growth under 10 KB; no new colors; no scrolling; desktop unchanged.

**Scale/Scope**: 1 new and 2 changed Core classes, 2 removed; 3 new web components, 1 new C#
wrapper, 1 removed component.

## Constitution Check

| Principle | Check | Pre-research | Post-design |
|-----------|-------|--------------|-------------|
| I. Test-First | Gesture reading, drop, restart lock and guide state are in Core (C55–C64), tests first; markup, styles and module are checked from the repository (C65) and in a browser. | ✅ | ✅ |
| II. Security & Privacy | One local flag, stated in the spec (FR-017). Nothing leaves the device. | ✅ | ✅ |
| III. Simplicity | No settings, gesture library or new file in JavaScript. | ✅ | ✅ |
| IV. Ask Before Major Decisions | Owner chose gestures without controller and a pause button (the instant drop was later removed), and approved the module change and the stored flag (2026-12-04). No push without approval. | ✅ | ✅ |
| V. Browser-Native, Zero Install | Unchanged. | ✅ | ✅ |
| VI. Original Content Only | Own pixel art, existing palette. | ✅ | ✅ |
| Platform: JS rule | Module holds no game rules. | ✅ | ✅ |
| Platform: performance targets stated | Yes (above). | ✅ | ✅ |

**Result**: PASS, no violations.

## Project Structure

```text
src/
├── DropZone.Core/
│   ├── FallingBlockGame.cs              # changed: Move, BlockNumber
│   ├── GameSession.cs                   # changed: restart lock, guide; PressStart removed
│   ├── Input/GestureController.cs       # new
│   └── Input/TouchController.cs, TouchButton.cs        # removed
└── DropZone.Web/
    ├── Display/BrowserTouch.cs          # new: wrapper for touch.js
    ├── Components/GestureSurface.razor(.css)           # new
    ├── Components/GestureGuide.razor(.css)             # new
    ├── Components/PauseIcon.razor       # new
    ├── Components/TouchControls.razor(.css)            # removed
    ├── Pages/Game.razor(.css)           # changed
    ├── Program.cs                       # changed
    └── wwwroot/js/touch.js              # changed
tests/DropZone.Core.Tests/
├── Input/GestureControllerTests.cs      # new (C55–C61)
├── MoveTests.cs                         # new (C62)
├── GuidePanelTests.cs                   # new (C64)
├── Presentation/GesturePageTests.cs     # new (C65)
└── Input/TouchControllerTests.cs        # removed
CREDITS.md                               # changed if it lists the controller graphics
```

## Risks

- Whether the gestures feel right can only be judged on a real phone. The thresholds are
  constants in one place ([data-model.md](./data-model.md)).
- Three 44 point buttons, three values and the next block share a row on a 360 point screen.
  Measured in quickstart V2; any change of the row's design goes to the owner.

## Decisions for owner review (minor, reversible)

- A tap anywhere in the gesture area resumes, not only on the play area.
- A second finger can tap to rotate while the first drags; only one finger steers.

## Measured during implementation (2026-12-04)

Headless Chrome on the development laptop, published builds, against a clean build of `main`.

| Measure | Before | After |
|---------|--------|-------|
| Tests | 600 | 635 (the controller's tests removed) |
| Download (Brotli, without icons) | 2 175 475 B | 2 178 361 B (+2 886 B) |
| Cell at 360 × 550, 1× / 2× | 16 / 16 | 16 / 20 |
| Cell at 390 × 844 (3×) | 26.7 | 29.3 |
| Cell at 430 × 930 (3×) | 32 | 32 |
| Desktop 1366 × 650 and 1920 × 950: heading, play field, side panel, buttons | – | identical |

- No scrolling and no overlapping targets at any tested phone size. At 360 wide on a **1×**
  screen the labels POÄNG, RADER and NIVÅ nearly touch (about 3 points apart); at 2× and 3× they
  are clearly apart. Changing the row's design is the owner's decision.
- Tap, drag, pause, resume, game over, restart lock and the guide (also after reload) were
  played with the browser's own touch events. Its events arrive too far apart to make a flick,
  so swipe and slow drag were checked with pointer events timed in the page.
- Not run: any real phone (quickstart V5–V8).
- For T004 and T005 the tests and the code were written in one step, so the tests were not seen
  to fail first. All later steps ran the failing tests before the code.

## Change after the first phone test (2026-12-04)

The owner tried the game and asked for the instant drop to go. Swipe reading, `Drop` and the
guide's fourth line are removed; a test now holds that a quick swipe leaves the block where it
is. The measurements above were taken before this change.

## Complexity Tracking

No violations.

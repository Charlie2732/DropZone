---
description: "Task list for touch gestures on phones"
---

# Tasks: Touch Gestures on Phones

**Input**: Design documents from `/specs/009-touch-gestures/`

**Tests**: Required (Constitution I). Every test task comes before its code and must fail first.

**Paths**: `Core` = `src/DropZone.Core`, `Web` = `src/DropZone.Web`, `Tests` =
`tests/DropZone.Core.Tests`.

## Phase 1: Setup

- [X] T001 Run `dotnet test DropZone.slnx` and publish `src/DropZone.Web` on the unchanged branch; note test count and Brotli download size for plan.md, and keep the published copy in the scratchpad as "before"

## Phase 2: Foundational

- [X] T002 Write failing tests for `Move` and `BlockNumber` (contract C62 in contracts/core-api.md; data-model.md "FallingBlockGame additions") in tests/DropZone.Core.Tests/DropTests.cs
- [X] T003 Add `Move(HorizontalDirection)` and `BlockNumber` (data-model.md "FallingBlockGame additions") in src/DropZone.Core/FallingBlockGame.cs

## Phase 3: User Story 1 - Steer the block with a finger (P1) 🎯 MVP

**Goal**: tap rotates, sideways drag moves, held downward drag speeds the fall.

**Independent test**: on a phone, clear rows using only taps and drags (quickstart V6).

- [X] T004 [US1] Write failing tests for C55, C56, C57, C59, C60 and the Play rows of C61 in tests/DropZone.Core.Tests/Input/GestureControllerTests.cs, using `GestureController.CellWidth`, `Touch.Purpose` and the constants in data-model.md
- [X] T005 [US1] Create src/DropZone.Core/Input/GestureController.cs (Press, Move, Release, Cancel, ReleaseAll with pointer id, x, y, time; returns changed flag and audio commands) per data-model.md `GestureController.CellWidth`, `Touch`, "Constants" and "What a touch does"
- [X] T006 [US1] Write failing repository tests for the layer and module (contracts/ui.md "Phone layout", "Page module"; C65) in tests/DropZone.Core.Tests/Presentation/GesturePageTests.cs: layer hidden by default and shown only in the phone media query, marked `data-touch-surface`; touch.js exports `readScreen`
- [X] T007 [US1] Add `readScreen()` to src/DropZone.Web/wwwroot/js/touch.js, keeping the guard unchanged
- [X] T008 [US1] Create src/DropZone.Web/Display/BrowserTouch.cs (wrapper like BrowserFullscreen, errors swallowed) and register it in src/DropZone.Web/Program.cs
- [X] T009 [US1] Create src/DropZone.Web/Components/GestureSurface.razor and .razor.css (research.md R1; renders only on change)
- [X] T010 [US1] Wire the surface, cell width reading, clock and release-all (tab gap, fullscreen change, help panel) in src/DropZone.Web/Pages/Game.razor and .razor.css, with buttons above the layer

## Phase 4: User Story 2 - Bigger play area, pause and new game (P2)

**Goal**: no controller, larger play area, pause button, tap to resume and restart.

**Independent test**: quickstart V2 and V7.

- [X] T011 [US2] Write failing tests for the restart lock (data-model.md `GameSession.CanTapRestart`) and the Resume and Restart rows of C61 in tests/DropZone.Core.Tests/Input/GestureControllerTests.cs
- [X] T012 [US2] Add `CanTapRestart` (data-model.md "GameSession additions", "Constants" RestartLock) in src/DropZone.Core/GameSession.cs and the Resume and Restart purposes in src/DropZone.Core/Input/GestureController.cs
- [X] T013 [US2] Write failing repository tests in tests/DropZone.Core.Tests/Presentation/GesturePageTests.cs: no controller in markup, `touch-pause` button sharing the status row button rules and 44 × 44 target, hint "Tryck för ny omgång" in PixelFontTests.cs; update tests/DropZone.Core.Tests/Presentation/StatusRowButtonTests.cs for three buttons
- [X] T014 [US2] Create src/DropZone.Web/Components/PauseIcon.razor (original pixel art: two bars, triangle while paused)
- [X] T015 [US2] In src/DropZone.Web/Pages/Game.razor and .razor.css: add `touch-pause`, change the game over hint, remove the controller, and give the play area its room (research.md R5, R6)
- [X] T016 [US2] Remove src/DropZone.Web/Components/TouchControls.razor(.css), src/DropZone.Core/Input/TouchController.cs, TouchButton.cs, tests/DropZone.Core.Tests/Input/TouchControllerTests.cs and `PressStart` with its tests (GameSessionTests.cs, HelpPanelTests.cs); move any still valid assertions

## Phase 5: User Story 3 - Drop the block at once (P3)

**Goal**: a quick swipe down locks the block at its landing place.

**Independent test**: quickstart V4 and V8.

- [X] T017 [US3] Write failing tests for `Drop` (C62) and `GameSession.Drop` (C63) in tests/DropZone.Core.Tests/DropTests.cs
- [X] T018 [US3] Add `Drop()` in src/DropZone.Core/FallingBlockGame.cs and `Drop()` returning sound commands in src/DropZone.Core/GameSession.cs (research.md R4)
- [X] T019 [US3] Write failing swipe tests (C58, drop part of C59 and C60) in tests/DropZone.Core.Tests/Input/GestureControllerTests.cs
- [X] T020 [US3] Add swipe reading in src/DropZone.Core/Input/GestureController.cs (data-model.md "Constants" SwipeWindow, SwipeDistance; `Touch.MayDrop`, `Touch.Samples`)

## Phase 6: User Story 4 - Learn the gestures (P4)

**Goal**: a panel explains the gestures the first time.

**Independent test**: quickstart V5.

- [X] T021 [US4] Write failing tests for C64 (data-model.md `GameSession.GuideOpen`) in tests/DropZone.Core.Tests/GuidePanelTests.cs
- [X] T022 [US4] Add `GuideOpen`, `OpenGuide`, `CloseGuide` in src/DropZone.Core/GameSession.cs
- [X] T023 [US4] Write failing tests for the panel texts (PixelFontTests.cs) and for `guideSeen`, `rememberGuide` and the storage key (data-model.md "Stored on the device") in tests/DropZone.Core.Tests/Presentation/GesturePageTests.cs
- [X] T024 [US4] Add `guideSeen()` and `rememberGuide()` to src/DropZone.Web/wwwroot/js/touch.js and to src/DropZone.Web/Display/BrowserTouch.cs, remembering for the visit if storage fails
- [X] T025 [US4] Create src/DropZone.Web/Components/GestureGuide.razor and .razor.css (contracts/ui.md "Guide panel")
- [X] T026 [US4] Show the panel when a game starts in the phone layout, with keys per contracts/ui.md, in src/DropZone.Web/Pages/Game.razor

## Phase 7: Polish

- [X] T027 Update CREDITS.md (controller graphics out, pause icon and guide in)
- [X] T028 Run all tests, then quickstart V2–V4 in headless Chrome against a published build; compare desktop with "before"
- [X] T029 Record measurements (tests, download size, cell sizes, row fit) in specs/009-touch-gestures/plan.md
- [X] T030 Owner: quickstart V5–V8 on a real phone, before any commit to main or push (done on Android 2026-12-04; not run on an iPhone)

## Phase 8: After the first phone test (2026-12-04)

Phase 5 (US3, T017–T020) was built and is now removed again at the owner's request.

- [X] T031 Write failing tests that a quick swipe down leaves the block where it is (C58) in tests/DropZone.Core.Tests/Input/GestureControllerTests.cs
- [X] T032 Remove swipe reading, `Drop` and its tests, and the guide's swipe line; update the design documents

## Dependencies

- T001 → T002–T003 → US1 → US2 → US3 → US4 → Polish.
- US2 needs US1 (gestures must exist before the controller goes). US3 and US4 need only US1,
  but all four share `Game.razor` and `GameSession.cs`, so they are done in order.
- No tasks are marked [P]: the work is small and shares files.

## Implementation Strategy

MVP is US1 (T001–T010): gestures work while the controller is still there. Each later story is
a complete step on top. Nothing is committed or pushed without the owner's approval.

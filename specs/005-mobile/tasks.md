---

description: "Task list for feature 005-mobile"
---

# Tasks: Mobile Play in Portrait

**Input**: Design documents from `/specs/005-mobile/`

**Prerequisites**: plan.md, spec.md, research.md, data-model.md, contracts/, quickstart.md

**Tests**: Included. Constitution I (Test-First, NON-NEGOTIABLE) requires a failing test before
the code for every rule. Run each test task and see it fail (a compile error for a missing type
or member counts) before its implementation starts. Razor, CSS and JS are checked manually with
[quickstart.md](./quickstart.md); see plan.md Complexity Tracking.

**Organization**: One phase per user story (US1 thumbs, US2 screen, US3 START and SELECT). Each
phase ends with `dotnet build DropZone.slnx` and `dotnet test DropZone.slnx` passing.
`dotnet test` alone does not compile `DropZone.Web`.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: Can run in parallel (different files, no dependencies on incomplete tasks)
- **[Story]**: The user story the task belongs to (US1–US3)
- `C29`–`C33` are in [contracts/core-api.md](./contracts/core-api.md), page rules in
  [contracts/ui.md](./contracts/ui.md), decisions `R1`–`R8` in [research.md](./research.md).
  Field rules are cited as `data-model.md` → `Entity.field`.
- All CSS colors come from `src/DropZone.Web/wwwroot/css/palette.css` (003 contract C22).
- All new on-screen text is drawn with `PixelText`.
- Nothing may change the look or behavior when the main pointer is not touch (FR-023).

---

## Phase 1: Setup

- [X] T001 Run `dotnet build DropZone.slnx` and `dotnet test DropZone.slnx` from the repository root on branch `005-mobile` and confirm the baseline (325 passing). Publish `src/DropZone.Web/DropZone.Web.csproj` in Release to a new folder outside the repository and note the size of its `wwwroot`, for T020.

**Foundational phase**: none. `TouchController` is created in US1, the first story that needs it.

---

## Phase 2: User Story 1 - Play a game with the thumbs (Priority: P1) 🎯 MVP

**Goal**: On a touch screen in portrait, a directional pad and an A button below the play area
control the block, and sound works after tapping Start.

**Independent Test**: Quickstart V3 and V4 in phone emulation.

### Tests (write FIRST, confirm they FAIL) ⚠️

- [X] T002 [P] [US1] Create `tests/DropZone.Core.Tests/Input/TouchControllerTests.cs` for C29–C32, using `GameTestHelpers` and a session brought to the game screen (`AdvanceIntro(SplashDuration + TitleFadeDuration)`, then `Start`). Cover: every zone and edge of `HitPad` (`data-model.md` → "Pad geometry"), including outside, negative, NaN and infinity; press, hold-repeat timing and release of Left and Right; soft drop while Down is held; one rotation per press of Rotate; nothing moves on the title; the "Pointer lifecycle" table (`data-model.md` → `TouchController.Active pointers`), including unknown ids, a repeated `Press` of one id, move to the same button not restarting the repeat delay, off the pad and back; two pointers on one button and on opposite directions; Rotate while a direction is held; `ReleaseAll` leaving a keyboard-held direction alone when no pointer holds one; no new press after pause and resume or `Restart` for a pointer that has not changed button; `Move` never rotating; `IsPressed`; `TouchUpdate.Changed` false when nothing visible changes.

### Implementation

- [X] T003 [US1] Create `src/DropZone.Core/Input/TouchButton.cs` and `src/DropZone.Core/Input/TouchController.cs` (namespace `DropZone.Core.Input`) with the members of contracts/core-api.md, the geometry and lifecycle of data-model.md and the rules of R3. Actions apply only while `session.Screen == Screen.Game`. `Start` and `Select` are tracked for `IsPressed` but have no action until T016. Make T002 pass.
- [X] T004 [US1] Create `src/DropZone.Web/Components/TouchControls.razor` per contracts/ui.md "Controller", with the pad and A (START and SELECT come in T017). Parameters: the `TouchController` and an `EventCallback<TouchUpdate> OnChanged`. The pad is one 144 × 132 element whose children have `pointer-events: none`; on `pointerdown` and `pointermove` call `HitPad(e.OffsetX, e.OffsetY)` then `Press` or `Move`. A presses `Rotate`. `pointerup`, `pointercancel` and `lostpointercapture` call `Release`; `pointermove` for a pointer that never pressed does nothing (C31). Use `@onpointerdown:preventDefault` and `@oncontextmenu:preventDefault`, and make no element focusable (R1). Implement `IHandleEvent` so an event renders nothing unless `TouchUpdate.Changed`, in which case invoke `OnChanged` and re-render (R8). The root carries `data-testid="controller"` and `data-touch-surface`.
- [X] T005 [US1] Create `src/DropZone.Web/Components/TouchControls.razor.css`: the root is `display: none`, and shown only under `@media (pointer: coarse) and (orientation: portrait)`. Pixel-style cross in ink and stone with arrows on left, right and down and a plain up arm; round pixel-art A button in coral, at least 64 × 64, with label "A"; pressed parts (class `pressed`, only the pressed arm of the pad) look sunk. Pad on the left, A on the right. Palette colors only.
- [X] T006 [US1] In `src/DropZone.Web/Pages/Game.razor`, create one `TouchController` on the page's `GameSession` and render `TouchControls` after `.board` on the game screen only. In the `OnChanged` handler play the update's commands, call `ResetClock` if any command is not `SetMuted`, and let the page re-render. In `RunLoopAsync`, when a gap above `MaxGap` is discarded on the game screen, call `ReleaseAll` and re-render if it reports a change (R3). Leave the keyboard handlers unchanged.
- [X] T007 [P] [US1] In `src/DropZone.Web/wwwroot/js/audio.js`, replace the one-shot unlock in `init` per R6: listen in the capture phase for `pointerdown`, `pointerup`, `touchend`, `click` and `keydown`, never remove the listeners, and on each resume the context only if its state is not `running`, the player has not paused and the tab is not hidden. Keep the module free of game rules.
- [X] T008 [P] [US1] In `CREDITS.md`, add a "Touch controller graphics" entry: original CSS/pixel artwork made for DropZone in its own palette; no console logo, trademark or copied artwork; source files `src/DropZone.Web/Components/TouchControls.razor` and `.razor.css`.

**Checkpoint**: Build and tests pass; a game can be played by touch in emulation.

---

## Phase 3: User Story 2 - A screen that fits and stays put (Priority: P2)

**Goal**: Status row, large play area and controller fit one screen that never scrolls or zooms.

**Independent Test**: Quickstart V1, V2 and, on a real phone, V9 and V11.

**Depends on**: US1 (`TouchControls`).

### Implementation

- [X] T009 [US2] In `src/DropZone.Web/Pages/Game.razor`, add to `.hud` a `data-testid="sound-state"` element: the existing speaker SVG (`SpeakerOn`/`SpeakerOff`) with `sr-only` text "Ljud: på" or "Ljud: av". Add `data-touch-surface` to each `.stat`, `.status`, the sound-state element and `.play-field`, but not to `.hud`, whose buttons are still shown in the landscape layout (contracts/ui.md "Page behavior": no `click` button inside such an element).
- [X] T010 [US2] In `src/DropZone.Web/Pages/Game.razor.css`, add the game layout under `@media (pointer: coarse) and (orientation: portrait)` per contracts/ui.md "Game screen" and R4: `.game` is `100dvh` high with `env(safe-area-inset-*)` padding; `.board` is a column with `.hud` first as one row about 32 high (stats and sound state, `--font-px` a whole number of device pixels); heading, `.pause`, `.restart`, `.sound` and `.hint` are not displayed; `--cell` is the largest of 13 columns and 23 rows that fits, rounded down to 8 device pixels (1px, 0.5px or 1px/3 per device pixel via `min-resolution` 2dppx and 3dppx), at least 8px; the controller is `min(25dvh, calc(140px + env(safe-area-inset-bottom)))` high at the bottom (set the height in `Components/TouchControls.razor.css`, with the inset as its bottom padding). `sound-state` is `display: none` outside this query. At 360 × 550 everything must fit without scrolling.
- [X] T011 [US2] In the same media query in `src/DropZone.Web/Pages/Game.razor.css`, size splash and title per R7: logo 6px per font pixel, copyright 2px per font pixel, Start at least 48px high, splash text readable and fully visible at 360px width.
- [X] T012 [P] [US2] Create `src/DropZone.Web/wwwroot/js/touch.js` per R5 "Guard": a module that adds its non-passive document listeners on import, does nothing unless `matchMedia('(pointer: coarse)')` matches at the time of the event, never cancels a `touchstart` or `touchend` on a `button` element, exports nothing and holds no game rules.
- [X] T013 [US2] In `src/DropZone.Web/wwwroot/index.html`, add `viewport-fit=cover` to the viewport meta and load the guard with `<script type="module">import("./js/touch.js").catch(() => { });</script>` next to the `audio.js` line. Depends on T012.
- [X] T014 [P] [US2] In `src/DropZone.Web/wwwroot/css/app.css`, add under `@media (pointer: coarse)` the page rules of R5 (`touch-action: none`, `overscroll-behavior: none`, `user-select` and `-webkit-user-select: none`, `-webkit-touch-callout: none`, transparent tap highlight; `html`, `body` filling `100dvh`).

**Checkpoint**: Build and tests pass; V1 and V2 pass in emulation at device pixel ratio 2 or 3; the desktop page is unchanged.

---

## Phase 4: User Story 3 - Pause, sound and a new game by touch (Priority: P3)

**Goal**: START pauses, resumes and starts a new game after game over; SELECT toggles sound.

**Independent Test**: Quickstart V5–V7.

**Depends on**: US1; the game-over panel and sound icon rely on the layout of US2.

### Tests (write FIRST, confirm they FAIL) ⚠️

- [X] T015 [P] [US3] Add C33 tests: in `tests/DropZone.Core.Tests/GameSessionTests.cs`, `PressStart` by game state (`data-model.md` → "START by game state") with the commands of C27 and of `Restart`; in `tests/DropZone.Core.Tests/Input/TouchControllerTests.cs`, Start and Select act on `Press` only (not on `Move` or `Release`), `Select` toggles mute and returns `SetMuted`, a pointer pressed on Start before game over does nothing more, and a held direction does not carry into the new game. In `tests/DropZone.Core.Tests/Presentation/PixelFontTests.cs`, add `"START"`, `"SELECT"`, `"A"` and `"START: ny omgång"` to `UiStrings` (these pass at once; all glyphs exist).

### Implementation

- [X] T016 [US3] Add `PressStart` to `src/DropZone.Core/GameSession.cs` and give `Start` and `Select` their actions in `src/DropZone.Core/Input/TouchController.cs` (`data-model.md` → "Actions"). Make T015 pass.
- [X] T017 [US3] Add SELECT and START to `src/DropZone.Web/Components/TouchControls.razor` and `.razor.css` per contracts/ui.md "Controller": small pixel bars between pad and A with labels, SELECT left of START, touch targets at least 48 × 48 that overlap nothing at 360px width, pressed look.
- [X] T018 [US3] In `src/DropZone.Web/Pages/Game.razor`, add inside `.status` at game over a `span` with class `touch-hint` and `PixelText` "START: ny omgång". In `src/DropZone.Web/Pages/Game.razor.css`, hide `.touch-hint` by default; in the touch portrait query display it and show `.status` as a solid panel centered over the play area (like `.pause-overlay`, not covering the controller).

**Checkpoint**: Build and tests pass; a whole session can be played by touch.

---

## Phase 5: Polish & Cross-Cutting

- [X] T019 Run `dotnet build DropZone.slnx -c Release` and `dotnet test DropZone.slnx -c Release`; confirm no warnings introduced by this feature.
- [X] T020 Publish as in T001 and confirm download growth of at most about 10 KB (plan.md Constraints).
- [X] T021 Run `dotnet run --project src/DropZone.Web` and walk through V1–V8 of `specs/005-mobile/quickstart.md` in a Chromium browser with touch emulation (device pixel ratio 2 or 3), and without emulation for V8. Record results at the end of this file, including what could not be checked.
- [ ] T022 **Owner, on real devices**: V9–V15 of `specs/005-mobile/quickstart.md` on an iPhone (Safari) and an Android phone (Chrome), over the local network. Record results at the end of this file. Required before merge.

---

## Dependencies & Execution Order

```text
T001 → US1 (T002–T008) → US2 (T009–T014) → US3 (T015–T018) → Polish (T019–T022)
```

- US1: T002 → T003 → T004 → T005, T006. T007 and T008 are independent of the rest.
- US2: T009 → T010 → T011; T012 → T013; T014 independent.
- US3: T015 → T016 → T017, T018.
- Stories are done in order: they share `Game.razor`, its stylesheet and `TouchController`.

## Parallel Opportunities

- **US1**: T007 and T008 alongside T002–T006.
- **US2**: T012 and T014 alongside T009–T011.
- **US3**: T017 and T018 after T016.

## Implementation Strategy

1. **MVP**: T001–T008. The game can be played with the thumbs; try it in emulation.
2. Make it fit and stay put (US2). Try it on the iPhone early: the zoom guard and the sound can
   only be confirmed there.
3. Add START and SELECT (US3).
4. Polish and the real-device run.

Commit, push and merge only with the owner's approval (Constitution IV).

---

## Verification results (2026-12-04)

- `dotnet build` and `dotnet test` (Release): no warnings, 378 tests passing (baseline 325).
- Download growth: about 6.3 KB of Brotli files against the build before this feature (target 10).
- V1–V8 run by script in headless Edge with touch emulation: sizes 360 × 550 (2× and 3×),
  375 × 667 (2×), 390 × 844 (3×) and 430 × 930 (3×). Everything fits without scrolling;
  controller 15–25 % and play area (with frame) 67–79 % of the height.
- Touch input checked by script: tap, hold, slide between pad directions, A held, two fingers,
  START, SELECT, game over and new game, rotation to landscape and back. Sliding off the pad
  released the button; the block was at the wall then, so movement stopping is covered by C31.
- V8: the desktop title screen is pixel-identical to the build before this feature, and the
  desktop game screen's element positions are identical; arrows, P and R work.
- `audio.js` and `touch.js` logic checked with throwaway fakes in Node (16 checks). **This does
  not show browser behavior**: headless Edge starts audio without any gesture, so neither the
  sound defect (research R6) nor its fix could be reproduced.
- Changed during the walk-through: the status row's panels cut into the text and were removed;
  pad arrows enlarged; the grid is clipped inside the frame on touch screens.
- **Left for the owner (T022)**: V9–V15 on a real iPhone and Android phone, including sound,
  zoom guard, notch and home indicator (safe areas were not emulated), and how the controls
  feel. Listening and Firefox were not checked.

---
description: "Task list for feature 008-fullscreen"
---

# Tasks: Fullscreen and Centered Heading

**Input**: Design documents from `/specs/008-fullscreen/`

**Prerequisites**: plan.md, spec.md, research.md, data-model.md, contracts/, quickstart.md

**Tests**: Included. Constitution I (Test-First, NON-NEGOTIABLE) requires a failing test before
the code for every rule. Run each test task and see it fail (a compile error for a missing type
or member counts) before its implementation starts. Razor, CSS and JavaScript are checked
manually with [quickstart.md](./quickstart.md).

**Organization**: One phase per user story (US1 fullscreen; US2 heading; US3 iPhone home screen
and its help panel). Each phase ends with `dotnet build DropZone.slnx` and
`dotnet test DropZone.slnx` passing. `dotnet test` alone does not compile `DropZone.Web`.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: Can run in parallel (different files, no dependencies on incomplete tasks)
- **[Story]**: The user story the task belongs to (US1–US3)
- `C49`–`C54` are in [contracts/core-api.md](./contracts/core-api.md), page rules in
  [contracts/ui.md](./contracts/ui.md), decisions `R1`–`R7` in [research.md](./research.md).
  Field rules are cited as `data-model.md` → `Entity.field`.
- All CSS, SVG and manifest colors come from `src/DropZone.Web/wwwroot/css/palette.css`
  (003 contract C22). No new JavaScript besides `js/fullscreen.js`; it holds no game rules.
- All new on-screen text is drawn with `PixelText`.
- All graphics are drawn for DropZone; no Apple or other third-party icon is copied
  (Constitution VI).

---

## Phase 1: Setup

- [X] T001 Before changing code, run `dotnet build DropZone.slnx` and `dotnet test DropZone.slnx` from the repository root on branch `008-fullscreen` and note the number of passing tests. Publish `src/DropZone.Web/DropZone.Web.csproj` in Release to a new folder outside the repository and note the size of its `wwwroot`, for T022. In the unchanged game, note the size of one play area cell in 1920 × 950, 1366 × 650 and 1280 × 600 windows and in phone emulation at 360 × 550, 390 × 844 and 430 × 930, and the controller height on the phone sizes, for T023.

**Foundational phase**: none. US1 and US2 are independent; US3 builds on US1.

---

## Phase 2: User Story 1 - Play in fullscreen (Priority: P1) 🎯 MVP

**Goal**: A button and the F key take the game in and out of fullscreen, on computers and on
Android phones.

**Independent Test**: Quickstart V2–V8.

### Tests (write FIRST, confirm they FAIL) ⚠️

- [X] T002 [P] [US1] Create `tests/DropZone.Core.Tests/Presentation/FullscreenOfferTests.cs` for C49: all eight combinations of `data-model.md` → `BrowserDisplay.CanFullscreen`, `BrowserDisplay.IsIPhone`, `BrowserDisplay.FromHomeScreen`, expecting the values of `data-model.md` → "FullscreenOffer".
- [X] T003 [P] [US1] Create `tests/DropZone.Core.Tests/Input/FullscreenKeyTests.cs` for C50: `"f"` and `"F"` true; each of `repeat`, `ctrl`, `alt`, `meta` alone makes it false; other keys (`"Escape"`, `"g"`, `"Enter"`, `""`) false.

### Implementation

- [X] T004 [P] [US1] Create `src/DropZone.Core/Presentation/FullscreenOffer.cs` with `BrowserDisplay`, `FullscreenOffer` and `FullscreenOffers.For` per contracts/core-api.md (`data-model.md` → `BrowserDisplay.CanFullscreen`, `BrowserDisplay.IsIPhone`, `BrowserDisplay.FromHomeScreen`, "FullscreenOffer"). Make T002 pass.
- [X] T005 [P] [US1] Create `src/DropZone.Core/Input/FullscreenKey.cs` per R3. Make T003 pass.
- [X] T006 [P] [US1] Create `src/DropZone.Web/wwwroot/js/fullscreen.js` per contracts/ui.md "Module", R1 and R2: `init(listener)`, `toggle()`, `dispose()`; element `document.documentElement`; `webkit` prefixed fallbacks for enabled, element, request, exit and change event; iPhone from `navigator.userAgent` matching `iPhone|iPod`; home screen from `(display-mode: standalone)` or `navigator.standalone === true`, never `(display-mode: fullscreen)`; `toggle` calls the request synchronously and swallows throws and rejected promises. Header comment in the style of `js/touch.js`, naming the owner's approval of 2026-12-04.
- [X] T007 [US1] Create `src/DropZone.Web/Display/BrowserFullscreen.cs`, in the style of `src/DropZone.Web/Audio/AudioPlayer.cs`: imports `./js/fullscreen.js` as `IJSInProcessObjectReference`, passes a `DotNetObjectReference` with `[JSInvokable] OnFullscreenChanged(bool)`, exposes `Offer` (`FullscreenOffer.None` until `init` has answered, and if the module fails), `IsFullscreen` (`data-model.md` → "Page state"), a `Changed` event, a synchronous `Toggle()`, and `IAsyncDisposable`. Register it in `src/DropZone.Web/Program.cs` and add the namespace where needed. Depends on T004, T006.
- [X] T008 [P] [US1] Create `src/DropZone.Web/Components/FullscreenIcon.razor`: parameter `bool Leave`; an original 7 × 7 pixel SVG (`fill="currentColor"`, `shape-rendering="crispEdges"`, `aria-hidden="true"`) with four corners pointing outward, or inward when `Leave`.
- [X] T009 [US1] In `src/DropZone.Web/Pages/Game.razor`: load `BrowserFullscreen` after the first render without holding up the game, re-render on `Changed`, and on every fullscreen change call `Round.ReleaseAllInput()` and `_touch.ReleaseAll()`. In `OnKeyDown` handle F through `FullscreenKey.IsToggle` (passing `e.Repeat`, `e.CtrlKey`, `e.AltKey`, `e.MetaKey`) before other keys; it toggles only when the offer is `Toggle`. Add the three buttons of contracts/ui.md "Fullscreen button" (`fullscreen` after the sound button in `.hud`, `touch-fullscreen` as the last part of `.hud`, `title-fullscreen` in the title screen) with accessible names, shown only when the offer is `Toggle`; the click handler calls `Toggle()` before any `await`, then focuses the game container. Add the key hint line "F fullskärm" under the same condition, and the class `is-fullscreen` on `.game`. Depends on T005, T007, T008.
- [X] T010 [US1] In `src/DropZone.Web/Pages/Game.razor.css`: style the side panel button like `.sound` (icon and "Fullskärm"); hide `.touch-fullscreen` outside the phone layout and `.fullscreen` inside it; in the phone layout give `.touch-fullscreen` a 44 × 44 target that hangs below the status row without changing the row's height (R5), after the speaker icon; place `.title-fullscreen` in the top right corner of `.game`, clear of `env(safe-area-inset-top)` and `env(safe-area-inset-right)`, at least 44 × 44 under `(pointer: coarse)`, with a visible focus outline.
- [X] T011 [US1] In `src/DropZone.Web/Pages/Game.razor.css` add the fullscreen cell size of R5 under `@media (pointer: fine), (pointer: none), (orientation: landscape)`: `.game.is-fullscreen` with `--cell: max(8px, round(down, min(100vh / 25, 100vw / 24), var(--dot) * 8))`, `--dot: 1px`, and `resolution` queries setting `--dot` to 0.8px, `calc(1px / 1.5)`, `calc(1px / 1.75)` and 0.5px at 1.25, 1.5, 1.75 and 2 dppx; round `--font-px` to `var(--dot)` there. Leave the window formula unchanged.
- [X] T012 [US1] Add "Fullskärm" and "F" strings used by the page to `UiStrings` in `tests/DropZone.Core.Tests/Presentation/PixelFontTests.cs`. Run `dotnet build DropZone.slnx` and `dotnet test DropZone.slnx`, then quickstart V2–V7 in desktop Chrome and phone emulation. If the side panel is cut off in V3, tighten the key hint spacing in `Game.razor.css`; ask the owner before any larger change.

**Checkpoint**: Fullscreen works on computers and in Android emulation.

---

## Phase 3: User Story 2 - A heading that belongs to the play area (Priority: P2)

**Goal**: The game screen's heading is centered over the play field.

**Independent Test**: Quickstart V1.

- [X] T013 [US2] In `src/DropZone.Web/Pages/Game.razor` move the game screen's `h1.title` into `.board` as its first child. In `src/DropZone.Web/Pages/Game.razor.css` make `.board` a grid of two `auto` columns (column gap `calc(var(--px) * 6)`, row gap `calc(var(--px) * 4)`): heading in column 1 row 1, centered; `.play-field` in column 1 row 2; `.hud` in column 2 row 2, top aligned. In the phone layout set `.board` back to `display: flex` (column) and replace the selector `.game > h1.title:not(.logo)` with one that hides the heading inside `.board`. The title screen logo is unchanged (contracts/ui.md "Heading").
- [X] T014 [US2] Run `dotnet build DropZone.slnx` and `dotnet test DropZone.slnx`, then quickstart V1 in a window and in fullscreen, V3 again, and check at 360 × 550 that the phone layout is as before.

**Checkpoint**: Heading centered; phone unchanged.

---

## Phase 4: User Story 3 - The game on the iPhone home screen (Priority: P3)

**Goal**: The game can be added to the iPhone home screen, opens without bars, and the button in
iPhone Safari explains how. Needs US1.

**Independent Test**: Quickstart V9–V11.

### Tests (write FIRST, confirm they FAIL) ⚠️

- [X] T015 [P] [US3] Create `tests/DropZone.Core.Tests/HelpPanelTests.cs` for C51–C53 (`data-model.md` → `GameSession.HelpOpen`, "GameSession additions"): every row of the transition table with its sound commands; same blocks and score after close; opening twice and closing when closed; `Start`, `Restart`, `TogglePause`, `PressStart` inert while open; `ToggleMute` while open keeps its setting after close; `Advance` while open moves nothing; `AdvanceIntro` still runs on the title screen.
- [X] T016 [P] [US3] Create `tests/DropZone.Core.Tests/Presentation/HomeScreenAssetTests.cs` for C54, reading files with `RepoPaths`: parse `wwwroot/manifest.webmanifest` as JSON (`name`, `short_name`, `display`, relative `start_url`, `scope`, icon `src`; `theme_color` and `background_color` equal to `--c-ink`; icons 192 and 512); read each PNG `wwwroot/img/icon-180.png`, `icon-192.png`, `icon-512.png` (IHDR size, 8-bit RGB or RGBA, inflate with `ZLibStream`, undo the line filters, every pixel opaque and in the 16 palette colors); check in `wwwroot/index.html` the manifest link, `apple-touch-icon`, `apple-mobile-web-app-capable` = yes, `mobile-web-app-capable` = yes, `apple-mobile-web-app-title` = DropZone, `apple-mobile-web-app-status-bar-style` = black and `theme-color`, none with an address starting with `/`.
- [X] T017 [P] [US3] Add the help panel strings of contracts/ui.md "Help panel" to `UiStrings` in `tests/DropZone.Core.Tests/Presentation/PixelFontTests.cs`; add any missing glyph to `src/DropZone.Core/Presentation/PixelFont.cs` only after seeing the test fail.

### Implementation

- [X] T018 [US3] Add `HelpOpen`, `OpenHelp` and `CloseHelp` to `src/DropZone.Core/GameSession.cs` per R4, contracts/core-api.md and `data-model.md` → `GameSession.HelpOpen`, "GameSession additions". Make T015 pass.
- [X] T019 [P] [US3] Create `src/DropZone.Web/wwwroot/img/icon.svg` (32 × 32 grid, `shape-rendering="crispEdges"`, ink background, brick frame inset 4 from each edge, a beveled T block falling toward a row of beveled blocks; R7), render it with headless Chrome to `icon-192.png`, `icon-512.png` and `icon-180.png` (160 centered on ink) in the same folder, per quickstart "Rendering the icons", with temporary files outside the repository, and look at the results. Create `src/DropZone.Web/wwwroot/manifest.webmanifest` and add the tags of R6 to `src/DropZone.Web/wwwroot/index.html`. Make T016 pass.
- [X] T020 [US3] Create `src/DropZone.Web/Components/HomeScreenHelp.razor` and `HomeScreenHelp.razor.css` per contracts/ui.md "Help panel": parameter `EventCallback OnClose`, own pixel share symbol, wraps within 360 wide, clear of safe areas, "Stäng" button at least 44 high, `@onpointerdown` on the backdrop reaching nothing behind it.
- [X] T021 [US3] In `src/DropZone.Web/Pages/Game.razor` (and `Game.razor.css` if needed): show the three fullscreen buttons and the key hint also for the offer `HomeScreenHelp`, with the name "Fullskärm"; button and F then call `OpenHelp`, release held keys and touches, and reset the clock; show `HomeScreenHelp` while `HelpOpen`; while open, `OnKeyDown` acts only on Escape and F (close) and M, and movement keys are ignored; closing calls `CloseHelp`, resets the clock and focuses the game container. Run `dotnet build DropZone.slnx` and `dotnet test DropZone.slnx`, then check the panel in phone emulation with an iPhone user agent at 360 × 550 and 390 × 844 (open during play, close; open while paused, close; on the title screen), and that with `display-mode: standalone` no button is shown.

**Checkpoint**: All three stories work in emulation.

---

## Phase 5: Polish & Cross-Cutting Concerns

- [X] T022 [P] Add the fullscreen icon, share symbol and home screen icon (SVG and PNG files) to `CREDITS.md`. Publish in Release to a new folder outside the repository and check that what a game load downloads (without the PNG icons) grew by less than 10 KB against T001, and that the published `index.html` and import map resolve `js/fullscreen.js`.
- [X] T023 Run quickstart V1–V7 and "Regression" in full, compare cell sizes and controller height with T001, and check the browser console for errors. Run V2 also in Firefox if installed; otherwise report it as not run.
  - T022 result: +10 261 B, 21 B over 10 KiB (plan.md "Measured"). T023: Firefox not installed,
    not run.
- [ ] T024 Quickstart V8–V11 on a real Android phone and iPhone (done by the owner before merge). Leave open until the owner reports the result.
  - 2026-12-04: the owner reports Android and computer tested, all working, and asked for the
    merge. iPhone (V9–V11) not reported.

---

## Dependencies & Execution Order

- T001 → everything.
- US1: T002 and T003 in parallel → T004, T005; T006 → T007; T008; then T009 → T010 → T011 →
  T012.
- US2: independent of US1 in behavior, but edits `Game.razor` and `Game.razor.css`, so run it
  after US1. T013 → T014.
- US3: after US1 (and after US2 to avoid edits of the same files at once). T015–T017 in
  parallel; T018 after T015; T019 after T016; T020 after T017; T021 after T018 and T020.
- Polish: after all stories.

## Parallel Example: User Story 1

```text
T002 and T003 (two test files)
Then T004, T005, T006 and T008 (four new files)
```

US3: T015, T016 and T017 together. US2 has no parallel tasks.

## Implementation Strategy

1. **MVP**: T001–T012. Fullscreen by button and F; stop and check.
2. Add US2 (T013–T014): centered heading.
3. Add US3 (T015–T021): home screen, icon and iPhone panel.
4. Polish (T022–T024). Commit, push and merge only with the owner's approval (Constitution IV).

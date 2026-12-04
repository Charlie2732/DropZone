---

description: "Task list for feature 004-start-screen"
---

# Tasks: Splash Screen, Title Screen and Pause

**Input**: Design documents from `/specs/004-start-screen/`

**Prerequisites**: plan.md, spec.md, research.md, data-model.md, contracts/, quickstart.md

**Tests**: Included. Constitution I (Test-First, NON-NEGOTIABLE) requires a failing test before
the code for every rule. Run each test task and see it fail (a compile error for a missing type
or member counts) before its implementation starts. Razor, CSS and JS are checked manually with
[quickstart.md](./quickstart.md).

**Organization**: One phase per user story (US1 title screen, US2 pause, US3 splash). Each phase
ends with `dotnet test DropZone.slnx` passing and the game running.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: Can run in parallel (different files, no dependencies on incomplete tasks)
- **[Story]**: The user story the task belongs to (US1–US3)
- `C23`–`C28` are in [contracts/core-api.md](./contracts/core-api.md), page rules in
  [contracts/ui.md](./contracts/ui.md), JS exports in
  [contracts/audio-interop.md](./contracts/audio-interop.md). Field rules are cited as
  `data-model.md` → `Entity.field`.
- All CSS colors come from `src/DropZone.Web/wwwroot/css/palette.css` (003 contract C22).
- All new on-screen text is drawn with `PixelText`.

---

## Phase 1: Setup

- [X] T001 Run `dotnet test DropZone.slnx` from the repository root on branch `004-start-screen` and confirm the baseline (283 passing).

**Foundational phase**: none. `GameSession` is created in US1, the first story that needs it.

---

## Phase 2: User Story 1 - Title screen with Start (Priority: P1) 🎯 MVP

**Goal**: The page opens on a title screen; a game and its music begin only on Start or Enter.

**Independent Test**: Quickstart V5, V6 and V15; on loading, nothing falls and nothing sounds.

**Note**: In this phase a new session starts directly on a ready title. US3 puts the splash and
fade in front of it.

### Tests (write FIRST, confirm they FAIL) ⚠️

- [X] T002 [P] [US1] In `tests/DropZone.Core.Tests/Audio/SoundDirectorTests.cs`, replace every test of `OnInteraction` and `HasInteracted` with tests for the `OnGameStart`, `OnRestart`, `ToggleMute` and `Replay` rows of C24 that do not involve pause (`data-model.md` → `SoundDirector.MusicPlaying`). Rewrite other tests there that used `OnInteraction` as setup to use `OnGameStart`; keep their assertions about mute, locks and game over.
- [X] T003 [P] [US1] Create `tests/DropZone.Core.Tests/GameSessionTests.cs` for C26, C28 and the restart part of C27. Build sessions through one private helper that returns a session on a ready title. Cover: `Advance` and `Restart` on the title change nothing and return no commands; `Start` gives `Screen.Game`, a fresh game (empty stack, score 0, rows 0, level 1) and `StartMusic`; a second `Start` does nothing; `ToggleMute` works on title and game and a mute set on the title still holds after `Start` (`data-model.md` → `GameSession.Muted`); `Advance` returns one `PlayEffect` per lock and `StopMusic` exactly once at game over (inject a `FallingBlockGame` using `GameTestHelpers`); `Restart` after game over gives `StartMusic`.
- [X] T004 [P] [US1] In `tests/DropZone.Core.Tests/Presentation/PixelFontTests.cs`, add `"Start"` and `"© 2026 DUTCH GAME STUDIOS"` to `UiStrings`, and add `©` to the characters checked by `C21_each_glyph_stays_inside_5_by_7_and_only_space_is_empty`.

### Implementation

- [X] T005 [P] [US1] Draw an own 5 × 7 `©` glyph in `src/DropZone.Core/Presentation/PixelFont.cs`. Make T004 pass.
- [X] T006 [US1] In `src/DropZone.Core/Audio/SoundDirector.cs`, remove `OnInteraction` and `HasInteracted`, add `OnGameStart`, and make `OnRestart` follow C24 without any interaction condition. Make T002 pass.
- [X] T007 [US1] Create `src/DropZone.Core/Screen.cs` (`Splash`, `Title`, `Game`; `data-model.md` → `Screen`) and `src/DropZone.Core/GameSession.cs` with the C26/C28 members of contracts/core-api.md: `Screen`, `TitleReady`, `Game`, `Muted`, `Start`, `Advance` (returns `SessionUpdate`), `Restart`, `ToggleMute`, `ReplaySound`. For now the constructor sets `Screen.Title` with `TitleReady` true. Move the lock-event and game-over sound handling from `AfterGameChange` in `src/DropZone.Web/Pages/Game.razor` into `Advance`. Make T003 pass.
- [X] T008 [US1] Rewire `src/DropZone.Web/Pages/Game.razor` to a `GameSession` (replacing its own `FallingBlockGame`, `SoundDirector`, `_wasGameOver` and `AfterGameChange`). Remove `OnPointerDown` and its handler attribute. Render by `Screen` inside the unchanged `data-testid="game"` container: the title screen per contracts/ui.md (without fade), or the existing game markup. Keys follow the contracts/ui.md input table: `Enter` → `Start`, `R` → `Restart`, `M` → `ToggleMute`, arrows go to `Session.Game` only on the game screen; repeats stay ignored. The Start button calls `Start` and then focuses the container (research.md R5). The loop calls `Advance` and sends its commands; `Start` and `Restart` reset `_lastTick`. `LoadAudioAsync` uses `ReplaySound`.
- [X] T009 [US1] Add title screen styles to `src/DropZone.Web/Pages/Game.razor.css`: "DropZone" much larger than any other text (`--font-px: calc(var(--px) * 3)`), a Start button with the same bevel, hover and focus style as `.restart`, and the copyright line at the bottom of the screen with `--font-px` of at least 2px. Everything stays whole-pixel sized and fits at the smallest `--cell`.

**Checkpoint**: `dotnet test` passes; the title screen starts the game.

---

## Phase 3: User Story 2 - Pause and resume (Priority: P2)

**Goal**: P or a button freezes game and music, shows "PAUS", and resumes exactly.

**Independent Test**: Quickstart V7–V14 and V17.

**Depends on**: US1 (`GameSession`).

### Tests (write FIRST, confirm they FAIL) ⚠️

- [X] T010 [P] [US2] Create `tests/DropZone.Core.Tests/PauseTests.cs` for C23 (`data-model.md` → `GameStatus`), using `GameTestHelpers.Snapshot`: nothing changes during a long `Advance` or on movement input while paused; held direction and soft drop are released; after `Resume` the next step comes after exactly the remaining time; `Pause` and `Resume` return `false` when they do not apply, including at game over; `Restart` while paused gives `Running`.
- [X] T011 [P] [US2] In `tests/DropZone.Core.Tests/Audio/SoundDirectorTests.cs`, add the pause rows of C24: `OnPause`, `OnResume`, repeats, `OnRestart` while paused (`StopMusic`, `StartMusic`, `ResumeAudio`), `ToggleMute` while paused and `Replay` order (`data-model.md` → `SoundDirector.Paused`).
- [X] T012 [P] [US2] In `tests/DropZone.Core.Tests/GameSessionTests.cs`, add C27: `TogglePause` on the title and at game over does nothing; on the game screen it alternates `PauseAudio` and `ResumeAudio` and the game status; `Advance` while paused changes nothing; `Restart` while paused gives a running game and ends with `ResumeAudio`.
- [X] T013 [P] [US2] In `tests/DropZone.Core.Tests/Presentation/PixelFontTests.cs`, add `"Paus"`, `"Fortsätt"`, `"PAUS"` and `"P paus"` to `UiStrings`.

### Implementation

- [X] T014 [P] [US2] Add `Paused` to `src/DropZone.Core/GameStatus.cs`, and `IsPaused`, `Pause` and `Resume` to `src/DropZone.Core/FallingBlockGame.cs` (research.md R2). `Advance`, `PressHorizontal`, `Rotate` and `SetSoftDrop` act only while `Running`. Make T010 pass.
- [X] T015 [P] [US2] Add `PauseAudio` and `ResumeAudio` to `src/DropZone.Core/Audio/AudioCommand.cs`, and `Paused`, `OnPause`, `OnResume` and the paused cases of `OnRestart` and `Replay` to `src/DropZone.Core/Audio/SoundDirector.cs`. Make T011 pass.
- [X] T016 [US2] Add `TogglePause` to `src/DropZone.Core/GameSession.cs`. Depends on T014 and T015. Make T012 pass.
- [X] T017 [P] [US2] Add `pauseAudio` and `resumeAudio` to `src/DropZone.Web/wwwroot/js/audio.js` per contracts/audio-interop.md, and make the `visibilitychange` and first-gesture handlers resume only when not paused.
- [X] T018 [US2] Map the two new commands in `src/DropZone.Web/Audio/AudioPlayer.cs`. Depends on T015 and T017.
- [X] T019 [US2] In `src/DropZone.Web/Pages/Game.razor`, add the pause button, the pause overlay, the `P paus` hint line and the `P`/`p` key per contracts/ui.md. Wrap the play area in a positioned container for the overlay so the 231 cells are unchanged. The button focuses the container after a click; resuming and restarting reset `_lastTick`. Depends on T016 and T018.
- [X] T020 [US2] In `src/DropZone.Web/Pages/Game.razor.css`, style the pause button (like `.sound`) and the overlay (centered over the play area, solid `--c-ink` panel with a pixel bevel, "PAUS" in `--c-paper` and larger than HUD text).

**Checkpoint**: `dotnet test` passes; pause works with key and button.

---

## Phase 4: User Story 3 - Studio splash screen (Priority: P3)

**Goal**: A 3-second studio splash, then the title screen fades in.

**Independent Test**: Quickstart V1–V4.

**Depends on**: US1.

### Tests (write FIRST, confirm they FAIL) ⚠️

- [X] T021 [P] [US3] In `tests/DropZone.Core.Tests/GameSessionTests.cs`, add C25 (`data-model.md` → `Screen`, `GameSession.TitleReady`): a new session is on `Splash`; boundaries just before and at 3 s and 4 s; one large call and many small calls give the same result; `AdvanceIntro` returns `true` only when `Screen` or `TitleReady` changes; `Start` during splash and fade does nothing; negative time throws `ArgumentOutOfRangeException`. Change the ready-title helper to call `AdvanceIntro(SplashDuration + TitleFadeDuration)`.
- [X] T022 [P] [US3] In `tests/DropZone.Core.Tests/Presentation/PixelFontTests.cs`, add `"DUTCH GAME"`, `"STUDIOS"` and `"presents"` to `UiStrings`.

### Implementation

- [X] T023 [US3] In `src/DropZone.Core/GameSession.cs`, start on `Screen.Splash` and add `SplashDuration`, `TitleFadeDuration` and `AdvanceIntro` (research.md R4). Make T021 pass.
- [X] T024 [US3] In `src/DropZone.Web/Pages/Game.razor`, render the splash screen per contracts/ui.md. In the loop, outside the game screen call `AdvanceIntro` with the gap capped at `MaxGap` and re-render when it returns `true`; on the game screen keep discarding gaps above `MaxGap`.
- [X] T025 [US3] In `src/DropZone.Web/Pages/Game.razor.css`, center the splash text (studio name larger than "presents") and give the title screen a 1 s opacity fade-in with `steps(8)`.

**Checkpoint**: `dotnet test` passes; splash → fade → title → game.

---

## Phase 5: Polish & Cross-Cutting

- [X] T026 Run `dotnet test DropZone.slnx -c Release` and `dotnet publish src/DropZone.Web/DropZone.Web.csproj -c Release` to a folder outside the repository; confirm no warnings introduced by this feature and download growth of at most about 5 KB against `main` (plan.md Constraints).
- [X] T027 Run `dotnet run --project src/DropZone.Web` and walk through V1–V17 in `specs/004-start-screen/quickstart.md`, in a Chromium browser and V1, V5, V8 in Firefox. Record any step that could not be checked, in particular anything that needs listening, for the owner.

---

## Dependencies & Execution Order

```text
T001 → US1 (T002–T009) → US2 (T010–T020)
                       ↘ US3 (T021–T025)
US2 + US3 → Polish (T026–T027)
```

- US2 and US3 are independent in behavior but both edit `GameSession.cs`, `Game.razor`,
  `Game.razor.css` and two test files, so do them one after the other (US2 first).
- Within a story: tests, then Core, then web.

## Parallel Opportunities

- **US1**: T002, T003, T004 together; then T005 alongside T006.
- **US2**: T010–T013 together; then T014, T015 and T017 together.
- **US3**: T021 and T022 together.

## Implementation Strategy

1. **MVP**: T001–T009. The game now waits for the player; stop and try it.
2. Add pause (US2) and check it.
3. Add the splash (US3) and check it.
4. Polish.

Commit only with the owner's approval (Constitution IV).

---

## Verification results (2026-12-04)

- `dotnet build` and `dotnet test` (Release): no warnings, 323 tests passing (baseline 283).
- `dotnet test` does not compile `DropZone.Web`; run `dotnet build DropZone.slnx` as well.
- Download growth: see the implementation summary against the "about 5 KB" target (T026).
- V1–V17 run by script in headless Edge: all pass. Hidden tab (V10, V11) was simulated, zoom
  (V16) was emulated with the device scale factor, and sound was checked only through the audio
  context's state and clock.
- V10 found and led to a fix: returning to the tab restarted the audio of a paused game.
- **Left for the owner**: listening (music silent on title, continues correctly after pause),
  a real tab switch, real browser zoom, and V1, V5, V8 in Firefox (not installed here).

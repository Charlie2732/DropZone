---
description: "Task list for feature 007-explosions"
---

# Tasks: Row Explosions and Fair Shape Order

**Input**: Design documents from `/specs/007-explosions/`

**Prerequisites**: plan.md, spec.md, research.md, data-model.md, contracts/, quickstart.md

**Tests**: Included. Constitution I (Test-First, NON-NEGOTIABLE) requires a failing test before
the code for every rule. Run each test task and see it fail (a compile error for a missing type
or member counts) before its implementation starts. Razor and CSS are checked manually with
[quickstart.md](./quickstart.md).

**Organization**: One phase per user story (US1 stop, blink and particles; US2 shape rounds;
US3 shake and "BOOM!"). Each phase ends with `dotnet build DropZone.slnx` and
`dotnet test DropZone.slnx` passing. `dotnet test` alone does not compile `DropZone.Web`.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: Can run in parallel (different files, no dependencies on incomplete tasks)
- **[Story]**: The user story the task belongs to (US1–US3)
- `C39`–`C48` are in [contracts/core-api.md](./contracts/core-api.md), page rules in
  [contracts/ui.md](./contracts/ui.md), decisions `R1`–`R7` in [research.md](./research.md).
  Field rules are cited as `data-model.md` → `Entity.field`.
- All CSS colors come from `src/DropZone.Web/wwwroot/css/palette.css` (003 contract C22); no
  `rgb()`, `color-mix()` or other new color values. No new JavaScript.
- All new on-screen text is drawn with `PixelText`.
- Numbers written into `style` attributes use `CultureInfo.InvariantCulture`.

---

## Phase 1: Setup

- [X] T001 Before changing code, run `dotnet build DropZone.slnx` and `dotnet test DropZone.slnx` from the repository root on branch `007-explosions` and confirm the baseline (469 passing). Publish `src/DropZone.Web/DropZone.Web.csproj` in Release to a new folder outside the repository and note the size of its `wwwroot`, for T024. With the unchanged game in phone emulation at 360 × 550, 375 × 667, 390 × 844 and 430 × 930, note the size of one play area cell, for quickstart V9.

**Foundational phase**: none. US1 and US2 are independent; US3 builds on US1.

---

## Phase 2: User Story 1 - Cleared rows blink and explode (Priority: P1) 🎯 MVP

**Goal**: A clearing lock stops the game for 0.3 s while the rows flash, then they burst into
particles while play goes on.

**Independent Test**: Quickstart V1, V4–V7.

### Tests (write FIRST, confirm they FAIL) ⚠️

- [X] T002 [US1] Add `FinishClear(FallingBlockGame)` to `tests/DropZone.Core.Tests/GameTestHelpers.cs` (advances `FallingBlockGame.RowClearDelay` when `Clearing` is set) and create `tests/DropZone.Core.Tests/RowClearStopTests.cs` for C41–C44 (`data-model.md` → `RowClear.Rows`, `RowClear.Cells`, `FallingBlockGame.Clearing`, "States"). Cover: score, rows, level, speed and lock event at the lock; full rows still in the stack with the just locked cells; `Current` and `Landing` null, `NextShape` unchanged, soft drop off; nothing happens at 299 ms, removal and spawn at 300 ms; one large `Advance` equals many small ones (`Snapshot`); non-adjacent rows; a lock without full rows spawns at once; game over after the stop when the block does not fit; left/right/rotate during the stop move nothing and queue nothing; direction held through or pressed during the stop repeats after its remaining delay; released one does not; soft drop pressed and held during the stop applies to the new block, pressed and released does not; pause freezes the stop, resume finishes it; restart during the stop gives an empty stack, `Clearing` null and no effects.
- [X] T003 [P] [US1] Create `tests/DropZone.Core.Tests/RowClearTimelineTests.cs` for C45 (`data-model.md` → `ActiveClear.Id`, `ActiveClear.Clear`, `ActiveClear.Age`, `ActiveClear.Flashes`). Test `RowClearTimeline` directly (age 0 on add, steps of 50 ms, `Advance` true only when a step passes or an effect ends, removal at 900 ms, several effects with own ids and ages, flash budget: a second clear 300 ms later gets 1 flash, a third at 600 ms gets 0, one added more than 1 s after the last flash gets 2, `Clear` also resets the budget) and through the game (`Effects` filled at the lock, frozen while paused, still ageing after game over, `Advance` true when only an effect changed).
- [X] T004 [P] [US1] Create `tests/DropZone.Core.Tests/Presentation/RowClearAnimationTests.cs` for C46 and C47 (`data-model.md` → "Timeline of one clear", `Particle.X`, `Particle.Y`, `Particle.VelocityX`, `Particle.VelocityY`, `Particle.Shape`): `IsLit` at each step for 2, 1 and 0 flashes; `RowOpacity`; `BurstSeconds`; `ParticleOpacity` never rising and 0 at 900 ms; four particles per cell of a one-row and a four-row clear, each inside its cell, with its shape, within the speed limits, equal on a second call, with differing velocities.
- [X] T005 [P] [US1] Add to `tests/DropZone.Core.Tests/GameSessionTests.cs`: the row-clear sound is returned by the advance that locks; `TogglePause`, `ToggleMute` and `Restart` work during the stop; when the block after the stop does not fit, that advance stops the music and plays no extra effect.

### Implementation

- [X] T006 [P] [US1] Create `src/DropZone.Core/RowClear.cs` with `ClearedCell` and `RowClear` per contracts/core-api.md, and add to `src/DropZone.Core/BlockStack.cs` a method that returns the full rows as a `RowClear` (or null) without changing the stack (`data-model.md` → `RowClear.Rows`, `RowClear.Cells`). Keep `ClearFullRows`.
- [X] T007 [US1] Create `src/DropZone.Core/RowClearTimeline.cs` with `ActiveClear` per contracts/core-api.md and R5 (`data-model.md` → `ActiveClear.Id`, `ActiveClear.Age`, `ActiveClear.Flashes`): exact ages kept inside, `Active` shows them rounded down to `Step`, oldest first. Ids keep rising across `Clear`. Make the direct tests of T003 pass.
- [X] T008 [US1] Change `src/DropZone.Core/FallingBlockGame.cs` per R2 (`data-model.md` → `FallingBlockGame.Clearing`, `FallingBlockGame.Effects`): add `RowClearDelay`, `Clearing`, `Effects`; a lock with full rows scores and records its event, turns soft drop off, sets `Current` to null, sets `Clearing` and adds it to the timeline; `Advance` first spends time on the clear timer, then removes the rows, resets the fall timer and spawns; the timeline advances with every consumed slice of time, also the rest after the loop and after game over, never while paused; `PressHorizontal` and `SetSoftDrop` remember held input during the stop without moving; `Restart` clears timer, `Clearing` and timeline. Update the class comments. Make T002, T003 and T005 pass.
- [X] T009 [US1] Update existing tests under `tests/DropZone.Core.Tests/` that expect removed rows or a new block right after a clearing lock (start with `RowClearingGameTests.cs`, `LockEventTests.cs`, `GameSessionTests.cs`, `GameOverTests.cs`, `LandingTests.cs`) by calling `FinishClear`. Do not change expected stacks, scores or sounds. Then run `dotnet test DropZone.slnx`.
- [X] T010 [P] [US1] Create `src/DropZone.Core/Presentation/RowClearAnimation.cs` with `Particle`, `IsLit`, `RowOpacity`, `Particles`, `BurstSeconds` and `ParticleOpacity` per contracts/core-api.md, R6 and `data-model.md` → `Particle`. Particles: quarter `i` (qx = i % 2, qy = i / 2) starts at `X = col + 0.125 + 0.5·qx`, `Y = row + 0.125 + 0.5·qy`; speeds from the offset to the middle column, the quarter and a fixed hash of column, row and `i`, clamped to the limits. `ParticleOpacity`: 1 up to 500 ms of age, then linear to 0 at 900 ms. Make T004 pass.
- [X] T011 [US1] Move `ShapeClass` from `src/DropZone.Web/Pages/Game.razor` to a new static class in `src/DropZone.Web/Components/ShapeStyle.cs`, and create `src/DropZone.Web/Components/RowClearParticles.razor`: parameter `RowClear Clear`, one `div.particle` with the shape class per `RowClearAnimation.Particles` item and `--x`, `--y`, `--vx`, `--vy` in its style; override `ShouldRender` to return false so it renders once.
- [X] T012 [US1] Create `src/DropZone.Web/Components/RowClearParticles.razor.css`: each particle absolutely placed, `calc(var(--px) * 2)` square in `var(--shape)`, offset by the frame (`var(--cell)`), moved with `transform: translate(…)` by `(x + vx·t) · var(--cell)` and `(y + vy·t + 12·t²) · var(--cell)`, `t` = inherited `--t`, each rounded to `var(--px)`. In `src/DropZone.Web/Pages/Game.razor.css` let the `.shape-…` rules also reach the component with `::deep`.
- [X] T013 [US1] In `src/DropZone.Web/Pages/Game.razor`: extend `CellClass` so cells in `Round.Clearing.Rows` get `clearing`, plus `flash` when `IsLit` of the newest effect (contracts/ui.md "Play area cells"); set `--row-opacity` on the play area; inside `.play-field`, after the play area and before the pause announcer, add for each effect with a `BurstSeconds` a `div.burst` (`@key` = id, `data-testid="burst"`, `aria-hidden="true"`, `--t` and `opacity` in its style) holding `RowClearParticles`.
- [X] T014 [US1] In `src/DropZone.Web/Pages/Game.razor.css`: `.cell.block.flash` in `--c-paper` with `--c-mist` shade (wins over the shape classes), `.burst` absolute over the whole play field, `overflow: hidden`, `pointer-events: none`; under `@media (prefers-reduced-motion: reduce)` hide `.burst`, make `flash` keep the cell's own colors and give `.clearing` `opacity: var(--row-opacity)` (R7).
- [X] T015 [US1] Check every other use of `FallingBlockGame.Current` in `src/` treats null as "game over or clearing" correctly, run `dotnet build DropZone.slnx` and `dotnet test DropZone.slnx`, then quickstart V1 and V4–V7 (V2's rows only; shake and text come in US3).

**Checkpoint**: Rows flash and explode on computer and phone.

---

## Phase 3: User Story 2 - A fair order of shapes (Priority: P2)

**Goal**: Shapes come in shuffled rounds of seven; every new game starts a new round.

**Independent Test**: Quickstart V8.

### Tests (write FIRST, confirm they FAIL) ⚠️

- [X] T016 [P] [US2] Create `tests/DropZone.Core.Tests/ShapeBagTests.cs` for C39 (`data-model.md` → `ShapeBag.remaining`) with seeded `Random`: 1 001 rounds each holding all seven; never three equal in a row and at most 12 others between two of a kind; over many seeds every shape at every place of the first round; equal seeds give equal draws; `Reset` mid-round starts a full round.
- [X] T017 [P] [US2] In `tests/DropZone.Core.Tests/NextShapeTests.cs`, replace the two restart tests of C35 per C40: with an injected source, restart while running, paused or over draws a fresh current and next shape; with the default source (`new FallingBlockGame()`), the first seven blocks are all different, checked over many games and after restarts at several points within a round, and `NextShape` is the block that comes next across the round border (call `Restart` before the stack gets high).

### Implementation

- [X] T018 [US2] Create `src/DropZone.Core/ShapeBag.cs` per R1 and `data-model.md` → `ShapeBag.remaining`. Make T016 pass.
- [X] T019 [US2] In `src/DropZone.Core/FallingBlockGame.cs`, use a `ShapeBag(Random.Shared)` when no `nextShape` source is given; `Restart` resets it and clears `NextShape` before spawning (C40). Update comments that mention the kept queued shape. Make T017 pass, then run `dotnet build DropZone.slnx` and `dotnet test DropZone.slnx` and quickstart V8.

**Checkpoint**: Fair order in every game.

---

## Phase 4: User Story 3 - "BOOM!" for four rows at once (Priority: P3)

**Goal**: Four rows shake the play area and show "BOOM!". Needs US1.

**Independent Test**: Quickstart V2 and V3.

### Tests (write FIRST, confirm they FAIL) ⚠️

- [X] T020 [US3] Add tests for C48 to `tests/DropZone.Core.Tests/Presentation/RowClearAnimationTests.cs` (every step for 1–4 rows) and add `"BOOM!"` to `UiStrings` in `tests/DropZone.Core.Tests/Presentation/PixelFontTests.cs` (a guard that passes at once).

### Implementation

- [X] T021 [US3] Add `ShakeOffset` and `ShowsBoom` to `src/DropZone.Core/Presentation/RowClearAnimation.cs`; the offsets at ages 300–550 ms are +0.5, −0.4, +0.3, −0.2, +0.15, −0.1 cells. Make T020 pass.
- [X] T022 [US3] In `src/DropZone.Web/Pages/Game.razor`, give `.play-field` the class `shaking` and `--shake` while an effect has a non-zero offset, and add the "BOOM!" element of contracts/ui.md "Four rows" (`data-testid="boom"`, `PixelText`) after the burst layers and before the pause announcer.
- [X] T023 [US3] In `src/DropZone.Web/Pages/Game.razor.css`: `.play-field.shaking` moved sideways by `--shake · var(--cell)` in whole pixels, not under reduced motion; "BOOM!" centered over the play area, `--font-px: calc(var(--px) * 2)`, `--c-amber` with a one-art-pixel `--c-ink` edge made of `drop-shadow` filters, `pointer-events: none`; check desktop and 360 × 550. Run `dotnet build DropZone.slnx` and `dotnet test DropZone.slnx`, then quickstart V2 and V3.

**Checkpoint**: All three stories work.

---

## Phase 5: Polish & Cross-Cutting Concerns

- [X] T024 Publish in Release to a new folder outside the repository and check that `wwwroot` grew by less than 10 KB against T001. In that build, record a four-row clear in the browser's performance tool with 4× CPU slowdown and note the longest render step (plan: well under 50 ms).
- [X] T025 Run quickstart V1–V9 in full, compare the cell sizes with T001, check the browser console for errors, and repeat the checks of `specs/006-next-and-ghost/quickstart.md` V1–V7.
- [ ] T026 Quickstart V10 on real phones (done by the owner before merge). Leave open until the owner reports the result.

---

## Dependencies & Execution Order

- T001 → everything.
- US1: T002 first (helper); T003–T005 in parallel; T006 → T007 → T008 → T009; T010 after T006;
  T011 → T012; T013 after T008, T010, T011; T014 → T015.
- US2: independent of US1 in behavior, but T019 edits `FallingBlockGame.cs` like T008, so run
  it after US1. T016 and T017 in parallel.
- US3: after US1. T020 → T021 → T022 → T023.
- Polish: after all stories.

## Parallel Example: User Story 1

```text
After T002: T003, T004, T005 (three different test files)
After T006: T010 (RowClearAnimation.cs) beside T007 and T008
```

US2: T016 and T017 together. US3 has no parallel tasks.

## Implementation Strategy

1. **MVP**: T001–T015. Rows blink and explode; stop and check on computer and phone.
2. Add US2 (T016–T019): fair shape order.
3. Add US3 (T020–T023): shake and "BOOM!".
4. Polish (T024–T026). Commit, push and merge only with the owner's approval (Constitution IV).

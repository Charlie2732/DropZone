---

description: "Task list for feature 002-playable-game"
---

# Tasks: Playable Game

**Input**: Design documents from `/specs/002-playable-game/`

**Prerequisites**: plan.md, spec.md, research.md, data-model.md, contracts/, quickstart.md

**Tests**: Included. Constitution I (Test-First, NON-NEGOTIABLE) requires a failing test before
the code for every game rule. Every test task below MUST be run and seen failing before its
implementation task starts.

**Organization**: Tasks are grouped by the four user stories in spec.md (US1–US4, P1–P4). Each
phase ends in a build where `dotnet test` passes and the game runs.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: Can run in parallel (different files, no dependencies on incomplete tasks)
- **[Story]**: The user story the task belongs to (US1–US4)
- Paths follow plan.md: `src/DropZone.Core/`, `src/DropZone.Web/`, `tests/DropZone.Core.Tests/`
- Guarantees `C1`–`C12` refer to [contracts/core-api.md](./contracts/core-api.md). Field rules
  are cited as `data-model.md` → `Entity.field`.

---

## Phase 1: Setup (Shared Infrastructure)

**Purpose**: Confirm the 001 baseline before changing it

- [X] T001 Run `dotnet build` and `dotnet test` from the repository root on branch `002-playable-game` and confirm that the 001 baseline (`DropZone.slnx`) builds and all existing tests in `tests/DropZone.Core.Tests/` pass; record the result in the implementation summary
- [X] T002 Add `<InternalsVisibleTo Include="DropZone.Core.Tests" />` to `src/DropZone.Core/DropZone.Core.csproj`, so that tests can preset board cells through internal helpers (research.md R12)

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: Grid, shapes, pieces, stack occupancy and the speed table. Every story uses them.

**⚠️ CRITICAL**: No user story work can begin until this phase is complete

### Tests (write FIRST, confirm they FAIL) ⚠️

- [X] T003 [P] Update `tests/DropZone.Core.Tests/PlayAreaTests.cs` for the new defaults and rules. Defaults are 11 × 21 with center 5 and bottom 20 (`data-model.md` → `PlayArea.Columns`, `PlayArea.Rows`). `rows < 4` throws `ArgumentOutOfRangeException`; even or non-positive columns still throw. `Contains(GridPosition)` is true inside the area and false for column −1, column = Columns, row −1 and row = Rows.
- [X] T004 [P] Create `tests/DropZone.Core.Tests/ShapesTests.cs` for C12:
  - `Shapes.All` has exactly 7 distinct kinds.
  - `BoxSize` is 2 for Square, 4 for Line and 3 for the rest.
  - Every `Cells(kind, r)` for r = 0..3 has 4 distinct cells inside the box, joined edge to edge.
  - Rotation 0 of every kind has a cell in box row 0, and matches the layouts in `data-model.md` → `Shapes.Cells`.
  - Each rotation equals the previous one turned clockwise by `(c, r) → (n−1−r, c)`; 4 rotations return the start.
  - The Square is the same in all rotations.
  - No two kinds are equal under any rotation, even after translation.
  - Rotation −1 or 4 throws `ArgumentOutOfRangeException`.
- [X] T005 [P] Create `tests/DropZone.Core.Tests/FallingPieceTests.cs`. `Cells` = `Origin` + `Shapes.Cells(Shape, Rotation)`. `Moved(dc, dr)` shifts `Origin` only. `RotatedClockwise()` goes from rotation 3 back to 0 and keeps `Origin`. The origin may be negative while cells are computed correctly (`data-model.md` → `FallingPiece.Rotation`, `FallingPiece.Origin`).
- [X] T006 [P] Create `tests/DropZone.Core.Tests/BlockStackTests.cs` (occupancy part):
  - A new stack is all `null`.
  - `IsFree` is false outside the play area and false on an occupied cell.
  - `Fits` is false if any of the 4 cells is outside or occupied.
  - `Lock` writes the piece's `ShapeKind` into exactly its 4 cells.
  - `Lock` of a piece that does not fit throws `InvalidOperationException` (`data-model.md` → `BlockStack` rule "no cell ever holds two blocks").
  - `Clear()` empties every cell.
  - Add a test-only internal `Set(GridPosition, ShapeKind?)` used by later tests.
- [X] T007 [P] Create `tests/DropZone.Core.Tests/ScoringTests.cs` (speed part, C11). `StepIntervalFor(1)` = 500 ms, `(2)` = 455 ms, `(10)` = 95 ms, `(11)` and `(50)` = 95 ms. Levels 1..10 are strictly decreasing. `SoftDropInterval(500 ms)` = 50 ms and `SoftDropInterval(95 ms)` = 9.5 ms. `StepIntervalFor(0)` throws (`data-model.md` → `Scoring.StepIntervalFor`, `Scoring.SoftDropInterval`).

### Implementation

- [X] T008 Update `src/DropZone.Core/PlayArea.cs`: defaults 11 × 21, `rows >= 4`, and add `Contains(GridPosition)` (`data-model.md` → `PlayArea.Columns`, `PlayArea.Rows`, `PlayArea.Contains`). Makes T003 pass.
- [X] T009 [P] Create `src/DropZone.Core/ShapeKind.cs`, `src/DropZone.Core/GameStatus.cs` and `src/DropZone.Core/HorizontalDirection.cs` with the enum values from contracts/core-api.md (`data-model.md` → `ShapeKind`, `GameStatus`, `HorizontalDirection`).
- [X] T010 Create `src/DropZone.Core/Shapes.cs`: rotation-0 layouts from `data-model.md` → `Shapes.Cells`, clockwise rotation formula from research.md R3, `All` and `BoxSize`. Rotations are computed once and cached as read-only lists. Makes T004 pass (depends on T009).
- [X] T011 Create `src/DropZone.Core/FallingPiece.cs` as a `readonly record struct` with `Cells`, `Moved` and `RotatedClockwise` (`data-model.md` → `FallingPiece.Shape`, `FallingPiece.Rotation`, `FallingPiece.Origin`, `FallingPiece.Cells`). Makes T005 pass (depends on T010).
- [X] T012 Create `src/DropZone.Core/BlockStack.cs` with an indexer, `IsFree`, `Fits`, `Lock`, `Clear` and an internal `Set` (`data-model.md` → `BlockStack`). Leave `ClearFullRows` for US3. Makes T006 pass (depends on T008, T011).
- [X] T013 [P] Create `src/DropZone.Core/Scoring.cs` with `StepIntervalFor` and `SoftDropInterval` per research.md R5 (`data-model.md` → `Scoring.StepIntervalFor`, `Scoring.SoftDropInterval`). Makes T007 pass.

**Checkpoint**: `dotnet test` passes T003–T007. The old `FallingBlockGame` tests still pass,
because they do not use the default area. Delete them now if they block the build.

---

## Phase 3: User Story 1 - Steer and rotate the falling block (Priority: P1) 🎯 MVP

**Goal**: A 4-cell colored block spawns centered at the top and falls stepwise. ← → move it
(with hold-repeat), ↑ rotates it, ↓ speeds it up, and it never leaves the play area. In this
increment the block stops when it can no longer fall; locking and new blocks come in US2.

**Independent Test**: `dotnet test` passes C1 (spawn), C2, C3, C4, C5, C6 (fall part), C10 and C11.
quickstart.md V1–V5, V14 and V16 pass in a browser.

### Tests for User Story 1 (write FIRST, confirm they FAIL) ⚠️

- [X] T014 [US1] Replace `tests/DropZone.Core.Tests/FallingBlockGameTests.cs` with tests for the new game. Use a fixed `nextShape` sequence. Remove all 001 single-cell tests (BlockState, BlockPosition, IsLanded, 7 × 11, 5.0 s / 5.5 s).
  - **C1 spawn**: `Current` is `(shape, 0, ((Columns − BoxSize)/2, 0))` for each of the 7 kinds; Status Running; Level 1; `StepInterval` 500 ms.
  - **C6 fall**: < 500 ms → no move; 500 ms → down 1 row; the remainder is carried over; the block never moves up or sideways from falling.
  - **C2**: after `Advance(1 hour)` every cell is still inside the play area.
  - **Floor**: with no lock yet (US1), the block stops on the floor.
  - Negative elapsed throws.
- [X] T015 [US1] Add move and rotate tests to `tests/DropZone.Core.Tests/FallingBlockGameTests.cs`:
  - **C3**: Left/Right move exactly one column; blocked at walls they return false and change nothing; `HeldDirection` is set to the latest press; `ReleaseHorizontal` of the non-held direction keeps the held one.
  - **C5**: rotate in open space gives `RotatedClockwise()`; a rotation that would leave the area (Line next to a wall) or hit a stack cell (preset via `Stack.Set`) returns false and changes nothing; Square rotation keeps its cells.
- [X] T016 [US1] Add hold, soft-drop and determinism tests to `tests/DropZone.Core.Tests/FallingBlockGameTests.cs`:
  - **C4**: held Right with no extra move before 170 ms; one move at 170 ms, then one every 50 ms; it stops at the wall; release stops it.
  - **Soft drop** (C6/FR-009): `SetSoftDrop(true)` falls 1 row per 50 ms at level 1; `false` returns to 500 ms.
  - **C10**: the same calls and shape sequence with `Advance` split as 1 × 2000 ms, 100 × 20 ms and mixed sizes give identical `Current`, while holding a direction and while soft-dropping.
  - `ReleaseAllInput()` clears the held direction and soft drop.

### Implementation for User Story 1

- [X] T017 [US1] Delete `src/DropZone.Core/BlockState.cs` and rewrite `src/DropZone.Core/FallingBlockGame.cs` to the contracts/core-api.md surface:
  - Constructor `(PlayArea?, Func<ShapeKind>?)`, with a default of uniform `Random.Shared` over `Shapes.All` (research.md R4).
  - Properties `PlayArea`, `Stack`, `Current`, `Status`, `Score`, `ClearedRows`, `Level`, `StepInterval`, `IsSoftDropping`, `HeldDirection` (`data-model.md` → `FallingBlockGame` state table).
  - Spawn (C1).
  - `PressHorizontal`, `ReleaseHorizontal`, `Rotate`, `SetSoftDrop`, `ReleaseAllInput`.
  - `Advance` processes fall steps and hold-repeats in time order (C4, C6, C10; plan Design Notes "Advance loop"). Use constants `HorizontalRepeatDelay` = 170 ms and `HorizontalRepeatInterval` = 50 ms.
  - A fall step that cannot move down does nothing yet (US2 adds locking).
  - Basic `Restart()` re-spawns and resets timers.

  Makes T014–T016 pass.
- [X] T018 [US1] Rewrite rendering and input in `src/DropZone.Web/Pages/Game.razor` per contracts/ui.md:
  - Render cells from `Stack` and `Current.Cells` with classes `block shape-{kind}`, plus `falling` for the current block.
  - `@onkeydown` handles ArrowLeft/Right/Up/Down and R, ignoring `e.Repeat`. `@onkeyup` handles ArrowLeft/Right/Down. `@onfocusout` calls `ReleaseAllInput()`.
  - Driver tick is 20 ms; keep the 250 ms gap rule (research.md R9).
  - Call `StateHasChanged()` only when a call reports a change.
  - Add an HUD with `data-testid` `score`, `rows` and `level`, a `status` element and a `hint` with the Swedish texts from contracts/ui.md.
- [X] T019 [P] [US1] Update `src/DropZone.Web/Pages/Game.razor.css`:
  - The seven `.shape-*` color classes from research.md R11.
  - A `.falling` style.
  - Cell size `min(4vh, 7vw)`.
  - HUD layout.
  - Remove the 001 `.landed` style.
- [X] T020 [P] [US1] Set `html, body { overflow: hidden; height: 100%; }` in `src/DropZone.Web/wwwroot/css/app.css`, so that arrow keys cannot scroll the page (FR-011, research.md R10).
- [ ] T021 [US1] Run `dotnet test`, then start `dotnet run --project src/DropZone.Web` and check quickstart.md V1–V5, V14 and V16 in a browser. Note any check that could not be done.

**Checkpoint**: The MVP. A controllable, rotatable, fast-droppable block that stays inside the
play area.

---

## Phase 4: User Story 2 - Blocks land, stack and keep coming (Priority: P2)

**Goal**: A block that cannot fall locks with its color, a new random block spawns at once, and
blocks pile up.

**Independent Test**: `dotnet test` passes C7 (without row clearing) and the stacking parts of C2.
quickstart.md V6–V8 pass.

### Tests for User Story 2 (write FIRST, confirm they FAIL) ⚠️

- [X] T022 [P] [US2] Create `tests/DropZone.Core.Tests/StackingTests.cs`:
  - **C7**: a block on the floor locks on the next fall step; its 4 cells hold its `ShapeKind` in `Stack`; the next shape from the sequence spawns per C1 in the same `Advance` call.
  - A block resting on a preset stack cell locks the same way.
  - A block resting on the stack but moved sideways to a free column before the next step keeps falling (US2-3).
  - Locked cells never change from input.
  - Soft drop is off after a lock, and the held direction is kept (C7, research.md R8).
  - Over a long scripted game, `Current` never overlaps `Stack` (C2).
  - The default shape source returns all 7 kinds within 1000 draws (FR-004).

### Implementation for User Story 2

- [X] T023 [US2] In `src/DropZone.Core/FallingBlockGame.cs`, implement lock on a blocked fall step: call `Stack.Lock(Current)`, turn soft drop off, and spawn the next block (C1, C7). Makes T022 pass.
- [ ] T024 [US2] Confirm that `src/DropZone.Web/Pages/Game.razor` renders locked stack cells with their shape colors and without `falling`, and that a new block is drawn right after a lock. Then check quickstart.md V6–V8 in a browser.

**Checkpoint**: Endless stacking; US1 controls still work.

---

## Phase 5: User Story 3 - Clear full rows and score points (Priority: P3)

**Goal**: Full rows vanish, blocks above drop, and score, rows and level update. The fall speeds up
per level.

**Independent Test**: `dotnet test` passes C8 and the scoring part of C11. quickstart.md V9–V11
pass.

### Tests for User Story 3 (write FIRST, confirm they FAIL) ⚠️

- [X] T025 [P] [US3] Add `ClearFullRows` tests to `tests/DropZone.Core.Tests/BlockStackTests.cs`:
  - No full rows → returns 0 and nothing changes.
  - One full bottom row → returns 1 and every cell above moves down 1 with its color.
  - Two non-adjacent full rows (e.g. rows 20 and 18, with row 19 partly filled) → returns 2; row 19's content ends up in row 20, and rows above move down 2.
  - Four full rows → returns 4.
  - The top rows are empty after clearing.
- [X] T026 [P] [US3] Add to `tests/DropZone.Core.Tests/ScoringTests.cs`:
  - `PointsFor(0..4)` = 0, 100, 400, 900, 1600; −1 and 5 throw (`data-model.md` → `Scoring.PointsFor`).
  - `LevelFor(0)` = 1, `(9)` = 1, `(10)` = 2, `(25)` = 3, `(100)` = 11 (`data-model.md` → `Scoring.LevelFor`).
- [X] T027 [P] [US3] Create `tests/DropZone.Core.Tests/RowClearingGameTests.cs` with preset stacks and a fixed shape sequence:
  - **C8**: a lock that fills 1 row → Score 100, ClearedRows 1.
  - Filling 2, 3 or 4 rows with one lock → +400, +900, +1600 respectively.
  - A lock that fills no row → Score unchanged.
  - Reaching 10 cleared rows → Level 2 and `StepInterval` 455 ms, measured with `Advance` on the next block (`data-model.md` → `FallingBlockGame.Score`, `FallingBlockGame.ClearedRows`, `FallingBlockGame.Level`, `FallingBlockGame.StepInterval`).

### Implementation for User Story 3

- [X] T028 [US3] Implement `ClearFullRows()` in `src/DropZone.Core/BlockStack.cs` (`data-model.md` → `BlockStack.ClearFullRows`). Makes T025 pass.
- [X] T029 [P] [US3] Add `PointsFor` and `LevelFor` to `src/DropZone.Core/Scoring.cs` (`data-model.md` → `Scoring.PointsFor`, `Scoring.LevelFor`). Makes T026 pass.
- [X] T030 [US3] In `src/DropZone.Core/FallingBlockGame.cs`, call `ClearFullRows()` after each lock, before spawning. Then update `Score`, `ClearedRows` and `Level`, and set `StepInterval = Scoring.StepIntervalFor(Level)` (C8). `Score` and `ClearedRows` only grow (`data-model.md` → `FallingBlockGame.Score`, `FallingBlockGame.ClearedRows`). Makes T027 pass (depends on T023, T028, T029).
- [ ] T031 [US3] Confirm that the HUD in `src/DropZone.Web/Pages/Game.razor` shows "Poäng", "Rader" and "Nivå" updating after clears. Then check quickstart.md V9–V11 in a browser.

**Checkpoint**: A full scoring loop with rising speed.

---

## Phase 6: User Story 4 - Game over and restart (Priority: P4)

**Goal**: The game ends when a new block cannot spawn. The final score is shown, and restart
gives a fresh game.

**Independent Test**: `dotnet test` passes C9 and the full reset in C1. quickstart.md V12, V13
and V15 pass.

### Tests for User Story 4 (write FIRST, confirm they FAIL) ⚠️

- [X] T032 [P] [US4] Create `tests/DropZone.Core.Tests/GameOverTests.cs`:
  - **C9**: preset stack cells on the next shape's spawn cells, then lock the current block → `Status` GameOver, `IsGameOver` true, `Current` null (`data-model.md` → `FallingBlockGame.Current` is "null only when GameOver"). After that, `Advance`, `PressHorizontal`, `Rotate` and `SetSoftDrop` return false or change nothing, and the score is kept.
  - **C1 restart**: `Restart()` from GameOver and from mid-game empties the stack and sets Score 0, ClearedRows 0, Level 1 and `StepInterval` 500 ms, with no held direction, soft drop off, and a new spawn.

### Implementation for User Story 4

- [X] T033 [US4] In `src/DropZone.Core/FallingBlockGame.cs`:
  - Spawn checks `Stack.Fits`. If it fails: `Status = GameOver`, `Current = null`, clear held input.
  - Guard all input methods and `Advance` when game over.
  - Make `Restart()` do the full reset from C1 (`Stack.Clear()`, score, rows, level, timers, input) (`data-model.md` → `FallingBlockGame` state transitions).

  Makes T032 pass.
- [X] T034 [US4] In `src/DropZone.Web/Pages/Game.razor`, show `"Spelet är slut! Slutpoäng: {Score}"` in `data-testid="status"` when game over, keep the HUD visible, and make sure the R key and the "Starta om" button restart and return focus (contracts/ui.md). Then check quickstart.md V12, V13 and V15 in a browser.

**Checkpoint**: All four stories work; the game is complete.

---

## Phase 7: Polish & Cross-Cutting Concerns

**Purpose**: Final checks across stories

- [X] T035 [P] Review `src/DropZone.Core/` for dead code left from 001 (references to `BlockState`, `BlockPosition`, `IsLanded`, `DefaultStepInterval`) and remove it. Confirm that `NotFound.razor` and the other pages still build.
- [X] T036 [P] Check that the colors in `src/DropZone.Web/Pages/Game.razor.css` are told apart easily on the dark play area. Confirm that no shape uses the conventional color of a well-known game (research.md R11, FR-021). Record "no external assets added" in the implementation summary (Constitution VI).
- [ ] T037 Run the full quickstart.md: `dotnet test`, then V1–V17 in at least one browser, including V17 (CPU throttling). Then run `dotnet publish src/DropZone.Web -c Release -o publish` and confirm static output. List any checks that were not done.

---

## Dependencies & Execution Order

### Phase Dependencies

- **Setup (Phase 1)**: no dependencies.
- **Foundational (Phase 2)**: depends on Setup. Blocks all stories.
- **US1 (Phase 3)**: depends on Foundational.
- **US2 (Phase 4)**: depends on US1. It extends `FallingBlockGame.cs`, which US1 rewrote.
- **US3 (Phase 5)**: depends on US2, because row clearing runs after a lock. T025, T026, T028 and T029 can start right after Foundational.
- **US4 (Phase 6)**: depends on US2 (blocks must stack to reach the top). It is independent of US3.
- **Polish (Phase 7)**: after all stories.

### User Story Dependencies

```text
Foundational ──► US1 ──► US2 ──┬──► US3
                               └──► US4      (US3 and US4 can run in either order)
```

All four stories edit `src/DropZone.Core/FallingBlockGame.cs`, so their implementation tasks are
sequential. Their test files and helper classes are separate and can be written in parallel.

### Within Each User Story

- Tests are written first and must FAIL before implementation (Constitution I).
- Core rules come before the UI.
- Each story ends with its browser checks from quickstart.md.

### Parallel Opportunities

- Phase 2: T003–T007 (5 test files) in parallel; then T009 and T013 in parallel with T008.
- US1: T019 and T020 (CSS files) in parallel with each other, after T017.
- US3: T025, T026 and T027 (3 test files) in parallel; T029 in parallel with T028.
- US3 and US4 test tasks (T025–T027, T032) can be written in parallel once US2 is done.
- Polish: T035 and T036 in parallel.

---

## Parallel Example: Foundational tests

```text
Task: "Update tests/DropZone.Core.Tests/PlayAreaTests.cs (T003)"
Task: "Create tests/DropZone.Core.Tests/ShapesTests.cs (T004)"
Task: "Create tests/DropZone.Core.Tests/FallingPieceTests.cs (T005)"
Task: "Create tests/DropZone.Core.Tests/BlockStackTests.cs (T006)"
Task: "Create tests/DropZone.Core.Tests/ScoringTests.cs (T007)"
```

## Parallel Example: User Story 3

```text
Task: "ClearFullRows tests in tests/DropZone.Core.Tests/BlockStackTests.cs (T025)"
Task: "PointsFor/LevelFor tests in tests/DropZone.Core.Tests/ScoringTests.cs (T026)"
Task: "Game-level row clearing tests in tests/DropZone.Core.Tests/RowClearingGameTests.cs (T027)"
```

---

## Implementation Strategy

### MVP First (User Story 1 Only)

1. Phase 1 Setup, then Phase 2 Foundational.
2. Phase 3 (US1): a controllable block.
3. **STOP and VALIDATE**: `dotnet test` and quickstart.md V1–V5, V14, V16.

### Incremental Delivery

1. US1: control (MVP).
2. US2: stacking. The game loop never ends yet, but it plays.
3. US3: rows, score and levels. Real goal and difficulty curve.
4. US4: game over and full restart. Complete game.
5. Polish and the full quickstart.

Each step leaves `dotnet test` green and the game runnable.

---

## Notes

- [P] = different files, no dependencies on unfinished tasks.
- Commits happen only with the owner's approval (Constitution IV).
- Minor decisions taken while implementing must be listed in the final summary (Constitution IV).

## Implementation status (2026-12-04)

- Done: every code and test task. `dotnet test` gives 164/164 passing, `dotnet build` has 0 warnings, and
  `dotnet publish -c Release` produces static files only. A dev-server smoke check served the page
  and all seven `.shape-*` styles.
- Still open: T021, T024, T031 and T037. These are the manual browser checks from quickstart.md
  (V1–V17). The agent cannot drive a browser, so the owner must run them.
- Order deviation: US4 (T032–T034) was done before US3, which the dependency graph allows. The
  long-game C2 tests need game over to stay green.
- `Restart()` already did the full C1 reset in T017, so the two restart tests in T032 passed
  as soon as they were written. Only the C9 tests were red first.

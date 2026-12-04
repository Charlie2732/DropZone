---

description: "Task list for feature 001-falling-block"
---

# Tasks: Falling Block

**Input**: Design documents from `/specs/001-falling-block/`

**Prerequisites**: plan.md, spec.md, research.md, data-model.md, contracts/, quickstart.md

**Tests**: Included. Constitution I (Test-First, NON-NEGOTIABLE) requires failing tests before
implementation for all game rules.

**Organization**: The spec has one user story (US1, P1). Tasks are grouped so US1 is a complete,
independently testable increment.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: Can run in parallel (different files, no dependencies)
- **[Story]**: Which user story this task belongs to (US1)
- Paths follow the structure in plan.md: `src/DropZone.Core/`, `src/DropZone.Web/`,
  `tests/DropZone.Core.Tests/`

---

## Phase 1: Setup (Shared Infrastructure)

**Purpose**: Create the solution and the three projects from plan.md

- [X] T001 Create the solution file `DropZone.slnx` at the repository root (`dotnet new sln -n DropZone`) and a .NET `.gitignore` at the repository root (`dotnet new gitignore`)
- [X] T002 [P] Create class library `src/DropZone.Core/DropZone.Core.csproj` targeting `net10.0` with `Nullable` and `ImplicitUsings` enabled; delete the template's `Class1.cs`
- [X] T003 [P] Create standalone Blazor WebAssembly app `src/DropZone.Web/DropZone.Web.csproj` (`dotnet new blazorwasm --empty`, `net10.0`), add `<InvariantGlobalization>true</InvariantGlobalization>` (research.md R9) and a project reference to `src/DropZone.Core/DropZone.Core.csproj`
- [X] T004 [P] Create xUnit test project `tests/DropZone.Core.Tests/DropZone.Core.Tests.csproj` (`dotnet new xunit`, `net10.0`) with a project reference to `src/DropZone.Core/DropZone.Core.csproj`; delete the template's `UnitTest1.cs`
- [X] T005 Add all three projects to `DropZone.slnx` and confirm `dotnet build` and `dotnet test` succeed from the repository root (depends on T001–T004)

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: Strip the web app down to a single page so US1 UI work has a clean host

**⚠️ CRITICAL**: US1 UI tasks (T015+) cannot begin until this phase is complete

- [X] T006 Reduce the Blazor app to one routable page: remove any sample pages/layout navigation, keep `src/DropZone.Web/App.razor` routing to pages, set the page title to "DropZone" in `src/DropZone.Web/wwwroot/index.html`, and keep only minimal global styles in `src/DropZone.Web/wwwroot/css/app.css` (no third-party CSS, Constitution III/VI)

**Checkpoint**: `dotnet run --project src/DropZone.Web` serves an empty page titled "DropZone"

---

## Phase 3: User Story 1 - Watch a block fall and land (Priority: P1) 🎯 MVP

**Goal**: A single block spawns in the top row, center column of a 7 × 11 grid, steps down one
row every 500 ms, lands, shows that it has landed, and can be restarted.

**Independent Test**: `dotnet test` passes guarantees C1–C6 in contracts/core-api.md, and
quickstart.md checks V1–V9 pass in a browser.

### Tests for User Story 1 (write FIRST, confirm they FAIL) ⚠️

- [X] T007 [P] [US1] Write `PlayArea` tests in `tests/DropZone.Core.Tests/PlayAreaTests.cs`: defaults and derived values for data-model.md `PlayArea.Columns`, `PlayArea.Rows`, `PlayArea.CenterColumn`, `PlayArea.BottomRow`; constructor throws `ArgumentOutOfRangeException` for every invalid case in data-model.md PlayArea validation
- [X] T008 [P] [US1] Write `FallingBlockGame` tests in `tests/DropZone.Core.Tests/FallingBlockGameTests.cs` covering contracts/core-api.md guarantees C1–C6: spawn and post-restart position/state (data-model.md `Block.Position`, `Block.State`); one row per whole `StepInterval` with remainder carried (data-model.md `FallingBlockGame.Accumulated`); no move below one interval; never past `BottomRow`; landing on the step after reaching `BottomRow`; `Advance` returns false and changes nothing once landed (data-model.md `FallingBlockGame.IsLanded`); identical result for 5.5 s given as one call, 110 × 50 ms, and an irregular split (C5); reaches row 10 at exactly 5.0 s and lands at 5.5 s with defaults (C6); restart mid-fall and after landing resets `Accumulated`; negative `elapsed` throws; non-positive data-model.md `FallingBlockGame.StepInterval` throws
- [X] T009 [US1] Run `dotnet test` and confirm T007–T008 fail (red) because the types do not exist yet (depends on T007, T008)

### Implementation for User Story 1

- [X] T010 [P] [US1] Implement `GridPosition` as a `readonly record struct` in `src/DropZone.Core/GridPosition.cs` per contracts/core-api.md (fields data-model.md `GridPosition.Column`, `GridPosition.Row`)
- [X] T011 [P] [US1] Implement `BlockState` enum (`Falling`, `Landed`) in `src/DropZone.Core/BlockState.cs` (data-model.md `Block.State`)
- [X] T012 [P] [US1] Implement `PlayArea` in `src/DropZone.Core/PlayArea.cs` per contracts/core-api.md, enforcing data-model.md `PlayArea.Columns` and `PlayArea.Rows` and deriving `PlayArea.CenterColumn` and `PlayArea.BottomRow`
- [X] T013 [US1] Implement `FallingBlockGame` in `src/DropZone.Core/FallingBlockGame.cs` per contracts/core-api.md and the state diagram in data-model.md: constructor defaults (`new PlayArea()`, 500 ms) validating data-model.md `FallingBlockGame.StepInterval`; spawn at data-model.md `Block.Position` = (`CenterColumn`, 0); `Advance(TimeSpan)` using data-model.md `FallingBlockGame.Accumulated` and keeping data-model.md `GridPosition.Row` ≤ `BottomRow`; `Restart()`; no clock or UI dependencies (depends on T010–T012)
- [X] T014 [US1] Run `dotnet test` and confirm all tests from T007–T008 pass (green); refactor only while green (depends on T013)
- [X] T015 [US1] Create page `src/DropZone.Web/Pages/Game.razor` with `@page "/"` and markup per contracts/ui.md: focusable game container (`data-testid="game"`, `tabindex="0"`), play area grid rendering one cell per data-model.md `GridPosition` with `data-col`/`data-row`, `block` class on the block's cell plus `landed` when data-model.md `FallingBlockGame.IsLanded`, status text "Blocket faller…" / "Blocket har landat!", and a "Starta om" button (`data-testid="restart"`) (depends on T006, T014)
- [X] T016 [US1] Create `src/DropZone.Web/Pages/Game.razor.css` with original styling: CSS Grid sized from `PlayArea` (7 × 11), visible side walls and floor, a distinct block color and a distinct landed appearance (FR-001, FR-007, Constitution VI); cells keep their grid position on window resize (depends on T015)
- [X] T017 [US1] Add the game loop to `src/DropZone.Web/Pages/Game.razor` per research.md R4/R5 and plan.md Design Notes: start a 50 ms `PeriodicTimer` on first render, measure elapsed time with a `Stopwatch`, discard gaps > 250 ms, call `Advance`, call `StateHasChanged()` only when it returns true, and implement `IAsyncDisposable` to stop the timer (depends on T015)
- [X] T018 [US1] Add input handling to `src/DropZone.Web/Pages/Game.razor` per contracts/ui.md and research.md R7: focus the game container on first render with `ElementReference.FocusAsync()`, restart on `R`/`r` key and on the button (calling `Restart()` and resetting the stopwatch baseline), ignore all other input (FR-010) (depends on T017)

**Checkpoint**: User Story 1 is fully functional — run `dotnet run --project src/DropZone.Web` and check quickstart.md V1–V6

---

## Phase 4: Polish & Cross-Cutting Concerns

**Purpose**: Verify edge cases, timing and deployability

- [ ] T019 Run quickstart.md edge-case and timing checks V7 (hidden tab), V8 (resize) and V9 (6× CPU slowdown) in at least one supported browser and fix any failures in `src/DropZone.Web/Pages/Game.razor`
- [X] T020 Run `dotnet publish src/DropZone.Web -c Release -o publish` and confirm `publish/wwwroot` holds only static files and the game loads and starts within ~3 s when served statically (quickstart.md §3, SC-001); add `publish/` to the root `.gitignore`
- [ ] T021 Final gate per constitution Development Workflow: `dotnet build` with no warnings, `dotnet test` all green, no secrets committed, no browser console errors on the game page

---

## Dependencies & Execution Order

### Phase Dependencies

- **Setup (Phase 1)**: No dependencies; T005 waits for T001–T004
- **Foundational (Phase 2)**: Depends on Setup; blocks US1 UI tasks (T015+)
- **User Story 1 (Phase 3)**: Core tasks (T007–T014) need only Setup; UI tasks (T015–T018) also need Phase 2 and a green core
- **Polish (Phase 4)**: Depends on US1 complete

### Within User Story 1

- Tests T007–T008 → red check T009 → types T010–T012 → `FallingBlockGame` T013 → green check T014
- UI: markup T015 → styles T016 and game loop T017 (parallel-safe: different files) → input T018

### Parallel Opportunities

- T002, T003, T004 (separate projects)
- T006 (Phase 2) can run alongside T007–T014 (core work in other projects)
- T007 and T008 (separate test files)
- T010, T011, T012 (separate source files)
- T016 alongside T017 (CSS file vs. Razor file)

---

## Parallel Example: User Story 1

```text
# Write both test files together:
Task: "Write PlayArea tests in tests/DropZone.Core.Tests/PlayAreaTests.cs"
Task: "Write FallingBlockGame tests in tests/DropZone.Core.Tests/FallingBlockGameTests.cs"

# Then the independent core types together:
Task: "Implement GridPosition in src/DropZone.Core/GridPosition.cs"
Task: "Implement BlockState in src/DropZone.Core/BlockState.cs"
Task: "Implement PlayArea in src/DropZone.Core/PlayArea.cs"
```

---

## Implementation Strategy

### MVP First (User Story 1 Only)

1. Phase 1: Setup
2. Phase 2: Foundational
3. Phase 3: User Story 1 (red → green → UI)
4. **STOP and VALIDATE**: `dotnet test` + quickstart.md V1–V9
5. Phase 4: Polish, then demo

This feature has a single story, so the MVP is the whole feature.

---

## Notes

- [P] tasks = different files, no dependencies on incomplete tasks
- Verify tests fail before implementing (Constitution I)
- Do not add NuGet packages beyond the SDK templates without asking the owner (Constitution IV)
- Commit only with the owner's approval (Constitution IV)

---

description: "Task list for feature 006-next-and-ghost"
---

# Tasks: Next Block and Landing Shadow

**Input**: Design documents from `/specs/006-next-and-ghost/`

**Prerequisites**: plan.md, spec.md, research.md, data-model.md, contracts/, quickstart.md

**Tests**: Included. Constitution I (Test-First, NON-NEGOTIABLE) requires a failing test before
the code for every rule. Run each test task and see it fail (a compile error for a missing type
or member counts) before its implementation starts. Razor and CSS are checked manually with
[quickstart.md](./quickstart.md).

**Organization**: One phase per user story (US1 shadow, US2 next box on a computer, US3 phone).
Each phase ends with `dotnet build DropZone.slnx` and `dotnet test DropZone.slnx` passing.
`dotnet test` alone does not compile `DropZone.Web`.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: Can run in parallel (different files, no dependencies on incomplete tasks)
- **[Story]**: The user story the task belongs to (US1–US3)
- `C34`–`C38` are in [contracts/core-api.md](./contracts/core-api.md), page rules in
  [contracts/ui.md](./contracts/ui.md), decisions `R1`–`R5` in [research.md](./research.md).
  Field rules are cited as `data-model.md` → `Entity.field`.
- All CSS colors come from `src/DropZone.Web/wwwroot/css/palette.css` (003 contract C22); no
  `rgb()`, `color-mix()` or other new color values.
- All new on-screen text is drawn with `PixelText`.

---

## Phase 1: Setup

- [X] T001 Before changing code, run `dotnet build DropZone.slnx` and `dotnet test DropZone.slnx` from the repository root on branch `006-next-and-ghost` and confirm the baseline (378 passing). Publish `src/DropZone.Web/DropZone.Web.csproj` in Release to a new folder outside the repository and note the size of its `wwwroot`, for T018. With the unchanged game in phone emulation at 360 × 550, 375 × 667, 390 × 844 and 430 × 930, note the size of one play area cell, for quickstart V5.

**Foundational phase**: none. US1 and US2 build on separate members of the game.

---

## Phase 2: User Story 1 - See where the block will land (Priority: P1) 🎯 MVP

**Goal**: A faint outline shows where the falling block will come to rest.

**Independent Test**: Quickstart V1 and V2.

### Tests (write FIRST, confirm they FAIL) ⚠️

- [X] T002 [P] [US1] Create `tests/DropZone.Core.Tests/LandingTests.cs` for C36 and C37 (`data-model.md` → `FallingBlockGame.Landing`), using `GameTestHelpers`. Cover: on an empty play area; every shape in every rotation reaching the floor; on an uneven stack; above an overhang with a gap below it; equal to `Current` when the piece rests; updated after a sideways move, a rotation, a fall step, a spawn and a row clear; unchanged while paused; `null` at game over; a piece left alone locks exactly in the cells `Landing` had; reading it leaves `GameTestHelpers.Snapshot` unchanged.

### Implementation

- [X] T003 [US1] Add the read-only property `FallingPiece? Landing` to `src/DropZone.Core/FallingBlockGame.cs` per R2: move a copy of `Current` down while `Stack.Fits` accepts the next row; no cached state. Make T002 pass.
- [X] T004 [US1] In `src/DropZone.Web/Pages/Game.razor`, compute the landing cells once per render beside the falling cells and extend `CellClass` per contracts/ui.md "Play area cells": falling first, then landed, then `cell ghost shape-…`, then `cell`.
- [X] T005 [US1] In `src/DropZone.Web/Pages/Game.razor.css`, add `.ghost` per R3: an outline in `var(--shape)`, one art pixel (`var(--px)`) wide, drawn inside the cell with a negative `outline-offset`, with `opacity` about 0.5; no background, ink edge or bevel. Check that the rule works with the existing `.shape-…` classes in both the desktop and the touch layout.
- [X] T006 [US1] Run `dotnet build DropZone.slnx` and `dotnet test DropZone.slnx`, then quickstart V1 and V2.

**Checkpoint**: The shadow works on computer and phone.

---

## Phase 3: User Story 2 - See which block comes next on a computer (Priority: P2)

**Goal**: A box labelled "Nästa" beside the play area shows the coming block.

**Independent Test**: Quickstart V3 and V4.

### Tests (write FIRST, confirm they FAIL) ⚠️

- [X] T007 [P] [US2] Create `tests/DropZone.Core.Tests/NextShapeTests.cs` for C34 and C35 (`data-model.md` → `FallingBlockGame.NextShape` and the table "Next shape through a game"), using `GameTestHelpers.NewGame` with a mixed sequence. Cover: first and second draw in a new game; each lock moves the next shape into play, over a whole sequence with none skipped; the same shape twice in a row; unchanged by move, rotation, fall step, soft drop, pause and resume; `null` at game over; restart while running and while paused starts with the queued shape; restart after game over gives a current and a next shape; one draw per spawn that fits, counted with a counting shape source.
- [X] T008 [P] [US2] Add tests for C38 to `tests/DropZone.Core.Tests/ShapesTests.cs` (`data-model.md` → `ShapePreview.Width`, `ShapePreview.Height`, `ShapePreview.Cells`), for all seven kinds: four distinct cells, the same layout as rotation 0, smallest column and row 0, size equal to the used extent.
- [X] T009 [P] [US2] Add `"Nästa"` to `UiStrings` in `tests/DropZone.Core.Tests/Presentation/PixelFontTests.cs`. It is a guard and is expected to pass at once, since all its letters exist.

### Implementation

- [X] T010 [US2] In `src/DropZone.Core/FallingBlockGame.cs`, add `ShapeKind? NextShape` per R1: one queued shape; `Spawn` takes it or draws one, draws the next only if the piece fits, and leaves nothing queued at game over; `Restart` keeps a queued shape. Make T007 pass without changing any existing test.
- [X] T011 [US2] Create `src/DropZone.Core/ShapePreview.cs` and add `Preview(ShapeKind)` to `src/DropZone.Core/Shapes.cs` per contracts/core-api.md. Make T008 pass.
- [X] T012 [US2] In `src/DropZone.Web/Pages/Game.razor`, add the panel of contracts/ui.md "Next panel" as the first child of the `.hud` aside: `data-testid="next"`, `data-touch-surface`, `role="group"` with `aria-label="Nästa"`, a visible `PixelText` "Nästa" with `aria-hidden` on its wrapper, and a box that holds a grid of `Shapes.Preview(next).Width` × `Height` with four `data-testid="next-cell"` blocks at their positions. `data-shape` and the cells are absent when `NextShape` is `null`.
- [X] T013 [US2] In `src/DropZone.Web/Pages/Game.razor.css`, style the panel per R4: the same bevelled panel as `.stat`, label in `--c-mist` above a box of fixed size 4 × 2 cells of `var(--next-cell)`, with `--next-cell: var(--cell)`; the shape centered, also when its width is odd against the box; the blocks inside use `--px: calc(var(--next-cell) / 8)` so their bevel scales with them.
- [X] T014 [US2] Run `dotnet build DropZone.slnx` and `dotnet test DropZone.slnx`, then quickstart V3 and V4.

**Checkpoint**: Shadow and next box work on a computer. The phone status row is not yet
arranged for the box.

---

## Phase 4: User Story 3 - The next block on a phone (Priority: P3)

**Goal**: The next box fits in the phone's status row; the play area is as large as before.

**Independent Test**: Quickstart V5–V7.

### Implementation

- [X] T015 [US3] In the `(pointer: coarse) and (orientation: portrait)` rules of `src/DropZone.Web/Pages/Game.razor.css`, arrange the status row per contracts/ui.md "Phone" and R5: each `.stat` a column with its value under its label, within the 32-point `--status-row`; the next panel after the level and before the speaker (CSS `order`), in a thin frame (as in the approved layout) without its visible label; `--next-cell` 8px, 12px under `min-resolution: 2dppx` and `calc(32px / 3)` under `3dppx`. Do not change `--cell`, `--status-row`, `--controller` or `--gap`, and nothing outside the touch media queries.
- [X] T016 [US3] Run `dotnet build DropZone.slnx` and `dotnet test DropZone.slnx`, then quickstart V5 (against the sizes noted in T001), V6 and V7.

**Checkpoint**: All three stories work.

---

## Phase 5: Polish & Cross-Cutting Concerns

- [X] T017 Run quickstart V8 (`specs/005-mobile/quickstart.md` V1–V7) and, with emulation off, V1, V5, V7, V13 and V14 of `specs/004-start-screen/quickstart.md`. Fix any regression.
- [X] T018 Publish `src/DropZone.Web/DropZone.Web.csproj` in Release to a new folder outside the repository and confirm that `wwwroot` grew by less than 5 KB against T001, and that no new asset file or JavaScript change is in `git diff main`.
  - Result: download (Brotli) +1.9 KB, within the plan's 5 KB; uncompressed files +6.7 KB; the `wwwroot` folder with its `.br` and `.gz` copies +10.9 KB. No new asset file, no JavaScript change.
- [ ] T019 Run quickstart V9 on a real iPhone and a real Android phone (done by the owner; required before merge). Tune the shadow's strength or width in `src/DropZone.Web/Pages/Game.razor.css` only within the approved look (R3).

---

## Dependencies & Execution Order

- T001 first.
- **US1** (T002–T006) depends only on T001.
- **US2** (T007–T014) depends only on T001, but shares `FallingBlockGame.cs`, `Game.razor` and
  `Game.razor.css` with US1, so do it after US1.
- **US3** (T015–T016) depends on US2.
- **Polish** (T017–T019) after all stories.
- In each story: tests, then Core, then markup, then CSS, then verification.

## Parallel Opportunities

- US1: only one test file; no parallel work.
- US2: T007, T008 and T009 are in different files and can be written together.

```text
Task: "T007 NextShapeTests.cs"
Task: "T008 ShapesTests.cs, C38"
Task: "T009 PixelFontTests.cs, Nästa"
```

- US3: one CSS file; no parallel work.

## Implementation Strategy

1. **MVP**: T001–T006. The shadow alone is a finished improvement on computer and phone.
2. Add US2 and check it on a computer.
3. Add US3. Merge only with US3 done, since US2 alone leaves the phone's status row crowded.
4. Polish, then ask the owner before committing to shared branches, pushing or deploying
   (Constitution IV).

## Notes

- Emulation checks need a browser; report any check that could not be run instead of ticking it.
- No change to `CREDITS.md`: the shadow and the box reuse the existing blocks, font and palette.

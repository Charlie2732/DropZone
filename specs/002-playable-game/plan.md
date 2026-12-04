# Implementation Plan: Playable Game

**Branch**: `002-playable-game` | **Date**: 2026-12-04 | **Spec**: [spec.md](./spec.md)

**Input**: Feature specification from `/specs/002-playable-game/spec.md`

**Note**: This template is filled in by the `/speckit-plan` command; its definition describes the execution workflow.

## Summary

This feature turns the 001 single falling cell into a complete falling-block game on the existing
Blazor WebAssembly solution:

- Seven 4-cell shapes in DropZone's own colors fall stepwise through an 11 × 21 grid.
- The player moves them with ← →, which repeat when held. ↑ rotates clockwise, with no wall kick.
  ↓ makes the block fall 10 × faster.
- Blocks lock when they cannot fall, then full rows clear for `100 × n²` points.
- The level rises every 10 rows, and the fall speeds up from 500 ms to 95 ms per step by level 10.
- The game ends when a new block cannot spawn.

All rules stay in the pure, time-injected `DropZone.Core` library and are tested with xUnit. The
Razor page only renders and forwards keys. No new dependencies, no JavaScript.

## Technical Context

**Language/Version**: C# 14 / .NET 10 (`net10.0`, SDK 10.0.103), unchanged from 001

**Primary Dependencies**: Blazor WebAssembly (in the .NET SDK). No third-party runtime dependencies, and none added.

**Storage**: N/A (in-memory; score not saved)

**Testing**: xUnit (`DropZone.Core.Tests`); manual UI validation via [quickstart.md](./quickstart.md)

**Target Platform**: Evergreen desktop browsers via WebAssembly; static file hosting

**Project Type**: Browser game (standalone single-page web app + class library)

**Performance Goals**:
- Keys answered within 100 ms (SC-002).
- Level-1 step is 500 ms, ± one 20 ms tick.
- Steady 60 fps-capable rendering. At most 231 cells are re-rendered, and only when the state
  changes.
- Playable within 3 s of load (SC-001).

**Constraints**:
- No install, sign-in or JS interop; static files only.
- The simulation is deterministic and independent of frame rate (C10).
- The page never scrolls (FR-011).

**Scale/Scope**: 1 page, 11 × 21 grid, 7 shapes. About 8 core types (4 new, 2 changed, 1 removed).

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

| Principle | Check | Pre-research | Post-design |
|-----------|-------|--------------|-------------|
| I. Test-First | All rules (moves, rotation, lock, clear, score, level, hold-repeat, game over) are in Core with an injected clock and shape source; tests are written first against C1–C12 | ✅ | ✅ The UI only maps keys to Core calls (contracts/ui.md) |
| II. Security & Privacy | No network, no personal data, no persistence; input is limited to fixed keys | ✅ | ✅ |
| III. Simplicity | Same 2 + 1 projects; no new packages; no JS (CSS-only scroll fix, R10) | ✅ | ✅ The 001 `BlockState` is removed rather than kept beside new code |
| IV. Ask Before Major Decisions | Stack given by the owner ("bygg vidare på Blazor WASM"); scoring and levels chosen by the owner in clarify; the grid size and colors were left to planning by the spec | ✅ | ✅ Minor choices are listed under Decisions for owner review below |
| V. Browser-Native, Zero Install | Unchanged: standalone WASM, static publish, auto-start | ✅ | ✅ |
| VI. Original Content Only | Own grid size (11 × 21, not 10 × 20), own color mapping (R11), own internal shape names, no kick table, no external assets | ✅ | ✅ |
| Platform: performance targets stated | Yes (above) | ✅ | ✅ |

**Result**: PASS, no violations.

## Project Structure

### Documentation (this feature)

```text
specs/002-playable-game/
├── plan.md              # This file
├── research.md          # Phase 0 output (R1–R12)
├── data-model.md        # Phase 1 output
├── quickstart.md        # Phase 1 output (V1–V17)
├── contracts/
│   ├── core-api.md      # DropZone.Core API + guarantees C1–C12
│   └── ui.md            # Player-facing page contract
├── checklists/
│   └── requirements.md
└── tasks.md             # Phase 2 output (/speckit-tasks, not created here)
```

### Source Code (repository root)

```text
src/
├── DropZone.Core/
│   ├── PlayArea.cs            # changed: default 11×21, Contains()
│   ├── GridPosition.cs        # unchanged
│   ├── BlockState.cs          # removed (replaced by GameStatus)
│   ├── GameStatus.cs          # new
│   ├── HorizontalDirection.cs # new
│   ├── ShapeKind.cs           # new
│   ├── Shapes.cs              # new: layouts + rotation
│   ├── FallingPiece.cs        # new
│   ├── BlockStack.cs          # new: landed cells, row clearing
│   ├── Scoring.cs             # new: points, level, intervals
│   └── FallingBlockGame.cs    # rewritten: full game loop rules
└── DropZone.Web/
    ├── Pages/
    │   ├── Game.razor         # changed: render stack + piece, HUD, key down/up, focusout, 20 ms tick
    │   └── Game.razor.css     # changed: shape colors, HUD, smaller cells
    └── wwwroot/css/app.css    # changed: overflow hidden (FR-011)
tests/
└── DropZone.Core.Tests/
    ├── PlayAreaTests.cs       # updated
    ├── ShapesTests.cs         # new (C12)
    ├── BlockStackTests.cs     # new (C8 row clearing)
    ├── ScoringTests.cs        # new (C8, C11)
    └── FallingBlockGameTests.cs  # rewritten (C1–C10)
```

**Structure Decision**: Keep the 001 layout: `DropZone.Core` (rules), `DropZone.Web` (thin UI)
and `DropZone.Core.Tests`. New rule types go into Core as small files. No new projects.

## Design Notes

- **Advance loop** (R7, C10): inside one `Advance(elapsed)`, the next fall event and the next
  hold-repeat event are processed in time order until `elapsed` is used up. This makes split
  calls produce the same result as one call. The game spawns a new block in the same call as the
  lock.
- **Key mapping** (R8): the UI ignores `KeyboardEventArgs.Repeat`. Hold behavior comes only from
  the core, so it is the same on every machine.
- **Rendering**: each cell's class comes from `Stack[col,row]`, or from `Current.Cells` for the
  falling block (with the extra `falling` class). `StateHasChanged()` is called only when
  `Advance` or an input method reports a change.
- **UI text** stays Swedish: "Poäng", "Rader", "Nivå", "Spelet är slut! Slutpoäng: N",
  "Starta om". See [contracts/ui.md](./contracts/ui.md).

## Decisions for owner review (minor, reversible; Constitution IV)

These were left to planning by the spec and are easy to tune later:

- Grid **11 × 21** (R2).
- Hold-repeat **170 ms** delay, then every **50 ms** (R7).
- Speed curve **500 ms → 95 ms**, minus 45 ms per level (R5).
- Color palette (R11).
- Uniform random shapes, not a "bag" (R4).
- The 001 single-cell code and its tests are replaced rather than kept, as the spec states (R1).

## Complexity Tracking

No constitution violations; nothing to justify.

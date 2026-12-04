# Implementation Plan: Falling Block

**Branch**: `001-falling-block` | **Date**: 2026-12-03 | **Spec**: [spec.md](./spec.md)

**Input**: Feature specification from `/specs/001-falling-block/spec.md`

**Note**: This template is filled in by the `/speckit-plan` command; its definition describes the execution workflow.

## Summary

A single one-cell block spawns in the top row, center column of a 7 × 11 grid, steps down one row
every 500 ms (5 s to the bottom), lands, and stays until the player restarts. Built as a
standalone Blazor WebAssembly app in C#: all game rules live in a pure, deterministic
`DropZone.Core` library tested with xUnit; a thin Razor page renders the grid with HTML/CSS and
drives the simulation with a timer. No JavaScript, no server.

## Technical Context

**Language/Version**: C# 14 / .NET 10 (`net10.0`, SDK 10.0.103)

**Primary Dependencies**: Blazor WebAssembly (part of .NET SDK; `Microsoft.AspNetCore.Components.WebAssembly`). No third-party runtime dependencies.

**Storage**: N/A (in-memory only; nothing persisted)

**Testing**: xUnit (`DropZone.Core.Tests`); manual UI validation via [quickstart.md](./quickstart.md)

**Target Platform**: Current evergreen desktop browsers (Chromium, Firefox, Safari) via WebAssembly; static file hosting

**Project Type**: Browser game (standalone single-page web app + class library)

**Performance Goals**: Steady step rhythm (500 ms ± one 50 ms tick); fall 5 s ± 10%; game visible within 3 s of opening the URL

**Constraints**: No install, no sign-in, static files only; no JavaScript interop; deterministic, frame-rate-independent simulation

**Scale/Scope**: 1 page, 1 block, 7 × 11 grid; ~4 core types

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

| Principle | Check | Pre-research | Post-design |
|-----------|-------|--------------|-------------|
| I. Test-First | Rules separated from rendering; xUnit tests written first for C1–C6 | ✅ | ✅ `DropZone.Core` has no UI or clock dependency; elapsed time is injected |
| II. Security & Privacy | No secrets, no personal data, no network calls, input limited to one key + one button | ✅ | ✅ No external input besides keys; no third-party packages |
| III. Simplicity | Only SDK-provided frameworks; no JS, no canvas, no extra libraries | ✅ | ✅ 2 source projects + 1 test project; justified below |
| IV. Ask Before Major Decisions | Stack chosen by owner (Blazor WASM, C#, xUnit) | ✅ | ✅ bUnit deliberately not added (would need approval) |
| V. Browser-Native, Zero Install | Standalone WASM, static publish, auto-start | ✅ | ✅ Verified by quickstart §3 |
| VI. Original Content Only | Own grid size (7 × 11), own CSS visuals, no external assets | ✅ | ✅ No image/audio assets in this feature |
| Platform: performance targets stated | Yes (above) | ✅ | ✅ |

**Result**: PASS — no violations.

## Project Structure

### Documentation (this feature)

```text
specs/001-falling-block/
├── plan.md              # This file
├── research.md          # Phase 0 output
├── data-model.md        # Phase 1 output
├── quickstart.md        # Phase 1 output
├── contracts/
│   ├── core-api.md      # DropZone.Core public API + guarantees C1–C6
│   └── ui.md            # Player-facing page contract
└── tasks.md             # Phase 2 output (/speckit-tasks - not created here)
```

### Source Code (repository root)

```text
DropZone.slnx                     # solution
src/
├── DropZone.Core/                # class library, pure game rules (no UI, no clock)
│   ├── PlayArea.cs
│   ├── GridPosition.cs
│   ├── BlockState.cs
│   └── FallingBlockGame.cs
└── DropZone.Web/                 # standalone Blazor WebAssembly app
    ├── Program.cs
    ├── App.razor
    ├── Pages/
    │   ├── Game.razor            # route "/", renders grid, timer loop, input
    │   └── Game.razor.css        # grid + block styling (original visuals)
    └── wwwroot/
        ├── index.html
        └── css/app.css
tests/
└── DropZone.Core.Tests/          # xUnit
    ├── PlayAreaTests.cs
    └── FallingBlockGameTests.cs
```

**Structure Decision**: Two source projects so the rules (`DropZone.Core`) can be tested without
a browser (Constitution I), plus one xUnit test project. The Blazor template's sample pages
(Counter, Weather, layout navigation) are removed — the app has a single page.

## Design Notes

- **Game loop** (research R4/R5): `Game.razor` runs a `PeriodicTimer` at 50 ms on first render,
  measures real time with a `Stopwatch`, and calls `game.Advance(elapsed)`; gaps > 250 ms are
  discarded (pause while hidden). `StateHasChanged()` only when `Advance` returns true. The timer
  is disposed with the component (`IAsyncDisposable`).
- **Landing timing**: block reaches the bottom row at 5.0 s and becomes `Landed` on the next step
  at 5.5 s, as in spec acceptance scenario 3 (contract C6).
- **Publish settings** (research R9): `InvariantGlobalization=true`; default trimming in Release.
- **UI text** is Swedish ("Blocket faller…", "Blocket har landat!", "Starta om"), see
  [contracts/ui.md](./contracts/ui.md).

## Complexity Tracking

No constitution violations. The only structural choice beyond a single project is the
Core/Web split, which the constitution itself requires (Principle I: game logic testable
without a browser canvas).

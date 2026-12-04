# Implementation Plan: Next Block and Landing Shadow

**Branch**: `006-next-and-ghost` | **Date**: 2026-12-04 | **Spec**: [spec.md](./spec.md)

**Input**: Feature specification from `/specs/006-next-and-ghost/spec.md`

## Summary

The player sees where the falling block will land and which block comes next.

- Core: `FallingBlockGame` chooses one shape ahead and exposes it as `NextShape`, and computes
  `Landing`, the falling piece moved straight down as far as it fits. `Shapes.Preview` gives a
  shape's cells trimmed for the small box. All three are unit-tested first.
- Web: `Game.razor` marks the landing cells as `ghost` and adds a `next` panel to the side
  panel. On a computer it sits above the score, labelled "Nästa".
- Phone: CSS only. Each value in the status row moves under its label, which frees room for the
  next box. The row keeps its 32 points, and the cell size formula is not touched.
- Look (approved by the owner 2026-12-04): the shadow is a thin, half see-through outline in the
  block's color.

## Technical Context

**Language/Version**: C# 14 / .NET 10 (`net10.0`) and CSS. No JavaScript changes.

**Primary Dependencies**: Blazor WebAssembly. No new packages.

**Storage**: N/A.

**Testing**: xUnit (`DropZone.Core.Tests`, 378 tests passing before this feature). Manual checks
in a browser and on phones via [quickstart.md](./quickstart.md).

**Target Platform**: Evergreen desktop browsers; current Safari on iOS and Chrome on Android in
portrait.

**Project Type**: Browser game (Blazor WASM single page + class library)

**Performance Goals**: steady 60 fps as before (SC-006). `Landing` costs at most 21 fit checks
of 4 cells per render.

**Constraints**: download growth under 5 KB; no new asset files; phone play area cells exactly
as before (FR-013); status row stays 32 points; visible screen from 360 × 550 points.

**Scale/Scope**: 1 new Core type, 2 changed Core classes, 2 changed web files.

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

| Principle | Check | Pre-research | Post-design |
|-----------|-------|--------------|-------------|
| I. Test-First | Next shape, landing and preview cells are in Core (C34–C38), tests first. Markup and CSS have no automated harness, as before; they get manual checks (V1–V9). | ✅ | ✅ |
| II. Security & Privacy | No input, network, data or persistence is added. | ✅ | ✅ |
| III. Simplicity | One shape ahead only; no queue, setting, hard drop or new component. No new dependency. | ✅ | ✅ |
| IV. Ask Before Major Decisions | The owner chose the phone placement, the shadow's look and the status row layout (2026-12-04). No push or deploy without approval. | ✅ | ✅ |
| V. Browser-Native, Zero Install | Unchanged; static files. | ✅ | ✅ |
| VI. Original Content Only | Drawn with the existing blocks, font and palette; no new assets. | ✅ | ✅ |
| Platform: mobile/touch scope | Required by this spec. | ✅ | ✅ |
| Platform: tech stack and JS rule | No stack or JavaScript change. | ✅ | ✅ |
| Platform: performance targets stated | Yes (above). | ✅ | ✅ |

**Result**: PASS, no violations.

## Project Structure

### Documentation (this feature)

```text
specs/006-next-and-ghost/
├── plan.md
├── research.md          # R1–R5
├── data-model.md
├── quickstart.md
├── contracts/
│   ├── core-api.md      # guarantees C34–C38
│   └── ui.md
├── checklists/requirements.md
└── tasks.md             # /speckit-tasks, not created here
```

### Source Code (repository root)

```text
src/
├── DropZone.Core/
│   ├── FallingBlockGame.cs   # changed: NextShape, Landing
│   ├── ShapePreview.cs       # new record
│   └── Shapes.cs             # changed: Preview(kind)
└── DropZone.Web/
    ├── Pages/Game.razor      # changed: ghost cells, next panel
    └── Pages/Game.razor.css  # changed: ghost, next panel, phone status row
tests/DropZone.Core.Tests/
├── NextShapeTests.cs             # new (C34, C35)
├── LandingTests.cs               # new (C36, C37)
├── ShapesTests.cs                # changed (C38)
└── Presentation/PixelFontTests.cs # changed: "Nästa"
```

**Structure Decision**: Keep the three existing projects.

## Design Notes

- **Order of work** follows the spec priorities: shadow (US1), next box on a computer (US2),
  phone status row (US3).
- The order in which shapes appear is the same as before for the same shape source (R1), so
  existing tests should pass unchanged.
- `--cell`, `--status-row` and `--controller` in the portrait rules stay as they are.

## Risks

- A one-art-pixel outline at half strength may be faint on a small phone in sunlight. Checked on
  a real phone (V9); strength and width can be tuned within the approved look.
- Dark shape colors (violet, blue) give a weaker outline than amber or lime (V2).
- The side panel grows by one box. In a very low desktop window its bottom may be cut off
  somewhat earlier than today (V4).

## Decisions for owner review (minor, reversible; Constitution IV)

- A restarted game begins with the block that was in the box, unless the old game was over (R1).
- On a computer the box is at the top of the side panel (R4).
- The box on a phone uses smaller cells than the play area (R5).

## Complexity Tracking

No violations.

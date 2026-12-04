# Quickstart: Playable Game

How to prove the feature works end-to-end. The exact behavior is in
[contracts/core-api.md](./contracts/core-api.md) (C1–C12) and [contracts/ui.md](./contracts/ui.md).

## Prerequisites

- .NET SDK 10.0.x (`dotnet --list-sdks`)
- A current desktop browser (Chrome/Edge, Firefox or Safari) and a keyboard

## 1. Automated tests (game rules)

```powershell
dotnet test
```

Expected: all `DropZone.Core.Tests` pass, covering guarantees C1–C12 (SC-003, SC-004).

## 2. Run the game locally

```powershell
dotnet run --project src/DropZone.Web
```

Open the printed URL (e.g. `http://localhost:5xxx`).

| # | Check | Expected |
|---|-------|----------|
| V1 | Page loads | Within about 3 s an 11 × 21 grid shows a colored 4-cell block at the top, centered. Score 0, Rows 0, Level 1 (SC-001, FR-005, FR-015). |
| V2 | ← / → taps | The block moves one column per tap and stops at each wall (US1-1..3). |
| V3 | Hold ← | After a short pause the block glides one column at a time to the wall (FR-007). |
| V4 | ↑ in open space / next to a wall | Turns a quarter clockwise / does nothing if the turn would leave the area (US1-4/5). Holding ↑ turns only once. |
| V5 | Hold ↓, then release | The block falls much faster, then back to normal speed (FR-009). |
| V6 | Keep ↓ held through a landing | The next block falls at normal speed until ↓ is pressed again (edge case). |
| V7 | Let blocks land | Each locks, keeps its color, and the next appears at once. Over about 20 blocks, several different shapes and colors appear (US2, FR-004). |
| V8 | Slide a block under an overhang before it locks | It moves in if there is space (US2-3). |
| V9 | Fill one row | The row vanishes, blocks above drop one row, Score +100, Rows +1 (US3-1). |
| V10 | Clear 2+ rows with one block | All vanish together. Score +400 for 2, +900 for 3, +1600 for 4 (US3-2). |
| V11 | Clear 10 rows | Level shows 2 and blocks fall visibly faster (FR-016, SC-007). |
| V12 | Stack to the top | "Spelet är slut! Slutpoäng: …" is shown, arrows do nothing (US4-1/2). |
| V13 | Restart (button and `R`), during play and after game over | Empty grid, Score 0, Rows 0, Level 1, new block at top (US4-3). |
| V14 | Page scroll | Arrow keys never scroll the page, even in a small window (FR-011). |
| V15 | Hide the tab for about 10 s mid-fall, holding → when leaving | On return the block is where it was and is not sliding (edge cases). |
| V16 | Key responsiveness | Every arrow press visibly responds immediately, under 0.1 s (SC-002). |
| V17 | DevTools → CPU 6× slowdown | Fall rhythm and controls still behave the same (FR-019). |

## 3. Static build (deployability)

```powershell
dotnet publish src/DropZone.Web -c Release -o publish
```

Expected: `publish/wwwroot` holds only static files and runs from any static host, with no
install or sign-in (Constitution V).

# Quickstart: Falling Block

How to prove the feature works end-to-end. See [contracts/core-api.md](./contracts/core-api.md)
and [contracts/ui.md](./contracts/ui.md) for the exact behavior being checked.

## Prerequisites

- .NET SDK 10.0.x (`dotnet --list-sdks`)
- A current desktop browser (Chrome/Edge, Firefox or Safari)

## 1. Automated tests (game rules)

```powershell
dotnet test
```

Expected: all `DropZone.Core.Tests` pass, covering guarantees C1–C6 in the core API contract.

## 2. Run the game locally

```powershell
dotnet run --project src/DropZone.Web
```

Open the URL printed in the console (e.g. `http://localhost:5xxx`).

| # | Check | Expected |
|---|-------|----------|
| V1 | Page loads | Within ~3 s a 7 × 11 grid is shown with one block in the top row, center column; status "Blocket faller…" (SC-001, FR-003). |
| V2 | Watch the fall | Block moves down exactly one cell about every 0.5 s, never sideways (FR-004, SC-004). |
| V3 | Landing | After ~5 s the block is in the bottom row; ~0.5 s later it changes appearance and status shows "Blocket har landat!". It stays there (FR-006, FR-007, SC-002, SC-003). |
| V4 | Other keys | Arrow keys, space etc. do nothing (FR-010). |
| V5 | Restart button | Block returns to top row, center, and falls again (FR-009). |
| V6 | `R` key mid-fall | Same as V5, also while still falling (edge case). |
| V7 | Hide the tab for ~10 s mid-fall | On return the block is in the same row it was in, then continues (edge case). |
| V8 | Resize the window mid-fall | Block stays in its cell and still lands in the bottom row (edge case). |
| V9 | DevTools → Performance → CPU 6× slowdown, restart | Fall still takes ~5 s (±10%) and ends in the bottom row (SC-003, FR-008). |

## 3. Static build (deployability)

```powershell
dotnet publish src/DropZone.Web -c Release -o publish
```

Expected: `publish/wwwroot` contains only static files and can be served by any static file
host; no install or sign-in needed to play (Constitution V).

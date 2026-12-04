# Quickstart: validating feature 007

```powershell
dotnet build DropZone.slnx
dotnet test DropZone.slnx
dotnet run --project src/DropZone.Web
```

Expected behavior: [contracts/ui.md](./contracts/ui.md) and the timeline in
[data-model.md](./data-model.md).

## Computer

| # | Do | Expect |
|---|----|--------|
| V1 | Clear one row, then two or three, also not adjacent | Short stop; exactly those rows flash white twice, burst into particles of their colors; all gone within a second |
| V2 | Clear four rows | As V1, plus a clear shake of the play area and a large amber "BOOM!"; nothing else moves |
| V3 | Clear three rows | No shake, no "BOOM!" |
| V4 | Hold ← through a clear; press ↑ and tap → during the flashing | Held direction continues on the new block; the taps do nothing |
| V5 | Pause during the flashing and during the particles; resume; restart during an effect | Picture stands still and continues; restart removes everything |
| V6 | Switch the tab away during an effect and back | The effect continues from where it was |
| V7 | Turn on reduced motion (system setting or developer tools emulation); clear one and four rows | Calm fade; no flashes, particles or shake; "BOOM!" shown |
| V8 | Watch the next box over some twenty blocks from a new game and after a restart | Each group of seven from the start holds all shapes; the box is always right |

## Phone emulation

Sizes 360 × 550, 375 × 667, 390 × 844 and 430 × 930, with touch.

| # | Do | Expect |
|---|----|--------|
| V9 | Clear rows, including four; use the controller during the effects | As on a computer; status row and controller still; no scrolling; play area as large as on `main` |

## Real phones (before merge)

Start with `dotnet run --project src/DropZone.Web --urls http://0.0.0.0:5080` and open
`http://<the computer's IP>:5080` on the same Wi-Fi.

| # | Do | Expect |
|---|----|--------|
| V10 | On an iPhone and an Android phone, play and clear rows, including four | Effects smooth enough, buttons respond at once afterwards, nothing left on screen |

`dotnet run` serves a debug build that is slower than the published one; judge smoothness on a
published build if it stutters.

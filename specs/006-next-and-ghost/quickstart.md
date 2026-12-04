# Quickstart: validating feature 006

```powershell
dotnet build DropZone.slnx
dotnet test DropZone.slnx
dotnet run --project src/DropZone.Web
```

Expected behavior: [contracts/ui.md](./contracts/ui.md).

## Computer

| # | Do | Expect |
|---|----|--------|
| V1 | Start a game; move and rotate over an uneven stack and under an overhang; let blocks fall | Shadow follows at once; each block locks where its shadow was |
| V2 | Look at each of the seven shapes' shadows next to landed blocks | Clearly a shadow, visible in every color; the grid shows through |
| V3 | Watch the box over ten locks; pause, resume; restart; play to game over | Box always shows the coming block, centered; unchanged by pause; empty at game over, panel does not move; no shadow at game over |
| V4 | Window sizes 1920 × 1080, 1280 × 720 and 1024 × 600, also at game over | Box beside the play area; nothing overlaps or is cut off |

## Phone emulation

Sizes 360 × 550, 375 × 667, 390 × 844 and 430 × 930, with touch.

| # | Do | Expect |
|---|----|--------|
| V5 | Before the change (on `main`) and after: measure one play area cell at each size | Identical |
| V6 | Look at the status row; set a six-digit score in the developer tools | Order and layout as in the UI contract; nothing overlaps; no scrolling |
| V7 | Play, pause, game over, new game with START | Shadow and box behave as on a computer |
| V8 | Repeat feature 005's quickstart V1–V7 | Still pass |

## Real phones (before merge)

Start with `dotnet run --project src/DropZone.Web --urls http://0.0.0.0:5080` and open
`http://<the computer's IP>:5080` on the same Wi-Fi.

| # | Do | Expect |
|---|----|--------|
| V9 | Play a few minutes on an iPhone and an Android phone, also in bright light | Shadow is easy to see yet not taken for a block; the next shape is readable at a glance; smooth |

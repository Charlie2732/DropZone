# Quickstart: Touch Gestures on Phones

## Run

```bash
dotnet test DropZone.slnx
dotnet run --project src/DropZone.Web --urls http://0.0.0.0:5080
```

On a phone on the same network, open `http://<computer address>:5080`.

## Scenarios

| Id | Check | Expected |
|----|-------|----------|
| V1 | Tests | All pass |
| V2 | Headless Chrome as phone at 360 × 550, 390 × 844, 430 × 930 | No controller, no scrolling, row fits without overlap, cell ≥ before (20 at 360 × 550) |
| V3 | Headless Chrome desktop 1366 × 650 | As before this feature; no pause button, layer or guide |
| V4 | Headless Chrome phone with touch input | Tap rotates, drag follows, drag down speeds, a quick swipe does not drop, pause and resume, restart after 1 s |
| V5 | Phone: first game, then reload and start again | Guide shown once (US4) |
| V6 | Phone: US1 scenarios | As written |
| V7 | Phone: US2 scenarios | As written |
| V8 | Phone: quick swipes down, then 5 minutes of play | No block jumps to the bottom, no scroll or zoom (SC-005) |

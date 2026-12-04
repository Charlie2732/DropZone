# Quickstart: validating feature 005

```powershell
dotnet build DropZone.slnx
dotnet test DropZone.slnx
dotnet run --project src/DropZone.Web
```

Expected behavior: [contracts/ui.md](./contracts/ui.md).

## Phone emulation (desktop browser)

In the developer tools, use device emulation with touch, in sizes 360 × 550, 375 × 667,
390 × 844 and 430 × 930.

| # | Do | Expect |
|---|----|--------|
| V1 | Each size: splash, title, game | Everything fits; no scrolling; no controller before the game |
| V2 | Measure controller and play area | Controller ≤ 25 % and play area (with frame) ≥ 60 % of the height |
| V3 | Tap and hold each pad direction; slide between them and off | Moves, repeats, soft drops and releases as in the spec |
| V4 | Tap and hold A | One rotation per tap |
| V5 | START, then pad and A, then START | Pause with "PAUS", nothing moves, resume |
| V6 | SELECT twice | Speaker icon follows; sound off and on |
| V7 | Play to game over, tap START | Message with "START: ny omgång"; new game |
| V8 | Turn emulation off, repeat feature 004's quickstart V1, V5, V7, V13, V14 | Desktop page as before; no controller or new elements |

## Real phones (before merge)

Start the server so the phone can reach it, on the same Wi-Fi, and open
`http://<the computer's IP>:5080`. Windows may ask to allow it through the firewall.

```powershell
dotnet run --project src/DropZone.Web --urls http://0.0.0.0:5080
```

Run on an iPhone (Safari) and an Android phone (Chrome).

| # | Do | Expect |
|---|----|--------|
| V9 | On splash, title, play, pause and game over: swipe, pull down, pinch, double-tap (also fast repeated taps on A) and long-press everywhere, with the address bar both shown and collapsed | Nothing scrolls, zooms, reloads, selects or opens; Start and every control still react. iOS system gestures from the screen edges are not counted |
| V10 | Hold a direction and tap A with the other thumb | Both work |
| V11 | Check notch, home indicator, address bar | Nothing hidden |
| V12 | Fresh load, ringer on, tap Start | Music plays; landing a block makes a sound |
| V13 | Switch app and return; take or simulate a call | Game and sound recover; no stuck button |
| V14 | Rotate to landscape and back | Game state intact |
| V15 | Play 5 minutes | Fewer than 1 in 50 presses missed or wrong; smooth |

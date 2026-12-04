# Quickstart: validating feature 008

```powershell
dotnet build DropZone.slnx
dotnet test DropZone.slnx
dotnet run --project src/DropZone.Web
```

Expected behavior: [contracts/ui.md](./contracts/ui.md).

## Computer (Chrome or Edge, then Firefox)

| # | Do | Expect |
|---|----|--------|
| V1 | Game screen at several window sizes | Middle of the heading within 2 px of the middle of the play field (SC-001) |
| V2 | Title and game: click the button, press it again; F twice; F then Esc | Fullscreen on and off; icon and name follow; keys work right after a click |
| V3 | Windows of 1366 × 650 and 1280 × 600, running and game over | Whole side panel visible, with the new button and hint |
| V4 | 1920 × 1080 at 100 % and 150 % scaling: compare the cell in window and fullscreen | Larger in fullscreen (SC-004); sharp; nothing scrolls |
| V5 | Switch 20 times during a game, also while paused and while holding an arrow | Same state; no block keeps moving (SC-005) |
| V6 | Ctrl+F; hold F | Browser search; one switch |

## Phone emulation and Android

| # | Do | Expect |
|---|----|--------|
| V7 | Sizes 360 × 550, 390 × 844, 430 × 930: title and game | Button in place, 44 × 44, nothing overlaps or is pushed off; controller height as before |
| V8 | Android Chrome: enter and leave with the button and the back gesture | Bars hidden; play area grows; button follows |

## iPhone (real device, before merge)

Start the server so the phone can reach it, on the same Wi-Fi, and open
`http://<the computer's IP>:5080`.

| # | Do | Expect |
|---|----|--------|
| V9 | In Safari, tap the button during a game; close | Panel; game paused; then it goes on |
| V10 | Share → Add to Home Screen | Own icon, name "DropZone" |
| V11 | Open from the icon and play | No bars, no button, nothing under notch or home indicator, sound after Start (SC-006) |

## Rendering the icons

`img/icon.svg` is the source. Render it with a headless browser to 192 × 192 and 512 × 512, and
at 160 × 160 centered on `--c-ink` for 180 × 180. The test of C54 checks the results.

## Regression

Feature 005's V1–V8 and feature 004's V1, V5, V7, V13, V14.

# Quickstart: validating feature 004

```powershell
dotnet build DropZone.slnx
dotnet test DropZone.slnx
dotnet run --project src/DropZone.Web
```

Open the printed URL, with sound on. Expected behavior: [contracts/ui.md](./contracts/ui.md).

| # | Do | Expect |
|---|----|--------|
| V1 | Load the page and touch nothing | Splash for about 3 s, stepped fade to the title, silence |
| V2 | Wait 60 s on the title | No game, no sound |
| V3 | Click and press Enter during splash and fade | No game starts |
| V4 | Hold Enter from the splash into the title | No game until Enter is pressed again |
| V5 | Click Start, then press ← | Game and music start; the block moves |
| V6 | Reload, press Enter on the title | Same as V5 |
| V7 | Press P mid-fall, wait 30 s, press arrows | "PAUS" shown, silence, nothing moves |
| V8 | Press P again | Same position; music continues from where it stopped |
| V9 | Pause and resume with the button, then press arrows and Enter | Arrows work; Enter does nothing |
| V10 | Pause, switch tab, return; then click in the page | Still paused and silent |
| V11 | Play, switch tab, return | Resumes as before, no "PAUS" |
| V12 | Pause, press M twice, resume; pause, press M once, resume | No sound while paused; setting applies after resume |
| V13 | Pause, press R | New running game, music from the start |
| V14 | Let the game end, press P, then R | P does nothing; R starts a new game without splash or title |
| V15 | Press M on the title, then start | Game is silent; button shows "Ljud: av" |
| V16 | Resize to a small window and zoom to 150 % on all screens | Everything visible and sharp |
| V17 | Hold ← while pausing, release, resume | Block does not keep moving |

Run V1, V5 and V8 in a Chromium browser and in Firefox.

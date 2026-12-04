# Quickstart: NES-Style Retro Look and Sound

These steps prove that the feature works from start to finish. The exact behavior is defined in
[contracts/core-api.md](./contracts/core-api.md) (C13–C22),
[contracts/audio-interop.md](./contracts/audio-interop.md) and [contracts/ui.md](./contracts/ui.md).

## Prerequisites

- .NET SDK 10.0.x (`dotnet --list-sdks`)
- A current desktop browser (Chrome or Edge, Firefox, or Safari), a keyboard, and speakers or
  headphones

## 1. Automated tests

```powershell
dotnet test
```

Expected:

- All 001 and 002 tests pass unchanged (SC-008).
- The new tests pass:
  - lock events (C13)
  - generators (C14)
  - parser (C15)
  - song (C16)
  - rendering and seam (C17)
  - effects (C18)
  - PCM encoding (C19)
  - sound director (C20)
  - pixel font (C21)
  - palette check of the CSS and SVG (C22, SC-002)

## 2. Run the game locally

```powershell
dotnet run --project src/DropZone.Web
```

Open the URL that the command prints.

### Look (US1)

| # | Check | Expected |
|---|-------|----------|
| V1 | Page loads | The title, the stats, the hint and the buttons are all in a blocky pixel font with hard edges (FR-001). |
| V2 | Zoom in close on a landed block | Each cell has a light top and left edge, a dark bottom and right edge, and a dark outline. There are no rounded corners, blur or glow (FR-002). |
| V3 | Empty play area | A faint grid shows every cell, and blocks stand out clearly from it (FR-005). |
| V4 | Frame | A pixel brick frame surrounds all four sides of the play area (FR-006). |
| V5 | Browser zoom at 67 %, 100 % and 150 %, and a resized window | Pixels stay sharp and square, the text stays readable, and the page does not scroll (FR-007, 002's FR-011). At a 800 × 600 window the whole play area and frame are visible. |
| V6 | Seven shapes | Over about 20 blocks, all shape colors can be told apart, and they match the 002 hues (FR-004). |

### Music (US2)

| # | Check | Expected |
|---|-------|----------|
| V7 | Page loads, no input yet | Silence and no errors in the console (US2-1). |
| V8 | Press an arrow key | Music starts within about 0.5 s. It is fast, in a minor key, and you hear lead, harmony, bass and drums (US2-2/3). |
| V9 | Listen for about 80 s | It loops at least twice with no gap, click or stumble at the loop point (FR-010). |
| V10 | Switch tab for 5 s, then come back | The music and the game pause, then resume together (US2-5). |
| V11 | Stack to the top, then press R | The music stops at game over, then starts again from the beginning on restart (US2-6). |

### Sound control (US3)

| # | Check | Expected |
|---|-------|----------|
| V12 | Press M during play | All sound stops at once. The button shows "LJUD: AV" (US3-1). |
| V13 | Press M again | Sound comes back, the music continues in time, and the button shows "LJUD: PÅ" (US3-2). |
| V14 | Click the sound button, then press the arrow keys | Sound toggles, and the arrows still move the block (FR-020). |
| V15 | Mute, then land a block and clear a row | No effects are heard (US3-3). |
| V16 | Press M on the game-over screen, then restart | The setting toggles, and the next game uses the new setting (US3-4). |
| V17 | Hold ← while pressing M | The block keeps moving (edge case). |
| V18 | Reload the page | Sound is on again (FR-019). |

### Effects (US4)

| # | Check | Expected |
|---|-------|----------|
| V19 | Land a block without clearing a row | A short thud or blip plays (US4-1). |
| V20 | Clear one row, then clear 2 or more rows at once | A rising chime plays once each time, different from the landing sound (US4-2, edge case). |
| V21 | Hold ↓ through several landings | Each landing is heard, the sounds do not pile up, and the music keeps its tempo (US4-3/4). |

### Robustness

| # | Check | Expected |
|---|-------|----------|
| V22 | Open DevTools → Performance and play for 30 s with music | The frame rate is steady and the arrows respond as quickly as before (SC-007). The music is ready within about 2 s of load (R8). |
| V23 | Disable audio (for example a browser with Web Audio off, or `AudioContext` deleted in the console before load) | The game plays normally and silently, with no error shown. The sound button still toggles its label (FR-021). |

## 3. Originality check (before merge)

- `CREDITS.md` lists these as original DropZone work, with their origin:
  - the font (`PixelFont`)
  - the palette
  - `frame.svg`
  - the music (`Song.DropZoneTheme`)
  - the effects
- At least 5 listeners who know classic 8-bit games hear the music. None of them names an
  existing tune or says it closely resembles one (SC-003, FR-011). Record the result in the
  PR.

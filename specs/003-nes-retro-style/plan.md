# Implementation Plan: NES-Style Retro Look and Sound

**Branch**: `003-nes-retro-style` | **Date**: 2026-12-04 | **Spec**: [spec.md](./spec.md)

**Input**: Feature specification from `/specs/003-nes-retro-style/spec.md`

**Note**: This template is filled in by the `/speckit-plan` command; its definition describes the execution workflow.

## Summary

This feature gives the 002 game an 8-bit look and sound without changing any game rules.

**Look**:

- An own 5 × 7 bitmap pixel font, drawn as crisp SVG.
- Blocks with hard 1-pixel highlight and shadow edges.
- A palette of 16 own colors.
- A clearer pixel grid.
- A pixel brick frame on all four sides.
- Everything snaps to a whole-pixel unit, so it stays sharp at every size.

**Sound**:

- An original 36-second loop in C minor at 160 BPM, on four voices: two square, triangle and
  noise.
- Two short effects: one for a landed block and one for cleared rows.
- One mute toggle, available as the M key and as a button.

All sound is synthesized and tested in C# (`DropZone.Core.Audio`). A pure `SoundDirector`
decides when sound plays. An own JS module of about 60 lines only plays the finished buffers
through Web Audio. The owner chose this approach on 2026-12-04, together with the own bitmap
font.

## Technical Context

**Language/Version**: C# 14 / .NET 10 (`net10.0`), unchanged. Plus one ES2020 JavaScript module (`wwwroot/js/audio.js`).

**Primary Dependencies**: Blazor WebAssembly (in the SDK) and the browser's Web Audio API (platform). No packages added.

**Storage**: N/A. Sound on or off lives only for the session (FR-019).

**Testing**: xUnit (`DropZone.Core.Tests`) for C13–C22. Manual browser checks via [quickstart.md](./quickstart.md).

**Target Platform**: Evergreen desktop browsers (Chromium, Firefox, Safari). Needs CSS `round()` and Web Audio, both available in current versions.

**Project Type**: Browser game (Blazor WASM single page + class library)

**Performance Goals**:
- 60 fps and key response unchanged while audio plays (SC-007).
- Music rendered and ready within 2 s after the first render, in 1 s chunks that do not block
  the 20 ms tick (R8).
- Effects heard within 100 ms of the event (SC-006).
- Mute takes effect within 100 ms (FR-018).

**Constraints**:
- Download growth is about 10 KB at most: the JS (~3 KB), the frame SVG (< 1 KB) and the
  code. No audio or font files.
- Audio memory is about 3.5 MB for the 36 s float buffer.
- No sound before the first gesture (browser rule).
- The game must work silently without Web Audio (FR-021).

**Scale/Scope**:
- New Core types: 1 game record and about 10 audio types (2 of them sound classes), plus 1
  font type.
- New web files: 1 Razor component, 1 JS module, 1 SVG and 1 CSS file.
- 1 new `CREDITS.md`.

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

| Principle | Check | Pre-research | Post-design |
|-----------|-------|--------------|-------------|
| I. Test-First | The synthesis, score, effects, mute and start/stop rules, lock events, font coverage and palette are all in Core or checkable from Core tests (C13–C22), and the tests are written first. The untested part is only the JS playback and the CSS look, which are checked manually. | ✅ | ✅ The JS has no rules (contracts/audio-interop.md). |
| II. Security & Privacy | No network, no personal data, no persistence. The JS makes no requests. Input is limited to fixed keys. | ✅ | ✅ |
| III. Simplicity | One new JS module, justified below. No packages. No new projects. The font and the audio use the existing Core library. | ⚠️ JS interop is new | ✅ Justified in Complexity Tracking, the smallest possible JS |
| IV. Ask Before Major Decisions | The JS interop and the font source are major. The owner was asked and chose them on 2026-12-04. Smaller choices are listed below for review. | ✅ | ✅ |
| V. Browser-Native, Zero Install | Platform Web Audio only, no plugin. Static files. It plays silently where audio is unavailable. | ✅ | ✅ |
| VI. Original Content Only | Own font, palette, frame, melody and effects, recorded in a new `CREDITS.md`. The style reference stays in the spec input only. The melody has a documented originality process and a listening check (R4, SC-003). | ✅ | ✅ |
| Platform: performance targets stated | Yes (above) | ✅ | ✅ |

**Result**: PASS. The one item marked ⚠️ is justified in Complexity Tracking and approved by the
owner.

## Project Structure

### Documentation (this feature)

```text
specs/003-nes-retro-style/
├── plan.md              # This file
├── research.md          # Phase 0 output (R1–R13)
├── data-model.md        # Phase 1 output
├── quickstart.md        # Phase 1 output (V1–V23 + originality check)
├── contracts/
│   ├── core-api.md      # Core additions + guarantees C13–C22 + music notation
│   ├── audio-interop.md # JS module exports and rules
│   └── ui.md            # Page contract changes
├── checklists/
│   └── requirements.md
└── tasks.md             # Phase 2 output (/speckit-tasks, not created here)
```

### Source Code (repository root)

```text
src/
├── DropZone.Core/
│   ├── LockEvent.cs              # new
│   ├── FallingBlockGame.cs       # changed: records LockEvents, TakeLockEvents()
│   ├── Audio/
│   │   ├── Voice.cs, Duty.cs, Drum.cs, SoundEffect.cs   # new enums
│   │   ├── NoteEvent.cs          # new
│   │   ├── Pitch.cs              # new
│   │   ├── Generators.cs         # new: pulse, triangle, LFSR noise
│   │   ├── PatternParser.cs      # new
│   │   ├── Song.cs               # new: DropZoneTheme patterns (original composition)
│   │   ├── PcmBuffer.cs          # new
│   │   ├── Synthesizer.cs        # new: song + effects rendering, chunks
│   │   ├── AudioCommand.cs       # new
│   │   └── SoundDirector.cs      # new
│   └── Presentation/
│       └── PixelFont.cs          # new: 5×7 glyph data
└── DropZone.Web/
    ├── Pages/
    │   ├── Game.razor            # changed: PixelText, sound button, M key, audio wiring
    │   └── Game.razor.css        # changed: pixel blocks, grid, frame, panels (palette only)
    ├── Components/
    │   └── PixelText.razor       # new: SVG text + hidden plain text
    ├── Audio/
    │   └── AudioPlayer.cs        # new: thin wrapper over the JS module, swallows JS errors
    └── wwwroot/
        ├── css/palette.css       # new: 16 colors as custom properties
        ├── css/app.css           # changed: palette colors, no system font for game text
        ├── img/frame.svg         # new: own brick tile
        ├── js/audio.js           # new
        └── index.html            # changed: link palette.css
tests/
└── DropZone.Core.Tests/
    ├── LockEventTests.cs         # new (C13)
    ├── Audio/GeneratorTests.cs   # new (C14)
    ├── Audio/PatternParserTests.cs  # new (C15)
    ├── Audio/SongTests.cs        # new (C16)
    ├── Audio/SynthesizerTests.cs # new (C17–C19)
    ├── Audio/SoundDirectorTests.cs  # new (C20)
    ├── Presentation/PixelFontTests.cs  # new (C21)
    └── Presentation/PaletteTests.cs    # new (C22: reads web CSS/SVG from the repo)
CREDITS.md                        # new: origin of font, palette, frame, music, effects
```

**Structure Decision**: Keep the existing three projects. Audio and font code go into Core
namespaces (`Audio`, `Presentation`), so they can be tested without a browser. The web project
gains one component, one small audio wrapper and static assets. Nothing is removed. The 002 game
rules are untouched except for the additive `TakeLockEvents()`.

## Design Notes

- **Order of work**:
  1. Visual (US1), with no JS.
  2. Lock events and the sound director.
  3. Synthesis and the song.
  4. The JS module and wiring (US2 to US4).
  Each step can be shipped and tested on its own.
- **Audio wiring in `Game.razor`**: after each `Advance` or input, drain `TakeLockEvents()` →
  `SoundDirector.OnLocks` → `AudioPlayer`. Watch for the change into `IsGameOver` →
  `OnGameOver()`. `Restart()` → `OnRestart()`. Keydown and click → `OnInteraction()` before
  the key is handled.
- **Composing the theme**: it is written in the pattern notation ([core-api.md](./contracts/core-api.md#music-notation))
  inside `Song.cs`, following the form in R4.
  - The C16 tests (key, length, voices, seam) are written first and keep the composition
    honest.
  - The melody itself is judged by ear and by the listening check.
- **UI text stays in Swedish**. The font has Å, Ä and Ö. Text is shown in uppercase.

## Decisions for owner review (minor, reversible; Constitution IV)

- C minor, 160 BPM, 24 bars or 36 s; form Intro–A–B–Turnaround and the chord progressions (R2,
  R4).
- The 16 palette colors, with shape hues kept from 002 (R11).
- Effect designs: a falling blip for Landed, a rising chime for RowsCleared (R5).
- The sound button label "LJUD: PÅ" / "LJUD: AV" (R12).
- Text shown in uppercase in the pixel font (R9).
- The falling block's glow is removed, so it looks the same as landed blocks (R10).
- The music runs silently while muted rather than pausing (R6, US3-2).

## Complexity Tracking

| Violation | Why Needed | Simpler Alternative Rejected Because |
|-----------|------------|-------------------------------------|
| First JavaScript in the project (`audio.js`, about 60 lines) plus Blazor JS interop | Browsers expose sound only through Web Audio or media elements, and Blazor can reach either one only through JS interop. FR-008 to FR-018 cannot be met without it. Owner-approved on 2026-12-04. | No sound at all fails US2 to US4. An `<audio loop>` element still needs JS for `play()` and loops with a gap. A JS sequencer means more JS and less testability. |

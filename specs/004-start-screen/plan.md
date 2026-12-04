# Implementation Plan: Splash Screen, Title Screen and Pause

**Branch**: `004-start-screen` | **Date**: 2026-12-04 | **Spec**: [spec.md](./spec.md)

**Input**: Feature specification from `/specs/004-start-screen/spec.md`

## Summary

The page now opens on a 3-second splash, fades in a title screen and starts a game only on Start
or Enter. A running game can be paused with P or a button.

- A new pure class, `GameSession` (`DropZone.Core`), owns the screen flow, the game and the sound
  director. Every new rule (when Start, pause and restart apply, and what sound follows) lives
  there and is unit-tested.
- `FallingBlockGame` gains a `Paused` status in which time and movement input do nothing.
- `SoundDirector` starts music when the game starts, not on first interaction, and gains two
  commands: pause audio and resume audio. In `audio.js` they suspend and resume the audio
  context, which keeps the song position for free.
- `Game.razor` draws the three screens, the pause button and the "PAUS" overlay. The pixel font
  gains one glyph, `©`.

## Technical Context

**Language/Version**: C# 14 / .NET 10 (`net10.0`) and the existing ES module `wwwroot/js/audio.js`.

**Primary Dependencies**: Blazor WebAssembly and Web Audio. No packages or new JS modules.

**Storage**: N/A.

**Testing**: xUnit (`DropZone.Core.Tests`), 283 tests passing before this feature. Manual browser
checks via [quickstart.md](./quickstart.md).

**Target Platform**: Evergreen desktop browsers.

**Project Type**: Browser game (Blazor WASM single page + class library)

**Performance Goals**: title screen ready 4 s after the splash appears (SC-001: at most 5 s);
pause and resume visible and audible within 100 ms (SC-004); 60 fps and key response unchanged
(SC-006).

**Constraints**: download growth at most about 5 KB; no new asset files; the game still works
silently without Web Audio.

**Scale/Scope**: 2 new Core types (`GameSession`, `Screen`), 4 changed Core files, 4 changed web
files.

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

| Principle | Check | Pre-research | Post-design |
|-----------|-------|--------------|-------------|
| I. Test-First | Screen flow, pause, input guards and sound commands are in Core (C23–C28), tests first. JS and CSS are checked manually. | ✅ | ✅ |
| II. Security & Privacy | No network, data or persistence. Input is fixed keys and buttons. | ✅ | ✅ |
| III. Simplicity | One new class that replaces glue now in the page. No new dependency, project or JS module. | ✅ | ✅ |
| IV. Ask Before Major Decisions | Screens and pause are the owner's request. The defaults are listed below for review. No push or deploy without approval. | ✅ | ✅ |
| V. Browser-Native, Zero Install | Unchanged; static files. | ✅ | ✅ |
| VI. Original Content Only | The studio name is the owner's own (spec assumption). The `©` glyph is drawn for DropZone. | ✅ | ✅ |
| Platform: tech stack and JS rule | The existing module gains two functions without game rules. | ✅ | ✅ |
| Platform: performance targets stated | Yes (above). | ✅ | ✅ |

**Result**: PASS. No violations.

## Project Structure

### Documentation (this feature)

```text
specs/004-start-screen/
├── plan.md
├── research.md          # R1–R6
├── data-model.md
├── quickstart.md
├── contracts/
│   ├── core-api.md      # guarantees C23–C28
│   ├── audio-interop.md
│   └── ui.md
├── checklists/requirements.md
└── tasks.md             # /speckit-tasks, not created here
```

### Source Code (repository root)

```text
src/
├── DropZone.Core/
│   ├── Screen.cs                 # new enum
│   ├── GameSession.cs            # new
│   ├── GameStatus.cs             # changed: Paused
│   ├── FallingBlockGame.cs       # changed: Pause(), Resume(), IsPaused
│   ├── Audio/AudioCommand.cs     # changed: PauseAudio, ResumeAudio
│   ├── Audio/SoundDirector.cs    # changed: OnGameStart/OnPause/OnResume; OnInteraction removed
│   └── Presentation/PixelFont.cs # changed: © glyph
└── DropZone.Web/
    ├── Pages/Game.razor          # changed: screens, pause button, overlay, uses GameSession
    ├── Pages/Game.razor.css      # changed: splash, title, fade, pause styles
    ├── Audio/AudioPlayer.cs      # changed: two commands
    └── wwwroot/js/audio.js       # changed: pauseAudio, resumeAudio
tests/DropZone.Core.Tests/
├── GameSessionTests.cs           # new (C25–C28)
├── PauseTests.cs                 # new (C23)
├── Audio/SoundDirectorTests.cs   # changed (C24, replaces the first-interaction part of C20)
└── Presentation/PixelFontTests.cs  # changed: new UI strings and ©
```

**Structure Decision**: Keep the three existing projects.

## Design Notes

- **Order of work** follows the spec priorities: title screen and `GameSession` (US1), pause
  (US2), splash and fade (US3). Each step can be tried on its own.
- The loop, the stopwatch and focus handling stay in the page.
- Feature 003's rule that the first key press or click starts the music is replaced (FR-014).
  Its tests are rewritten, not kept alongside.

## Decisions for owner review (minor, reversible; Constitution IV)

- `GameSession` gathers screen flow and sound wiring in Core (R1).
- The fade is stepped (8 steps) rather than smooth. In-between colors appear only during that
  second (R4).
- The splash is laid out as "DUTCH GAME" / "STUDIOS" / "PRESENTS", in capitals like all pixel
  text.
- Pausing suspends all audio, so a sound effect that is mid-play finishes after resume (R3).

## Complexity Tracking

No violations.

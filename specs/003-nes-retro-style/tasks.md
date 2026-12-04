---

description: "Task list for feature 003-nes-retro-style"
---

# Tasks: NES-Style Retro Look and Sound

**Input**: Design documents from `/specs/003-nes-retro-style/`

**Prerequisites**: plan.md, spec.md, research.md, data-model.md, contracts/, quickstart.md

**Tests**: Included. Constitution I (Test-First, NON-NEGOTIABLE) requires a failing test before
the code for every rule. Every test task below MUST be run and seen failing before its
implementation task starts. The JS module and the CSS look have no automated tests; they are
checked manually with [quickstart.md](./quickstart.md).

**Organization**: Tasks are grouped by the four user stories in spec.md (US1–US4, P1–P4). Each
phase ends with `dotnet test` passing and the game running.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: Can run in parallel (different files, no dependencies on incomplete tasks)
- **[Story]**: The user story the task belongs to (US1–US4)
- Paths follow plan.md: `src/DropZone.Core/`, `src/DropZone.Web/`, `tests/DropZone.Core.Tests/`
- `C13`–`C22` refer to [contracts/core-api.md](./contracts/core-api.md). The JS exports are in
  [contracts/audio-interop.md](./contracts/audio-interop.md) and the page rules are in
  [contracts/ui.md](./contracts/ui.md). Field rules are cited as `data-model.md` →
  `Entity.field`.
- Rule for all stories: no 001 or 002 test file may be changed (SC-008, FR-022).

---

## Phase 1: Setup (Shared Infrastructure)

**Purpose**: Confirm the 002 baseline and add the shared files

- [X] T001 Run `dotnet build` and `dotnet test` from the repository root on branch `003-nes-retro-style`. Confirm that `DropZone.slnx` builds and that all existing tests in `tests/DropZone.Core.Tests/` pass. Record the test count in the implementation summary as the SC-008 baseline.
- [X] T002 [P] Create `CREDITS.md` at the repository root with one section each for Pixel font, Palette, Frame graphic, Music and Sound effects. Each section reads "Original work made for DropZone" and has a TODO line for its origin, to be filled in by the story that adds the asset (Constitution VI).
- [X] T003 [P] Create `tests/DropZone.Core.Tests/RepoPaths.cs`, an internal static helper whose `Root` walks up from `AppContext.BaseDirectory` until it finds `DropZone.slnx`. Throw `InvalidOperationException` with a clear message if the file is not found. `PaletteTests` uses it to read the web assets.

---

## Phase 2: Foundational (Audio base, blocking US2–US4)

**Purpose**: The sound building blocks and the JS player that music, mute and effects all use.
**US1 does not depend on this phase**, so US1 can be built in parallel with it.

**⚠️ CRITICAL**: US2, US3 and US4 cannot start until this phase is complete

### Tests (write FIRST, confirm they FAIL) ⚠️

- [X] T004 [P] Create `tests/DropZone.Core.Tests/Audio/GeneratorTests.cs` for C14 and for `Pitch.Frequency`.
  - **Pitch**: MIDI 69 is 440 Hz, 60 is about 261.63 Hz and 57 is 220 Hz.
  - **Pulse frequency**: sample `Generators.Pulse` at 24 000 Hz for 1 s at 220, 440 and 880 Hz. Upward zero crossings are within ±1 % of the frequency.
  - **Pulse duty**: the fraction of samples > 0 is 0.125, 0.25 and 0.5 (±1 %) for `Duty.Eighth`, `Quarter` and `Half`.
  - **Range**: every value is in [−1, 1].
  - **Triangle**: over one period, `Generators.Triangle` takes exactly 16 distinct values, and sampling the middle of each 1/32 of the period gives the levels 15→0 then 0→15, and its frequency is within ±1 %.
  - **Noise**: two `Generators.Noise` instances with the same seed give the same 10 000 values. Different seeds give different sequences. Every value is in [−1, 1].
- [X] T005 [P] Create `tests/DropZone.Core.Tests/Audio/PcmBufferTests.cs` for C19 (`data-model.md` → `PcmBuffer.SampleRate`, `PcmBuffer.Samples`).
  - **Encoding**: `ToPcm16()` gives 2 bytes per sample in little-endian order. 1.0 → 32767, −1.0 → −32767, 0 → 0 and 0.5 → 16383 or 16384.
  - **Duration**: `Duration` equals `Samples.Length / SampleRate`.
  - **Validation**: constructing with a sample outside [−1, 1] throws `ArgumentOutOfRangeException`.

### Implementation

- [X] T006 [P] Create the enums `Voice`, `Duty`, `Drum` and `SoundEffect` in namespace `DropZone.Core.Audio`, in `src/DropZone.Core/Audio/Voice.cs`, `Duty.cs`, `Drum.cs` and `SoundEffect.cs`. The members are listed in contracts/core-api.md, and there are exactly four voices (`data-model.md` → `Voice`).
- [X] T007 [P] Implement `Pitch.Frequency(int midiNote)` in `src/DropZone.Core/Audio/Pitch.cs` using the formula 440·2^((n−69)/12) (research.md R3).
- [X] T008 Implement `Generators` in `src/DropZone.Core/Audio/Generators.cs` (research.md R3). It depends on T006. Make T004 pass.
  - `Pulse(frequency, duty, t)` returns +1 for the first `duty` fraction of each period and −1 for the rest.
  - `Triangle(frequency, t)` is a stepped triangle: 32 equal steps per period through 16 levels (15→0 then 0→15), scaled so the levels span [−1, 1].
  - `Noise` is a 15-bit LFSR. It takes feedback from bits 0 and 1 and shifts each time its clock passes a sample, then outputs ±1.
- [X] T009 [P] Implement `PcmBuffer` in `src/DropZone.Core/Audio/PcmBuffer.cs` with `SampleRate`, `Samples`, `Duration` and `ToPcm16()` (`data-model.md` → `PcmBuffer.SampleRate`, `PcmBuffer.Samples`, `PcmBuffer.ToPcm16()`). Make T005 pass.
- [X] T010 [P] Create the `AudioCommand` record hierarchy in `src/DropZone.Core/Audio/AudioCommand.cs`: `StartMusic`, `StopMusic`, `PlayEffect(SoundEffect)` and `SetMuted(bool)`, as in contracts/core-api.md.
- [X] T011 Create `src/DropZone.Web/wwwroot/js/audio.js` as an ES module (contracts/audio-interop.md, research.md R7). This task covers only the base part.
  - **`init()`**: create an `AudioContext` and a master `GainNode` (gain 1) connected to the destination. Add one-time `pointerdown` and `keydown` listeners on `document` that call `ctx.resume()` and then remove themselves. Add a `visibilitychange` listener that suspends the context while the page is hidden and resumes it when visible. Return `false`, with no side effects, if `AudioContext` is missing or anything throws.
  - **Shared helper**: `pcm16ToAudioBuffer(bytes, sampleRate)`.
  - Every later export must be a no-op when `init()` failed. Add no other listeners and no network access.
- [X] T012 Create `src/DropZone.Web/Audio/AudioPlayer.cs`, a class that wraps the JS module. Register it as scoped in `src/DropZone.Web/Program.cs`.
  - **`InitAsync()`**: import `./js/audio.js` through `IJSRuntime`, call `init` and remember the result in `IsAvailable`.
  - **`SendAsync(AudioCommand)`**: map each command to its export: `startMusic`, `stopMusic`, `playEffect(name)` or `setMuted(bool)`.
  - **Errors**: every interop call returns at once when not available, and catches and ignores `JSException` and `JSDisconnectedException` (FR-021).
  - **Disposal**: implement `IAsyncDisposable` and dispose of the module reference.

**Checkpoint**: `dotnet test` passes. The audio building blocks exist, but no sound is played yet.

---

## Phase 3: User Story 1 - Retro pixel look (Priority: P1) 🎯 MVP

**Goal**: Pixel font everywhere, beveled pixel blocks, a clearer grid, a brick frame, a palette of 16 colors and sharp scaling.

**Independent Test**: quickstart.md V1–V6 with sound off, and C21 and C22 green.

### Tests for User Story 1 (write FIRST, confirm they FAIL) ⚠️

- [X] T013 [P] [US1] Create `tests/DropZone.Core.Tests/Presentation/PixelFontTests.cs` for C21 (`data-model.md` → `PixelFont.GlyphWidth`, `PixelFont.GlyphHeight`, `PixelFont.Spacing`, `PixelFont.Glyph`, `PixelFont.Character set`, `PixelFont.Measure(text)`, `PixelFont.Pixels(text)`).
  - **Coverage**: `Supports` is true for every character of these UI strings, in both cases: "DropZone", "Poäng", "Rader", "Nivå", "Spelet är slut! Slutpoäng: 0123456789", "Starta om", "Ljud: på", "Ljud: av", "← → flytta", "↑ rotera", "↓ snabbare", "R starta om" and "M ljud".
  - **Glyph pixels**: for each supported character, `Pixels(c.ToString())` stays inside 5 × 7. Space has 0 pixels and every other glyph has at least 1.
  - **Measure**: `Measure("AB")` is (11, 7) and `Measure("")` is (0, 7).
  - **Offsets**: `Pixels("AA")` is the first A's pixels plus the same pixels shifted 6 to the right.
  - **Case**: lowercase and uppercase give the same pixels.
  - **Unsupported characters**: `Pixels("€")` throws `ArgumentException`.
  - **Distinctness**: no two of A–Z, Å, Ä, Ö and 0–9 have identical pixels.
- [X] T014 [P] [US1] Create `tests/DropZone.Core.Tests/Presentation/PaletteTests.cs` for C22, using `RepoPaths.Root` from T003 (research.md R11).
  - **Palette file**: parse `src/DropZone.Web/wwwroot/css/palette.css`. It defines at most 16 `--c-*` custom properties, each a distinct `#rrggbb` value, and they equal the R11 table.
  - **Other files**: in every other `*.css` file under `src/DropZone.Web/wwwroot/css/`, in `src/DropZone.Web/Pages/*.razor.css`, and in `src/DropZone.Web/wwwroot/img/*.svg`, no color literal may appear outside the palette:
    - Hex colors of 3, 4, 6 or 8 digits must be one of the palette's hex values.
    - `rgb()`, `rgba()`, `hsl()` and named colors other than `transparent`, `currentColor` and `inherit` are not allowed.
  - **Failure message**: list each file and offending value.

### Implementation for User Story 1

- [X] T015 [US1] Implement `PixelFont` in `src/DropZone.Core/Presentation/PixelFont.cs` (research.md R9).
  - **Glyph data**: original 5 × 7 glyphs for A–Z, Å, Ä, Ö, 0–9, space, `! : . - /` and ← → ↑ ↓. Write each glyph as 7 strings of `#` and `.`, designed for DropZone and not copied from any existing font.
  - **API**: `Supports`, `Measure` and `Pixels` (`data-model.md` → `PixelFont.GlyphWidth`, `PixelFont.GlyphHeight`, `PixelFont.Spacing`, `PixelFont.Glyph`, `PixelFont.Character set`, `PixelFont.Measure(text)`, `PixelFont.Pixels(text)`).
  - Make T013 pass.
- [X] T016 [P] [US1] Create `src/DropZone.Web/wwwroot/css/palette.css`. It defines the 16 colors of research.md R11 on `:root` as `--c-ink`, `--c-board`, `--c-grid`, `--c-stone`, `--c-mist`, `--c-paper`, `--c-coral`, `--c-ember`, `--c-amber`, `--c-teal`, `--c-deep-teal`, `--c-lime`, `--c-blue`, `--c-violet`, `--c-pink` and `--c-dusk`. Link it before `css/app.css` in `src/DropZone.Web/wwwroot/index.html`.
- [X] T017 [P] [US1] Create `src/DropZone.Web/wwwroot/img/frame.svg`: an original 24 × 24 brick tile for `border-image`, with an 8-pixel border slice, made only from the palette's ink, grid, stone and mist hex values (research.md R10). Use `shape-rendering="crispEdges"`.
- [X] T018 [P] [US1] Create `src/DropZone.Web/Components/PixelText.razor` with parameters `Text` (string), `Scale` (int, the CSS pixels per font pixel, default 2) and `Class`. Add `@using DropZone.Web.Components` and `@using DropZone.Core.Presentation` to `src/DropZone.Web/_Imports.razor`.
  - **Pixels**: one `<svg aria-hidden="true" shape-rendering="crispEdges">` sized `Measure(Text) × Scale`, with `viewBox` in font pixels and a single `<path fill="currentColor">` built from `PixelFont.Pixels(Text)` (`M x y h1 v1 h-1z` per pixel).
  - **Plain text**: a visually hidden `<span class="sr-only">@Text</span>`, so the `data-testid` text from contracts/ui.md stays readable.
- [X] T019 [US1] Rewrite `src/DropZone.Web/wwwroot/css/app.css` to use only `var(--c-*)` palette values. Replace `#14161f`, `#e8e8ef`, `#2a2e3d`, `#f2a93b`, `lightyellow`, `#222` and `rgba(...)` in the body, error UI and loading spinner. Add an `.sr-only` utility class. Keep `overflow: hidden` (002's FR-011).
- [X] T020 [US1] Rewrite `src/DropZone.Web/Pages/Game.razor.css` for the pixel look, using only palette variables (contracts/ui.md visual rules, research.md R10). It depends on T016 and T017.
  - **Pixel unit**: `--cell: max(8px, round(down, min(100vh / 26, 100vw / 24), 8px))` and `--px: calc(var(--cell) / 8)`. The floor of 8px keeps cells visible in tiny windows. The budget of 26 × 24 cells fits the play area, the frame, the title and the HUD inside the viewport.
  - **Play area**: the board color, with a 1 `--px` grid in `--c-grid` on every cell edge.
  - **Frame**: the brick frame on all four sides via `border-image: url(../img/frame.svg) 8 / calc(var(--px) * 8) round`, with `image-rendering: pixelated`. Remove the open dashed top.
  - **Blocks**: no `border-radius` and no glow. Each block has a base fill, a 1 `--px` `paper` highlight on the top and left, a 1 `--px` shadow on the bottom and right, and an ink outline. The per-shape base and shadow colors come from `data-model.md` → `Palette` (the shape table).
  - **Panels and buttons**: the HUD panels, the restart button and `kbd` are square, with a 1 `--px` light/dark bevel.
  - **Removed**: all `font-weight`, `border-radius` and blur rules.
- [X] T021 [US1] Update `src/DropZone.Web/Pages/Game.razor` so that every visible text uses `PixelText`: the title, the stat labels and values, the status message, the restart label and the hint lines. It depends on T015 and T018.
  - Keep every `data-testid` and the 002 text content in the hidden span (contracts/ui.md).
  - Draw the hint keys as pixel text inside the bevelled `kbd`.
  - Do not change any game logic.
- [X] T022 [US1] Fill the Pixel font, Palette and Frame graphic sections of `CREDITS.md` with:
  - where each one lives in the repository;
  - that each is original DropZone work;
  - for the palette, that it is not taken from any console's hardware palette.
- [X] T023 [US1] Run `dotnet test`, then `dotnet run --project src/DropZone.Web`. Check quickstart.md V1–V6, and V5 at zoom 67 %, 100 % and 150 %. Fix any issues in the US1 files.

**Checkpoint**: The game looks 8-bit and plays exactly as in 002. This is the MVP and can be shipped.

---

## Phase 4: User Story 2 - Looping 8-bit background music (Priority: P2)

**Goal**: The original 36 s theme on four voices, in C minor at 160 BPM, looping without a seam. It starts on the first interaction, pauses with the tab, stops at game over and restarts with a new game.

**Independent Test**: quickstart.md V7–V11, plus V22 for render time, and C15–C17 and the music part of C20 green.

### Tests for User Story 2 (write FIRST, confirm they FAIL) ⚠️

- [X] T024 [P] [US2] Create `tests/DropZone.Core.Tests/Audio/PatternParserTests.cs` for C15. The notation is in contracts/core-api.md#music-notation.
  - **Pitches**: `"C4 - - ."` gives one note, C4 = MIDI 60, with `StartStep` 0 and `LengthSteps` 3. `Eb4`, `F#3` and `B3` map to the right MIDI numbers.
  - **Bar lines**: `|` is ignored.
  - **Start offset**: the `startStep` offset is applied.
  - **Drums**: `K`, `S` and `H` parse only on `Voice.Noise`. They throw `FormatException` on pitched voices, and pitch tokens throw on `Noise`.
  - **Bad input**: unknown tokens such as `X4`, `C9` or `-` as the first token throw `FormatException`.
  - **Field rules**: pitched notes respect `data-model.md` → `NoteEvent.Pitch` and `NoteEvent.LengthSteps`.
- [X] T025 [P] [US2] Create `tests/DropZone.Core.Tests/Audio/SongTests.cs` for C16 (`data-model.md` → `Song.Tempo`, `Song.StepsPerBeat`, `Song.LengthSteps`, `Song.Key`, `NoteEvent.StartStep`, `NoteEvent.LengthSteps`, `NoteEvent.Volume`, `NoteEvent.Duty`). For `Song.DropZoneTheme`:
  - **Timing**: Tempo is 160 (≥ 150), StepsPerBeat is 4 and LengthSteps is 384, so the length is ≥ 30 s.
  - **Voices**: every one of the four voices has at least one note, and the Noise voice uses Kick, Snare and HiHat.
  - **Key**: every pitched note's pitch class is in {C, D, E♭, F, G, A♭, B♭, B}.
  - **Seam**: no note has `StartStep + LengthSteps > 384`.
  - **Field rules**: volumes are in (0, 1]. Pulse notes have a `Duty`; Triangle and Noise notes do not.
  - **Melody**: Pulse1 has notes in at least 16 of the 24 bars.
- [X] T026 [P] [US2] Create `tests/DropZone.Core.Tests/Audio/SynthesizerTests.cs` (song part, C17).
  - **Length**: `Synthesizer.SampleRate` is 24 000. `RenderSong(Song.DropZoneTheme)` has exactly 864 000 samples (`data-model.md` → `Song` derived values) and a duration of 36 s.
  - **Peak**: every sample is in [−0.9, 0.9], and the peak is > 0.2, so the song is not silent.
  - **Seam**: `|s[last] − s[0]|` is ≤ the largest `|s[i+1] − s[i]|` inside the buffer.
  - **Chunks**: joining all `RenderSongChunks(theme, 24_000)` gives a sequence equal to `RenderSong`, made of 36 chunks.
  - **Mix**: a test song with a single Triangle note renders at the triangle mix gain from R3, ±1 %.
- [X] T027 [P] [US2] Create `tests/DropZone.Core.Tests/Audio/SoundDirectorTests.cs` (music part of C20, `data-model.md` → `SoundDirector.HasInteracted`, `SoundDirector.MusicPlaying`).
  - **First interaction**: a new director has `HasInteracted = false`. The first `OnInteraction(gameOver: false)` returns `[StartMusic]`, and later calls return `[]`.
  - **Interaction after game over**: `OnInteraction(gameOver: true)` the first time returns `[]` but sets `HasInteracted`.
  - **Game over**: `OnGameOver()` while playing returns `[StopMusic]`, and while not playing returns `[]`.
  - **Restart**: `OnRestart()` before any interaction returns `[]`. After one, it returns `[StopMusic, StartMusic]` while playing and `[StartMusic]` after game over.

### Implementation for User Story 2

- [X] T028 [P] [US2] Create the `NoteEvent` record struct in `src/DropZone.Core/Audio/NoteEvent.cs`. Its constructor validates `data-model.md` → `NoteEvent.StartStep`, `NoteEvent.LengthSteps`, `NoteEvent.Pitch`, `NoteEvent.Volume` and `NoteEvent.Duty`, and throws `ArgumentOutOfRangeException`. The song-length bound is checked in `Song`.
- [X] T029 [US2] Implement `PatternParser.Parse(voice, pattern, startStep)` in `src/DropZone.Core/Audio/PatternParser.cs`, following contracts/core-api.md#music-notation. Make T024 pass.
- [X] T030 [US2] Compose `Song.DropZoneTheme` in `src/DropZone.Core/Audio/Song.cs` (research.md R2 and R4). It depends on T029.
  - **Setup**: 160 BPM, 4 steps per beat, 384 steps (`data-model.md` → `Song.Tempo`, `Song.StepsPerBeat`, `Song.LengthSteps`, `Song.Key`, `Song.Notes`).
  - **Patterns**: text patterns per voice, joined by an order list, with per-pattern volume and duty.
  - **Form**: Intro (bars 1–4, drums and bass), A (bars 5–12, i–iv–♭VII–V, Pulse1 lead, Pulse2 arpeggios), B (bars 13–20, ♭VI–♭III–iv–V, higher lead, Pulse2 counter-line) and Turnaround (bars 21–24, fill and pickup into bar 1).
  - **Originality**: write the melody note by note for DropZone. Do not transcribe, adapt or start from any existing tune (FR-011, Constitution VI). Add a header comment saying so.
  - **Validation**: `Song` validates that no note crosses step 384 (`data-model.md` → `NoteEvent.LengthSteps`).
  - Make T025 pass.
- [X] T031 [US2] Implement `Synthesizer.RenderSong` and `RenderSongChunks` in `src/DropZone.Core/Audio/Synthesizer.cs` (research.md R2, R3, R8). It depends on T008, T009 and T030.
  - **Rate**: 2 250 samples per step at 24 000 Hz.
  - **Envelopes**: a 2 ms attack and a 4 ms release on every note, with no volume envelope on the triangle.
  - **Noise drums**: a per-drum clock rate and decay, where Kick is low and short, Snare is mid and HiHat is high and very short.
  - **Mix**: gains Pulse1 0.22, Pulse2 0.16, Triangle 0.30, Noise 0.14.
  - **Chunks**: `RenderSongChunks` yields `float[]` pieces and awaits `Task.Yield()` between them. It produces exactly the same samples as `RenderSong`.
  - Make T026 pass.
- [X] T032 [US2] Implement the music part of `SoundDirector` in `src/DropZone.Core/Audio/SoundDirector.cs`: `HasInteracted`, `MusicPlaying`, `OnInteraction(gameOver)`, `OnGameOver()` and `OnRestart()`, per `data-model.md` → `SoundDirector.HasInteracted`, `SoundDirector.MusicPlaying` and its transition table. Make T027 pass.
- [X] T033 [US2] Add `appendMusic(pcm16, sampleRate, totalSamples)`, `startMusic()` and `stopMusic()` to `src/DropZone.Web/wwwroot/js/audio.js` (contracts/audio-interop.md).
  - **Buffer**: one music `AudioBuffer` is created on the first chunk and filled at the right offset.
  - **Start**: `startMusic` stops any running source and starts a new source with `loop = true` from 0 through the master gain. If the music is not complete yet, the start is remembered.
  - **Stop**: `stopMusic` stops the source and clears a remembered start.
- [X] T034 [US2] Add `LoadMusicAsync(Song song)` to `src/DropZone.Web/Audio/AudioPlayer.cs`. It streams `Synthesizer.RenderSongChunks` and sends each chunk as `byte[]` through `PcmBuffer.ToPcm16` to `appendMusic`, with total 864 000. It returns at once when audio is not available.
- [X] T035 [US2] Wire the music into `src/DropZone.Web/Pages/Game.razor` (contracts/ui.md Audio wiring). The tick loop and game logic must stay unchanged.
  - **Setup**: inject `AudioPlayer` and create one `SoundDirector`.
  - **After the first render**: call `await InitAsync()`, then start `LoadMusicAsync(Song.DropZoneTheme)` without blocking the tick loop.
  - **Interaction**: call `OnInteraction(_game.IsGameOver)` at the start of `OnKeyDown`, and on a `@onpointerdown` on the game container.
  - **Game over**: track the previous `IsGameOver` after each `Advance` or input, and call `OnGameOver()` when it turns true.
  - **Restart**: call `OnRestart()` inside `Restart()`.
  - **Commands**: send every returned command with `SendAsync`.
- [X] T036 [US2] Fill the Music section of `CREDITS.md`. Record that `Song.DropZoneTheme` in `src/DropZone.Core/Audio/Song.cs` is an original composition for DropZone (C minor, 160 BPM, 36 s) and is synthesized at runtime. Add a line for the SC-003 listening-check result, to be filled in before merge.
- [ ] T037 [US2] Run `dotnet test`, then check quickstart.md V7–V11 in Chrome and in Firefox. Note how long the music takes to be ready (V22, target ≤ 2 s) in the implementation summary.

**Checkpoint**: The music plays and loops, and the look from US1 is unchanged.

---

## Phase 5: User Story 3 - Mute button and key (Priority: P3)

**Goal**: The M key and a sound button turn all sound off and on, and both show the current state.

**Independent Test**: quickstart.md V12–V18 and the mute part of C20 green.

### Tests for User Story 3 (write FIRST, confirm they FAIL) ⚠️

- [X] T038 [US3] Extend `tests/DropZone.Core.Tests/Audio/SoundDirectorTests.cs` with the mute part of C20 (`data-model.md` → `SoundDirector.Muted`).
  - **Start state**: a new director is unmuted (FR-019).
  - **Toggle**: `ToggleMute()` returns exactly `[SetMuted(true)]`, then `[SetMuted(false)]`.
  - **Muted music**: while muted, the first `OnInteraction(false)` still returns `[StartMusic]` (silent music, US3-2), and `OnRestart()` still restarts the music.
  - **Game over**: toggling works in the game-over state.

### Implementation for User Story 3

- [X] T039 [US3] Implement `Muted` and `ToggleMute()` in `src/DropZone.Core/Audio/SoundDirector.cs` (`data-model.md` → `SoundDirector.Muted`). Make T038 pass.
- [X] T040 [P] [US3] Add `setMuted(muted)` to `src/DropZone.Web/wwwroot/js/audio.js`. It ramps the master gain to 0 or 1 with `setTargetAtTime(value, ctx.currentTime, 0.01)` (FR-018, contracts/audio-interop.md).
- [X] T041 [US3] Add the sound button and the M key to `src/DropZone.Web/Pages/Game.razor` (contracts/ui.md, research.md R12).
  - **Button**: `<button data-testid="sound" aria-pressed="@muted">`. It shows a pixel speaker icon (crossed out when off) and `PixelText` "Ljud: på" or "Ljud: av". A click calls `ToggleMute()`, sends the commands and then calls `_gameElement.FocusAsync()` (FR-020).
  - **Key**: `M` or `m` keydown without repeat calls `ToggleMute()` in every game state, and does not touch held arrows.
  - **Hint**: add the line `M ljud` to the hint.
- [X] T042 [US3] Style the sound button in `src/DropZone.Web/Pages/Game.razor.css` like the restart button: square, pixel bevel and palette colors only. Draw the speaker icon with the pixel unit.
- [X] T043 [US3] Run `dotnet test`, which includes PaletteTests and the font coverage for "Ljud: på" and "Ljud: av". Then check quickstart.md V12–V18.

**Checkpoint**: Sound can be turned off and on from the keyboard and the mouse, and the music and look still work.

---

## Phase 6: User Story 4 - Landing and row-clear sound effects (Priority: P4)

**Goal**: A short landing blip, and a distinct row-clear chime played once for each clearing lock. Neither is heard while muted, and they never pile up.

**Independent Test**: quickstart.md V19–V21, and C13, C18 and the effects part of C20 green.

### Tests for User Story 4 (write FIRST, confirm they FAIL) ⚠️

- [X] T044 [P] [US4] Create `tests/DropZone.Core.Tests/LockEventTests.cs` for C13 (`data-model.md` → `LockEvent.RowsCleared`). Use the 002 helpers in `GameTestHelpers.cs` without changing them.
  - **No locks**: a new game's `TakeLockEvents()` is empty.
  - **One lock**: after one block lands without clearing, there is one event with `RowsCleared` 0.
  - **Clearing locks**: filling a single row gives `RowsCleared` 1, and a 4-row clear gives 4.
  - **Draining**: `TakeLockEvents()` empties the list, so a second call is empty.
  - **Several locks**: in one long `Advance` with soft drop, they give one event each, in order.
  - **Restart**: `Restart()` clears pending events.
  - **Game over**: the lock that causes game over still gives its event.
- [X] T045 [P] [US4] Extend `tests/DropZone.Core.Tests/Audio/SynthesizerTests.cs` with C18 (`data-model.md` → `SoundEffect.Landed`, `SoundEffect.RowsCleared`).
  - **Length**: `RenderEffect(Landed).Duration` is ≤ 0.3 s and `RenderEffect(RowsCleared).Duration` is ≤ 1 s.
  - **Peak**: both peak at ≤ 0.9 and at > 0.2.
  - **Difference**: the two buffers differ in length, and the zero-crossing rate of RowsCleared in its first 0.2 s is higher than that of Landed.
- [X] T046 [P] [US4] Extend `tests/DropZone.Core.Tests/Audio/SoundDirectorTests.cs` with the effects part of C20.
  - **Mapping**: `OnLocks([LockEvent(0)])` returns `[PlayEffect(Landed)]`, and `OnLocks([LockEvent(3)])` returns `[PlayEffect(RowsCleared)]`, one even for several rows.
  - **Several events**: two events give two commands, in order.
  - **Muted**: while muted it returns `[]`.
  - **Empty input**: an empty list gives `[]`.

### Implementation for User Story 4

- [X] T047 [P] [US4] Create `src/DropZone.Core/LockEvent.cs` (`data-model.md` → `LockEvent.RowsCleared`).
- [X] T048 [US4] Update `src/DropZone.Core/FallingBlockGame.cs` (research.md R6). Make T044 pass, and keep every existing 002 test passing unchanged.
  - In `LockCurrent`, add `new LockEvent(rowsCleared)` to a private list after the rows are cleared.
  - Add `TakeLockEvents()`, which returns a copy of the list and clears it.
  - Clear the list in `Restart()`.
- [X] T049 [US4] Implement `Synthesizer.RenderEffect(SoundEffect)` in `src/DropZone.Core/Audio/Synthesizer.cs` (research.md R5).
  - **Landed**: 0.12 s. A Pulse 12.5 % pitch drop from G4 to C3 over 60 ms, plus a low-clock noise thud.
  - **RowsCleared**: 0.45 s. A Pulse 25 % arpeggio C5–E♭5–G5–C6 at 60 ms per note, then a decaying C6, plus high-clock noise at the start.
  - Lengths per `data-model.md` → `SoundEffect.Landed`, `SoundEffect.RowsCleared`.
  - Use the same generators and envelopes as the song. Make T045 pass.
- [X] T050 [US4] Implement `OnLocks(events)` in `src/DropZone.Core/Audio/SoundDirector.cs`. It follows the transition table in `data-model.md` (SoundDirector), with `data-model.md` → `SoundDirector.Muted`: no effects while muted. Make T046 pass.
- [X] T051 [P] [US4] Add `loadEffect(name, pcm16, sampleRate)` and `playEffect(name)` to `src/DropZone.Web/wwwroot/js/audio.js`. `playEffect` stops a still-playing instance of the same effect before starting a new `AudioBufferSourceNode` through the master gain (US4-4, contracts/audio-interop.md).
- [X] T052 [US4] Add `LoadEffectsAsync()` to `src/DropZone.Web/Audio/AudioPlayer.cs`. For each `SoundEffect`, it calls `RenderEffect`, then `ToPcm16`, then `loadEffect(effect.ToString(), …)`.
- [X] T053 [US4] Update `src/DropZone.Web/Pages/Game.razor`.
  - **Startup**: call `LoadEffectsAsync()` after `InitAsync()` and before the music starts loading (research.md R8).
  - **Effects**: after every `Advance` and after every input handler, pass `_game.TakeLockEvents()` to `SoundDirector.OnLocks` and send the commands.
- [X] T054 [US4] Fill the Sound effects section of `CREDITS.md` with an original, runtime-synthesized description for each effect.
- [X] T055 [US4] Run `dotnet test`, then check quickstart.md V19–V21.

**Checkpoint**: All four user stories work together.

---

## Phase 7: Polish & Cross-Cutting Concerns

**Purpose**: Whole-feature validation, plus the merge gates from the constitution

- [X] T056 Run `dotnet test` and confirm that the total is the T001 baseline plus the new tests, all green. Run `git diff main -- tests/DropZone.Core.Tests/` and confirm that no 001 or 002 test file was changed (SC-008).
- [X] T057 [P] Check that no 002 rule constant or method changed in `src/DropZone.Core/` other than the additive `TakeLockEvents` and `LockEvent`. Compare `git diff 002-playable-game -- src/DropZone.Core/FallingBlockGame.cs` against research.md R6 (FR-022).
- [X] T058 Run `dotnet publish src/DropZone.Web -c Release -o publish`. Serve `publish/wwwroot` as static files and confirm that `js/audio.js`, `img/frame.svg` and `css/palette.css` are served and that the game works with sound (Constitution V).
- [ ] T059 Run the full quickstart.md V1–V23 in at least one Chromium-based browser and in Firefox, including V22 (performance with music) and V23 (audio disabled). Record the results in the implementation summary.
- [X] T060 Remove the remaining TODO lines from `CREDITS.md`, and confirm that it covers the font, palette, frame, music and effects (Constitution VI). Leave the SC-003 listening-check line for the owner to fill in before merge (quickstart.md section 3).

---

## Dependencies & Execution Order

### Phase Dependencies

- **Setup (Phase 1)**: has no dependencies.
- **Foundational (Phase 2)**: depends on Setup. It blocks US2, US3 and US4 but **not** US1.
- **US1 (Phase 3)**: depends only on Setup (T003 for PaletteTests). It can run in parallel with Phase 2.
- **US2 (Phase 4)**: depends on Phase 2.
- **US3 (Phase 5)**: depends on Phase 2.
  - Its `SoundDirector` file is shared with US2, so T039 comes after T032.
  - Its button label uses `PixelText` from US1. If US1 is not done, use plain text until it is.
- **US4 (Phase 6)**: depends on Phase 2. `SoundDirector.cs` and `Synthesizer.cs` are shared with US2, so T049 and T050 come after T031 and T032.
- **Polish (Phase 7)**: depends on all stories.

### Within Each User Story

- Tests are written first and fail, then the models and data, then the Core logic, then the JS, then the page wiring, then the manual check.
- Tasks that touch the same file are done in order:
  - `Game.razor`: T021 → T035 → T041 → T053
  - `Game.razor.css`: T020 → T042
  - `audio.js`: T011 → T033 → T040 → T051
  - `AudioPlayer.cs`: T012 → T034 → T052
  - `SoundDirector.cs`: T032 → T039 → T050
  - `Synthesizer.cs`: T031 → T049
  - `SoundDirectorTests.cs`: T027 → T038 → T046
  - `SynthesizerTests.cs`: T026 → T045

### Parallel Opportunities

- **Phase 1**: T002 and T003.
- **Phase 2**: T004, T005, T006, T007, T009 and T010. Then T008, which needs T006. T011 can run alongside the C# work.
- **Phases 2 and 3**: US1 (T013–T023) can run beside Phase 2.
- **US1**: T013, T014, T016, T017 and T018 together, then T015, T019 and T020, then T021.
- **US2**: T024 to T027 and T028 together.
- **US4**: T044, T045, T046, T047 and T051 together.

---

## Parallel Example: User Story 1

```bash
# Tests first (both must fail):
Task: "PixelFontTests for C21 in tests/DropZone.Core.Tests/Presentation/PixelFontTests.cs"
Task: "PaletteTests for C22 in tests/DropZone.Core.Tests/Presentation/PaletteTests.cs"

# Independent assets and component:
Task: "16-color palette in src/DropZone.Web/wwwroot/css/palette.css"
Task: "Brick tile in src/DropZone.Web/wwwroot/img/frame.svg"
Task: "PixelText component in src/DropZone.Web/Components/PixelText.razor"
```

## Parallel Example: User Story 4

```bash
Task: "LockEventTests for C13 in tests/DropZone.Core.Tests/LockEventTests.cs"
Task: "Effect tests for C18 in tests/DropZone.Core.Tests/Audio/SynthesizerTests.cs"
Task: "OnLocks tests in tests/DropZone.Core.Tests/Audio/SoundDirectorTests.cs"
Task: "LockEvent record in src/DropZone.Core/LockEvent.cs"
Task: "loadEffect/playEffect in src/DropZone.Web/wwwroot/js/audio.js"
```

---

## Implementation Strategy

### MVP First (User Story 1 only)

1. Phase 1: Setup.
2. Phase 3: US1. Phase 2 is not needed for the look.
3. **Stop and validate**: run quickstart.md V1–V6. The game now looks 8-bit, with no JS added.

### Incremental Delivery

1. Setup → US1, the look. This is the MVP, with no JS.
2. Foundational, the audio base → US2, the music.
3. US3, mute. It should follow US2 closely, because sound without mute is unfriendly.
4. US4, the effects.
5. Polish: publish, run the full quickstart, credits, then the owner's listening check.

Each step keeps `dotnet test` green and the 002 gameplay unchanged.

---

## Notes

- [P] means different files with no dependencies on incomplete tasks.
- Commit only with the owner's approval (Constitution IV).
- The melody in T030 is judged by ear as well as by tests. If the owner or the listening check
  hears a resemblance to an existing tune, T030 is redone.
- Avoid adding any package, any other JS, or any font or audio file. Each of these would need
  owner approval (Constitution III and IV).

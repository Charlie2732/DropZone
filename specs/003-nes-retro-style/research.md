# Research: NES-Style Retro Look and Sound

**Feature**: [spec.md](./spec.md) | **Plan**: [plan.md](./plan.md) | **Date**: 2026-12-04

The stack stays **Blazor WebAssembly + C# (.NET 10) + xUnit** from features 001 and 002. The
owner made two decisions on 2026-12-04 (Constitution IV):

1. **Sound**: synthesize music and effects in C# inside `DropZone.Core`, then play the finished
   buffers through a small, project-owned JavaScript module that uses the browser's Web Audio
   API. No library.
2. **Font**: an own 5 × 7 bitmap pixel font, defined as data and drawn as sharp pixels. No font
   file and no third-party license.

The items below resolve the remaining unknowns within those decisions.

## R1. Where the sound is made (owner decision 1)

- **Decision**:
  - All sound is computed in C# in a new namespace, `DropZone.Core.Audio`. This covers the
    waveforms, note pitches, the music score, the mixing and the sound effects. The output is
    16-bit mono PCM.
  - The web project passes the finished bytes once to `wwwroot/js/audio.js`. This is an own ES
    module of about 60 lines. It turns the bytes into `AudioBuffer`s, loops the music with
    `AudioBufferSourceNode.loop = true`, plays the effects, and routes everything through one
    master `GainNode` for mute.
- **Rationale**:
  - Every audible property in the spec can then be unit-tested in xUnit: four voices,
    waveforms, minor key, tempo, length, loop seam, effect length and no clipping
    (Constitution I).
  - A looping buffer is sample-exact, so the loop has no gap (FR-010, SC-004).
  - The JS only plays the sound and holds no rules, so the untested surface is small.
- **Alternatives considered**:
  - A live JS sequencer with oscillators makes timing and sound hard to test, and it is about
    3 × more JS.
  - An `<audio loop>` element loops with an audible gap in some browsers, and it still needs JS
    to call `play()`.
  - Both were rejected by the owner.

## R2. Sample rate, tempo and length (FR-009, FR-010)

- **Decision**:
  - **24 000 Hz** mono.
  - **160 BPM** in 4/4, with a sixteenth note as the smallest step. One step is
    60 / 160 / 4 = 0.09375 s = exactly **2 250 samples**.
  - **24 bars** = 384 steps = **864 000 samples = 36.0 s** per loop.
- **Rationale**:
  - Because a step is a whole number of samples, every note starts on an exact sample and the
    loop length is exact.
  - 160 BPM is "fast" and above the 150 BPM floor in the spec. 36 s is above the 30 s floor.
  - 24 kHz gives room for frequencies up to 12 kHz, well above the bright noise drums, and it
    halves the work compared with 48 kHz. The browser resamples the buffer to the device's
    rate.
- **Alternatives considered**:
  - 44.1 kHz does not give a whole number of samples per step at 160 BPM, and it costs more
    CPU.
  - 22.05 kHz has the same problem.

## R3. Voices and waveforms (FR-008, FR-015)

- **Decision**: Four voices, each rendered from its own simple generator:

  | Voice | Generator | Use |
  |-------|-----------|-----|
  | `Pulse1` | Square wave, duty 25 % (12.5 % for accents) | Lead melody |
  | `Pulse2` | Square wave, duty 50 % | Harmony, arpeggios, counter-melody |
  | `Triangle` | Stepped triangle: 32 steps per period through 16 levels (15→0, 0→15), the "4-bit" character, no volume envelope (always full or silent) | Bass |
  | `Noise` | 15-bit linear-feedback shift register (LFSR) clocked at a per-hit rate, with a decay envelope | Drums: kick (low rate, short), snare (mid rate), hi-hat (high rate, very short) |

  - Pitch: MIDI note number → `440 × 2^((n − 69) / 12)` Hz.
  - Each note has a 2 ms linear attack and a 4 ms release, so no note starts or ends with a
    click.
  - Pulse notes may also have a decay envelope from a set start volume.
  - Mix gains: Pulse1 0.22, Pulse2 0.16, Triangle 0.30, Noise 0.14. Because 0.22 + 0.16 +
    0.30 + 0.14 = 0.82, the mix can never clip, which the tests verify.
- **Rationale**:
  - These four generators are the generic building blocks of the 8-bit console sound the spec
    asks for. None of them is a copy of a specific console's hardware (spec assumption).
  - Stepped triangle and LFSR noise give the recognizable gritty character.
  - Each generator is a pure function of time, so it can be tested.

## R4. The music score: format and composition (FR-009, FR-011)

- **Decision**:
  - **Format**: the score lives in C# as text patterns in a tracker-like notation, one step per
    token. The full notation is in [contracts/core-api.md](./contracts/core-api.md#music-notation).
  - A small parser (`PatternParser`) turns the patterns into note events. The song is an order
    list of patterns per voice.
  - **Form (24 bars, C minor, 160 BPM)**:
    - Intro, 4 bars: drums and bass only.
    - A, 8 bars: Pulse1 melody, Pulse2 arpeggios. The progression is i – iv – ♭VII – V
      (Cm – Fm – B♭ – G). The V uses the B natural of harmonic minor.
    - B, 8 bars: the melody moves up a register, and Pulse2 plays a counter-line. The
      progression is ♭VI – ♭III – iv – V (A♭ – E♭ – Fm – G).
    - Turnaround, 4 bars: a fill on drums and bass, and a short Pulse1 pickup. It ends so that
      bar 1 follows naturally when the song loops.
  - **Pitch rule**: every pitched note is in C natural minor, plus B natural (harmonic minor)
    over the V chord. Tests check this rule.
  - **Loop seam**: the last step has no note that is still sounding at sample 864 000. With the
    4 ms release, the waveform at the seam is continuous.
  - **Originality**: the melody is written note by note for DropZone. Nobody transcribes,
    adapts or "starts from" an existing tune. The commit and `CREDITS.md` record that it is an
    original composition. Before merge, the owner and at least 5 listeners do the SC-003
    listening check. If anyone hears a resemblance, the melody is rewritten.
- **Rationale**:
  - Text patterns are compact, readable in code review and easy to change.
  - The rule "all notes in the key" is a cheap automated check of "minor key" (FR-009).
  - A chord progression is a common musical building block, not a melody. The melody itself
    is the original part (Constitution VI).
- **Alternatives considered**:
  - A MIDI file needs a parser and a binary asset.
  - Notes as C# object lists are hard to read.
  - A melody generated at random by an algorithm is unpredictable in quality, and it is still
    hard to guarantee that it is original.

## R5. Sound effects (FR-013, FR-014)

- **Decision**: Rendered once, with the same generators:
  - **Landed**: 0.12 s in total. A Pulse 12.5 % blip that drops from G4 to C3 over 60 ms, plus
    a short low-rate noise thud. It is ≤ 0.3 s.
  - **RowsCleared**: 0.45 s in total. A rising Pulse 25 % arpeggio C5–E♭5–G5–C6 with 60 ms per
    note, then a held C6 that decays, with high-rate noise sparkle at the start. It is ≤ 1 s,
    and it is clearly different from Landed (higher, longer, rising).
  - One RowsCleared sound plays whatever the number of rows (spec edge case).
- **Rationale**: The two sounds are short, have the same character as the music, and are easy to
  tell apart. Tests check their length, peak level and that they differ.

## R6. When sound plays: the sound director (FR-012, FR-016 to FR-019)

- **Decision**:
  - A pure C# class `SoundDirector` in Core turns UI and game happenings into audio commands:
    `StartMusic`, `StopMusic`, `PlayEffect(kind)` and `SetMuted(bool)`.
    - The UI calls `OnInteraction()` on the first key or click, `ToggleMute()`,
      `OnLocks(events)`, `OnGameOver()` and `OnRestart()`.
    - The UI then forwards the returned commands to the JS module.
  - Rules:
    - Muted is `false` at start (FR-019).
    - Music starts on the first interaction, and only once.
    - Effects are not sent while muted.
    - Game over stops the music.
    - Restart starts the music from the beginning, but only after the first interaction.
    - Mute and unmute only change the master gain. The music keeps running underneath, so it
      stays in time with the game (US3-2).
  - **Game events**: `FallingBlockGame` gains `TakeLockEvents()`. It returns the
    `LockEvent(RowsCleared)` values recorded since the last call and empties the list. One lock
    gives one event. This lets several locks in one `Advance` each give their own sound
    (US4-4). No existing behavior changes.
- **Rationale**: All of FR-012 to FR-019 become xUnit tests. The JS stays a "dumb speaker".
- **Alternatives considered**:
  - A C# `event` on the game couples the rules to callbacks.
  - Comparing `ClearedRows` before and after `Advance` misses locks that clear no rows, and
    it merges several locks into one.

## R7. Browser audio rules: autoplay, hidden tab, no support (FR-012, FR-021)

- **Decision**:
  - `audio.js` creates its `AudioContext` in `init`. Browsers start it suspended.
  - The module adds one `pointerdown` listener and one `keydown` listener to `document`. On the
    first gesture they call `ctx.resume()` inside the real browser gesture, then remove
    themselves. This works no matter how Blazor schedules its own handler.
  - `startMusic` can run before the context is resumed. The music is then heard once the
    context resumes.
  - `visibilitychange` → `ctx.suspend()` while hidden, `ctx.resume()` when visible. The game
    pauses the same way (002, R9).
  - If `AudioContext` is missing or `init` throws, `init` returns `false`. The C# side then
    drops all audio commands: the game stays silent and shows no error. All interop calls are
    wrapped so a `JSException` cannot break the game.
- **Rationale**: These are the standard browser autoplay rules, handled in the smallest amount of
  JS.

## R8. Rendering cost and load time (SC-007)

- **Decision**:
  - The music is rendered once after the first page render, in chunks of 24 000 samples
    (1 s of audio). The renderer awaits `Task.Yield()` between chunks, so the 20 ms game tick
    keeps running.
  - The effects are rendered first, because they are tiny.
  - Target: the music is ready within **2 s** after the first render on a mid-range laptop.
  - If the player interacts earlier, `StartMusic` is queued and played as soon as the buffer is
    ready.
  - Cost: 864 000 samples × 4 voices of simple arithmetic.
  - Transfer: the PCM is sent as `byte[]` (1.73 MB), which Blazor passes to JS as binary.
- **Rationale**: Building at runtime adds 0 bytes to the download, and the work is spread out so
  play stays smooth.
- **Alternatives considered**:
  - A pre-rendered WAV in `wwwroot` adds a 1.7 MB download, and the file would drift from the
    score in the source.
  - A Web Worker needs more JS.
  - Both can be revisited if the 2 s target fails.

## R9. Pixel font (owner decision 2, FR-001)

- **Decision**:
  - The font is `PixelFont` in a new namespace, `DropZone.Core.Presentation`. Each glyph is
    5 × 7 pixels, written as 7 strings of `#` and `.`.
  - Characters: A–Z, Å Ä Ö, 0–9, space, `! : . - /`, and the arrows ← → ↑ ↓.
  - Lowercase text is drawn in uppercase, which is classic 8-bit style.
  - Glyphs are 1 pixel apart.
  - A Blazor component, `PixelText`, renders a string as one inline `<svg>` with a single
    `<path>` that has one square per lit pixel. It uses `shape-rendering="crispEdges"` and a
    pixel size that is a whole number of CSS pixels.
  - Accessibility and the `data-testid` text contracts are kept: the real text is also
    rendered in a visually hidden `<span>`, and the `<svg>` has `aria-hidden="true"`.
- **Rationale**:
  - Original by construction (Constitution VI), and nothing extra to download.
  - A test checks that every character used in any UI string has a glyph.
  - SVG with crisp edges stays sharp at any zoom (FR-007).
- **Alternatives considered**:
  - An open-licensed font file was rejected by the owner.
  - A canvas needs JS.

## R10. Pixel look of blocks, grid and frame (FR-002, FR-005 to FR-007)

- **Decision**:
  - **Pixel unit**: `--px` is a whole number of CSS pixels:
    `--cell: max(8px, round(down, min(100vh / 26, 100vw / 24), 8px))` (height budget 21 rows + 2 frame rows + 3 for the title; width budget 11 columns + 2 frame + about 11 for the HUD; at least 8px) and `--px: calc(var(--cell) / 8)`. So a cell is
    always 8 × 8 "pixels", each a whole number of screen pixels. CSS `round()` works in all
    current evergreen browsers.
  - **Blocks**: no rounded corners, no blur, no glow.
    - Base color fill.
    - `box-shadow: inset var(--px) var(--px) 0 var(--hi), inset calc(-1 * var(--px))
      calc(-1 * var(--px)) 0 var(--lo)` gives a 1-pixel highlight on the top and left and a
      1-pixel shadow on the bottom and right, with hard edges.
    - A 1-pixel ink outline separates neighbouring cells.
    - The falling block uses the same style as landed blocks. Its former glow is removed,
      because it would add a blurred non-palette color.
  - **Grid**: 1-pixel lines in the palette's grid color on the board color. Every cell edge is
    visible, but the contrast is lower than any block (FR-005).
  - **Frame**: a brick frame 1 cell thick around the play area, drawn with CSS `border-image`
    from an own SVG (`wwwroot/img/frame.svg`, a 24 × 24 brick tile in 4 palette colors (ink, grid, stone, mist)) with
    `image-rendering: pixelated`. The open top of 002 gets a frame too (FR-006: all four sides).
  - **HUD and buttons**: square panels with a 1-pixel light/dark bevel. No rounded corners.
- **Rationale**: Only CSS and one small own SVG are needed. Everything snaps to the pixel unit,
  so it stays sharp at every size.

## R11. Palette (FR-003, FR-004)

- **Decision**: A palette of 16 own colors, defined once as CSS custom properties in
  `wwwroot/css/palette.css`. All other CSS and the SVG frame may use only these values.

  | # | Name | Hex | Used for |
  |---|------|-----|----------|
  | 1 | ink | `#0d0b1a` | Page background, block outline |
  | 2 | board | `#241f3d` | Play-area background, panels |
  | 3 | grid | `#3b3463` | Grid lines, frame shadow |
  | 4 | stone | `#6b63a8` | Frame bricks, labels |
  | 5 | mist | `#c9c2e8` | Frame highlight, hint text |
  | 6 | paper | `#f7f1e3` | Main text, block highlight |
  | 7 | coral | `#ff5a4e` | Line, game-over text |
  | 8 | ember | `#8f1d2c` | Shadow for coral, amber, pink |
  | 9 | amber | `#ffb030` | Tee, title, buttons |
  | 10 | teal | `#3fd6c0` | Square |
  | 11 | deep-teal | `#1d6b74` | Shadow for teal, lime |
  | 12 | lime | `#9be05a` | RightHook |
  | 13 | blue | `#4d8cff` | RightStep |
  | 14 | violet | `#b07cff` | LeftHook |
  | 15 | pink | `#ff7ec8` | LeftStep |
  | 16 | dusk | `#4a2a8a` | Shadow for blue, violet |

  - Every block uses `paper` as its highlight and its group's dark color as its shadow.
  - The hues of the seven shapes keep the 002 mapping: coral, teal, amber, violet, lime, pink,
    blue. Players see the same shape colors as before.
- **Rationale**:
  - Flat, saturated colors and shared highlight and shadow colors work the way 8-bit tile
    palettes do.
  - The colors are DropZone's own (Constitution VI). They are not taken from any console's
    hardware palette.
  - A test reads the stylesheets and the SVG and checks that no color outside this list
    appears (SC-002).

## R12. Mute button and key (FR-016, FR-017, FR-020)

- **Decision**:
  - A button `data-testid="sound"` with `aria-pressed`. Its label is drawn in the pixel font:
    "LJUD: PÅ" or "LJUD: AV". It also has a small speaker icon made of pixels, crossed out when
    off.
  - Key `M` or `m`: keydown without repeat → `ToggleMute()`.
  - After a click on the button, focus goes back to the game container, as the restart button
    does.
  - The key and the button work in every game state, including game over.
  - The hint panel gains the line "M LJUD".
- **Rationale**: This mirrors the existing restart button and key pattern, so nothing new for
  the player to learn.

## R13. Testing strategy

- **Decision**:
  - The xUnit tests in `DropZone.Core.Tests` are written first. They cover:
    - the generators: frequency, duty, triangle steps, LFSR determinism;
    - the parser;
    - the song: length, tempo, four voices, pitches in key, seam, peak level;
    - the effects: length, difference between the two;
    - the PCM encoding;
    - `SoundDirector` rules;
    - `TakeLockEvents`;
    - `PixelFont` coverage and glyph shape;
    - the palette check of CSS and SVG files.
  - All existing 001 and 002 tests stay unchanged (SC-008).
  - Browser behavior is checked manually with [quickstart.md](./quickstart.md). This covers
    audio playback, autoplay unlock, visual look and focus.
- **Rationale**: Same approach as 001 and 002. No bUnit and no JS test framework, because these
  would be new dependencies that need owner approval.

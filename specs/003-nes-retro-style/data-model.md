# Data Model: NES-Style Retro Look and Sound

**Feature**: [spec.md](./spec.md) | **Research**: [research.md](./research.md)

Everything here is in memory and lives only for the session. Nothing is persisted or sent
anywhere. The game rule entities from feature 002 (play area, shape, falling block, stack,
score, game state) are unchanged. The only addition to them is `LockEvent`.

## Game side

### LockEvent (new)

| Field | Type | Rules |
|-------|------|-------|
| `RowsCleared` | int | 0–4. 0 means the block landed without clearing a row. |

- Recorded by `FallingBlockGame` once for each block that locks.
- `TakeLockEvents()` returns the events in order and empties the list.
- `Restart()` empties the list.

## Audio side (`DropZone.Core.Audio`)

### Voice (enum)

`Pulse1`, `Pulse2`, `Triangle`, `Noise`. There are exactly four (FR-008).

### NoteEvent

| Field | Type | Rules |
|-------|------|-------|
| `Voice` | Voice | |
| `StartStep` | int | ≥ 0, < song length in steps |
| `LengthSteps` | int | ≥ 1, and `StartStep + LengthSteps` ≤ song length (no note crosses the loop seam) |
| `Pitch` | int | MIDI note number 36–96 for pitched voices. For `Noise` it is the drum kind: `Kick`, `Snare` or `HiHat`. |
| `Volume` | double | 0 < v ≤ 1 |
| `Duty` | Duty? | Pulse voices only: `Eighth` (12.5 %), `Quarter` (25 %) or `Half` (50 %) |

### Song

| Field | Value | Rule source |
|-------|-------|-------------|
| `Tempo` | 160 BPM | FR-009 (≥ 150) |
| `StepsPerBeat` | 4 (sixteenth notes) | R2 |
| `LengthSteps` | 384 (24 bars) | FR-010 (≥ 30 s) |
| `Key` | C minor (natural, plus B natural over V) | FR-009 |
| `Notes` | list of `NoteEvent` | Parsed from the patterns (R4) |

Derived values:

- Samples per step = 24 000 × 60 / (160 × 4) = 2 250.
- Total samples = 864 000, which is 36.0 s.

### SoundEffect (enum) and rendered effects

| Effect | Length | Rule |
|--------|--------|------|
| `SoundEffect.Landed` | 0.12 s | ≤ 0.3 s (FR-013) |
| `SoundEffect.RowsCleared` | 0.45 s | ≤ 1 s, and different from `Landed` (FR-014) |

### PcmBuffer

| Field | Type | Rules |
|-------|------|-------|
| `SampleRate` | int | 24 000 |
| `Samples` | float[] | Every value is within [−1, 1]. Peak ≤ 0.9. |
| `ToPcm16()` | byte[] | 16-bit signed little-endian mono, 2 bytes per sample |

### SoundDirector (implements the spec's "Sound Setting")

| State | Start value | Changed by |
|-------|-------------|------------|
| `Muted` | false (FR-019) | `ToggleMute()` |
| `HasInteracted` | false | The first `OnInteraction()` |
| `MusicPlaying` | false | Start: the first interaction, or a restart after the first interaction. Stop: game over. |

Transitions and the commands they produce (FR-012, FR-016 to FR-018):

```text
OnInteraction()   first time  → HasInteracted = true; if game not over: [StartMusic]
                  later       → []
ToggleMute()                  → Muted = !Muted; [SetMuted(Muted)]
OnLocks(events)   per event   → if !Muted: [PlayEffect(RowsCleared > 0 ? RowsCleared : Landed)]
OnGameOver()                  → if MusicPlaying: [StopMusic]
Replay()                      → [SetMuted(true) if Muted] + [StartMusic if MusicPlaying]; no state change. Sent once when audio becomes available, because commands sent before that were lost.
OnRestart()                   → if HasInteracted: [StopMusic?, StartMusic]   (from the beginning)
```

`StartMusic` is still sent while muted. The music then plays silently and can be heard when
sound is turned on again (US3-2).

## Presentation side (`DropZone.Core.Presentation`)

### PixelFont

| Field | Rules |
|-------|-------|
| `GlyphWidth` / `GlyphHeight` | 5 / 7 |
| `Spacing` | 1 pixel between glyphs |
| Glyph | 7 rows of 5 `bool`s; space is all off; every other glyph has at least one pixel on |
| Character set | A–Z, Å, Ä, Ö, 0–9, space, `!`, `:`, `.`, `-`, `/`, `←`, `→`, `↑`, `↓`. Input is upper-cased first. |
| `Measure(text)` | width = n × 5 + (n − 1) × 1 pixels, height 7 |
| `Pixels(text)` | Lit pixel coordinates for the whole string. An unknown character throws `ArgumentException`. |

### Palette (CSS, not code)

The 16 named colors are listed in [research.md R11](./research.md#r11-palette-fr-003-fr-004).
Each shape maps to three palette colors:

| Shape | Base | Highlight | Shadow |
|-------|------|-----------|--------|
| Line | coral | paper | ember |
| Square | teal | paper | deep-teal |
| Tee | amber | paper | ember |
| LeftHook | violet | paper | dusk |
| RightHook | lime | paper | deep-teal |
| LeftStep | pink | paper | ember |
| RightStep | blue | paper | dusk |

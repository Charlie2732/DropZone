# Contract: DropZone.Core additions (feature 003)

This contract adds to [the 002 contract](../../002-playable-game/contracts/core-api.md) and
changes nothing in it. Every 002 guarantee from C1 to C12 still holds. The names below are
binding; how the code works inside is not.

```csharp
namespace DropZone.Core;

public readonly record struct LockEvent(int RowsCleared);

public sealed class FallingBlockGame
{
    // ...everything from 002 unchanged...
    public IReadOnlyList<LockEvent> TakeLockEvents();   // returns the events in order and empties the list
}
```

```csharp
namespace DropZone.Core.Audio;

public enum Voice { Pulse1, Pulse2, Triangle, Noise }
public enum Duty { Eighth, Quarter, Half }          // 12.5 %, 25 %, 50 %
public enum Drum { Kick, Snare, HiHat }
public enum SoundEffect { Landed, RowsCleared }

public readonly record struct NoteEvent(Voice Voice, int StartStep, int LengthSteps, int Pitch, double Volume, Duty? Duty);

public static class Pitch
{
    public static double Frequency(int midiNote);    // 440 * 2^((n-69)/12)
}

public static class Generators                       // pure; t in seconds, all return values in [-1, 1]
{
    public static double Pulse(double frequency, Duty duty, double t);
    public static double Triangle(double frequency, double t);     // 32 steps per period, 16 distinct levels
    public sealed class Noise                        // 15-bit LFSR, deterministic from the same seed
    {
        public Noise(int seed = 1);
        public double Next(double clockHz, double sampleRate);
    }
}

public static class PatternParser
{
    public static IReadOnlyList<NoteEvent> Parse(Voice voice, string pattern, int startStep = 0);  // FormatException on bad tokens
}

public sealed class Song
{
    public static Song DropZoneTheme { get; }        // the original track (R4)
    public int Tempo { get; }                        // 160
    public int StepsPerBeat { get; }                 // 4
    public int LengthSteps { get; }                  // 384
    public IReadOnlyList<NoteEvent> Notes { get; }
}

public sealed class PcmBuffer
{
    public int SampleRate { get; }                   // 24 000
    public float[] Samples { get; }
    public TimeSpan Duration { get; }
    public byte[] ToPcm16();                         // 16-bit LE mono
}

public static class Synthesizer
{
    public const int SampleRate = 24_000;
    public static PcmBuffer RenderSong(Song song);
    public static IAsyncEnumerable<float[]> RenderSongChunks(Song song, int chunkSamples = 24_000);  // same samples, in pieces (R8)
    public static PcmBuffer RenderEffect(SoundEffect effect);
}

public abstract record AudioCommand
{
    public sealed record StartMusic : AudioCommand;
    public sealed record StopMusic : AudioCommand;
    public sealed record PlayEffect(SoundEffect Effect) : AudioCommand;
    public sealed record SetMuted(bool Muted) : AudioCommand;
}

public sealed class SoundDirector
{
    public bool Muted { get; }
    public bool HasInteracted { get; }
    public IReadOnlyList<AudioCommand> OnInteraction(bool gameOver);
    public IReadOnlyList<AudioCommand> ToggleMute();
    public IReadOnlyList<AudioCommand> OnLocks(IReadOnlyList<LockEvent> events);
    public IReadOnlyList<AudioCommand> OnGameOver();
    public IReadOnlyList<AudioCommand> OnRestart();
}
```

```csharp
namespace DropZone.Core.Presentation;

public static class PixelFont
{
    public const int GlyphWidth = 5, GlyphHeight = 7, Spacing = 1;
    public static bool Supports(char c);                         // case-insensitive
    public static (int Width, int Height) Measure(string text);
    public static IReadOnlyList<(int X, int Y)> Pixels(string text);   // ArgumentException on an unsupported character
}
```

## Music notation

A pattern string has one token per sixteenth step. Tokens are separated by whitespace, and a
`|` is allowed as a bar line and ignored.

| Token | Meaning |
|-------|---------|
| `C4`, `Eb4`, `F#3`, `B3` | A pitched note starts here. Note name A–G, an optional `#` or `b`, then octave 0–8. |
| `-` | The previous note keeps sounding. |
| `.` | Silence. |
| `K`, `S`, `H` | Noise voice only: kick, snare or hi-hat. |
| `x2`, `x3`... (suffix, e.g. `C5x2`) | Not supported. Write `C5 -` instead, so that one token is always one step. |

Volume and duty are set for each pattern, not for each note. In
`Parse(voice, pattern, start)` they are the voice's defaults, and `Song` sets them for each
pattern.

## Guarantees (tests, written first)

| # | Guarantee | Spec |
|---|-----------|------|
| C13 | Each lock gives exactly one `LockEvent` whose `RowsCleared` equals the rows removed by that lock. Several locks in one `Advance` give several events, in order. `TakeLockEvents` empties the list. `Restart` clears it. The behavior of C1–C12 does not change. | FR-013, FR-014, FR-022, US4-4 |
| C14 | `Generators.Pulse` has the requested frequency (zero crossings over 1 s are within ±1 %) and duty (fraction of high samples within ±1 %). `Triangle` steps 32 times per period through exactly 16 distinct levels (each level visited once going down and once going up). `Noise` with the same seed gives the same sequence. | FR-008 |
| C15 | `PatternParser` maps tokens to steps exactly. `-` extends the note and `.` is a rest. Unknown tokens, and drum tokens on a pitched voice, throw `FormatException`. | R4 |
| C16 | `Song.DropZoneTheme` has tempo ≥ 150, length 384 steps (≥ 30 s), and notes on all four voices (the noise voice includes kick, snare and hi-hat). Every pitched note is in C natural minor or is B natural. No note crosses the end of the song. | FR-008, FR-009, FR-010 |
| C17 | `RenderSong` returns exactly 864 000 samples. Every sample is within [−0.9, 0.9]. The jump from the last sample to the first is no bigger than the largest jump between neighbouring samples inside the song (the seam is seamless). `RenderSongChunks` joined together equals `RenderSong`. | FR-010, SC-004 |
| C18 | `RenderEffect(Landed)` lasts ≤ 0.3 s and `RowsCleared` lasts ≤ 1 s. Both peak at ≤ 0.9 and are not silent. They differ in length and in their main frequency. | FR-013, FR-014 |
| C19 | `ToPcm16` gives 2 bytes per sample in little-endian order. 1.0 → 32767 and −1.0 → −32767. | R1 |
| C20 | `SoundDirector` follows the transition table in [data-model.md](../data-model.md#sounddirector-implements-the-specs-sound-setting). It starts unmuted. Music starts only on the first interaction. There are no effects while muted. Game over stops the music. Restart starts the music again only after the first interaction. Toggling produces exactly one `SetMuted`. | FR-012, FR-016 to FR-019 |
| C21 | `PixelFont` supports every character in every UI string in [ui.md](./ui.md). Each glyph is 5 × 7. `Measure` matches the formula. Lowercase and uppercase give the same pixels. | FR-001 |
| C22 | Every color literal in `src/DropZone.Web/wwwroot/css/*.css`, `src/DropZone.Web/Pages/*.razor.css` and `src/DropZone.Web/wwwroot/img/*.svg` is one of the 16 palette colors. The palette has at most 16 entries. | FR-003, SC-002 |

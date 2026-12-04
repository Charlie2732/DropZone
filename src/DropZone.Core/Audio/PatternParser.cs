using System.Text.RegularExpressions;

namespace DropZone.Core.Audio;

/// <summary>
/// Reads the tracker-like notation of contracts/core-api.md#music-notation: one token per sixteenth step.
/// <c>C4</c>, <c>Eb4</c>, <c>F#3</c> start a note; <c>-</c> holds the previous note; <c>.</c> is silence;
/// <c>K</c>, <c>S</c>, <c>H</c> are drums (noise voice only); <c>|</c> is a bar line and is ignored.
/// </summary>
public static partial class PatternParser
{
    private static readonly Dictionary<char, int> NoteOffsets = new()
    {
        ['C'] = 0, ['D'] = 2, ['E'] = 4, ['F'] = 5, ['G'] = 7, ['A'] = 9, ['B'] = 11,
    };

    /// <summary>Parses with the voice's default volume (1.0) and duty (Pulse1: 25 %, Pulse2: 50 %).</summary>
    public static IReadOnlyList<NoteEvent> Parse(Voice voice, string pattern, int startStep = 0) =>
        Parse(voice, pattern, startStep, 1.0, DefaultDuty(voice));

    /// <exception cref="FormatException">An unknown token, a drum on a pitched voice, a pitch on the noise voice, or a hold with nothing to hold.</exception>
    public static IReadOnlyList<NoteEvent> Parse(Voice voice, string pattern, int startStep, double volume, Duty? duty)
    {
        ArgumentNullException.ThrowIfNull(pattern);

        var notes = new List<NoteEvent>();
        (int Start, int Length, int Pitch)? current = null;
        var step = startStep;

        void Flush()
        {
            if (current is { } c)
            {
                notes.Add(new NoteEvent(voice, c.Start, c.Length, c.Pitch, volume, duty));
                current = null;
            }
        }

        foreach (var token in pattern.Split((char[])[' ', '\t', '\r', '\n'], StringSplitOptions.RemoveEmptyEntries))
        {
            if (token == "|")
            {
                continue;
            }

            switch (token)
            {
                case "-":
                    if (current is not { } held)
                    {
                        throw new FormatException($"'-' at step {step} has no note to hold.");
                    }

                    current = held with { Length = held.Length + 1 };
                    break;

                case ".":
                    Flush();
                    break;

                case "K" or "S" or "H":
                    if (voice != Voice.Noise)
                    {
                        throw new FormatException($"Drum '{token}' at step {step} is only allowed on the noise voice.");
                    }

                    Flush();
                    current = (step, 1, (int)(token switch { "K" => Drum.Kick, "S" => Drum.Snare, _ => Drum.HiHat }));
                    break;

                default:
                    var match = NoteToken().Match(token);
                    if (!match.Success)
                    {
                        throw new FormatException($"Unknown token '{token}' at step {step}.");
                    }

                    if (voice == Voice.Noise)
                    {
                        throw new FormatException($"Pitch '{token}' at step {step} is not allowed on the noise voice.");
                    }

                    Flush();
                    current = (step, 1, MidiNumber(match));
                    break;
            }

            step++;
        }

        Flush();
        return notes;
    }

    private static Duty? DefaultDuty(Voice voice) => voice switch
    {
        Voice.Pulse1 => Duty.Quarter,
        Voice.Pulse2 => Duty.Half,
        _ => null,
    };

    private static int MidiNumber(Match match)
    {
        var semitone = NoteOffsets[match.Groups[1].Value[0]];
        semitone += match.Groups[2].Value switch { "#" => 1, "b" => -1, _ => 0 };
        var octave = match.Groups[3].Value[0] - '0';
        return (12 * (octave + 1)) + semitone;
    }

    [GeneratedRegex("^([A-G])([#b]?)([0-8])$")]
    private static partial Regex NoteToken();
}

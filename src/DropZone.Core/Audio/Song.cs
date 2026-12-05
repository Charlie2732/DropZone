namespace DropZone.Core.Audio;

/// <summary>A looping piece of music: tempo, length and notes (data-model.md Song).</summary>
public sealed partial class Song
{
    public Song(int tempo, int stepsPerBeat, int lengthSteps, IReadOnlyList<NoteEvent> notes)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(tempo);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(stepsPerBeat);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(lengthSteps);
        ArgumentNullException.ThrowIfNull(notes);

        foreach (var note in notes)
        {
            // data-model.md NoteEvent.LengthSteps: no note crosses the loop seam.
            if (note.EndStep > lengthSteps)
            {
                throw new ArgumentException($"{note.Voice} note at step {note.StartStep} ends after the song ({lengthSteps} steps).", nameof(notes));
            }
        }

        foreach (var voice in notes.GroupBy(n => n.Voice))
        {
            var ordered = voice.OrderBy(n => n.StartStep).ToList();
            for (var i = 1; i < ordered.Count; i++)
            {
                if (ordered[i - 1].EndStep > ordered[i].StartStep)
                {
                    throw new ArgumentException($"{voice.Key} notes overlap at step {ordered[i].StartStep}.", nameof(notes));
                }
            }
        }

        Tempo = tempo;
        StepsPerBeat = stepsPerBeat;
        LengthSteps = lengthSteps;
        Notes = [.. notes.OrderBy(n => n.StartStep).ThenBy(n => n.Voice)];
    }

    /// <summary>Beats per minute.</summary>
    public int Tempo { get; }

    public int StepsPerBeat { get; }

    public int LengthSteps { get; }

    public IReadOnlyList<NoteEvent> Notes { get; }

    /// <summary>
    /// "DropZone Theme": the game's background music (research.md R4). C minor, 160 BPM, 24 bars, 36 s.
    /// <para>
    /// ORIGINAL COMPOSITION for DropZone. The melody was written note by note for this project; it is
    /// not transcribed, adapted or derived from any existing tune (FR-011, Constitution VI). Only the
    /// general style (fast, minor key, two square waves, triangle bass, noise drums) is 8-bit inspired.
    /// </para>
    /// Form: Intro (bars 1–4, drums and bass) · A (5–12, Cm–Fm–B♭–G) · B (13–20, A♭–E♭–Fm–G) ·
    /// Turnaround (21–24, Cm–A♭–B♭–G, leading back to bar 1).
    /// </summary>
    public static Song DropZoneTheme { get; } = BuildTheme();

    private static Song BuildTheme()
    {
        // ---- Pulse 1: lead melody (25 % duty) ----
        string[] lead =
        [
            // Intro: drums and bass only.
            Rest, Rest, Rest, Rest,

            // A: Cm
            "C5 - - G4 - - C5 - D5 - Eb5 - D5 - C5 -",
            "Bb4 - - - G4 - - - . . G4 Bb4 C5 - D5 -",
            // A: Fm
            "Eb5 - - D5 - - C5 - Ab4 - - - C5 - F5 -",
            "Eb5 - D5 - C5 - - - . . F4 G4 Ab4 - C5 -",
            // A: Bb
            "D5 - - Bb4 - - F5 - - - Eb5 - D5 - Bb4 -",
            "C5 - D5 - - - Bb4 - F4 - - - . . Bb4 C5",
            // A: G (B natural, harmonic minor)
            "D5 - - - B4 - - - G4 - B4 - D5 - F5 -",
            "Eb5 - - - D5 - - - B4 - - - . . G4 -",

            // B: Ab
            "C6 - - - Bb5 - Ab5 - Eb5 - - - Ab5 - C6 -",
            "Bb5 - - - Ab5 - - - G5 - Ab5 - Bb5 - - -",
            // B: Eb
            "G5 - - - Eb5 - - - Bb4 - Eb5 - G5 - Bb5 -",
            "Ab5 - G5 - F5 - - - Eb5 - - - . . D5 Eb5",
            // B: Fm
            "F5 - - - C5 - - - Ab5 - - - G5 - F5 -",
            "Eb5 - F5 - Ab5 - - - C6 - - - Bb5 - Ab5 -",
            // B: G
            "G5 - - - D5 - - - B4 - D5 - G5 - - -",
            "F5 - - - Eb5 - D5 - - - . . B4 - D5 -",

            // Turnaround: stabs, then a rising pickup over G.
            "C5 . . C5 . . Eb5 . . . . . . . . .",
            "Ab4 . . Ab4 . . C5 . . . . . . . . .",
            "Bb4 . . Bb4 . . D5 . . . . . . . . .",
            "G4 - - - B4 - - - D5 - - - G5 - - -",
        ];

        // ---- Pulse 2: arpeggios in A, counter-line in B, stabs in the turnaround (50 % duty) ----
        static string Arp(string a, string b, string c, string d) => string.Join(' ', Enumerable.Repeat($"{a} {b} {c} {d}", 4));
        string[] harmony =
        [
            Rest, Rest, Rest, Rest,

            Arp("C4", "Eb4", "G4", "C5"), Arp("C4", "Eb4", "G4", "C5"),
            Arp("F4", "Ab4", "C5", "F5"), Arp("F4", "Ab4", "C5", "F5"),
            Arp("Bb3", "D4", "F4", "Bb4"), Arp("Bb3", "D4", "F4", "Bb4"),
            Arp("G3", "B3", "D4", "G4"), Arp("G3", "B3", "D4", "G4"),

            "Eb4 - - - - - - - C4 - - - - - - -",
            "Eb4 - - - - - - - F4 - - - Eb4 - - -",
            "Bb3 - - - - - - - G3 - - - - - - -",
            "C4 - - - - - - - Bb3 - - - - - - -",
            "Ab3 - - - - - - - C4 - - - - - - -",
            "F4 - - - - - - - Eb4 - - - C4 - - -",
            "B3 - - - - - - - D4 - - - - - - -",
            "G4 - - - - - - - F4 - - - D4 - - -",

            "G4 . . G4 . . C5 . . . . . . . . .",
            "Eb4 . . Eb4 . . Ab4 . . . . . . . . .",
            "F4 . . F4 . . Bb4 . . . . . . . . .",
            "D4 - - - F4 - - - B4 - - - D5 - - -",
        ];

        // ---- Triangle: driving octave bass in eighth notes ----
        static string Octaves(string low, string high, string seventh) =>
            $"{low} - {high} - {low} - {high} - {low} - {high} - {seventh} - {high} -";
        string[] bass =
        [
            Octaves("C2", "C3", "Bb2"), Octaves("C2", "C3", "Bb2"),
            Octaves("Ab2", "Ab3", "G2"), "Bb2 - Bb3 - Bb2 - Bb3 - G2 - G3 - G2 - B2 -",

            Octaves("C2", "C3", "Bb2"), Octaves("C2", "C3", "G2"),
            Octaves("F2", "F3", "Eb2"), Octaves("F2", "F3", "C3"),
            Octaves("Bb2", "Bb3", "Ab2"), Octaves("Bb2", "Bb3", "F2"),
            Octaves("G2", "G3", "F2"), "G2 - G3 - G2 - G3 - B2 - D3 - G2 - B2 -",

            Octaves("Ab2", "Ab3", "G2"), Octaves("Ab2", "Ab3", "Eb2"),
            Octaves("Eb2", "Eb3", "D2"), Octaves("Eb2", "Eb3", "Bb2"),
            Octaves("F2", "F3", "Eb2"), Octaves("F2", "F3", "C3"),
            Octaves("G2", "G3", "F2"), "G2 - G3 - G2 - G3 - B2 - D3 - F3 - D3 -",

            Octaves("C2", "C3", "Bb2"),
            Octaves("Ab2", "Ab3", "G2"),
            "Bb2 - Bb3 - Bb2 - Bb3 - Bb2 - Bb3 - C3 - D3 -",
            "G2 - G2 - G3 - G2 - B2 - B2 - D3 - - -",
        ];

        // ---- Noise: drums ----
        const string groove = "K . H . S . H H K . K . S . H .";
        const string drive = "K . H K S . H . K . H K S . H H";
        const string fill = "K . H . S . H . K K S . S S S S";
        const string bigFill = "K . S S K . S S S S S S S S S S";
        string[] drums =
        [
            "K . H . S . H . K . K . S . H .", groove, groove, fill,
            groove, groove, groove, groove, groove, groove, groove, fill,
            drive, drive, drive, drive, drive, drive, drive, fill,
            groove, groove, fill, bigFill,
        ];

        return Score(160, lead, harmony, bass, drums);
    }

    private const string Rest = ". . . . . . . . . . . . . . . .";

    /// <summary>
    /// Turns four voices, written bar by bar in sixteenths, into a song with the game's mix: lead on a 25 %
    /// pulse, harmony on a 50 % pulse, triangle bass and noise drums.
    /// </summary>
    private static Song Score(int tempo, string[] lead, string[] harmony, string[] bass, string[] drums)
    {
        var bars = lead.Length;
        foreach (var (name, voiceBars) in new[] { ("lead", lead), ("harmony", harmony), ("bass", bass), ("drums", drums) })
        {
            if (voiceBars.Length != bars)
            {
                throw new InvalidOperationException($"The {name} has {voiceBars.Length} bars, not {bars}.");
            }

            for (var i = 0; i < bars; i++)
            {
                var steps = voiceBars[i].Split(' ', StringSplitOptions.RemoveEmptyEntries).Length;
                if (steps != 16)
                {
                    throw new InvalidOperationException($"Bar {i + 1} of the {name} at {tempo} BPM has {steps} steps, not 16.");
                }
            }
        }

        List<NoteEvent> notes =
        [
            .. PatternParser.Parse(Voice.Pulse1, string.Join(" | ", lead), 0, 0.9, Duty.Quarter),
            .. PatternParser.Parse(Voice.Pulse2, string.Join(" | ", harmony), 0, 0.6, Duty.Half),
            .. PatternParser.Parse(Voice.Triangle, string.Join(" | ", bass), 0, 1.0, null),
            .. PatternParser.Parse(Voice.Noise, string.Join(" | ", drums), 0, 0.9, null),
        ];

        return new Song(tempo, stepsPerBeat: 4, lengthSteps: bars * 16, notes);
    }
}

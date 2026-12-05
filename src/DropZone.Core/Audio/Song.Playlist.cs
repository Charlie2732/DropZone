namespace DropZone.Core.Audio;

/// <summary>
/// The songs added by feature 010 and the order the levels play them in.
/// <para>
/// ORIGINAL COMPOSITIONS for DropZone. Both were written note by note for this project; they are not
/// transcribed, adapted or derived from any existing tune (010 FR-004, Constitution VI).
/// </para>
/// </summary>
public sealed partial class Song
{
    private const int LevelsPerSong = 2;

    private static IReadOnlyList<Song>? _playlist;

    /// <summary>The songs by track number, each faster than the one before (contract C66).</summary>
    public static IReadOnlyList<Song> Playlist => _playlist ??= [DropZoneTheme, BrickRush, LastRow];

    /// <summary>Contract C67: two levels per song, in playlist order, over and over.</summary>
    public static int TrackForLevel(int level)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(level, 1);
        return (level - 1) / LevelsPerSong % Playlist.Count;
    }

    /// <summary>
    /// "Brick Rush": D minor, 180 BPM, 24 bars, 32 s. Form: Intro (1–4) · A (5–12, Dm–C–B♭–A) ·
    /// B (13–20, Gm–Dm–B♭–C–A) · Turnaround (21–24, Dm–B♭–C–A).
    /// </summary>
    public static Song BrickRush => _brickRush ??= BuildBrickRush();

    /// <summary>
    /// "Last Row": E minor, 200 BPM, 28 bars, 34 s. Form: Intro (1–4) · A (5–12) · B (13–20) ·
    /// A′ (21–24) · Turnaround (25–28), ending on B to lead back.
    /// </summary>
    public static Song LastRow => _lastRow ??= BuildLastRow();

    private static Song? _brickRush;
    private static Song? _lastRow;

    private static Song BuildBrickRush()
    {
        static string Arp(string a, string b, string c, string d) => string.Join(' ', Enumerable.Repeat($"{a} {c} {b} {d}", 4));
        static string Pump(string low, string high) => $"{low} - {low} - {high} - {low} - {low} - {low} - {high} - {high} -";

        string[] lead =
        [
            Rest, Rest, Rest, Rest,

            // A
            "D5 - D5 - A4 - D5 - - F5 - - E5 - D5 -",
            "A5 - - - F5 - E5 - D5 - E5 - F5 - A4 -",
            "E5 - E5 - C5 - E5 - - G5 - - F5 - E5 -",
            "D5 - - - C5 - - - . . G4 - C5 - E5 -",
            "F5 - F5 - D5 - F5 - - Bb5 - - A5 - F5 -",
            "G5 - F5 - D5 - - - Bb4 - D5 - F5 - - -",
            "E5 - - C#5 - - A4 - - C#5 - - E5 - G5 -",
            "F5 - E5 - D5 - C#5 - - - . . A4 - C#5 -",

            // B
            "Bb5 - - - - - A5 - G5 - - - D5 - G5 -",
            "A5 G5 A5 - Bb5 - - - G5 - D5 - G5 - Bb5 -",
            "A5 - - - - - G5 - F5 - - - D5 - F5 -",
            "G5 F5 G5 - A5 - - - F5 - A4 - D5 - F5 -",
            "Bb5 - - A5 - - F5 - Bb5 - - C6 - - D6 -",
            "C6 - - G5 - - E5 - C6 - - D6 - - E6 -",
            "E6 - - - C#6 - A5 - E5 - A5 - C#6 - E6 -",
            "D6 - C#6 - Bb5 - A5 - G5 - E5 - C#5 - A4 -",

            // Turnaround
            "D5 . D5 D5 . . A5 . D5 . D5 D5 . . F5 .",
            "Bb4 . Bb4 Bb4 . . F5 . Bb4 . Bb4 Bb4 . . D5 .",
            "C5 . C5 C5 . . G5 . C5 . C5 C5 . . E5 .",
            "A4 - C#5 - E5 - G5 - A5 - - - C#5 - E5 -",
        ];

        string[] harmony =
        [
            Rest, Rest, Arp("Bb3", "D4", "F4", "Bb4"), Arp("A3", "C#4", "E4", "A4"),

            Arp("D4", "F4", "A4", "D5"), Arp("D4", "F4", "A4", "D5"),
            Arp("C4", "E4", "G4", "C5"), Arp("C4", "E4", "G4", "C5"),
            Arp("Bb3", "D4", "F4", "Bb4"), Arp("Bb3", "D4", "F4", "Bb4"),
            Arp("A3", "C#4", "E4", "A4"), Arp("A3", "C#4", "E4", "A4"),

            "D4 - - - - - - - G4 - - - - - - -",
            "Bb4 - - - - - - - D4 - - - G4 - - -",
            "F4 - - - - - - - A4 - - - - - - -",
            "D4 - - - - - - - F4 - - - A4 - - -",
            "D4 - - - F4 - - - D4 - - - F4 - - -",
            "E4 - - - G4 - - - E4 - - - G4 - - -",
            "C#4 - - - E4 - - - A4 - - - E4 - - -",
            "G4 - - - E4 - - - C#4 - - - E4 - - -",

            Arp("D4", "F4", "A4", "D5"), Arp("Bb3", "D4", "F4", "Bb4"),
            Arp("C4", "E4", "G4", "C5"), Arp("A3", "C#4", "E4", "G4"),
        ];

        string[] bass =
        [
            Pump("D2", "D3"), Pump("D2", "D3"), Pump("Bb2", "Bb3"), Pump("A2", "A3"),

            Pump("D2", "D3"), Pump("D2", "D3"), Pump("C2", "C3"), Pump("C2", "C3"),
            Pump("Bb2", "Bb3"), Pump("Bb2", "Bb3"), Pump("A2", "A3"), "A2 - A3 - A2 - A3 - C#3 - E3 - G3 - C#3 -",

            Pump("G2", "G3"), Pump("G2", "G3"), Pump("D2", "D3"), Pump("D2", "D3"),
            Pump("Bb2", "Bb3"), Pump("C2", "C3"), Pump("A2", "A3"), "A2 - A2 - A3 - A2 - C#3 - C#3 - E3 - - -",

            Pump("D2", "D3"), Pump("Bb2", "Bb3"), Pump("C2", "C3"), "A2 - A2 - A3 - A3 - E3 - E3 - C#3 - A2 -",
        ];

        const string groove = "K . H H S . H . K K H . S . H H";
        const string drive = "K H H K S . H K K H H K S . H H";
        const string fill = "K . S . K S . S K S S S S S S S";
        string[] drums =
        [
            "K . . . K . . . K . . . K . H H", "K . H . K . H . K . H . K . H H", groove, fill,
            groove, groove, groove, groove, groove, groove, groove, fill,
            drive, drive, drive, drive, drive, drive, drive, fill,
            groove, groove, drive, fill,
        ];

        return Score(180, lead, harmony, bass, drums);
    }

    private static Song BuildLastRow()
    {
        static string Run(string a, string b, string c, string d) => $"{a} {b} {c} {d} {c} {b} {a} {b} {c} {d} {c} {b} {a} {b} {c} {d}";
        static string Offbeat(string a, string b) => $". . {a} . . . {b} . . . {a} . . . {b} .";
        static string Gallop(string low, string high) => $"{low} - {low} {low} {low} - {high} - {low} - {low} {low} {low} - {high} -";

        string[] lead =
        [
            Rest, Rest, Rest, Rest,

            // A
            "E5 E5 . E5 G5 - E5 - B5 - - - A5 - G5 -",
            "D5 D5 . D5 G5 - D5 - B5 - - - D6 - B5 -",
            "C6 - B5 - G5 - E5 - C5 - E5 - G5 - C6 -",
            "A5 - - F#5 - - D5 - A5 - - B5 - - A5 -",
            "E5 E5 . E5 G5 - E5 - B5 - - - C6 - B5 -",
            "D6 - - B5 - - G5 - D5 - G5 - B5 - D6 -",
            "C6 - A5 - E5 - A5 - C6 - E6 - D6 - C6 -",
            "B5 - - - D#6 - - - F#5 - B5 - D#6 - F#6 -",

            // B
            "G5 - - - - - E5 - C5 - - - E5 - G5 -",
            "F#5 - - - - - D5 - A4 - - - D5 - F#5 -",
            "E5 - B4 - G4 - B4 - E5 - F#5 - G5 - - -",
            "F#5 - E5 - D5 - B4 - - - . . G4 - B4 -",
            "A4 - C5 - E5 - - - C5 - A4 - E5 - - -",
            "G4 - C5 - E5 - - - C5 - G4 - E5 - G5 -",
            "F#5 - D#5 - B4 - F#4 - B4 - D#5 - F#5 - - -",
            "B5 B5 C6 C6 B5 B5 A5 A5 G5 G5 F#5 F#5 D#5 - F#5 -",

            // A'
            "E6 E6 . E6 B5 - G5 - E6 - - - F#6 - G6 -",
            "E6 E6 . E6 C6 - G5 - E6 - - - D6 - C6 -",
            "F#6 F#6 . F#6 D6 - A5 - F#6 - - - E6 - D6 -",
            "D#6 - - - F#6 - - - B5 - D#6 - F#6 - B5 -",

            // Turnaround
            "E5 . E5 . E5 E5 . . G5 . G5 . G5 G5 . .",
            "A5 . A5 . A5 A5 . . C6 . C6 . C6 C6 . .",
            "G5 . G5 . C6 C6 . . E6 . E6 . G6 G6 . .",
            "F#5 - B5 - D#6 - F#6 - B5 - - - F#5 - D#5 -",
        ];

        string[] harmony =
        [
            Rest, Rest, Run("C4", "E4", "G4", "C5"), Run("B3", "D#4", "F#4", "B4"),

            Run("E4", "G4", "B4", "E5"), Run("G3", "B3", "D4", "G4"),
            Run("C4", "E4", "G4", "C5"), Run("D4", "F#4", "A4", "D5"),
            Run("E4", "G4", "B4", "E5"), Run("G3", "B3", "D4", "G4"),
            Run("A3", "C4", "E4", "A4"), Run("B3", "D#4", "F#4", "B4"),

            Offbeat("E4", "G4"), Offbeat("F#4", "A4"), Offbeat("G4", "B4"), Offbeat("G4", "E4"),
            Offbeat("C4", "E4"), Offbeat("E4", "G4"), Offbeat("D#4", "F#4"), Offbeat("F#4", "B4"),

            Run("E4", "G4", "B4", "E5"), Run("C4", "E4", "G4", "C5"),
            Run("D4", "F#4", "A4", "D5"), Run("B3", "D#4", "F#4", "B4"),

            Offbeat("B4", "G4"), Offbeat("C5", "E4"), Offbeat("E4", "G4"), Run("B3", "D#4", "F#4", "B4"),
        ];

        string[] bass =
        [
            Gallop("E2", "E3"), Gallop("E2", "E3"), Gallop("C2", "C3"), Gallop("B2", "B3"),

            Gallop("E2", "E3"), Gallop("G2", "G3"), Gallop("C2", "C3"), Gallop("D2", "D3"),
            Gallop("E2", "E3"), Gallop("G2", "G3"), Gallop("A2", "A3"), Gallop("B2", "B3"),

            Gallop("C2", "C3"), Gallop("D2", "D3"), Gallop("E2", "E3"), Gallop("E2", "E3"),
            Gallop("A2", "A3"), Gallop("C2", "C3"), Gallop("B2", "B3"), "B2 - B2 B2 B3 - B2 - D#3 - F#3 - A3 - B3 -",

            Gallop("E2", "E3"), Gallop("C2", "C3"), Gallop("D2", "D3"), Gallop("B2", "B3"),

            Gallop("E2", "E3"), Gallop("A2", "A3"), Gallop("C2", "C3"), "B2 - B3 - B2 - B3 - F#3 - D#3 - B2 - F#2 -",
        ];

        const string groove = "K . K H S . H K K . K H S . H H";
        const string drive = "K H K H S H K H K H K H S H K S";
        const string fill = "K S S . K S S . K K S S S S S S";
        string[] drums =
        [
            "K . . K . . K . K . . K . . H H", "K . H K . H K . K . H K . H H H", groove, fill,
            groove, groove, groove, groove, groove, groove, groove, fill,
            drive, drive, drive, drive, drive, drive, drive, fill,
            drive, drive, drive, fill,
            groove, groove, drive, fill,
        ];

        return Score(200, lead, harmony, bass, drums);
    }
}

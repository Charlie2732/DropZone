using DropZone.Core.Audio;

namespace DropZone.Core.Tests.Audio;

/// <summary>Contract C16: the DropZone theme (FR-008, FR-009, FR-010).</summary>
public class SongTests
{
    private static readonly Song Theme = Song.DropZoneTheme;

    /// <summary>C natural minor, plus B natural (harmonic minor) over the V chord.</summary>
    private static readonly HashSet<int> PitchClassesInKey = [0, 2, 3, 5, 7, 8, 10, 11];

    [Fact]
    public void C16_tempo_meter_and_length()
    {
        Assert.Equal(160, Theme.Tempo);
        Assert.True(Theme.Tempo >= 150);
        Assert.Equal(4, Theme.StepsPerBeat);
        Assert.Equal(384, Theme.LengthSteps);

        var seconds = Theme.LengthSteps * 60.0 / (Theme.Tempo * Theme.StepsPerBeat);
        Assert.True(seconds >= 30, $"{seconds} s");
    }

    [Fact]
    public void C16_all_four_voices_play()
    {
        foreach (var voice in Enum.GetValues<Voice>())
        {
            Assert.Contains(Theme.Notes, n => n.Voice == voice);
        }
    }

    [Fact]
    public void C16_noise_uses_kick_snare_and_hihat()
    {
        var drums = Theme.Notes.Where(n => n.Voice == Voice.Noise).Select(n => (Drum)n.Pitch).ToHashSet();

        Assert.Equal(Enum.GetValues<Drum>().ToHashSet(), drums);
    }

    [Fact]
    public void C16_every_pitched_note_is_in_C_minor()
    {
        var outside = Theme.Notes
            .Where(n => n.Voice != Voice.Noise && !PitchClassesInKey.Contains(n.Pitch % 12))
            .Select(n => $"{n.Voice} step {n.StartStep}: MIDI {n.Pitch}")
            .ToList();

        Assert.Empty(outside);
    }

    [Fact]
    public void C16_no_note_crosses_the_loop_seam()
    {
        Assert.All(Theme.Notes, n => Assert.True(n.StartStep + n.LengthSteps <= Theme.LengthSteps, n.ToString()));
    }

    [Fact]
    public void C16_volumes_and_duties_follow_the_data_model()
    {
        Assert.All(Theme.Notes, n =>
        {
            Assert.InRange(n.Volume, double.Epsilon, 1.0);
            if (n.Voice is Voice.Pulse1 or Voice.Pulse2)
            {
                Assert.NotNull(n.Duty);
            }
            else
            {
                Assert.Null(n.Duty);
            }
        });
    }

    [Fact]
    public void C16_the_lead_plays_in_at_least_16_of_24_bars()
    {
        var bars = Theme.Notes.Where(n => n.Voice == Voice.Pulse1).Select(n => n.StartStep / 16).Distinct().Count();

        Assert.True(bars >= 16, $"lead plays in {bars} bars");
    }

    [Fact]
    public void Notes_on_one_voice_never_overlap()
    {
        foreach (var voice in Theme.Notes.GroupBy(n => n.Voice))
        {
            var ordered = voice.OrderBy(n => n.StartStep).ToList();
            for (var i = 1; i < ordered.Count; i++)
            {
                Assert.True(ordered[i - 1].StartStep + ordered[i - 1].LengthSteps <= ordered[i].StartStep, $"{voice.Key} overlap at step {ordered[i].StartStep}");
            }
        }
    }

    [Fact]
    public void A_song_rejects_notes_past_its_end_or_overlapping()
    {
        var past = new NoteEvent(Voice.Triangle, 15, 2, 48, 1.0, null);
        Assert.ThrowsAny<ArgumentException>(() => new Song(160, 4, 16, [past]));

        var a = new NoteEvent(Voice.Triangle, 0, 4, 48, 1.0, null);
        var b = new NoteEvent(Voice.Triangle, 2, 4, 50, 1.0, null);
        Assert.ThrowsAny<ArgumentException>(() => new Song(160, 4, 16, [a, b]));
    }
}

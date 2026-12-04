using DropZone.Core.Audio;

namespace DropZone.Core.Tests.Audio;

/// <summary>Contract C15: the tracker-like music notation (contracts/core-api.md#music-notation).</summary>
public class PatternParserTests
{
    [Fact]
    public void C15_a_note_with_dashes_lasts_one_step_per_token()
    {
        var notes = PatternParser.Parse(Voice.Pulse1, "C4 - - .");

        var note = Assert.Single(notes);
        Assert.Equal(Voice.Pulse1, note.Voice);
        Assert.Equal(60, note.Pitch);
        Assert.Equal(0, note.StartStep);
        Assert.Equal(3, note.LengthSteps);
    }

    [Theory]
    [InlineData("C4", 60)]
    [InlineData("Eb4", 63)]
    [InlineData("F#3", 54)]
    [InlineData("B3", 59)]
    [InlineData("Ab2", 44)]
    [InlineData("C2", 36)]
    [InlineData("C7", 96)]
    public void C15_note_names_map_to_MIDI_numbers(string token, int midi)
    {
        Assert.Equal(midi, Assert.Single(PatternParser.Parse(Voice.Triangle, token)).Pitch);
    }

    [Fact]
    public void C15_rests_and_bar_lines()
    {
        var notes = PatternParser.Parse(Voice.Pulse2, ". C4 | . . D4 - | E4");

        Assert.Equal([(1, 1, 60), (4, 2, 62), (6, 1, 64)], notes.Select(n => (n.StartStep, n.LengthSteps, n.Pitch)));
    }

    [Fact]
    public void C15_start_step_offset_is_applied()
    {
        var notes = PatternParser.Parse(Voice.Pulse1, ". G4 -", startStep: 32);

        Assert.Equal(33, Assert.Single(notes).StartStep);
    }

    [Fact]
    public void C15_drums_parse_on_the_noise_voice()
    {
        var notes = PatternParser.Parse(Voice.Noise, "K . S H -");

        Assert.Equal(
            [(0, 1, (int)Drum.Kick), (2, 1, (int)Drum.Snare), (3, 2, (int)Drum.HiHat)],
            notes.Select(n => (n.StartStep, n.LengthSteps, n.Pitch)));
        Assert.All(notes, n => Assert.Null(n.Duty));
    }

    [Theory]
    [InlineData(Voice.Pulse1, "K")]
    [InlineData(Voice.Triangle, "C4 S")]
    [InlineData(Voice.Noise, "C4")]
    [InlineData(Voice.Pulse1, "X4")]
    [InlineData(Voice.Pulse1, "C9")]
    [InlineData(Voice.Pulse1, "- C4")]
    [InlineData(Voice.Pulse1, "C4 . -")]
    [InlineData(Voice.Pulse1, "C5x2")]
    [InlineData(Voice.Pulse1, "c4")]
    public void C15_bad_tokens_throw_FormatException(Voice voice, string pattern)
    {
        Assert.Throws<FormatException>(() => PatternParser.Parse(voice, pattern));
    }

    [Fact]
    public void C15_pitches_outside_the_NoteEvent_range_are_rejected()
    {
        // data-model.md NoteEvent.Pitch: MIDI 36–96 for pitched voices.
        Assert.ThrowsAny<ArgumentException>(() => PatternParser.Parse(Voice.Pulse1, "B1"));
        Assert.ThrowsAny<ArgumentException>(() => PatternParser.Parse(Voice.Pulse1, "C#7"));
    }

    [Fact]
    public void Volume_and_duty_come_from_the_pattern()
    {
        var notes = PatternParser.Parse(Voice.Pulse2, "C4 D4", 0, volume: 0.5, duty: Duty.Eighth);

        Assert.All(notes, n =>
        {
            Assert.Equal(0.5, n.Volume);
            Assert.Equal(Duty.Eighth, n.Duty);
        });
    }

    [Fact]
    public void Voice_defaults_give_pulses_a_duty_and_others_none()
    {
        Assert.NotNull(PatternParser.Parse(Voice.Pulse1, "C4")[0].Duty);
        Assert.NotNull(PatternParser.Parse(Voice.Pulse2, "C4")[0].Duty);
        Assert.Null(PatternParser.Parse(Voice.Triangle, "C4")[0].Duty);
    }
}

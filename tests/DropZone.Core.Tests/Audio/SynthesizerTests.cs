using DropZone.Core.Audio;

namespace DropZone.Core.Tests.Audio;

/// <summary>Contracts C17 and C18: rendering the song and the effects.</summary>
public class SynthesizerTests
{
    private static readonly Lazy<PcmBuffer> Theme = new(() => Synthesizer.RenderSong(Song.DropZoneTheme));

    [Fact]
    public void C17_the_song_renders_to_exactly_36_seconds_at_24kHz()
    {
        Assert.Equal(24_000, Synthesizer.SampleRate);
        Assert.Equal(24_000, Theme.Value.SampleRate);
        Assert.Equal(864_000, Theme.Value.Samples.Length);
        Assert.Equal(TimeSpan.FromSeconds(36), Theme.Value.Duration);
    }

    [Fact]
    public void C17_the_song_never_clips_and_is_not_silent()
    {
        var peak = Theme.Value.Samples.Max(s => Math.Abs(s));

        Assert.InRange(peak, 0.2f, 0.9f);
    }

    [Fact]
    public void C17_the_loop_seam_is_no_bigger_than_any_jump_inside_the_song()
    {
        var s = Theme.Value.Samples;
        var largestInside = 0f;
        for (var i = 1; i < s.Length; i++)
        {
            largestInside = Math.Max(largestInside, Math.Abs(s[i] - s[i - 1]));
        }

        Assert.True(Math.Abs(s[^1] - s[0]) <= largestInside);
        Assert.True(Math.Abs(s[0]) < 0.01f, $"first sample {s[0]}");
        Assert.True(Math.Abs(s[^1]) < 0.05f, $"last sample {s[^1]}");
    }

    [Fact]
    public async Task C17_chunks_join_to_the_same_samples()
    {
        var chunks = new List<float[]>();
        await foreach (var chunk in Synthesizer.RenderSongChunks(Song.DropZoneTheme, 24_000))
        {
            chunks.Add(chunk);
        }

        Assert.Equal(36, chunks.Count);
        Assert.All(chunks, c => Assert.Equal(24_000, c.Length));
        Assert.True(chunks.SelectMany(c => c).SequenceEqual(Theme.Value.Samples));
    }

    [Fact]
    public void C17_a_lone_triangle_note_plays_at_the_triangle_mix_gain()
    {
        var song = new Song(160, 4, 16, [new NoteEvent(Voice.Triangle, 0, 16, 45, 1.0, null)]);

        var peak = Synthesizer.RenderSong(song).Samples.Max(s => Math.Abs(s));

        Assert.InRange(peak, 0.30 * 0.99, 0.30 * 1.01);
    }

    [Fact]
    public void A_tempo_that_does_not_fit_whole_samples_is_rejected()
    {
        var song = new Song(150, 4, 16, []);  // 24000 * 60 / 600 = 2400 → fine
        Assert.Equal(16 * 2_400, Synthesizer.RenderSong(song).Samples.Length);

        var odd = new Song(157, 4, 16, []);
        Assert.Throws<ArgumentException>(() => Synthesizer.RenderSong(odd));
    }

    // --- Effects (US4) ---

    /// <summary>Zero crossings per second: a rough measure of an effect's main frequency.</summary>
    private static double CrossingsPerSecond(PcmBuffer buffer)
    {
        var s = buffer.Samples;
        var crossings = 0;
        for (var i = 1; i < s.Length; i++)
        {
            if ((s[i - 1] < 0) != (s[i] < 0))
            {
                crossings++;
            }
        }

        return crossings / buffer.Duration.TotalSeconds;
    }

    [Fact]
    public void C18_landed_is_short_and_rows_cleared_is_at_most_a_second()
    {
        var landed = Synthesizer.RenderEffect(SoundEffect.Landed);
        var cleared = Synthesizer.RenderEffect(SoundEffect.RowsCleared);

        Assert.Equal(Synthesizer.SampleRate, landed.SampleRate);
        Assert.InRange(landed.Duration.TotalSeconds, 0.05, 0.3);
        Assert.InRange(cleared.Duration.TotalSeconds, 0.1, 1.0);
        Assert.NotEqual(landed.Samples.Length, cleared.Samples.Length);
    }

    [Theory]
    [InlineData(SoundEffect.Landed)]
    [InlineData(SoundEffect.RowsCleared)]
    public void C18_effects_are_audible_never_clip_and_do_not_click(SoundEffect effect)
    {
        var s = Synthesizer.RenderEffect(effect).Samples;

        Assert.InRange(s.Max(x => Math.Abs(x)), 0.1f, 0.9f);
        Assert.True(Math.Abs(s[0]) < 0.01f, $"first sample {s[0]}");
        Assert.True(Math.Abs(s[^1]) < 0.01f, $"last sample {s[^1]}");
    }

    [Fact]
    public void C18_rows_cleared_sounds_clearly_higher_than_landed()
    {
        var landed = CrossingsPerSecond(Synthesizer.RenderEffect(SoundEffect.Landed));
        var cleared = CrossingsPerSecond(Synthesizer.RenderEffect(SoundEffect.RowsCleared));

        Assert.True(cleared > 2 * landed, $"landed {landed:F0}/s, cleared {cleared:F0}/s");
    }

    [Fact]
    public void C18_effects_render_the_same_every_time()
    {
        Assert.Equal(
            Synthesizer.RenderEffect(SoundEffect.RowsCleared).Samples,
            Synthesizer.RenderEffect(SoundEffect.RowsCleared).Samples);
    }
}

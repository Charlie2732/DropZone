using DropZone.Core.Audio;

namespace DropZone.Core.Tests.Audio;

/// <summary>Contracts C66, C67 (feature 010): the three songs and which level has which.</summary>
public class PlaylistTests
{
    public static TheoryData<int, int[]> NewSongs => new()
    {
        { 1, [2, 4, 5, 7, 9, 10, 0, 1] },  // D minor, with C#
        { 2, [4, 6, 7, 9, 11, 0, 2, 3] },  // E minor, with D#
    };

    private static double Seconds(Song song) => song.LengthSteps * 60.0 / (song.Tempo * song.StepsPerBeat);

    [Fact]
    public void C66_three_songs_the_first_the_theme_each_faster_than_the_last()
    {
        Assert.Equal(3, Song.Playlist.Count);
        Assert.Same(Song.DropZoneTheme, Song.Playlist[0]);
        Assert.True(Song.Playlist[1].Tempo > Song.Playlist[0].Tempo);
        Assert.True(Song.Playlist[2].Tempo > Song.Playlist[1].Tempo);
    }

    [Fact]
    public void C66_the_theme_is_unchanged()
    {
        var theme = Song.DropZoneTheme;
        var sum = theme.Notes.Sum(n => (long)(n.StartStep + 1) * (n.Pitch + 1) * n.LengthSteps + (int)n.Voice);

        Assert.Equal((160, 384), (theme.Tempo, theme.LengthSteps));
        Assert.Equal((698, 11681516L), (theme.Notes.Count, sum));
    }

    [Theory]
    [MemberData(nameof(NewSongs))]
    public void C66_a_new_song_is_complete_and_in_its_key(int track, int[] key)
    {
        var song = Song.Playlist[track];

        Assert.True(Seconds(song) >= 30, $"{Seconds(song)} s");
        Assert.Equal(4, song.StepsPerBeat);
        Assert.Equal(0, song.LengthSteps % 16);
        Assert.All(Enum.GetValues<Voice>(), voice => Assert.Contains(song.Notes, n => n.Voice == voice));
        Assert.Equal(Enum.GetValues<Drum>().Length, song.Notes.Where(n => n.Voice == Voice.Noise).Select(n => n.Pitch).Distinct().Count());
        Assert.Empty(song.Notes.Where(n => n.Voice != Voice.Noise && !key.Contains(n.Pitch % 12)));
        var leadBars = song.Notes.Where(n => n.Voice == Voice.Pulse1).Select(n => n.StartStep / 16).Distinct().Count();
        Assert.True(leadBars * 3 >= song.LengthSteps / 16 * 2, $"lead plays in {leadBars} bars");
        // Something sounds right up to the seam and from it.
        Assert.Contains(song.Notes, n => n.StartStep == 0);
        Assert.Contains(song.Notes, n => n.EndStep >= song.LengthSteps - 1);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public void C66_a_new_song_renders_without_clipping(int track)
    {
        var samples = Synthesizer.RenderSong(Song.Playlist[track]).Samples.ToArray();

        Assert.InRange(samples.Max(s => Math.Abs(s)), 0.3f, 0.99f);
    }

    [Theory]
    [InlineData(1, 0)]
    [InlineData(2, 0)]
    [InlineData(3, 1)]
    [InlineData(4, 1)]
    [InlineData(5, 2)]
    [InlineData(6, 2)]
    [InlineData(7, 0)]
    [InlineData(9, 1)]
    [InlineData(13, 0)]
    public void C67_two_levels_per_song_over_and_over(int level, int track)
    {
        Assert.Equal(track, Song.TrackForLevel(level));
    }

    [Fact]
    public void C67_there_is_no_level_zero()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Song.TrackForLevel(0));
    }
}

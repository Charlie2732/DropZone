namespace DropZone.Core.Tests.Presentation;

/// <summary>Contract C70 (feature 010): the page and the audio module handle several songs.</summary>
public class MusicPageTests
{
    private static string Web(params string[] parts) => File.ReadAllText(RepoPaths.Combine(["src", "DropZone.Web", .. parts]));

    [Fact]
    public void The_player_tells_the_module_which_song()
    {
        var player = Web("Audio", "AudioPlayer.cs");
        var module = Web("wwwroot", "js", "audio.js");

        Assert.Contains("CallAsync(\"startMusic\", start.Track)", player);
        Assert.Contains("CallAsync(\"appendMusic\", track,", player);
        Assert.Contains("export function appendMusic(track, pcm16,", module);
        Assert.Contains("export function startMusic(track)", module);
    }

    [Fact]
    public void The_page_prepares_every_song_of_the_playlist()
    {
        var page = Web("Pages", "Game.razor");

        Assert.Contains("Song.Playlist[0]", page);
        Assert.Contains("track < Song.Playlist.Count", page);
    }
}

using DropZone.Core.Audio;
using DropZone.Core.Presentation;

namespace DropZone.Core.Tests.Presentation;

/// <summary>Contracts C71, C72 (feature 011): the space background and its colors by level.</summary>
public class SpaceTests
{
    private static string Web(params string[] parts) => File.ReadAllText(RepoPaths.Combine(["src", "DropZone.Web", .. parts]));

    [Theory]
    [InlineData(1, 1)]
    [InlineData(2, 1)]
    [InlineData(3, 2)]
    [InlineData(5, 3)]
    [InlineData(7, 1)]
    public void C71_the_theme_of_a_level(int level, int theme)
    {
        Assert.Equal(theme, LevelTheme.For(level));
    }

    [Fact]
    public void C71_the_colors_change_exactly_when_the_song_does()
    {
        Assert.All(Enumerable.Range(1, 30), level => Assert.Equal(Song.TrackForLevel(level) + 1, LevelTheme.For(level)));
    }

    [Theory]
    [InlineData("planet-1.svg")]
    [InlineData("planet-2.svg")]
    [InlineData("planet-3.svg")]
    [InlineData("moon-1.svg")]
    [InlineData("moon-2.svg")]
    [InlineData("moon-3.svg")]
    [InlineData("haze-1.svg")]
    [InlineData("haze-2.svg")]
    [InlineData("haze-3.svg")]
    [InlineData("frame-2.svg")]
    [InlineData("frame-3.svg")]
    [InlineData("stars.svg")]
    [InlineData("twinkle-1.svg")]
    [InlineData("twinkle-2.svg")]
    public void C72_the_art_exists_and_is_used(string file)
    {
        Assert.StartsWith("<svg", Web("wwwroot", "img", file));
        Assert.Contains($"url(\"img/{file}\")", Web("Pages", "Game.razor.css"));
    }

    [Fact]
    public void C72_the_page_sets_the_theme_and_loads_the_later_art_in_advance()
    {
        var page = Web("Pages", "Game.razor");

        Assert.Contains("theme-@Theme", page);
        Assert.Contains("LevelTheme.For(Round.Level)", page);
        Assert.Contains("art-preload", page);
    }

    [Fact]
    public void C73_a_touch_screen_has_stars_in_the_play_area_and_no_planet()
    {
        var css = Web("Pages", "Game.razor.css");
        var start = css.IndexOf("/* Touch screens: stars only", StringComparison.Ordinal);
        Assert.True(start > 0);
        var touch = css[start..];

        Assert.Contains("@media (pointer: coarse)", touch);
        Assert.DoesNotContain("planet-", touch);
        Assert.DoesNotContain("moon-", touch);
        for (var theme = 1; theme <= 3; theme++)
        {
            Assert.Contains($".game.theme-{theme}", touch);
            Assert.Contains($"url(\"img/haze-{theme}.svg\")", touch);
        }

        var playArea = touch[touch.IndexOf(".play-area {", StringComparison.Ordinal)..];
        Assert.Contains("url(\"img/stars.svg\")", playArea[..playArea.IndexOf('}')]);
    }

    [Fact]
    public void C72_the_stars_stand_still_under_reduced_motion()
    {
        var css = Web("Pages", "Game.razor.css");
        var animated = css.IndexOf("animation: twinkle", StringComparison.Ordinal);
        var allowed = css.LastIndexOf("@media (prefers-reduced-motion: no-preference)", animated, StringComparison.Ordinal);

        Assert.True(animated > 0 && allowed > 0 && animated - allowed < 300);
    }
}

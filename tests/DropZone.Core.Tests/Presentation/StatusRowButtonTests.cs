using System.Text.RegularExpressions;

namespace DropZone.Core.Tests.Presentation;

/// <summary>
/// Regression: on phones the sound and fullscreen buttons hung below the status row, lower than the score and
/// over the play area's frame. They must be as high as the next block box and stay in the row, with the
/// 44 × 44 touch target kept as an invisible area. Reads the page's stylesheet.
/// </summary>
public partial class StatusRowButtonTests
{
    private static string Css() =>
        File.ReadAllText(RepoPaths.Combine("src", "DropZone.Web", "Pages", "Game.razor.css")).Replace("\r\n", "\n");

    [Fact]
    public void The_buttons_are_as_high_as_the_next_box_and_do_not_hang_below_the_row()
    {
        var rule = Assert.Single(ButtonRule().Matches(Css())).Groups[1].Value;

        Assert.Contains("height: var(--row-box);", rule);
        Assert.DoesNotContain("align-self", rule);
        Assert.DoesNotContain("margin", rule);
    }

    [Fact]
    public void Their_touch_target_is_still_44_high()
    {
        var rule = Assert.Single(TargetRule().Matches(Css())).Groups[1].Value;

        Assert.Contains("height: 44px;", rule);
        Assert.DoesNotContain("background", rule);
    }

    [GeneratedRegex(@"\n    \.sound-state,\n    \.touch-fullscreen \{([^}]*)\}")]
    private static partial Regex ButtonRule();

    [GeneratedRegex(@"\.sound-state::after,\s*\.touch-fullscreen::after \{([^}]*)\}")]
    private static partial Regex TargetRule();
}

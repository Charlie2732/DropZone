using System.Text.RegularExpressions;

namespace DropZone.Core.Tests.Presentation;

/// <summary>
/// Regression: on phones the speaker in the status row only showed whether sound was on, so tapping it did
/// nothing while the music went on. It must be a button that toggles sound. Reads the page's markup.
/// </summary>
public partial class SoundButtonTests
{
    [Fact]
    public void The_phone_speaker_is_a_button_that_toggles_sound()
    {
        var page = File.ReadAllText(RepoPaths.Combine("src", "DropZone.Web", "Pages", "Game.razor"));

        var element = Assert.Single(Elements().Matches(page), m => m.Value.Contains("data-testid=\"sound-state\""));

        Assert.StartsWith("<button type=\"button\"", element.Value);
        Assert.Contains("@onclick=\"OnSoundClick\"", element.Value);
        Assert.Contains("aria-pressed=", element.Value);
    }

    /// <summary>An opening tag, with attribute values that may hold angle brackets.</summary>
    [GeneratedRegex("""<[a-z]+(?:\s+[^\s=<>/]+(?:="(?:@\([^\n]*?\)|[^"])*")?)*\s*/?>""")]
    private static partial Regex Elements();
}

using DropZone.Core.Input;

namespace DropZone.Core.Tests.Input;

/// <summary>Contract C50: which key press means fullscreen (feature 008, research.md R3).</summary>
public class FullscreenKeyTests
{
    [Theory]
    [InlineData("f")]
    [InlineData("F")]
    public void C50_F_alone_toggles(string key)
    {
        Assert.True(FullscreenKey.IsToggle(key, repeat: false, ctrl: false, alt: false, meta: false));
    }

    [Theory]
    [InlineData(true, false, false, false)]
    [InlineData(false, true, false, false)]
    [InlineData(false, false, true, false)]
    [InlineData(false, false, false, true)]
    public void C50_a_repeat_or_a_browser_shortcut_does_not(bool repeat, bool ctrl, bool alt, bool meta)
    {
        Assert.False(FullscreenKey.IsToggle("f", repeat, ctrl, alt, meta));
        Assert.False(FullscreenKey.IsToggle("F", repeat, ctrl, alt, meta));
    }

    [Theory]
    [InlineData("Escape")]
    [InlineData("g")]
    [InlineData("Enter")]
    [InlineData("F11")]
    [InlineData("")]
    public void C50_other_keys_do_not(string key)
    {
        Assert.False(FullscreenKey.IsToggle(key, repeat: false, ctrl: false, alt: false, meta: false));
    }
}

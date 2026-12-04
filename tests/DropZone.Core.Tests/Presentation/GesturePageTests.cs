using System.Text.RegularExpressions;

namespace DropZone.Core.Tests.Presentation;

/// <summary>
/// Contract C65 (feature 009, contracts/ui.md): the parts of the page the gestures depend on. Reads the
/// markup, styles and module from the repository.
/// </summary>
public partial class GesturePageTests
{
    private static string Web(params string[] parts) =>
        File.ReadAllText(RepoPaths.Combine(["src", "DropZone.Web", .. parts])).Replace("\r\n", "\n");

    [Fact]
    public void The_gesture_layer_exists_only_in_the_phone_layout()
    {
        var css = Web("Components", "GestureSurface.razor.css");
        var phone = css.IndexOf("@media (pointer: coarse) and (orientation: portrait)", StringComparison.Ordinal);

        Assert.True(phone > 0);
        Assert.Contains("display: none;", css[..phone]);
        Assert.Contains("display: block;", css[phone..]);
        Assert.Contains("touch-action: none;", css);
    }

    [Fact]
    public void The_gesture_layer_is_guarded_against_zoom_and_long_press()
    {
        var markup = Web("Components", "GestureSurface.razor");

        Assert.Matches(Layer(), markup);
        Assert.Contains("@onpointerdown:preventDefault", markup);
        Assert.Contains("@onpointercancel", markup);
    }

    [Fact]
    public void The_module_reads_the_screen()
    {
        var module = Web("wwwroot", "js", "touch.js");

        Assert.Contains("export function readScreen()", module);
        Assert.Contains("(pointer: coarse) and (orientation: portrait)", module);
    }

    [Fact]
    public void There_is_no_controller_on_the_page()
    {
        Assert.DoesNotContain("TouchControls", Web("Pages", "Game.razor"));
        Assert.False(File.Exists(RepoPaths.Combine("src", "DropZone.Web", "Components", "TouchControls.razor")));
    }

    [Fact]
    public void The_status_row_has_a_pause_button_shaped_like_the_others()
    {
        var page = Web("Pages", "Game.razor");
        var css = Web("Pages", "Game.razor.css");

        Assert.Contains("class=\"icon-button touch-pause\" data-testid=\"touch-pause\"", page);
        Assert.Contains("<PauseIcon Resume=\"Round.IsPaused\" />", page);
        // The three buttons share their rules.
        Assert.Contains(".touch-pause,\n    .sound-state,\n    .touch-fullscreen {", css);
        Assert.Contains(".touch-pause::after,\n    .sound-state::after,\n    .touch-fullscreen::after {", css);
        Assert.Contains(".touch-pause,\n.touch-fullscreen {\n    display: none;", css);
    }

    [Fact]
    public void The_phone_layout_gives_the_controllers_room_to_the_play_area()
    {
        var css = Web("Pages", "Game.razor.css");

        Assert.DoesNotContain("--controller", css);
        Assert.Contains("env(safe-area-inset-bottom, 0px) - var(--status-row)", css);
    }

    [Fact]
    public void Game_over_says_that_a_tap_starts_again()
    {
        var page = Web("Pages", "Game.razor");

        Assert.Contains("<PixelText Text=\"Tryck för ny omgång\" />", page);
        Assert.DoesNotContain("START: ny omgång", page);
    }

    [Fact]
    public void The_module_remembers_the_guide_without_failing()
    {
        var module = Web("wwwroot", "js", "touch.js");

        Assert.Contains("export function guideSeen()", module);
        Assert.Contains("export function rememberGuide()", module);
        Assert.Contains("\"dropzone.gestures-seen\"", module);
        Assert.Equal(2, module.Split("} catch {").Length - 1);
    }

    [Theory]
    [InlineData("Så spelar du")]
    [InlineData("Tryck: rotera")]
    [InlineData("Dra i sidled: flytta")]
    [InlineData("Dra nedåt: snabbare")]
    [InlineData("Spela")]
    public void The_guide_explains_the_gestures(string text)
    {
        Assert.Contains($"<PixelText Text=\"{text}\" />", Web("Components", "GestureGuide.razor"));
    }

    [GeneratedRegex("""<div class="gestures" data-testid="gestures" data-touch-surface""")]
    private static partial Regex Layer();
}

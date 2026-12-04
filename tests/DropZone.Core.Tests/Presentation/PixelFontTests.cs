using DropZone.Core.Presentation;

namespace DropZone.Core.Tests.Presentation;

/// <summary>Contract C21: DropZone's own 5×7 pixel font.</summary>
public class PixelFontTests
{
    /// <summary>Every text the game page draws (contracts/ui.md).</summary>
    public static TheoryData<string> UiStrings =>
    [
        "DropZone",
        "Poäng",
        "Rader",
        "Nivå",
        "Spelet är slut! Slutpoäng: 0123456789",
        "Starta om",
        "Ljud: på",
        "Ljud: av",
        "← → flytta",
        "↑ rotera",
        "↓ snabbare",
        "R starta om",
        "M ljud",
        "Start",
        "© 2026 DUTCH GAME STUDIOS",
        "Paus",
        "Fortsätt",
        "PAUS",
        "Nästa", "BOOM!",
        "Fullskärm",
        "F fullskärm",
        "1. Tryck på Dela",
        "2. Välj Lägg till på",
        "hemskärmen",
        "Öppna sedan spelet",
        "därifrån.",
        "Stäng",
        "P paus",
        "DUTCH GAME",
        "STUDIOS",
        "presents",
        "Tryck för ny omgång",
        "Så spelar du",
        "Tryck: rotera",
        "Dra i sidled: flytta",
        "Dra nedåt: snabbare",
        "Spela",
    ];

    private const string Letters = "ABCDEFGHIJKLMNOPQRSTUVWXYZÅÄÖ0123456789";

    [Theory]
    [MemberData(nameof(UiStrings))]
    public void C21_every_UI_character_is_supported_in_both_cases(string text)
    {
        foreach (var c in text.ToUpperInvariant() + text.ToLowerInvariant())
        {
            Assert.True(PixelFont.Supports(c), $"'{c}' (U+{(int)c:X4}) has no glyph");
        }
    }

    [Fact]
    public void C21_glyph_size_constants()
    {
        Assert.Equal(5, PixelFont.GlyphWidth);
        Assert.Equal(7, PixelFont.GlyphHeight);
        Assert.Equal(1, PixelFont.Spacing);
    }

    [Fact]
    public void C21_each_glyph_stays_inside_5_by_7_and_only_space_is_empty()
    {
        foreach (var c in Letters + " !:.-/←→↑↓©")
        {
            var pixels = PixelFont.Pixels(c.ToString());

            Assert.All(pixels, p =>
            {
                Assert.InRange(p.X, 0, 4);
                Assert.InRange(p.Y, 0, 6);
            });

            if (c == ' ')
            {
                Assert.Empty(pixels);
            }
            else
            {
                Assert.NotEmpty(pixels);
            }
        }
    }

    [Fact]
    public void C21_measure_follows_the_formula()
    {
        Assert.Equal((11, 7), PixelFont.Measure("AB"));
        Assert.Equal((5, 7), PixelFont.Measure("A"));
        Assert.Equal((0, 7), PixelFont.Measure(""));
        Assert.Equal((10 * 5 + 9, 7), PixelFont.Measure("Starta om!"));
    }

    [Fact]
    public void C21_later_glyphs_are_offset_by_width_plus_spacing()
    {
        var one = PixelFont.Pixels("A");
        var two = PixelFont.Pixels("AA");

        var expected = one.Concat(one.Select(p => (p.X + 6, p.Y))).OrderBy(p => p).ToList();
        Assert.Equal(expected, two.OrderBy(p => p).ToList());
    }

    [Fact]
    public void C21_lowercase_and_uppercase_draw_the_same()
    {
        Assert.Equal(PixelFont.Pixels("SPELET ÄR SLUT"), PixelFont.Pixels("spelet är slut"));
        Assert.Equal(PixelFont.Pixels("NIVÅ Ö"), PixelFont.Pixels("nivå ö"));
    }

    [Fact]
    public void C21_unsupported_characters_throw()
    {
        Assert.False(PixelFont.Supports('€'));
        Assert.Throws<ArgumentException>(() => PixelFont.Pixels("10 €"));
        Assert.Throws<ArgumentException>(() => PixelFont.Measure("€"));
    }

    [Fact]
    public void C21_no_two_letters_or_digits_look_the_same()
    {
        var shapes = Letters.ToDictionary(c => c, c => string.Join(";", PixelFont.Pixels(c.ToString()).OrderBy(p => p)));

        var duplicates = shapes.GroupBy(kv => kv.Value).Where(g => g.Count() > 1).Select(g => string.Concat(g.Select(kv => kv.Key)));
        Assert.Empty(duplicates);
    }
}

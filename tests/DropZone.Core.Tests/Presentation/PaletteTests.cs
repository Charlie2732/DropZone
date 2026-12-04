using System.Text.RegularExpressions;

namespace DropZone.Core.Tests.Presentation;

/// <summary>
/// Contract C22 / SC-002: the web page uses only DropZone's 16 palette colors (research.md R11).
/// Reads the stylesheets and SVG files straight from the repository.
/// </summary>
public partial class PaletteTests
{
    /// <summary>The palette from research.md R11, by CSS variable name.</summary>
    private static readonly Dictionary<string, string> Expected = new()
    {
        ["--c-ink"] = "#0d0b1a",
        ["--c-board"] = "#241f3d",
        ["--c-grid"] = "#3b3463",
        ["--c-stone"] = "#6b63a8",
        ["--c-mist"] = "#c9c2e8",
        ["--c-paper"] = "#f7f1e3",
        ["--c-coral"] = "#ff5a4e",
        ["--c-ember"] = "#8f1d2c",
        ["--c-amber"] = "#ffb030",
        ["--c-teal"] = "#3fd6c0",
        ["--c-deep-teal"] = "#1d6b74",
        ["--c-lime"] = "#9be05a",
        ["--c-blue"] = "#4d8cff",
        ["--c-violet"] = "#b07cff",
        ["--c-pink"] = "#ff7ec8",
        ["--c-dusk"] = "#4a2a8a",
    };

    /// <summary>CSS named colors (CSS Color 4). Only <c>transparent</c>, <c>currentColor</c> and <c>inherit</c> are allowed.</summary>
    private static readonly HashSet<string> NamedColors = new(
        """
        aliceblue antiquewhite aqua aquamarine azure beige bisque black blanchedalmond blue blueviolet brown
        burlywood cadetblue chartreuse chocolate coral cornflowerblue cornsilk crimson cyan darkblue darkcyan
        darkgoldenrod darkgray darkgreen darkgrey darkkhaki darkmagenta darkolivegreen darkorange darkorchid darkred
        darksalmon darkseagreen darkslateblue darkslategray darkslategrey darkturquoise darkviolet deeppink
        deepskyblue dimgray dimgrey dodgerblue firebrick floralwhite forestgreen fuchsia gainsboro ghostwhite gold
        goldenrod gray green greenyellow grey honeydew hotpink indianred indigo ivory khaki lavender lavenderblush
        lawngreen lemonchiffon lightblue lightcoral lightcyan lightgoldenrodyellow lightgray lightgreen lightgrey
        lightpink lightsalmon lightseagreen lightskyblue lightslategray lightslategrey lightsteelblue lightyellow
        lime limegreen linen magenta maroon mediumaquamarine mediumblue mediumorchid mediumpurple mediumseagreen
        mediumslateblue mediumspringgreen mediumturquoise mediumvioletred midnightblue mintcream mistyrose moccasin
        navajowhite navy oldlace olive olivedrab orange orangered orchid palegoldenrod palegreen paleturquoise
        palevioletred papayawhip peachpuff peru pink plum powderblue purple rebeccapurple red rosybrown royalblue
        saddlebrown salmon sandybrown seagreen seashell sienna silver skyblue slateblue slategray slategrey snow
        springgreen steelblue tan teal thistle tomato turquoise violet wheat white whitesmoke yellow yellowgreen
        """.Split((char[])[' ', '\r', '\n'], StringSplitOptions.RemoveEmptyEntries),
        StringComparer.OrdinalIgnoreCase);

    private static readonly string[] ColorFunctions = ["rgb(", "rgba(", "hsl(", "hsla(", "hwb(", "lab(", "lch(", "oklab(", "oklch(", "color(", "color-mix("];

    [Fact]
    public void C22_palette_css_defines_exactly_the_16_research_colors()
    {
        var css = File.ReadAllText(PalettePath);
        var defined = PaletteVariable().Matches(css).ToDictionary(m => m.Groups[1].Value, m => m.Groups[2].Value.ToLowerInvariant());

        Assert.True(defined.Count <= 16, $"{defined.Count} palette colors; at most 16 are allowed");
        Assert.Equal(Expected.OrderBy(kv => kv.Key), defined.OrderBy(kv => kv.Key));
        Assert.Equal(defined.Count, defined.Values.Distinct().Count());
    }

    [Fact]
    public void C22_no_stylesheet_or_svg_uses_a_color_outside_the_palette()
    {
        var palette = Expected.Values.ToHashSet();
        var problems = new List<string>();

        foreach (var file in CheckedFiles())
        {
            var text = StripComments(File.ReadAllText(file), file);
            var name = Path.GetRelativePath(RepoPaths.Root, file);

            foreach (Match hex in HexColor().Matches(text))
            {
                if (!palette.Contains(Normalize(hex.Value)))
                {
                    problems.Add($"{name}: {hex.Value}");
                }
            }

            foreach (var function in ColorFunctions)
            {
                if (text.Contains(function, StringComparison.OrdinalIgnoreCase))
                {
                    problems.Add($"{name}: {function}…)");
                }
            }

            foreach (var value in ColorValues(text, file))
            {
                foreach (Match word in Word().Matches(value))
                {
                    if (NamedColors.Contains(word.Value))
                    {
                        problems.Add($"{name}: named color '{word.Value}'");
                    }
                }
            }
        }

        Assert.True(problems.Count == 0, "Colors outside the palette:\n" + string.Join("\n", problems));
    }

    [Fact]
    public void C22_the_checked_file_set_is_not_empty()
    {
        var files = CheckedFiles().Select(f => Path.GetFileName(f)).ToList();

        Assert.Contains("app.css", files);
        Assert.Contains("Game.razor.css", files);
        Assert.Contains("frame.svg", files);
    }

    private static string PalettePath => RepoPaths.Combine("src", "DropZone.Web", "wwwroot", "css", "palette.css");

    private static IEnumerable<string> CheckedFiles()
    {
        var web = RepoPaths.Combine("src", "DropZone.Web");
        var files = Directory.EnumerateFiles(Path.Combine(web, "wwwroot", "css"), "*.css")
            .Where(f => !string.Equals(Path.GetFullPath(f), Path.GetFullPath(PalettePath), StringComparison.OrdinalIgnoreCase))
            .Concat(Directory.EnumerateFiles(Path.Combine(web, "Pages"), "*.razor.css"))
            .Concat(Directory.EnumerateFiles(Path.Combine(web, "wwwroot", "img"), "*.svg"));

        var components = Path.Combine(web, "Components");
        if (Directory.Exists(components))
        {
            files = files.Concat(Directory.EnumerateFiles(components, "*.razor.css"));
        }

        return files.ToList();
    }

    /// <summary>Lowercase #rrggbb; #rgb is expanded; alpha is kept unless fully opaque.</summary>
    private static string Normalize(string hex)
    {
        var digits = hex[1..].ToLowerInvariant();
        if (digits.Length is 3 or 4)
        {
            digits = string.Concat(digits.Select(d => $"{d}{d}"));
        }

        if (digits.Length == 8 && digits.EndsWith("ff", StringComparison.Ordinal))
        {
            digits = digits[..6];
        }

        return "#" + digits;
    }

    private static string StripComments(string text, string file) =>
        file.EndsWith(".svg", StringComparison.OrdinalIgnoreCase)
            ? XmlComment().Replace(text, " ")
            : CssComment().Replace(text, " ");

    /// <summary>Declaration values in CSS, or color attribute values in SVG (url(...) removed).</summary>
    private static IEnumerable<string> ColorValues(string text, string file)
    {
        var values = file.EndsWith(".svg", StringComparison.OrdinalIgnoreCase)
            ? SvgColorAttribute().Matches(text).Select(m => m.Groups[1].Value)
            : CssDeclaration().Matches(text).Select(m => m.Groups[2].Value);

        return values.Select(v => Url().Replace(v, " "));
    }

    [GeneratedRegex(@"(--c-[a-z-]+)\s*:\s*(#[0-9a-fA-F]{6})\s*;")]
    private static partial Regex PaletteVariable();

    [GeneratedRegex(@"(?<![\w&-])#(?:[0-9a-fA-F]{8}|[0-9a-fA-F]{6}|[0-9a-fA-F]{4}|[0-9a-fA-F]{3})(?![\w-])")]
    private static partial Regex HexColor();

    [GeneratedRegex(@"[A-Za-z][A-Za-z-]*")]
    private static partial Regex Word();

    [GeneratedRegex(@"/\*.*?\*/", RegexOptions.Singleline)]
    private static partial Regex CssComment();

    [GeneratedRegex(@"<!--.*?-->", RegexOptions.Singleline)]
    private static partial Regex XmlComment();

    [GeneratedRegex(@"([\w-]+)\s*:\s*([^;{}]+);")]
    private static partial Regex CssDeclaration();

    [GeneratedRegex(@"(?:fill|stroke|stop-color|flood-color|lighting-color|color|style)\s*=\s*""([^""]*)""")]
    private static partial Regex SvgColorAttribute();

    [GeneratedRegex(@"url\([^)]*\)")]
    private static partial Regex Url();
}

namespace DropZone.Core.Presentation;

/// <summary>
/// DropZone's own 5×7 pixel font (research.md R9, data-model.md PixelFont). Every glyph below was drawn
/// for DropZone; none is copied from an existing font. Text is drawn in capitals.
/// </summary>
public static class PixelFont
{
    public const int GlyphWidth = 5;
    public const int GlyphHeight = 7;
    public const int Spacing = 1;

    private static readonly Dictionary<char, (int X, int Y)[]> Glyphs = Build(new Dictionary<char, string>
    {
        ['A'] = ".###. #...# #...# ##### #...# #...# #...#",
        ['B'] = "####. #...# #...# ####. #...# #...# ####.",
        ['C'] = ".###. #...# #.... #.... #.... #...# .###.",
        ['D'] = "###.. #..#. #...# #...# #...# #..#. ###..",
        ['E'] = "##### #.... #.... ####. #.... #.... #####",
        ['F'] = "##### #.... #.... ####. #.... #.... #....",
        ['G'] = ".###. #...# #.... #.### #...# #...# .####",
        ['H'] = "#...# #...# #...# ##### #...# #...# #...#",
        ['I'] = ".###. ..#.. ..#.. ..#.. ..#.. ..#.. .###.",
        ['J'] = "..### ...#. ...#. ...#. ...#. #..#. .##..",
        ['K'] = "#...# #..#. #.#.. ##... #.#.. #..#. #...#",
        ['L'] = "#.... #.... #.... #.... #.... #.... #####",
        ['M'] = "#...# ##.## #.#.# #.#.# #...# #...# #...#",
        ['N'] = "#...# #...# ##..# #.#.# #..## #...# #...#",
        ['O'] = ".###. #...# #...# #...# #...# #...# .###.",
        ['P'] = "####. #...# #...# ####. #.... #.... #....",
        ['Q'] = ".###. #...# #...# #...# #.#.# #..#. .##.#",
        ['R'] = "####. #...# #...# ####. #.#.. #..#. #...#",
        ['S'] = ".#### #.... #.... .###. ....# ....# ####.",
        ['T'] = "##### ..#.. ..#.. ..#.. ..#.. ..#.. ..#..",
        ['U'] = "#...# #...# #...# #...# #...# #...# .###.",
        ['V'] = "#...# #...# #...# #...# #...# .#.#. ..#..",
        ['W'] = "#...# #...# #...# #.#.# #.#.# #.#.# .#.#.",
        ['X'] = "#...# #...# .#.#. ..#.. .#.#. #...# #...#",
        ['Y'] = "#...# #...# .#.#. ..#.. ..#.. ..#.. ..#..",
        ['Z'] = "##### ....# ...#. ..#.. .#... #.... #####",
        ['Å'] = "..#.. .#.#. ..#.. .###. #...# ##### #...#",
        ['Ä'] = ".#.#. ..... .###. #...# ##### #...# #...#",
        ['Ö'] = ".#.#. ..... .###. #...# #...# #...# .###.",
        ['0'] = ".###. #...# #..## #.#.# ##..# #...# .###.",
        ['1'] = "..#.. .##.. ..#.. ..#.. ..#.. ..#.. .###.",
        ['2'] = ".###. #...# ....# ...#. ..#.. .#... #####",
        ['3'] = "####. ....# ....# .###. ....# ....# ####.",
        ['4'] = "...#. ..##. .#.#. #..#. ##### ...#. ...#.",
        ['5'] = "##### #.... ####. ....# ....# #...# .###.",
        ['6'] = "..##. .#... #.... ####. #...# #...# .###.",
        ['7'] = "##### ....# ...#. ..#.. .#... .#... .#...",
        ['8'] = ".###. #...# #...# .###. #...# #...# .###.",
        ['9'] = ".###. #...# #...# .#### ....# ...#. .##..",
        [' '] = "..... ..... ..... ..... ..... ..... .....",
        ['!'] = "..#.. ..#.. ..#.. ..#.. ..#.. ..... ..#..",
        [':'] = "..... ..#.. ..#.. ..... ..#.. ..#.. .....",
        ['.'] = "..... ..... ..... ..... ..... ..... ..#..",
        ['-'] = "..... ..... ..... .###. ..... ..... .....",
        ['/'] = "....# ....# ...#. ..#.. .#... #.... #....",
        ['←'] = "..... ..#.. .#... ##### .#... ..#.. .....",
        ['→'] = "..... ..#.. ...#. ##### ...#. ..#.. .....",
        ['↑'] = "..#.. .###. #.#.# ..#.. ..#.. ..#.. ..#..",
        ['↓'] = "..#.. ..#.. ..#.. ..#.. #.#.# .###. ..#..",
        ['©'] = ".###. #...# #.##. #.#.. #.##. #...# .###.",
    });

    /// <summary>True if <paramref name="c"/> (in either case) has a glyph.</summary>
    public static bool Supports(char c) => Glyphs.ContainsKey(Normalize(c));

    /// <summary>Width = n × 5 + (n − 1) × 1 font pixels; height is always 7.</summary>
    public static (int Width, int Height) Measure(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        EnsureSupported(text);
        return (text.Length == 0 ? 0 : (text.Length * GlyphWidth) + ((text.Length - 1) * Spacing), GlyphHeight);
    }

    /// <summary>The lit pixels of the whole string, left to right.</summary>
    /// <exception cref="ArgumentException">A character has no glyph.</exception>
    public static IReadOnlyList<(int X, int Y)> Pixels(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        EnsureSupported(text);

        var pixels = new List<(int X, int Y)>();
        for (var i = 0; i < text.Length; i++)
        {
            var offset = i * (GlyphWidth + Spacing);
            foreach (var (x, y) in Glyphs[Normalize(text[i])])
            {
                pixels.Add((x + offset, y));
            }
        }

        return pixels;
    }

    private static void EnsureSupported(string text)
    {
        foreach (var c in text)
        {
            if (!Supports(c))
            {
                throw new ArgumentException($"The pixel font has no glyph for '{c}' (U+{(int)c:X4}).", nameof(text));
            }
        }
    }

    private static char Normalize(char c) => c switch
    {
        'å' => 'Å',
        'ä' => 'Ä',
        'ö' => 'Ö',
        _ => char.ToUpperInvariant(c),
    };

    private static Dictionary<char, (int X, int Y)[]> Build(Dictionary<char, string> rows)
    {
        var glyphs = new Dictionary<char, (int X, int Y)[]>();
        foreach (var (c, pattern) in rows)
        {
            var lines = pattern.Split(' ');
            if (lines.Length != GlyphHeight || lines.Any(l => l.Length != GlyphWidth))
            {
                throw new InvalidOperationException($"Glyph '{c}' is not {GlyphWidth}×{GlyphHeight}.");
            }

            glyphs[c] = [.. from y in Enumerable.Range(0, GlyphHeight)
                            from x in Enumerable.Range(0, GlyphWidth)
                            where lines[y][x] == '#'
                            select (x, y)];
        }

        return glyphs;
    }
}

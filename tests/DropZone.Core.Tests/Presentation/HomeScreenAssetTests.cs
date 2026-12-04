using System.Buffers.Binary;
using System.IO.Compression;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace DropZone.Core.Tests.Presentation;

/// <summary>
/// Contract C54 (feature 008): what the iPhone needs to put DropZone on the home screen. Reads the files
/// straight from the repository.
/// </summary>
public partial class HomeScreenAssetTests
{
    private const string Ink = "#0d0b1a";

    private static string Web(params string[] parts) => RepoPaths.Combine(["src", "DropZone.Web", "wwwroot", .. parts]);

    private static HashSet<string> Palette() =>
        HexColor().Matches(File.ReadAllText(Web("css", "palette.css"))).Select(m => m.Value.ToLowerInvariant()).ToHashSet();

    [Fact]
    public void C54_the_manifest_names_the_game_and_opens_it_without_browser_bars()
    {
        using var manifest = JsonDocument.Parse(File.ReadAllText(Web("manifest.webmanifest")));
        var root = manifest.RootElement;
        string Text(string name) => root.GetProperty(name).GetString()!;

        Assert.Equal("DropZone", Text("name"));
        Assert.Equal("DropZone", Text("short_name"));
        Assert.Equal("standalone", Text("display"));
        Assert.Equal(Ink, Text("theme_color"));
        Assert.Equal(Ink, Text("background_color"));

        // GitHub Pages serves the game under a sub path, so every address is relative.
        Assert.Equal(".", Text("start_url"));
        Assert.Equal(".", Text("scope"));

        var icons = root.GetProperty("icons").EnumerateArray()
            .ToDictionary(i => i.GetProperty("sizes").GetString()!, i => i.GetProperty("src").GetString()!);
        Assert.Equal("img/icon-192.png", icons["192x192"]);
        Assert.Equal("img/icon-512.png", icons["512x512"]);
    }

    [Theory]
    [InlineData(180)]
    [InlineData(192)]
    [InlineData(512)]
    public void C54_each_icon_has_its_size_is_opaque_and_uses_only_the_palette(int size)
    {
        var (width, height, pixels) = ReadPng(Web("img", $"icon-{size}.png"));
        var palette = Palette();

        Assert.Equal((size, size), (width, height));
        Assert.All(pixels, p => Assert.Equal(255, p.A));

        var colors = pixels.Select(p => $"#{p.R:x2}{p.G:x2}{p.B:x2}").Distinct().ToList();
        Assert.DoesNotContain(colors, c => !palette.Contains(c));
        Assert.True(colors.Count >= 4, "a drawing, not a blank square");
    }

    [Theory]
    [InlineData("<link rel=\"manifest\" href=\"manifest.webmanifest\"")]
    [InlineData("<link rel=\"apple-touch-icon\" href=\"img/icon-180.png\"")]
    [InlineData("<meta name=\"apple-mobile-web-app-capable\" content=\"yes\"")]
    [InlineData("<meta name=\"mobile-web-app-capable\" content=\"yes\"")]
    [InlineData("<meta name=\"apple-mobile-web-app-title\" content=\"DropZone\"")]
    [InlineData("<meta name=\"apple-mobile-web-app-status-bar-style\" content=\"black\"")]
    [InlineData("<meta name=\"theme-color\" content=\"#0d0b1a\"")]
    public void C54_index_html_has_the_home_screen_tags(string tag)
    {
        Assert.Contains(tag, File.ReadAllText(Web("index.html")));
    }

    private readonly record struct Pixel(byte R, byte G, byte B, byte A);

    /// <summary>Reads an 8-bit RGB or RGBA PNG without interlacing, which is what a browser screenshot is.</summary>
    private static (int Width, int Height, List<Pixel> Pixels) ReadPng(string path)
    {
        var file = File.ReadAllBytes(path);
        Assert.Equal([0x89, (byte)'P', (byte)'N', (byte)'G', 0x0D, 0x0A, 0x1A, 0x0A], file[..8]);

        int width = 0, height = 0, channels = 0;
        using var compressed = new MemoryStream();
        for (var at = 8; at < file.Length;)
        {
            var length = BinaryPrimitives.ReadInt32BigEndian(file.AsSpan(at));
            var type = System.Text.Encoding.ASCII.GetString(file, at + 4, 4);
            var data = file.AsSpan(at + 8, length);
            if (type == "IHDR")
            {
                width = BinaryPrimitives.ReadInt32BigEndian(data);
                height = BinaryPrimitives.ReadInt32BigEndian(data[4..]);
                Assert.Equal(8, data[8]);
                Assert.Contains(data[9], new byte[] { 2, 6 });
                channels = data[9] == 6 ? 4 : 3;
                Assert.Equal(0, data[12]);
            }
            else if (type == "IDAT")
            {
                compressed.Write(data);
            }

            at += length + 12;
        }

        compressed.Position = 0;
        using var inflated = new MemoryStream();
        using (var zlib = new ZLibStream(compressed, CompressionMode.Decompress))
        {
            zlib.CopyTo(inflated);
        }

        var raw = inflated.ToArray();
        var stride = width * channels;
        var previous = new byte[stride];
        var pixels = new List<Pixel>(width * height);
        for (var y = 0; y < height; y++)
        {
            var filter = raw[y * (stride + 1)];
            var line = raw.AsSpan(y * (stride + 1) + 1, stride).ToArray();
            for (var i = 0; i < stride; i++)
            {
                int left = i >= channels ? line[i - channels] : 0;
                int up = previous[i];
                int upLeft = i >= channels ? previous[i - channels] : 0;
                line[i] += filter switch
                {
                    0 => 0,
                    1 => (byte)left,
                    2 => (byte)up,
                    3 => (byte)((left + up) / 2),
                    4 => (byte)Paeth(left, up, upLeft),
                    _ => throw new InvalidDataException($"PNG filter {filter}"),
                };
            }

            for (var i = 0; i < stride; i += channels)
            {
                pixels.Add(new Pixel(line[i], line[i + 1], line[i + 2], channels == 4 ? line[i + 3] : (byte)255));
            }

            previous = line;
        }

        return (width, height, pixels);
    }

    private static int Paeth(int left, int up, int upLeft)
    {
        var estimate = left + up - upLeft;
        int toLeft = Math.Abs(estimate - left), toUp = Math.Abs(estimate - up), toUpLeft = Math.Abs(estimate - upLeft);
        return toLeft <= toUp && toLeft <= toUpLeft ? left : toUp <= toUpLeft ? up : upLeft;
    }

    [GeneratedRegex("#[0-9a-fA-F]{6}")]
    private static partial Regex HexColor();
}

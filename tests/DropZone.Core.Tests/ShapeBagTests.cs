using DropZone.Core;

namespace DropZone.Core.Tests;

/// <summary>Feature 007, user story 2: shapes dealt in shuffled rounds of seven (C39).</summary>
public class ShapeBagTests
{
    private static List<ShapeKind> Draw(ShapeBag bag, int count) =>
        [.. Enumerable.Range(0, count).Select(_ => bag.Draw())];

    [Fact]
    public void C39_every_round_holds_each_shape_once()
    {
        var draws = Draw(new ShapeBag(new Random(1)), 7 * 1001);

        Assert.All(draws.Chunk(7), round => Assert.Equal(Shapes.All, round.Order()));
    }

    [Fact]
    public void C39_a_shape_never_comes_three_times_in_a_row_or_stays_away_long()
    {
        var draws = Draw(new ShapeBag(new Random(2)), 20_000);

        for (var i = 2; i < draws.Count; i++)
        {
            Assert.False(draws[i] == draws[i - 1] && draws[i] == draws[i - 2], $"three in a row at {i}");
        }

        foreach (var kind in Shapes.All)
        {
            var at = draws.Select((d, i) => (d, i)).Where(x => x.d == kind).Select(x => x.i).ToList();
            Assert.All(at.Zip(at.Skip(1)), pair => Assert.True(pair.Second - pair.First - 1 <= 12));
        }
    }

    [Fact]
    public void C39_every_shape_can_come_at_every_place_in_a_round()
    {
        var seen = new HashSet<(int Place, ShapeKind Kind)>();
        for (var seed = 0; seed < 500; seed++)
        {
            var round = Draw(new ShapeBag(new Random(seed)), 7);
            seen.UnionWith(round.Select((kind, place) => (place, kind)));
        }

        Assert.Equal(49, seen.Count);
    }

    [Fact]
    public void C39_the_same_seed_gives_the_same_draws()
    {
        Assert.Equal(Draw(new ShapeBag(new Random(3)), 50), Draw(new ShapeBag(new Random(3)), 50));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(4)]
    [InlineData(7)]
    public void C39_reset_starts_a_full_round(int drawnFirst)
    {
        var bag = new ShapeBag(new Random(4));
        Draw(bag, drawnFirst);

        bag.Reset();

        Assert.Equal(Shapes.All, Draw(bag, 7).Order());
    }
}

using DropZone.Core;
using DropZone.Core.Presentation;
using static DropZone.Core.Tests.GameTestHelpers;

namespace DropZone.Core.Tests.Presentation;

/// <summary>Feature 007: what a row clear shows at each moment (C46, C47).</summary>
public class RowClearAnimationTests
{
    private static RowClear Rows(params int[] rows) =>
        new(rows, [.. from row in rows
                      from col in Enumerable.Range(0, 11)
                      select new ClearedCell(new GridPosition(col, row), (ShapeKind)(col % 7))]);

    private static ActiveClear At(double ms, int rows = 1, int flashes = 2) =>
        new(1, Rows([.. Enumerable.Range(21 - rows, rows)]), Ms(ms), flashes);

    [Theory]
    [InlineData(0, true, true)]
    [InlineData(50, true, true)]
    [InlineData(100, false, false)]
    [InlineData(150, false, false)]
    [InlineData(200, true, false)]
    [InlineData(250, true, false)]
    [InlineData(300, false, false)]
    [InlineData(850, false, false)]
    public void C46_the_rows_are_lit_in_the_flashes_they_were_given(double ms, bool withTwo, bool withOne)
    {
        Assert.Equal(withTwo, RowClearAnimation.IsLit(At(ms, flashes: 2)));
        Assert.Equal(withOne, RowClearAnimation.IsLit(At(ms, flashes: 1)));
        Assert.False(RowClearAnimation.IsLit(At(ms, flashes: 0)));
    }

    [Theory]
    [InlineData(0, 1.0)]
    [InlineData(150, 0.5)]
    [InlineData(300, 0.0)]
    [InlineData(600, 0.0)]
    public void C46_for_reduced_motion_the_rows_fade_during_the_stop(double ms, double opacity)
    {
        Assert.Equal(opacity, RowClearAnimation.RowOpacity(At(ms)), 3);
    }

    [Fact]
    public void C46_the_burst_starts_when_the_stop_ends()
    {
        Assert.Null(RowClearAnimation.BurstSeconds(At(250)));
        Assert.Equal(0.0, RowClearAnimation.BurstSeconds(At(300))!.Value, 3);
        Assert.Equal(0.55, RowClearAnimation.BurstSeconds(At(850))!.Value, 3);
    }

    [Fact]
    public void C46_particles_stay_clear_then_fade_out()
    {
        Assert.Equal(1.0, RowClearAnimation.ParticleOpacity(At(300)), 3);
        Assert.Equal(1.0, RowClearAnimation.ParticleOpacity(At(500)), 3);
        Assert.Equal(0.5, RowClearAnimation.ParticleOpacity(At(700)), 3);
        Assert.Equal(0.0, RowClearAnimation.ParticleOpacity(At(900)), 3);

        var all = Enumerable.Range(6, 13).Select(i => RowClearAnimation.ParticleOpacity(At(i * 50))).ToList();
        Assert.Equal(all.OrderByDescending(o => o), all);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public void C48_fewer_than_four_rows_neither_shake_nor_boom(int rows)
    {
        for (var ms = 0; ms < 900; ms += 50)
        {
            Assert.Equal(0, RowClearAnimation.ShakeOffset(At(ms, rows)));
            Assert.False(RowClearAnimation.ShowsBoom(At(ms, rows)));
        }
    }

    [Theory]
    [InlineData(250, 0)]
    [InlineData(300, 0.5)]
    [InlineData(350, -0.4)]
    [InlineData(400, 0.3)]
    [InlineData(450, -0.2)]
    [InlineData(500, 0.15)]
    [InlineData(550, -0.1)]
    [InlineData(600, 0)]
    [InlineData(850, 0)]
    public void C48_four_rows_shake_to_and_fro_and_settle(double ms, double offset)
    {
        Assert.Equal(offset, RowClearAnimation.ShakeOffset(At(ms, 4)), 3);
    }

    [Theory]
    [InlineData(0, false)]
    [InlineData(250, false)]
    [InlineData(300, true)]
    [InlineData(600, true)]
    [InlineData(850, true)]
    public void C48_boom_shows_for_four_rows_from_the_burst_to_the_end(double ms, bool shown)
    {
        Assert.Equal(shown, RowClearAnimation.ShowsBoom(At(ms, 4)));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(4)]
    public void C47_four_particles_per_block_in_its_color_starting_inside_it(int rows)
    {
        var clear = At(0, rows).Clear;

        var particles = RowClearAnimation.Particles(clear);

        Assert.Equal(clear.Cells.Count * 4, particles.Count);
        foreach (var cell in clear.Cells)
        {
            var own = particles.Where(p =>
                p.X >= cell.Position.Column && p.X < cell.Position.Column + 1 &&
                p.Y >= cell.Position.Row && p.Y < cell.Position.Row + 1).ToList();
            Assert.Equal(4, own.Count);
            Assert.All(own, p => Assert.Equal(cell.Shape, p.Shape));
        }
    }

    [Fact]
    public void C47_speeds_are_within_limits_varied_and_repeatable()
    {
        var clear = At(0, 4).Clear;

        var particles = RowClearAnimation.Particles(clear);

        Assert.All(particles, p =>
        {
            Assert.InRange(p.VelocityX, -8, 8);
            Assert.InRange(p.VelocityY, -10, 2);
        });
        Assert.True(particles.Select(p => (p.VelocityX, p.VelocityY)).Distinct().Count() > particles.Count / 2);
        Assert.Contains(particles, p => p.VelocityX < 0);
        Assert.Contains(particles, p => p.VelocityX > 0);
        Assert.True(particles.Count(p => p.VelocityY < 0) > particles.Count * 3 / 4);
        Assert.Equal(particles, RowClearAnimation.Particles(clear));
    }
}

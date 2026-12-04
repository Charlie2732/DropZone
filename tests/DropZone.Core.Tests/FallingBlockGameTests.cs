using DropZone.Core;

namespace DropZone.Core.Tests;

public class FallingBlockGameTests
{
    private static readonly TimeSpan Step = TimeSpan.FromMilliseconds(500);

    private static TimeSpan Ms(double ms) => TimeSpan.FromMilliseconds(ms);

    // ---- Construction / defaults -------------------------------------------------

    [Fact]
    public void Defaults_are_7x11_area_and_500ms_interval()
    {
        var game = new FallingBlockGame();

        Assert.Equal(7, game.PlayArea.Columns);
        Assert.Equal(11, game.PlayArea.Rows);
        Assert.Equal(Step, game.StepInterval);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Non_positive_step_interval_throws(double ms)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new FallingBlockGame(stepInterval: Ms(ms)));
    }

    // ---- C1: spawn ---------------------------------------------------------------

    [Fact]
    public void C1_spawns_in_top_row_center_column_falling()
    {
        var game = new FallingBlockGame();

        Assert.Equal(new GridPosition(3, 0), game.BlockPosition);
        Assert.Equal(BlockState.Falling, game.BlockState);
        Assert.False(game.IsLanded);
    }

    [Fact]
    public void C1_spawn_uses_center_of_custom_area()
    {
        var game = new FallingBlockGame(new PlayArea(5, 4));

        Assert.Equal(new GridPosition(2, 0), game.BlockPosition);
    }

    // ---- C2: stepping --------------------------------------------------------------

    [Fact]
    public void C2_less_than_one_interval_does_not_move()
    {
        var game = new FallingBlockGame();

        var changed = game.Advance(Ms(499));

        Assert.False(changed);
        Assert.Equal(new GridPosition(3, 0), game.BlockPosition);
    }

    [Fact]
    public void C2_one_interval_moves_down_one_row()
    {
        var game = new FallingBlockGame();

        var changed = game.Advance(Step);

        Assert.True(changed);
        Assert.Equal(new GridPosition(3, 1), game.BlockPosition);
    }

    [Fact]
    public void C2_remainder_is_carried_to_next_advance()
    {
        var game = new FallingBlockGame();

        game.Advance(Ms(300));
        game.Advance(Ms(300)); // total 600 -> 1 step, 100 carried
        Assert.Equal(1, game.BlockPosition.Row);

        game.Advance(Ms(399)); // total carried 499 -> no step
        Assert.Equal(1, game.BlockPosition.Row);

        game.Advance(Ms(1)); // 500 -> step
        Assert.Equal(2, game.BlockPosition.Row);
    }

    [Fact]
    public void C2_multiple_intervals_in_one_call_move_multiple_rows_and_never_sideways()
    {
        var game = new FallingBlockGame();

        game.Advance(Ms(1750));

        Assert.Equal(new GridPosition(3, 3), game.BlockPosition);
    }

    [Fact]
    public void C2_zero_elapsed_changes_nothing()
    {
        var game = new FallingBlockGame();

        Assert.False(game.Advance(TimeSpan.Zero));
        Assert.Equal(new GridPosition(3, 0), game.BlockPosition);
    }

    [Fact]
    public void Negative_elapsed_throws()
    {
        var game = new FallingBlockGame();

        Assert.Throws<ArgumentOutOfRangeException>(() => game.Advance(Ms(-1)));
    }

    [Fact]
    public void C2_row_never_decreases_and_column_never_changes()
    {
        var game = new FallingBlockGame();
        var previousRow = game.BlockPosition.Row;

        for (var i = 0; i < 200; i++)
        {
            game.Advance(Ms(37));
            Assert.Equal(3, game.BlockPosition.Column);
            Assert.True(game.BlockPosition.Row >= previousRow);
            Assert.True(game.BlockPosition.Row - previousRow <= 1);
            previousRow = game.BlockPosition.Row;
        }
    }

    // ---- C3: bounds ----------------------------------------------------------------

    [Fact]
    public void C3_row_never_exceeds_bottom_row_even_with_huge_elapsed()
    {
        var game = new FallingBlockGame();

        game.Advance(TimeSpan.FromHours(1));

        Assert.Equal(new GridPosition(3, 10), game.BlockPosition);
    }

    // ---- C4: landing -----------------------------------------------------------------

    [Fact]
    public void C4_reaching_bottom_row_is_still_falling()
    {
        var game = new FallingBlockGame();

        game.Advance(Step * 10);

        Assert.Equal(10, game.BlockPosition.Row);
        Assert.Equal(BlockState.Falling, game.BlockState);
    }

    [Fact]
    public void C4_next_step_from_bottom_row_lands_without_moving()
    {
        var game = new FallingBlockGame();
        game.Advance(Step * 10);

        var changed = game.Advance(Step);

        Assert.True(changed);
        Assert.Equal(new GridPosition(3, 10), game.BlockPosition);
        Assert.Equal(BlockState.Landed, game.BlockState);
        Assert.True(game.IsLanded);
    }

    [Fact]
    public void C4_advance_after_landing_returns_false_and_changes_nothing()
    {
        var game = new FallingBlockGame();
        game.Advance(Step * 11);

        var changed = game.Advance(TimeSpan.FromMinutes(5));

        Assert.False(changed);
        Assert.Equal(new GridPosition(3, 10), game.BlockPosition);
        Assert.Equal(BlockState.Landed, game.BlockState);
    }

    // ---- C5: determinism -------------------------------------------------------------

    public static TheoryData<double[]> SplitsOf5500Ms => new()
    {
        new[] { 5500.0 },
        Enumerable.Repeat(50.0, 110).ToArray(),
        new[] { 1.0, 999.0, 16.7, 33.3, 250.0, 700.0, 0.0, 1500.0, 2000.0 },
    };

    [Theory]
    [MemberData(nameof(SplitsOf5500Ms))]
    public void C5_same_total_time_gives_same_result_regardless_of_split(double[] splits)
    {
        var game = new FallingBlockGame();

        foreach (var ms in splits)
        {
            game.Advance(Ms(ms));
        }

        Assert.Equal(new GridPosition(3, 10), game.BlockPosition);
        Assert.Equal(BlockState.Landed, game.BlockState);
    }

    [Fact]
    public void C5_intermediate_positions_match_between_fine_and_coarse_steps()
    {
        var fine = new FallingBlockGame();
        var coarse = new FallingBlockGame();

        for (var t = 1; t <= 120; t++)
        {
            fine.Advance(Ms(50));
            if (t % 10 == 0)
            {
                coarse.Advance(Ms(500));
                Assert.Equal(coarse.BlockPosition, fine.BlockPosition);
                Assert.Equal(coarse.BlockState, fine.BlockState);
            }
        }
    }

    // ---- C6: timing --------------------------------------------------------------------

    [Fact]
    public void C6_reaches_bottom_row_at_exactly_5_seconds()
    {
        var game = new FallingBlockGame();

        game.Advance(Ms(4999));
        Assert.Equal(9, game.BlockPosition.Row);

        game.Advance(Ms(1));
        Assert.Equal(10, game.BlockPosition.Row);
        Assert.False(game.IsLanded);
    }

    [Fact]
    public void C6_lands_at_exactly_5_5_seconds()
    {
        var game = new FallingBlockGame();

        game.Advance(Ms(5499));
        Assert.False(game.IsLanded);

        game.Advance(Ms(1));
        Assert.True(game.IsLanded);
    }

    // ---- Restart -----------------------------------------------------------------------

    [Fact]
    public void Restart_mid_fall_returns_to_spawn_and_resets_accumulated_time()
    {
        var game = new FallingBlockGame();
        game.Advance(Ms(1400)); // row 2, 400 carried

        game.Restart();

        Assert.Equal(new GridPosition(3, 0), game.BlockPosition);
        Assert.Equal(BlockState.Falling, game.BlockState);

        game.Advance(Ms(499)); // would step if the 400 ms had been kept
        Assert.Equal(0, game.BlockPosition.Row);
    }

    [Fact]
    public void Restart_after_landing_falls_again_exactly_as_before()
    {
        var game = new FallingBlockGame();
        game.Advance(Ms(5600));
        Assert.True(game.IsLanded);

        game.Restart();

        Assert.Equal(new GridPosition(3, 0), game.BlockPosition);
        Assert.False(game.IsLanded);

        game.Advance(Ms(5000));
        Assert.Equal(10, game.BlockPosition.Row);
        Assert.False(game.IsLanded);
        game.Advance(Ms(500));
        Assert.True(game.IsLanded);
    }
}

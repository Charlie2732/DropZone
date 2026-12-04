using DropZone.Core;
using static DropZone.Core.Tests.GameTestHelpers;

namespace DropZone.Core.Tests;

/// <summary>User story 1: spawn, fall, move, hold, rotate, soft drop (C1–C6, C10).</summary>
public class FallingBlockGameTests
{
    // ---- C1 spawn ----------------------------------------------------------------------

    [Fact]
    public void Defaults_are_11x21_level_1_and_500ms()
    {
        var game = new FallingBlockGame();

        Assert.Equal(11, game.PlayArea.Columns);
        Assert.Equal(21, game.PlayArea.Rows);
        Assert.Equal(GameStatus.Running, game.Status);
        Assert.False(game.IsGameOver);
        Assert.NotNull(game.Current);
        Assert.Equal(1, game.Level);
        Assert.Equal(0, game.Score);
        Assert.Equal(0, game.ClearedRows);
        Assert.Equal(Ms(500), game.StepInterval);
        Assert.False(game.IsSoftDropping);
        Assert.Null(game.HeldDirection);
    }

    [Theory]
    [MemberData(nameof(ShapesTests.AllKinds), MemberType = typeof(ShapesTests))]
    public void C1_spawns_centered_in_rotation_zero_with_top_cells_in_row_zero(ShapeKind kind)
    {
        var game = NewGame(kind);

        var expectedColumn = (11 - Shapes.BoxSize(kind)) / 2;
        Assert.Equal(new FallingPiece(kind, 0, new GridPosition(expectedColumn, 0)), game.Current);
        Assert.Equal(0, game.Current!.Value.Cells.Min(c => c.Row));
    }

    [Fact]
    public void C1_tee_spawns_around_the_center_column()
    {
        var game = NewGame(ShapeKind.Tee);

        Assert.Equal(
            new[] { new GridPosition(4, 0), new GridPosition(5, 0), new GridPosition(6, 0), new GridPosition(5, 1) }.ToHashSet(),
            game.Current!.Value.Cells.ToHashSet());
    }

    // ---- C6 fall -----------------------------------------------------------------------

    [Fact]
    public void C6_less_than_one_interval_does_not_move()
    {
        var game = NewGame();
        var start = game.Current;

        Assert.False(game.Advance(Ms(499)));
        Assert.Equal(start, game.Current);
    }

    [Fact]
    public void C6_one_interval_moves_down_exactly_one_row()
    {
        var game = NewGame();
        var start = game.Current!.Value;

        Assert.True(game.Advance(Ms(500)));
        Assert.Equal(start.Moved(0, 1), game.Current);
    }

    [Fact]
    public void C6_remainder_is_carried_to_the_next_advance()
    {
        var game = NewGame();
        var start = game.Current!.Value;

        game.Advance(Ms(300));
        game.Advance(Ms(300));
        Assert.Equal(start.Moved(0, 1), game.Current);

        game.Advance(Ms(399));
        Assert.Equal(start.Moved(0, 1), game.Current);
        game.Advance(Ms(1));
        Assert.Equal(start.Moved(0, 2), game.Current);
    }

    [Fact]
    public void C6_falling_never_moves_up_or_sideways()
    {
        var game = NewGame(ShapeKind.Line);
        var previous = game.Current!.Value;

        for (var i = 0; i < 15; i++)
        {
            game.Advance(Ms(500));
            var now = game.Current!.Value;
            Assert.Equal(previous.Origin.Column, now.Origin.Column);
            Assert.Equal(previous.Origin.Row + 1, now.Origin.Row);
            Assert.Equal(previous.Rotation, now.Rotation);
            previous = now;
        }
    }

    [Fact]
    public void C6_block_reaches_the_floor()
    {
        var game = NewGame(ShapeKind.Square);

        game.Advance(Ms(500 * 19));

        Assert.Equal(20, game.Current!.Value.Cells.Max(c => c.Row));
    }

    [Fact]
    public void C2_cells_stay_inside_the_area_after_a_very_long_time()
    {
        var game = NewGame(ShapeKind.Line, ShapeKind.Tee);

        game.Advance(TimeSpan.FromHours(1));

        if (game.Current is { } piece)
        {
            Assert.All(piece.Cells, c => Assert.True(game.PlayArea.Contains(c)));
            Assert.True(game.Stack.Fits(piece));
        }
    }

    [Fact]
    public void Negative_elapsed_throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => NewGame().Advance(Ms(-1)));
    }

    [Fact]
    public void Zero_elapsed_changes_nothing()
    {
        var game = NewGame();
        var before = Snapshot(game);

        Assert.False(game.Advance(TimeSpan.Zero));
        Assert.Equal(before, Snapshot(game));
    }

    // ---- C3 move -----------------------------------------------------------------------

    [Fact]
    public void C3_left_and_right_move_exactly_one_column()
    {
        var game = NewGame();
        var start = game.Current!.Value;

        Assert.True(game.PressHorizontal(HorizontalDirection.Left));
        Assert.Equal(start.Moved(-1, 0), game.Current);
        game.ReleaseHorizontal(HorizontalDirection.Left);

        Assert.True(game.PressHorizontal(HorizontalDirection.Right));
        Assert.True(game.PressHorizontal(HorizontalDirection.Right));
        Assert.Equal(start.Moved(1, 0), game.Current);
    }

    [Theory]
    [InlineData(HorizontalDirection.Left, 4, 0)]
    [InlineData(HorizontalDirection.Right, 4, 8)]
    public void C3_blocked_at_the_wall_returns_false_and_changes_nothing(
        HorizontalDirection direction, int presses, int expectedOriginColumn)
    {
        var game = NewGame(ShapeKind.Tee);
        for (var i = 0; i < presses; i++)
        {
            Assert.True(game.PressHorizontal(direction));
        }

        Assert.Equal(expectedOriginColumn, game.Current!.Value.Origin.Column);
        var before = game.Current;

        Assert.False(game.PressHorizontal(direction));
        Assert.Equal(before, game.Current);
    }

    [Fact]
    public void C3_blocked_by_a_stack_cell()
    {
        var game = NewGame(ShapeKind.Tee);
        game.Stack.Set(new GridPosition(7, 0), ShapeKind.Square);

        Assert.False(game.PressHorizontal(HorizontalDirection.Right));
        Assert.Equal(4, game.Current!.Value.Origin.Column);
    }

    [Fact]
    public void C3_latest_press_becomes_the_held_direction()
    {
        var game = NewGame();

        game.PressHorizontal(HorizontalDirection.Left);
        Assert.Equal(HorizontalDirection.Left, game.HeldDirection);

        game.PressHorizontal(HorizontalDirection.Right);
        Assert.Equal(HorizontalDirection.Right, game.HeldDirection);

        game.ReleaseHorizontal(HorizontalDirection.Left);
        Assert.Equal(HorizontalDirection.Right, game.HeldDirection);

        game.ReleaseHorizontal(HorizontalDirection.Right);
        Assert.Null(game.HeldDirection);
    }

    [Fact]
    public void C3_blocked_press_still_sets_the_held_direction()
    {
        var game = NewGame(ShapeKind.Tee);
        for (var i = 0; i < 4; i++)
        {
            game.PressHorizontal(HorizontalDirection.Left);
        }

        Assert.False(game.PressHorizontal(HorizontalDirection.Left));
        Assert.Equal(HorizontalDirection.Left, game.HeldDirection);
    }

    // ---- C5 rotate ---------------------------------------------------------------------

    [Fact]
    public void C5_rotate_in_open_space_turns_clockwise()
    {
        var game = NewGame(ShapeKind.Tee);
        game.Advance(Ms(1000));
        var before = game.Current!.Value;

        Assert.True(game.Rotate());
        Assert.Equal(before.RotatedClockwise(), game.Current);
    }

    [Fact]
    public void C5_rotation_that_would_leave_the_area_is_refused()
    {
        var game = NewGame(ShapeKind.Line);
        game.Advance(Ms(1500));
        Assert.True(game.Rotate()); // vertical, in box column 3
        while (game.PressHorizontal(HorizontalDirection.Left))
        {
        }

        Assert.All(game.Current!.Value.Cells, c => Assert.Equal(0, c.Column));
        var before = game.Current;

        Assert.False(game.Rotate());
        Assert.Equal(before, game.Current);
    }

    [Fact]
    public void C5_rotation_that_would_hit_the_stack_is_refused()
    {
        var game = NewGame(ShapeKind.Tee);
        game.Stack.Set(new GridPosition(6, 2), ShapeKind.Square);
        var before = game.Current;

        Assert.False(game.Rotate());
        Assert.Equal(before, game.Current);
    }

    [Fact]
    public void C5_square_rotation_keeps_its_cells()
    {
        var game = NewGame(ShapeKind.Square);
        var cells = game.Current!.Value.Cells.ToHashSet();

        game.Rotate();

        Assert.Equal(cells, game.Current!.Value.Cells.ToHashSet());
    }

    // ---- C4 hold-repeat ----------------------------------------------------------------

    [Fact]
    public void C4_held_direction_repeats_after_delay_then_at_interval()
    {
        Assert.Equal(Ms(170), FallingBlockGame.HorizontalRepeatDelay);
        Assert.Equal(Ms(50), FallingBlockGame.HorizontalRepeatInterval);

        var game = NewGame(ShapeKind.Tee);
        game.PressHorizontal(HorizontalDirection.Right);
        Assert.Equal(5, game.Current!.Value.Origin.Column);

        game.Advance(Ms(169));
        Assert.Equal(5, game.Current!.Value.Origin.Column);

        game.Advance(Ms(1));
        Assert.Equal(6, game.Current!.Value.Origin.Column);

        game.Advance(Ms(49));
        Assert.Equal(6, game.Current!.Value.Origin.Column);
        game.Advance(Ms(1));
        Assert.Equal(7, game.Current!.Value.Origin.Column);

        game.Advance(Ms(50));
        Assert.Equal(8, game.Current!.Value.Origin.Column);

        game.Advance(Ms(200)); // at the wall
        Assert.Equal(8, game.Current!.Value.Origin.Column);
        Assert.Equal(HorizontalDirection.Right, game.HeldDirection);
    }

    [Fact]
    public void C4_release_stops_repeating()
    {
        var game = NewGame(ShapeKind.Tee);
        game.PressHorizontal(HorizontalDirection.Left);
        game.Advance(Ms(170));
        Assert.Equal(2, game.Current!.Value.Origin.Column);

        game.ReleaseHorizontal(HorizontalDirection.Left);
        game.Advance(Ms(400));

        Assert.Equal(2, game.Current!.Value.Origin.Column);
    }

    [Fact]
    public void C4_a_new_press_restarts_the_delay()
    {
        var game = NewGame(ShapeKind.Tee);
        game.PressHorizontal(HorizontalDirection.Left);
        game.Advance(Ms(150));
        game.PressHorizontal(HorizontalDirection.Right); // origin back to 4

        game.Advance(Ms(169));
        Assert.Equal(4, game.Current!.Value.Origin.Column);
        game.Advance(Ms(1));
        Assert.Equal(5, game.Current!.Value.Origin.Column);
    }

    // ---- soft drop ---------------------------------------------------------------------

    [Fact]
    public void Soft_drop_falls_ten_times_faster_and_stops_on_release()
    {
        var game = NewGame(ShapeKind.Tee);
        var start = game.Current!.Value;

        game.SetSoftDrop(true);
        Assert.True(game.IsSoftDropping);
        game.Advance(Ms(50));
        Assert.Equal(start.Moved(0, 1), game.Current);
        game.Advance(Ms(100));
        Assert.Equal(start.Moved(0, 3), game.Current);

        game.SetSoftDrop(false);
        Assert.False(game.IsSoftDropping);
        game.Advance(Ms(499));
        Assert.Equal(start.Moved(0, 3), game.Current);
        game.Advance(Ms(1));
        Assert.Equal(start.Moved(0, 4), game.Current);
    }

    [Fact]
    public void ReleaseAllInput_clears_held_direction_and_soft_drop()
    {
        var game = NewGame();
        game.PressHorizontal(HorizontalDirection.Left);
        game.SetSoftDrop(true);

        game.ReleaseAllInput();

        Assert.Null(game.HeldDirection);
        Assert.False(game.IsSoftDropping);
    }

    // ---- C10 determinism ---------------------------------------------------------------

    public static TheoryData<int> ChunkSizes() => new() { 1, 7, 20, 33, 250, 4000 };

    [Theory]
    [MemberData(nameof(ChunkSizes))]
    public void C10_result_does_not_depend_on_how_time_is_split(int chunkMs)
    {
        var reference = RunScript(int.MaxValue);
        Assert.Equal(reference, RunScript(chunkMs));
    }

    /// <summary>Runs a fixed input script; between inputs, time is fed in chunks of at most <paramref name="chunkMs"/>.</summary>
    private static string RunScript(int chunkMs)
    {
        var game = NewGame(ShapeKind.Tee, ShapeKind.Line, ShapeKind.LeftStep, ShapeKind.RightHook);
        var script = new (int AtMs, Action<FallingBlockGame> Act)[]
        {
            (100, g => g.PressHorizontal(HorizontalDirection.Right)),
            (430, g => g.ReleaseHorizontal(HorizontalDirection.Right)),
            (600, g => g.Rotate()),
            (900, g => g.SetSoftDrop(true)),
            (1300, g => g.SetSoftDrop(false)),
            (1350, g => g.PressHorizontal(HorizontalDirection.Left)),
            (2600, g => g.ReleaseHorizontal(HorizontalDirection.Left)),
            (2700, g => g.SetSoftDrop(true)),
            (9000, g => g.Rotate()),
            (9100, g => g.SetSoftDrop(true)),
        };
        const int totalMs = 15000;

        var now = 0;
        var next = 0;
        while (now < totalMs)
        {
            while (next < script.Length && script[next].AtMs == now)
            {
                script[next++].Act(game);
            }

            var target = next < script.Length ? script[next].AtMs : totalMs;
            var step = (int)Math.Min((long)target - now, chunkMs);
            game.Advance(Ms(step));
            now += step;
        }

        return Snapshot(game);
    }
}

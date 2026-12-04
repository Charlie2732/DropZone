using DropZone.Core;
using static DropZone.Core.Tests.GameTestHelpers;

namespace DropZone.Core.Tests;

/// <summary>Feature 007, user story 1: the short stop after a lock that fills rows (C41–C44).</summary>
public class RowClearStopTests
{
    private static readonly TimeSpan Delay = FallingBlockGame.RowClearDelay;

    /// <summary>
    /// A game one fall step away from nothing: a Square resting over a two-wide gap (columns 4 and 5) in the
    /// bottom <paramref name="rows"/> rows, so the next step locks it and fills them.
    /// </summary>
    private static FallingBlockGame AboutToClear(int rows = 1, params ShapeKind[] shapes)
    {
        var game = NewGame(shapes.Length == 0 ? [ShapeKind.Square, ShapeKind.Tee, ShapeKind.Line] : shapes);
        for (var r = 21 - rows; r <= 20; r++)
        {
            FillRow(game.Stack, r, 4, 5);
        }

        FallToRest(game);
        return game;
    }

    private static FallingBlockGame Clearing(int rows = 1)
    {
        var game = AboutToClear(rows);
        game.Advance(game.StepInterval);
        return game;
    }

    [Fact]
    public void C41_the_lock_scores_and_reports_at_once()
    {
        var game = AboutToClear(2);

        Assert.True(game.Advance(game.StepInterval));

        Assert.Equal((400, 2, 1), (game.Score, game.ClearedRows, game.Level));
        Assert.Equal([new LockEvent(2)], game.TakeLockEvents());
    }

    [Fact]
    public void C41_level_and_speed_change_at_the_lock()
    {
        var game = NewGame(ShapeKind.Square);
        for (var i = 0; i < 5; i++)
        {
            for (var r = 19; r <= 20; r++)
            {
                FillRow(game.Stack, r, 4, 5);
            }

            FallToRest(game);
            game.Advance(game.StepInterval);
            if (i < 4)
            {
                FinishClear(game);
            }
        }

        Assert.NotNull(game.Clearing);
        Assert.Equal(2, game.Level);
        Assert.Equal(Scoring.StepIntervalFor(2), game.StepInterval);
    }

    [Fact]
    public void C41_the_full_rows_stay_in_the_stack_and_no_block_falls()
    {
        var game = Clearing();

        var clear = Assert.IsType<RowClear>(game.Clearing);
        Assert.Equal([20], clear.Rows);
        Assert.Equal(11, clear.Cells.Count);
        Assert.All(clear.Cells, cell => Assert.Equal(cell.Shape, game.Stack[cell.Position.Column, cell.Position.Row]));
        Assert.Contains(new ClearedCell(new GridPosition(4, 20), ShapeKind.Square), clear.Cells);
        Assert.Null(game.Current);
        Assert.Null(game.Landing);
        Assert.Equal(ShapeKind.Tee, game.NextShape);
        Assert.Equal(GameStatus.Running, game.Status);
    }

    [Fact]
    public void C41_soft_drop_is_off_after_the_lock()
    {
        var game = AboutToClear();
        game.SetSoftDrop(true);

        game.Advance(Scoring.SoftDropInterval(game.StepInterval));

        Assert.NotNull(game.Clearing);
        Assert.False(game.IsSoftDropping);
    }

    [Fact]
    public void C41_a_lock_without_full_rows_brings_the_next_block_at_once()
    {
        var game = NewGame(ShapeKind.Square, ShapeKind.Tee);
        FallToRest(game);

        game.Advance(game.StepInterval);

        Assert.Null(game.Clearing);
        Assert.Empty(game.Effects);
        Assert.Equal(ShapeKind.Tee, game.Current!.Value.Shape);
    }

    [Fact]
    public void C42_the_rows_go_and_the_next_block_comes_after_the_delay_not_before()
    {
        var game = Clearing();

        game.Advance(Delay - Ms(1));

        Assert.NotNull(game.Clearing);
        Assert.Null(game.Current);

        Assert.True(game.Advance(Ms(1)));

        Assert.Null(game.Clearing);
        Assert.Equal(ShapeKind.Tee, game.Current!.Value.Shape);
        Assert.Equal(ShapeKind.Line, game.NextShape);
        // the Square's upper half has moved down into the cleared row
        Assert.Equal(ShapeKind.Square, game.Stack[4, 20]);
        Assert.Null(game.Stack[0, 20]);
        Assert.Null(game.Stack[4, 19]);
    }

    [Fact]
    public void C42_the_new_block_has_a_full_fall_interval_ahead()
    {
        var game = Clearing();
        game.Advance(Delay);
        var spawned = game.Current;

        game.Advance(game.StepInterval - Ms(1));

        Assert.Equal(spawned, game.Current);

        game.Advance(Ms(1));

        Assert.Equal(spawned!.Value.Moved(0, 1), game.Current);
    }

    [Fact]
    public void C42_non_adjacent_rows_go_together()
    {
        var game = NewGame(ShapeKind.Line);
        FillRow(game.Stack, 20, 5);
        FillRow(game.Stack, 19, 0, 5);
        FillRow(game.Stack, 18, 5);
        game.Rotate();
        game.PressHorizontal(HorizontalDirection.Left);
        game.ReleaseHorizontal(HorizontalDirection.Left);
        FallToRest(game);

        game.Advance(game.StepInterval);

        Assert.Equal([18, 20], game.Clearing!.Rows);

        FinishClear(game);

        Assert.Null(game.Stack[0, 20]); // the row with the gap at 0 moved down
        Assert.Equal(ShapeKind.Square, game.Stack[1, 20]);
    }

    [Fact]
    public void C42_one_long_advance_equals_many_short_ones()
    {
        var whole = AboutToClear(2);
        var pieces = AboutToClear(2);
        var total = whole.StepInterval + Delay + (whole.StepInterval * 3) + Ms(7);

        whole.Advance(total);
        for (var left = total; left > TimeSpan.Zero; left -= Ms(13))
        {
            pieces.Advance(left < Ms(13) ? left : Ms(13));
        }

        Assert.Null(whole.Clearing);
        Assert.Equal(Snapshot(whole), Snapshot(pieces));
    }

    [Fact]
    public void C42_the_game_ends_after_the_stop_when_the_block_does_not_fit()
    {
        var game = AboutToClear(1, ShapeKind.Square);
        // moves down to row 1 when row 20 goes: a spawn cell
        game.Stack.Set(new GridPosition(5, 0), ShapeKind.Tee);

        game.Advance(game.StepInterval);

        Assert.False(game.IsGameOver);

        FinishClear(game);

        Assert.True(game.IsGameOver);
        Assert.Null(game.Current);
        Assert.Null(game.NextShape);
        Assert.Null(game.Clearing);
    }

    [Fact]
    public void C43_moving_and_rotating_during_the_stop_do_nothing_and_are_not_saved()
    {
        var game = Clearing();

        Assert.False(game.PressHorizontal(HorizontalDirection.Left));
        game.ReleaseHorizontal(HorizontalDirection.Left);
        Assert.False(game.Rotate());

        FinishClear(game);
        var spawned = game.Current!.Value;
        game.Advance(FallingBlockGame.HorizontalRepeatDelay);

        Assert.Equal((0, 4), (spawned.Rotation, spawned.Origin.Column));
        Assert.Equal(spawned.Origin.Column, game.Current!.Value.Origin.Column);
    }

    [Fact]
    public void C43_a_direction_pressed_during_the_stop_and_held_repeats_after_its_delay()
    {
        var game = Clearing();
        game.PressHorizontal(HorizontalDirection.Left);

        FinishClear(game);
        var column = game.Current!.Value.Origin.Column;
        game.Advance(FallingBlockGame.HorizontalRepeatDelay - Ms(1));

        Assert.Equal(column, game.Current!.Value.Origin.Column);

        game.Advance(Ms(1));

        Assert.Equal(column - 1, game.Current!.Value.Origin.Column);
    }

    [Fact]
    public void C43_a_direction_held_through_the_lock_is_kept_or_forgotten_as_the_finger_says()
    {
        var game = AboutToClear();
        game.PressHorizontal(HorizontalDirection.Left); // held; the Square cannot leave the gap
        game.Advance(game.StepInterval);
        Assert.Equal(HorizontalDirection.Left, game.HeldDirection);

        game.ReleaseHorizontal(HorizontalDirection.Left);
        FinishClear(game);
        var column = game.Current!.Value.Origin.Column;
        game.Advance(FallingBlockGame.HorizontalRepeatDelay);

        Assert.Null(game.HeldDirection);
        Assert.Equal(column, game.Current!.Value.Origin.Column);
    }

    [Fact]
    public void C43_soft_drop_pressed_during_the_stop_and_held_applies_to_the_new_block()
    {
        var game = Clearing();
        game.SetSoftDrop(true);

        FinishClear(game);
        var row = game.Current!.Value.Origin.Row;
        game.Advance(Scoring.SoftDropInterval(game.StepInterval));

        Assert.Equal(row + 1, game.Current!.Value.Origin.Row);
    }

    [Fact]
    public void C43_soft_drop_pressed_and_released_during_the_stop_does_not()
    {
        var game = Clearing();
        game.SetSoftDrop(true);
        game.SetSoftDrop(false);

        FinishClear(game);

        Assert.False(game.IsSoftDropping);
    }

    [Fact]
    public void C44_pause_freezes_the_stop_and_resume_finishes_it()
    {
        var game = Clearing();
        game.Advance(Ms(100));
        game.Pause();

        Assert.False(game.Advance(Ms(10_000)));
        Assert.NotNull(game.Clearing);

        game.Resume();
        game.Advance(Delay - Ms(101));
        Assert.NotNull(game.Clearing);
        game.Advance(Ms(1));

        Assert.Null(game.Clearing);
    }

    [Fact]
    public void C44_restart_during_the_stop_begins_a_clean_game()
    {
        var game = Clearing();

        game.Restart();

        Assert.Null(game.Clearing);
        Assert.Empty(game.Effects);
        Assert.NotNull(game.Current);
        Assert.Null(game.Stack[0, 20]);
        game.Advance(Delay);
        Assert.Null(game.Stack[4, 20]);
    }
}

using DropZone.Core;
using static DropZone.Core.Tests.GameTestHelpers;

namespace DropZone.Core.Tests;

/// <summary>Contract C13: one <see cref="LockEvent"/> per lock (data-model.md LockEvent).</summary>
public class LockEventTests
{
    private static int LockedCells(FallingBlockGame game) =>
        Enumerable.Range(0, game.PlayArea.Columns)
            .Sum(c => Enumerable.Range(0, game.PlayArea.Rows).Count(r => game.Stack[c, r] is not null));

    [Fact]
    public void C13_a_new_game_has_no_events()
    {
        Assert.Empty(NewGame().TakeLockEvents());
    }

    [Fact]
    public void C13_falling_without_locking_gives_no_event()
    {
        var game = NewGame(ShapeKind.Square);
        game.Advance(game.StepInterval);

        Assert.Empty(game.TakeLockEvents());
    }

    [Fact]
    public void C13_a_lock_without_cleared_rows_gives_one_event_with_zero()
    {
        var game = NewGame(ShapeKind.Square);
        FallToRest(game);
        Assert.Empty(game.TakeLockEvents());

        game.Advance(game.StepInterval);

        Assert.Equal([new LockEvent(0)], game.TakeLockEvents());
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public void C13_a_lock_that_clears_rows_reports_how_many(int rows)
    {
        // A Square (2 wide) dropped into a 2-wide gap in the bottom rows.
        var game = NewGame(ShapeKind.Square);
        for (var r = 21 - rows; r <= 20; r++)
        {
            FillRow(game.Stack, r, 4, 5);
        }

        FallToRest(game);
        game.Advance(game.StepInterval);

        Assert.Equal(rows, game.ClearedRows);
        Assert.Equal([new LockEvent(rows)], game.TakeLockEvents());
    }

    [Fact]
    public void C13_several_locks_in_one_advance_give_one_event_each_in_order()
    {
        var game = NewGame(ShapeKind.Square);

        game.Advance(game.StepInterval * 1000); // runs until the stack reaches the top

        Assert.True(game.IsGameOver);
        var events = game.TakeLockEvents();
        Assert.Equal(LockedCells(game) / 4, events.Count);
        Assert.True(events.Count > 1);
        Assert.All(events, e => Assert.Equal(0, e.RowsCleared));
    }

    [Fact]
    public void C13_taking_the_events_empties_the_list()
    {
        var game = NewGame(ShapeKind.Square);
        FallToRest(game);
        game.Advance(game.StepInterval);

        Assert.Single(game.TakeLockEvents());
        Assert.Empty(game.TakeLockEvents());
    }

    [Fact]
    public void C13_restart_clears_events_not_yet_taken()
    {
        var game = NewGame(ShapeKind.Square);
        FallToRest(game);
        game.Advance(game.StepInterval);

        game.Restart();

        Assert.Empty(game.TakeLockEvents());
    }
}

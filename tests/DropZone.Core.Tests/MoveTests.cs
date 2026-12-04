using DropZone.Core;
using static DropZone.Core.Tests.GameTestHelpers;

namespace DropZone.Core.Tests;

/// <summary>Contract C62 (feature 009): the one-column move and the block counter.</summary>
public class MoveTests
{
    [Fact]
    public void C62_move_shifts_one_column_without_holding()
    {
        var game = NewGame();
        var column = game.Current!.Value.Origin.Column;

        Assert.True(game.Move(HorizontalDirection.Left));
        Assert.Equal(column - 1, game.Current!.Value.Origin.Column);
        Assert.Null(game.HeldDirection);

        game.Advance(Ms(400));
        Assert.Equal(column - 1, game.Current!.Value.Origin.Column);
    }

    [Fact]
    public void C62_move_is_refused_at_a_wall()
    {
        var game = NewGame();
        while (game.Move(HorizontalDirection.Right))
        {
        }

        var before = Snapshot(game);
        Assert.False(game.Move(HorizontalDirection.Right));
        Assert.Equal(before, Snapshot(game));
    }

    [Fact]
    public void C62_move_does_nothing_while_paused()
    {
        var game = NewGame();
        game.Pause();
        var before = Snapshot(game);

        Assert.False(game.Move(HorizontalDirection.Left));
        Assert.Equal(before, Snapshot(game));
    }

    [Fact]
    public void C62_the_block_number_rises_with_every_block_also_across_games()
    {
        var game = NewGame();
        var first = game.BlockNumber;

        game.Move(HorizontalDirection.Left);
        game.Rotate();
        Assert.Equal(first, game.BlockNumber);

        FallToRest(game);
        game.Advance(game.StepInterval);
        Assert.Equal(first + 1, game.BlockNumber);

        game.Restart();
        Assert.Equal(first + 2, game.BlockNumber);
    }
}

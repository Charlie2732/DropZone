using DropZone.Core;
using static DropZone.Core.Tests.GameTestHelpers;

namespace DropZone.Core.Tests;

/// <summary>User story 4: game over and restart (C1, C9).</summary>
public class GameOverTests
{
    /// <summary>Blocks the Tee's spawn cell (5, 1) and locks a Square elsewhere to trigger the next spawn.</summary>
    private static FallingBlockGame GameThatEnds()
    {
        var game = NewGame(ShapeKind.Square, ShapeKind.Tee);
        game.Stack.Set(new GridPosition(5, 1), ShapeKind.Line);
        // Square spawns in columns 4–5 rows 0–1, which overlaps (5, 1): move it away first.
        for (var i = 0; i < 4; i++)
        {
            game.PressHorizontal(HorizontalDirection.Left);
        }

        game.ReleaseHorizontal(HorizontalDirection.Left);
        game.SetSoftDrop(true);
        game.Advance(Ms(1000)); // lands at the floor and locks; the Tee cannot spawn
        return game;
    }

    [Fact]
    public void C9_occupied_spawn_cells_end_the_game()
    {
        var game = GameThatEnds();

        Assert.Equal(GameStatus.GameOver, game.Status);
        Assert.True(game.IsGameOver);
        Assert.Null(game.Current);
        Assert.Equal(ShapeKind.Square, game.Stack[0, 20]);
    }

    [Fact]
    public void C9_input_and_time_change_nothing_after_game_over()
    {
        var game = GameThatEnds();
        game.Stack.Set(new GridPosition(10, 20), ShapeKind.Tee); // marker, so snapshots are distinctive
        var before = Snapshot(game);

        Assert.False(game.Advance(TimeSpan.FromMinutes(5)));
        Assert.False(game.PressHorizontal(HorizontalDirection.Left));
        Assert.False(game.PressHorizontal(HorizontalDirection.Right));
        Assert.False(game.Rotate());
        game.SetSoftDrop(true);
        game.ReleaseHorizontal(HorizontalDirection.Left);

        Assert.Equal(before, Snapshot(game));
        Assert.Null(game.HeldDirection);
        Assert.False(game.IsSoftDropping);
    }

    [Fact]
    public void C9_score_is_kept_at_game_over()
    {
        var game = NewGame(ShapeKind.Line, ShapeKind.Square);
        // bottom row full except columns 0–3: a flat Line at the left fills it (+100).
        FillRow(game.Stack, 20, 0, 1, 2, 3);
        for (var i = 0; i < 3; i++)
        {
            game.PressHorizontal(HorizontalDirection.Left);
        }

        game.ReleaseHorizontal(HorizontalDirection.Left);
        // (4, 0) drops to (4, 1) when row 20 clears: one of the Square's spawn cells (4..5, 0..1).
        game.Stack.Set(new GridPosition(4, 0), ShapeKind.Tee);
        game.SetSoftDrop(true);
        game.Advance(Ms(2000));

        Assert.True(game.IsGameOver);
        Assert.Equal(100, game.Score);
        Assert.Equal(1, game.ClearedRows);
    }

    [Fact]
    public void C1_restart_from_game_over_gives_a_fresh_game()
    {
        var game = GameThatEnds();

        game.Restart();

        AssertFresh(game);
    }

    [Fact]
    public void C1_restart_mid_game_gives_a_fresh_game()
    {
        var game = NewGame(ShapeKind.Square, ShapeKind.Tee);
        game.Stack.Set(new GridPosition(0, 20), ShapeKind.Line);
        game.PressHorizontal(HorizontalDirection.Right);
        game.SetSoftDrop(true);
        game.Advance(Ms(130));

        game.Restart();

        AssertFresh(game);

        // the fall timer was reset too: no step before a full interval
        var spawned = game.Current;
        game.Advance(Ms(499));
        Assert.Equal(spawned, game.Current);
    }

    private static void AssertFresh(FallingBlockGame game)
    {
        Assert.Equal(GameStatus.Running, game.Status);
        Assert.NotNull(game.Current);
        Assert.Equal(0, game.Current!.Value.Origin.Row);
        Assert.Equal(0, game.Score);
        Assert.Equal(0, game.ClearedRows);
        Assert.Equal(1, game.Level);
        Assert.Equal(Ms(500), game.StepInterval);
        Assert.Null(game.HeldDirection);
        Assert.False(game.IsSoftDropping);
        for (var r = 0; r < game.PlayArea.Rows; r++)
        {
            for (var c = 0; c < game.PlayArea.Columns; c++)
            {
                Assert.Null(game.Stack[c, r]);
            }
        }
    }
}

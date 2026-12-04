using DropZone.Core;
using static DropZone.Core.Tests.GameTestHelpers;

namespace DropZone.Core.Tests;

/// <summary>Feature 006, user story 1: where the falling block will come to rest (C36, C37).</summary>
public class LandingTests
{
    public static TheoryData<ShapeKind, int> EveryShapeAndRotation()
    {
        var data = new TheoryData<ShapeKind, int>();
        foreach (var kind in Enum.GetValues<ShapeKind>())
        {
            for (var rotation = 0; rotation < 4; rotation++)
            {
                data.Add(kind, rotation);
            }
        }

        return data;
    }

    private static void Block(FallingBlockGame game, int column, int row) =>
        game.Stack.Set(new GridPosition(column, row), ShapeKind.Square);

    private static FallingPiece Landing(FallingBlockGame game)
    {
        Assert.NotNull(game.Landing);
        return game.Landing.Value;
    }

    /// <summary>C36: same shape, rotation and column; fits, one row lower does not, and every row between fits.</summary>
    private static void AssertLanding(FallingBlockGame game)
    {
        var current = game.Current!.Value;
        var landing = Landing(game);

        Assert.Equal(current.Shape, landing.Shape);
        Assert.Equal(current.Rotation, landing.Rotation);
        Assert.Equal(current.Origin.Column, landing.Origin.Column);

        for (var row = current.Origin.Row; row <= landing.Origin.Row; row++)
        {
            Assert.True(game.Stack.Fits(current.Moved(0, row - current.Origin.Row)));
        }

        Assert.False(game.Stack.Fits(landing.Moved(0, 1)));
    }

    private static void AdvanceUntilLock(FallingBlockGame game)
    {
        while (game.TakeLockEvents().Count == 0)
        {
            game.Advance(game.StepInterval);
        }
    }

    [Theory]
    [MemberData(nameof(EveryShapeAndRotation))]
    public void C36_on_an_empty_play_area_every_shape_and_rotation_lands_on_the_floor(ShapeKind kind, int rotation)
    {
        var game = NewGame(kind);
        for (var i = 0; i < rotation; i++)
        {
            Assert.True(game.Rotate());
        }

        AssertLanding(game);
        Assert.Equal(game.PlayArea.BottomRow, Landing(game).Cells.Max(c => c.Row));
    }

    [Fact]
    public void C36_on_an_uneven_stack_the_highest_obstacle_decides()
    {
        var game = NewGame(ShapeKind.Tee); // (4,0) (5,0) (6,0) (5,1)
        Block(game, 6, 15);

        AssertLanding(game);
        Assert.Equal(14, Landing(game).Origin.Row);
    }

    [Fact]
    public void C36_the_landing_rests_on_an_overhang_not_in_the_gap_below_it()
    {
        var game = NewGame(ShapeKind.Tee);
        for (var column = 4; column <= 6; column++)
        {
            Block(game, column, 10);
        }

        AssertLanding(game);
        Assert.Equal(8, Landing(game).Origin.Row);
    }

    [Fact]
    public void C36_a_resting_piece_is_its_own_landing()
    {
        var game = NewGame(ShapeKind.Tee);
        FallToRest(game);

        Assert.Equal(game.Current, game.Landing);
    }

    [Fact]
    public void C36_follows_a_sideways_move()
    {
        var game = NewGame(ShapeKind.Tee);
        Block(game, 6, 15);

        Assert.True(game.PressHorizontal(HorizontalDirection.Left));

        AssertLanding(game);
        Assert.Equal(19, Landing(game).Origin.Row);
    }

    [Fact]
    public void C36_follows_a_rotation()
    {
        var game = NewGame(ShapeKind.Line);
        Assert.Equal(20, Landing(game).Origin.Row);

        Assert.True(game.Rotate());

        AssertLanding(game);
        Assert.Equal(17, Landing(game).Origin.Row);
    }

    [Fact]
    public void C36_stays_put_while_the_piece_falls_toward_it()
    {
        var game = NewGame(ShapeKind.Tee);
        var before = game.Landing;

        game.Advance(game.StepInterval);

        Assert.Equal(1, game.Current!.Value.Origin.Row);
        Assert.Equal(before, game.Landing);
    }

    [Fact]
    public void C36_after_a_lock_it_belongs_to_the_new_piece()
    {
        var game = NewGame(ShapeKind.Square, ShapeKind.Tee);

        AdvanceUntilLock(game);

        Assert.Equal(ShapeKind.Tee, Landing(game).Shape);
        AssertLanding(game);
    }

    [Fact]
    public void C36_after_a_row_clear_it_reflects_the_stack_without_the_row()
    {
        var game = NewGame(ShapeKind.Line);
        FillRow(game.Stack, 20, 3, 4, 5, 6);

        AdvanceUntilLock(game);
        FinishClear(game);

        Assert.Equal(1, game.ClearedRows);
        Assert.Equal(20, Landing(game).Origin.Row);
    }

    [Fact]
    public void C36_is_unchanged_while_paused()
    {
        var game = NewGame(ShapeKind.Tee);
        var before = game.Landing;

        game.Pause();
        game.Advance(Ms(10_000));

        Assert.Equal(before, game.Landing);
    }

    [Fact]
    public void C36_there_is_no_landing_at_game_over()
    {
        var game = NewGame(ShapeKind.Square);
        while (!game.IsGameOver)
        {
            game.Advance(game.StepInterval);
        }

        Assert.Null(game.Landing);
    }

    [Theory]
    [MemberData(nameof(EveryShapeAndRotation))]
    public void C37_a_piece_left_alone_locks_in_the_cells_of_its_landing(ShapeKind kind, int rotation)
    {
        var game = NewGame(kind);
        Block(game, 4, 18);
        Block(game, 6, 14);
        for (var i = 0; i < rotation; i++)
        {
            Assert.True(game.Rotate());
        }

        var cells = Landing(game).Cells;

        AdvanceUntilLock(game);

        Assert.All(cells, c => Assert.Equal(kind, game.Stack[c.Column, c.Row]));
    }

    [Fact]
    public void C37_reading_the_landing_changes_nothing()
    {
        var game = NewGame(ShapeKind.Tee);
        FillRow(game.Stack, 20, 5);
        var before = Snapshot(game);

        _ = game.Landing;

        Assert.Equal(before, Snapshot(game));
    }
}

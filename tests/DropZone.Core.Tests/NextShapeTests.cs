using DropZone.Core;
using static DropZone.Core.Tests.GameTestHelpers;

namespace DropZone.Core.Tests;

/// <summary>Feature 006, user story 2: the shape chosen one ahead (C34, C35).</summary>
public class NextShapeTests
{
    /// <summary>A game fed by the repeating sequence, counting how many shapes have been drawn.</summary>
    private static (FallingBlockGame Game, Func<int> Draws) CountingGame(params ShapeKind[] shapes)
    {
        var source = Sequence(shapes);
        var draws = 0;
        var game = new FallingBlockGame(new PlayArea(), () =>
        {
            draws++;
            return source();
        });
        return (game, () => draws);
    }

    private static void AdvanceUntilLock(FallingBlockGame game)
    {
        while (game.TakeLockEvents().Count == 0)
        {
            game.Advance(game.StepInterval);
        }
    }

    private static void PlayToGameOver(FallingBlockGame game)
    {
        while (!game.IsGameOver)
        {
            game.Advance(game.StepInterval);
        }
    }

    [Fact]
    public void C34_a_new_game_has_the_first_draw_falling_and_the_second_next()
    {
        var game = NewGame(ShapeKind.Line, ShapeKind.Square, ShapeKind.Tee);

        Assert.Equal(ShapeKind.Line, game.Current!.Value.Shape);
        Assert.Equal(ShapeKind.Square, game.NextShape);
    }

    [Fact]
    public void C34_every_lock_brings_the_next_shape_into_play_and_none_is_skipped()
    {
        var order = Enum.GetValues<ShapeKind>();
        var game = NewGame(order);

        for (var i = 0; i < order.Length - 1; i++)
        {
            var next = game.NextShape;
            Assert.Equal(order[i], game.Current!.Value.Shape);
            Assert.Equal(order[i + 1], next);

            AdvanceUntilLock(game);

            Assert.Equal(next, game.Current!.Value.Shape);
        }
    }

    [Fact]
    public void C34_the_same_shape_may_come_twice_in_a_row()
    {
        var game = NewGame(ShapeKind.Square, ShapeKind.Square, ShapeKind.Tee);

        AdvanceUntilLock(game);

        Assert.Equal(ShapeKind.Square, game.Current!.Value.Shape);
        Assert.Equal(ShapeKind.Tee, game.NextShape);
    }

    [Fact]
    public void C34_moving_rotating_falling_and_pausing_leave_the_next_shape_alone()
    {
        var (game, draws) = CountingGame(ShapeKind.Tee, ShapeKind.Line, ShapeKind.Square);

        game.PressHorizontal(HorizontalDirection.Left);
        game.ReleaseHorizontal(HorizontalDirection.Left);
        game.Rotate();
        game.SetSoftDrop(true);
        game.Advance(game.StepInterval);
        game.SetSoftDrop(false);
        game.Pause();
        game.Advance(Ms(10_000));

        Assert.Equal(ShapeKind.Line, game.NextShape);

        game.Resume();

        Assert.Equal(ShapeKind.Line, game.NextShape);
        Assert.Equal(2, draws());
    }

    [Fact]
    public void C34_one_shape_is_drawn_for_each_new_block()
    {
        var (game, draws) = CountingGame(ShapeKind.Tee, ShapeKind.Line, ShapeKind.Square);

        AdvanceUntilLock(game);
        AdvanceUntilLock(game);

        Assert.Equal(4, draws());
    }

    [Fact]
    public void C35_there_is_no_next_shape_at_game_over()
    {
        var (game, draws) = CountingGame(ShapeKind.Square);

        PlayToGameOver(game);

        Assert.Null(game.Current);
        Assert.Null(game.NextShape);
        // every drawn shape became a block, except the last one, which did not fit
        var landed = Enumerable.Range(0, 21).Sum(r => Enumerable.Range(0, 11).Count(c => game.Stack[c, r] is not null));
        Assert.Equal(landed / 4 + 1, draws());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void C40_restarting_an_unfinished_game_draws_a_fresh_current_and_next(bool paused)
    {
        var game = NewGame(ShapeKind.Line, ShapeKind.Square, ShapeKind.Tee, ShapeKind.LeftHook);
        if (paused)
        {
            game.Pause();
        }

        game.Restart();

        Assert.Equal(ShapeKind.Tee, game.Current!.Value.Shape);
        Assert.Equal(ShapeKind.LeftHook, game.NextShape);
    }

    [Fact]
    public void C40_restarting_after_game_over_draws_a_current_and_a_next_shape()
    {
        var (game, draws) = CountingGame(ShapeKind.Square);
        PlayToGameOver(game);
        var before = draws();

        game.Restart();

        Assert.NotNull(game.Current);
        Assert.Equal(ShapeKind.Square, game.NextShape);
        Assert.Equal(before + 2, draws());
    }

    /// <summary>The shapes of the first <paramref name="count"/> blocks, checking each against the box.</summary>
    private static List<ShapeKind> Blocks(FallingBlockGame game, int count)
    {
        var shapes = new List<ShapeKind> { game.Current!.Value.Shape };
        while (shapes.Count < count)
        {
            var next = game.NextShape;
            AdvanceUntilLock(game);
            FinishClear(game);
            Assert.Equal(next, game.Current!.Value.Shape);
            shapes.Add(game.Current!.Value.Shape);
        }

        return shapes;
    }

    [Fact]
    public void C40_by_default_every_new_game_begins_with_a_full_round()
    {
        var game = new FallingBlockGame();

        for (var i = 0; i < 100; i++)
        {
            Assert.Equal(Shapes.All, Blocks(game, 7).Order());
            game.Restart();
        }
    }

    [Theory]
    [InlineData(1)]
    [InlineData(3)]
    [InlineData(6)]
    public void C40_a_restart_in_the_middle_of_a_round_begins_a_new_one(int blocksFirst)
    {
        var game = new FallingBlockGame();

        for (var i = 0; i < 50; i++)
        {
            Blocks(game, blocksFirst);
            game.Restart();

            Assert.Equal(Shapes.All, Blocks(game, 7).Order());
            game.Restart();
        }
    }

    [Fact]
    public void C40_the_box_stays_right_across_the_border_between_rounds()
    {
        var game = new FallingBlockGame();

        var shapes = Blocks(game, 9); // Blocks checks the box at every step

        Assert.Equal(Shapes.All, shapes.Take(7).Order());
        Assert.NotEqual(shapes[7], shapes[8]);
    }
}

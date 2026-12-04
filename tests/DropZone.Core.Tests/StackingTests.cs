using DropZone.Core;
using static DropZone.Core.Tests.GameTestHelpers;

namespace DropZone.Core.Tests;

/// <summary>User story 2: lock, stack, next block (C2, C7, FR-004).</summary>
public class StackingTests
{
    [Fact]
    public void C7_block_on_the_floor_locks_on_the_next_step_and_the_next_shape_spawns()
    {
        var game = NewGame(ShapeKind.Square, ShapeKind.Tee);
        FallToRest(game);
        var resting = game.Current!.Value;
        Assert.Equal(20, resting.Cells.Max(c => c.Row));

        Assert.True(game.Advance(Ms(500)));

        Assert.All(resting.Cells, c => Assert.Equal(ShapeKind.Square, game.Stack[c.Column, c.Row]));
        Assert.Equal(new FallingPiece(ShapeKind.Tee, 0, new GridPosition(4, 0)), game.Current);
        Assert.Equal(GameStatus.Running, game.Status);
    }

    [Fact]
    public void C7_block_resting_on_a_stack_cell_locks()
    {
        var game = NewGame(ShapeKind.Square);
        game.Stack.Set(new GridPosition(5, 10), ShapeKind.Line);
        FallToRest(game);
        var resting = game.Current!.Value;
        Assert.Equal(9, resting.Cells.Max(c => c.Row));

        game.Advance(Ms(500));

        Assert.All(resting.Cells, c => Assert.Equal(ShapeKind.Square, game.Stack[c.Column, c.Row]));
        Assert.Equal(0, game.Current!.Value.Origin.Row);
    }

    [Fact]
    public void Block_moved_off_a_ledge_before_the_next_step_keeps_falling()
    {
        var game = NewGame(ShapeKind.Square);
        game.Stack.Set(new GridPosition(4, 10), ShapeKind.Line); // under the square's left column only
        FallToRest(game);
        Assert.Equal(9, game.Current!.Value.Cells.Max(c => c.Row));

        // square is in columns 4–5; one step right clears the ledge in column 4
        game.PressHorizontal(HorizontalDirection.Right);
        game.ReleaseHorizontal(HorizontalDirection.Right);
        game.Advance(Ms(500));

        Assert.Equal(10, game.Current!.Value.Cells.Max(c => c.Row));
        Assert.Null(game.Stack[5, 9]);
    }

    [Fact]
    public void Locked_cells_never_change_from_input()
    {
        var game = NewGame(ShapeKind.Square, ShapeKind.Line);
        FallToRest(game);
        game.Advance(Ms(500));
        var before = Snapshot(game);
        var stackBefore = before[(before.LastIndexOf('|') + 1)..];

        game.PressHorizontal(HorizontalDirection.Left);
        game.Rotate();
        game.SetSoftDrop(true);
        game.PressHorizontal(HorizontalDirection.Right);

        var after = Snapshot(game);
        Assert.Equal(stackBefore, after[(after.LastIndexOf('|') + 1)..]);
    }

    [Fact]
    public void C7_soft_drop_is_off_after_a_lock_and_held_direction_is_kept()
    {
        var game = NewGame(ShapeKind.Square);
        game.PressHorizontal(HorizontalDirection.Left);
        game.SetSoftDrop(true);

        // soft drop: 20 steps of 50 ms reach the floor and lock
        game.Advance(Ms(1000));

        Assert.Equal(0, game.Current!.Value.Origin.Row);
        Assert.False(game.IsSoftDropping);
        Assert.Equal(HorizontalDirection.Left, game.HeldDirection);
    }

    [Fact]
    public void New_block_falls_at_normal_speed_after_a_soft_dropped_lock()
    {
        var game = NewGame(ShapeKind.Square);
        game.SetSoftDrop(true);
        game.Advance(Ms(1000)); // lock happens at exactly 1000 ms
        Assert.Equal(0, game.Current!.Value.Origin.Row);

        game.Advance(Ms(499));
        Assert.Equal(0, game.Current!.Value.Origin.Row);
        game.Advance(Ms(1));
        Assert.Equal(1, game.Current!.Value.Origin.Row);
    }

    [Fact]
    public void C2_current_never_overlaps_the_stack_in_a_long_scripted_game()
    {
        var game = NewGame(ShapeKind.Line, ShapeKind.Tee, ShapeKind.LeftStep, ShapeKind.Square,
            ShapeKind.RightHook, ShapeKind.RightStep, ShapeKind.LeftHook);
        var direction = HorizontalDirection.Left;

        for (var i = 0; i < 3000 && !game.IsGameOver; i++)
        {
            if (i % 37 == 0)
            {
                direction = direction == HorizontalDirection.Left ? HorizontalDirection.Right : HorizontalDirection.Left;
                game.PressHorizontal(direction);
            }

            if (i % 11 == 0)
            {
                game.Rotate();
            }

            game.SetSoftDrop(i % 5 != 0);
            game.Advance(Ms(20));

            if (game.Current is { } piece)
            {
                Assert.True(game.Stack.Fits(piece), $"overlap at iteration {i}");
            }
        }
    }

    [Fact]
    public void Default_shape_source_produces_all_seven_shapes()
    {
        var seen = new HashSet<ShapeKind>();
        for (var i = 0; i < 1000 && seen.Count < 7; i++)
        {
            var game = new FallingBlockGame();
            seen.Add(game.Current!.Value.Shape);
        }

        Assert.Equal(7, seen.Count);
    }
}

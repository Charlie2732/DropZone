using DropZone.Core;
using static DropZone.Core.Tests.GameTestHelpers;

namespace DropZone.Core.Tests;

/// <summary>User story 3: rows, score, level and speed inside the game (C8).</summary>
public class RowClearingGameTests
{
    /// <summary>Drops a vertical Line (rotation 1) into column <paramref name="column"/> with soft drop until it locks.</summary>
    private static void DropVerticalLineInto(FallingBlockGame game, int column)
    {
        Assert.Equal(ShapeKind.Line, game.Current!.Value.Shape);
        Assert.True(game.Rotate()); // vertical in box column 3 → board column origin + 3 = 6
        var shift = column - 6;
        var direction = shift < 0 ? HorizontalDirection.Left : HorizontalDirection.Right;
        for (var i = 0; i < Math.Abs(shift); i++)
        {
            Assert.True(game.PressHorizontal(direction));
        }

        game.ReleaseHorizontal(direction);

        // The dropped Line has rotation 1; the next spawned Line has rotation 0.
        game.SetSoftDrop(true);
        while (game.Current is { Rotation: 1 })
        {
            game.Advance(Scoring.SoftDropInterval(game.StepInterval));
        }

        FinishClear(game);
    }

    [Theory]
    [InlineData(1, 100)]
    [InlineData(2, 400)]
    [InlineData(3, 900)]
    [InlineData(4, 1600)]
    public void C8_one_lock_filling_n_rows_scores_100_n_squared(int rows, int expectedScore)
    {
        var game = NewGame(ShapeKind.Line);
        for (var r = 21 - rows; r <= 20; r++)
        {
            FillRow(game.Stack, r, 0);
        }

        DropVerticalLineInto(game, 0);

        Assert.Equal(expectedScore, game.Score);
        Assert.Equal(rows, game.ClearedRows);
        // the cleared rows are gone; only the part of the Line above them is left
        Assert.Equal(4 - rows, Enumerable.Range(0, 21).Count(r => game.Stack[0, r] is not null));
        Assert.Null(game.Stack[5, 20]);
    }

    [Fact]
    public void C8_non_adjacent_rows_cleared_by_one_lock()
    {
        var game = NewGame(ShapeKind.Line);
        FillRow(game.Stack, 20, 0);
        FillRow(game.Stack, 19, 0, 5); // stays: gap at 5
        FillRow(game.Stack, 18, 0);

        DropVerticalLineInto(game, 0);

        Assert.Equal(400, game.Score);
        Assert.Equal(2, game.ClearedRows);
        Assert.Null(game.Stack[5, 20]); // old row 19 (with its gap) is now the bottom row
        Assert.Equal(ShapeKind.Square, game.Stack[4, 20]);
    }

    [Fact]
    public void C8_lock_without_a_full_row_leaves_the_score_unchanged()
    {
        var game = NewGame(ShapeKind.Line);
        FillRow(game.Stack, 20, 0, 1);

        DropVerticalLineInto(game, 0);

        Assert.Equal(0, game.Score);
        Assert.Equal(0, game.ClearedRows);
        Assert.Equal(ShapeKind.Square, game.Stack[2, 20]);
    }

    [Fact]
    public void C8_ten_cleared_rows_raise_the_level_and_the_speed()
    {
        var game = NewGame(ShapeKind.Line);
        var drops = 0;
        while (game.ClearedRows < 10)
        {
            for (var r = 17; r <= 20; r++)
            {
                FillRow(game.Stack, r, 0);
            }

            DropVerticalLineInto(game, 0);
            drops++;
            Assert.Equal(drops < 3 ? 1 : 2, game.Level);
        }

        Assert.Equal(12, game.ClearedRows);
        Assert.Equal(3 * 1600, game.Score);
        Assert.Equal(2, game.Level);
        Assert.Equal(Ms(455), game.StepInterval);

        var start = game.Current!.Value;
        game.Advance(Ms(454));
        Assert.Equal(start, game.Current);
        game.Advance(Ms(1));
        Assert.Equal(start.Moved(0, 1), game.Current);
    }

    [Fact]
    public void C8_score_and_rows_only_grow()
    {
        var game = NewGame(ShapeKind.Line);
        var lastScore = 0;
        var lastRows = 0;
        for (var i = 0; i < 4; i++)
        {
            if (i % 2 == 0)
            {
                FillRow(game.Stack, 20, 0);
            }

            DropVerticalLineInto(game, 0);
            Assert.True(game.Score >= lastScore);
            Assert.True(game.ClearedRows >= lastRows);
            lastScore = game.Score;
            lastRows = game.ClearedRows;
        }
    }
}

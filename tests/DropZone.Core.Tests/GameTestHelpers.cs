using DropZone.Core;

namespace DropZone.Core.Tests;

internal static class GameTestHelpers
{
    /// <summary>A shape source that repeats the given sequence forever.</summary>
    public static Func<ShapeKind> Sequence(params ShapeKind[] shapes)
    {
        var i = 0;
        return () => shapes[i++ % shapes.Length];
    }

    public static FallingBlockGame NewGame(params ShapeKind[] shapes) =>
        new(new PlayArea(), Sequence(shapes.Length == 0 ? [ShapeKind.Tee] : shapes));

    public static TimeSpan Ms(double ms) => TimeSpan.FromMilliseconds(ms);

    /// <summary>Fills every cell of a row except the given columns.</summary>
    public static void FillRow(BlockStack stack, int row, params int[] gaps)
    {
        for (var c = 0; c < 11; c++)
        {
            if (!gaps.Contains(c))
            {
                stack.Set(new GridPosition(c, row), ShapeKind.Square);
            }
        }
    }

    /// <summary>Waits out the stop after a clearing lock (007 C42), if one is on.</summary>
    public static void FinishClear(FallingBlockGame game)
    {
        if (game.Clearing is not null)
        {
            game.Advance(FallingBlockGame.RowClearDelay);
        }
    }

    /// <summary>A comparable snapshot of the whole game state.</summary>
    public static string Snapshot(FallingBlockGame game)
    {
        var cells = new System.Text.StringBuilder();
        for (var r = 0; r < game.PlayArea.Rows; r++)
        {
            for (var c = 0; c < game.PlayArea.Columns; c++)
            {
                cells.Append(game.Stack[c, r] is { } k ? (char)('a' + (int)k) : '.');
            }
        }

        return $"{game.Current}|{game.Status}|{game.Score}|{game.ClearedRows}|{game.Level}|{game.IsSoftDropping}|{game.HeldDirection}|{cells}";
    }

    /// <summary>Advances until the current piece cannot fall further (before it locks).</summary>
    public static void FallToRest(FallingBlockGame game)
    {
        while (game.Current is { } p && game.Stack.Fits(p.Moved(0, 1)))
        {
            game.Advance(game.StepInterval);
        }
    }
}

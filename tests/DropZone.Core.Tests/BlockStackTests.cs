using DropZone.Core;

namespace DropZone.Core.Tests;

/// <summary>data-model.md → BlockStack.</summary>
public class BlockStackTests
{
    private static readonly PlayArea Area = new();

    [Fact]
    public void New_stack_is_empty()
    {
        var stack = new BlockStack(Area);

        for (var r = 0; r < Area.Rows; r++)
        {
            for (var c = 0; c < Area.Columns; c++)
            {
                Assert.Null(stack[c, r]);
            }
        }
    }

    [Theory]
    [InlineData(-1, 0)]
    [InlineData(11, 0)]
    [InlineData(0, -1)]
    [InlineData(0, 21)]
    public void Cells_outside_the_area_are_not_free(int col, int row)
    {
        Assert.False(new BlockStack(Area).IsFree(new GridPosition(col, row)));
    }

    [Fact]
    public void Occupied_cell_is_not_free()
    {
        var stack = new BlockStack(Area);
        stack.Set(new GridPosition(3, 4), ShapeKind.Tee);

        Assert.False(stack.IsFree(new GridPosition(3, 4)));
        Assert.True(stack.IsFree(new GridPosition(4, 4)));
    }

    [Fact]
    public void Fits_is_false_when_any_cell_is_outside_or_occupied()
    {
        var stack = new BlockStack(Area);
        var square = new FallingPiece(ShapeKind.Square, 0, new GridPosition(0, 0));

        Assert.True(stack.Fits(square));
        Assert.False(stack.Fits(square.Moved(-1, 0)));
        Assert.False(stack.Fits(square.Moved(0, 20)));

        stack.Set(new GridPosition(1, 1), ShapeKind.Line);
        Assert.False(stack.Fits(square));
    }

    [Fact]
    public void Lock_writes_the_shape_into_exactly_its_four_cells()
    {
        var stack = new BlockStack(Area);
        var piece = new FallingPiece(ShapeKind.RightStep, 0, new GridPosition(4, 19));

        stack.Lock(piece);

        var cells = piece.Cells.ToHashSet();
        for (var r = 0; r < Area.Rows; r++)
        {
            for (var c = 0; c < Area.Columns; c++)
            {
                var expected = cells.Contains(new GridPosition(c, r)) ? ShapeKind.RightStep : (ShapeKind?)null;
                Assert.Equal(expected, stack[c, r]);
            }
        }
    }

    [Fact]
    public void Lock_of_a_piece_that_does_not_fit_throws()
    {
        var stack = new BlockStack(Area);
        var piece = new FallingPiece(ShapeKind.Square, 0, new GridPosition(0, 0));
        stack.Lock(piece);

        Assert.Throws<InvalidOperationException>(() => stack.Lock(piece));
        Assert.Throws<InvalidOperationException>(() => stack.Lock(piece.Moved(0, 20)));
    }

    // ---- ClearFullRows (US3, C8) -------------------------------------------------------

    [Fact]
    public void ClearFullRows_with_no_full_rows_returns_zero_and_changes_nothing()
    {
        var stack = new BlockStack(Area);
        GameTestHelpers.FillRow(stack, 20, 7);
        stack.Set(new GridPosition(2, 19), ShapeKind.Tee);

        Assert.Equal(0, stack.ClearFullRows());
        Assert.Null(stack[7, 20]);
        Assert.Equal(ShapeKind.Square, stack[0, 20]);
        Assert.Equal(ShapeKind.Tee, stack[2, 19]);
    }

    [Fact]
    public void ClearFullRows_removes_a_full_bottom_row_and_drops_cells_above_with_their_shape()
    {
        var stack = new BlockStack(Area);
        GameTestHelpers.FillRow(stack, 20);
        stack.Set(new GridPosition(3, 19), ShapeKind.LeftHook);
        stack.Set(new GridPosition(8, 15), ShapeKind.RightStep);

        Assert.Equal(1, stack.ClearFullRows());

        Assert.Equal(ShapeKind.LeftHook, stack[3, 20]);
        Assert.Equal(ShapeKind.RightStep, stack[8, 16]);
        Assert.Null(stack[3, 19]);
        Assert.Null(stack[8, 15]);
        Assert.Null(stack[0, 20]);
    }

    [Fact]
    public void ClearFullRows_removes_non_adjacent_rows_and_shifts_each_part_correctly()
    {
        var stack = new BlockStack(Area);
        GameTestHelpers.FillRow(stack, 20);
        stack.Set(new GridPosition(1, 19), ShapeKind.Tee);
        stack.Set(new GridPosition(9, 19), ShapeKind.Line);
        GameTestHelpers.FillRow(stack, 18);
        stack.Set(new GridPosition(4, 17), ShapeKind.LeftStep);

        Assert.Equal(2, stack.ClearFullRows());

        // row 19 drops one row (one cleared row below it); row 17 drops two.
        Assert.Equal(ShapeKind.Tee, stack[1, 20]);
        Assert.Equal(ShapeKind.Line, stack[9, 20]);
        Assert.Null(stack[0, 20]);
        Assert.Equal(ShapeKind.LeftStep, stack[4, 19]);
        for (var r = 0; r <= 18; r++)
        {
            for (var c = 0; c < Area.Columns; c++)
            {
                Assert.Null(stack[c, r]);
            }
        }
    }

    [Fact]
    public void ClearFullRows_removes_four_rows_and_leaves_the_top_empty()
    {
        var stack = new BlockStack(Area);
        for (var r = 17; r <= 20; r++)
        {
            GameTestHelpers.FillRow(stack, r);
        }

        stack.Set(new GridPosition(5, 16), ShapeKind.Square);

        Assert.Equal(4, stack.ClearFullRows());
        Assert.Equal(ShapeKind.Square, stack[5, 20]);
        for (var r = 0; r < 20; r++)
        {
            for (var c = 0; c < Area.Columns; c++)
            {
                Assert.Null(stack[c, r]);
            }
        }
    }

    [Fact]
    public void Clear_empties_every_cell()
    {
        var stack = new BlockStack(Area);
        stack.Lock(new FallingPiece(ShapeKind.Square, 0, new GridPosition(0, 19)));
        stack.Set(new GridPosition(10, 0), ShapeKind.Tee);

        stack.Clear();

        Assert.True(stack.IsFree(new GridPosition(0, 19)));
        Assert.True(stack.IsFree(new GridPosition(10, 0)));
    }
}

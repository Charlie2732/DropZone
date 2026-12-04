using DropZone.Core;

namespace DropZone.Core.Tests;

/// <summary>data-model.md → FallingPiece.</summary>
public class FallingPieceTests
{
    [Fact]
    public void Cells_are_origin_plus_shape_offsets()
    {
        var piece = new FallingPiece(ShapeKind.Tee, 1, new GridPosition(4, 7));

        var expected = Shapes.Cells(ShapeKind.Tee, 1)
            .Select(c => new GridPosition(c.Column + 4, c.Row + 7))
            .ToHashSet();
        Assert.Equal(expected, piece.Cells.ToHashSet());
    }

    [Fact]
    public void Moved_shifts_only_the_origin()
    {
        var piece = new FallingPiece(ShapeKind.LeftHook, 2, new GridPosition(3, 5));

        var moved = piece.Moved(-1, 2);

        Assert.Equal(new GridPosition(2, 7), moved.Origin);
        Assert.Equal(ShapeKind.LeftHook, moved.Shape);
        Assert.Equal(2, moved.Rotation);
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(1, 2)]
    [InlineData(2, 3)]
    [InlineData(3, 0)]
    public void RotatedClockwise_advances_rotation_and_keeps_origin(int from, int to)
    {
        var piece = new FallingPiece(ShapeKind.Line, from, new GridPosition(3, 0));

        var rotated = piece.RotatedClockwise();

        Assert.Equal(to, rotated.Rotation);
        Assert.Equal(piece.Origin, rotated.Origin);
        Assert.Equal(piece.Shape, rotated.Shape);
    }

    [Fact]
    public void Negative_origin_still_gives_correct_cells()
    {
        // Line rotation 1 is the vertical bar in box column 3: origin column -3 puts it at column 0.
        var piece = new FallingPiece(ShapeKind.Line, 1, new GridPosition(-3, -1));

        Assert.All(piece.Cells, c => Assert.Equal(0, c.Column));
        Assert.Equal(new[] { -1, 0, 1, 2 }, piece.Cells.Select(c => c.Row).OrderBy(r => r));
    }
}

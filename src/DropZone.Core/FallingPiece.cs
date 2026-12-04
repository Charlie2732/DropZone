namespace DropZone.Core;

/// <summary>
/// A shape at a rotation, placed with the top-left of its box at <see cref="Origin"/>.
/// The origin may lie outside the play area; only <see cref="Cells"/> must be inside.
/// </summary>
public readonly record struct FallingPiece(ShapeKind Shape, int Rotation, GridPosition Origin)
{
    public IReadOnlyList<GridPosition> Cells
    {
        get
        {
            var origin = Origin;
            return Shapes.Cells(Shape, Rotation)
                .Select(c => new GridPosition(c.Column + origin.Column, c.Row + origin.Row))
                .ToArray();
        }
    }

    public FallingPiece Moved(int columns, int rows) =>
        this with { Origin = new GridPosition(Origin.Column + columns, Origin.Row + rows) };

    public FallingPiece RotatedClockwise() => this with { Rotation = (Rotation + 1) % 4 };
}

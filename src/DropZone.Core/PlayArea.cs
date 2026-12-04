namespace DropZone.Core;

/// <summary>The bounded grid blocks move in. Column 0 is the left edge, row 0 the top row.</summary>
public sealed class PlayArea
{
    public PlayArea(int columns = 11, int rows = 21)
    {
        if (columns <= 0 || columns % 2 == 0)
        {
            throw new ArgumentOutOfRangeException(nameof(columns), columns, "Columns must be positive and odd.");
        }

        if (rows < 4)
        {
            throw new ArgumentOutOfRangeException(nameof(rows), rows, "Rows must be at least 4.");
        }

        Columns = columns;
        Rows = rows;
    }

    public int Columns { get; }

    public int Rows { get; }

    public int CenterColumn => Columns / 2;

    public int BottomRow => Rows - 1;

    public bool Contains(GridPosition position) =>
        position.Column >= 0 && position.Column < Columns &&
        position.Row >= 0 && position.Row < Rows;
}

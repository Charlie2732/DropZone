namespace DropZone.Core;

/// <summary>The bounded grid the block moves in.</summary>
public sealed class PlayArea
{
    public PlayArea(int columns = 7, int rows = 11)
    {
        if (columns <= 0 || columns % 2 == 0)
        {
            throw new ArgumentOutOfRangeException(nameof(columns), columns, "Columns must be positive and odd.");
        }

        if (rows < 2)
        {
            throw new ArgumentOutOfRangeException(nameof(rows), rows, "Rows must be at least 2.");
        }

        Columns = columns;
        Rows = rows;
    }

    public int Columns { get; }

    public int Rows { get; }

    public int CenterColumn => Columns / 2;

    public int BottomRow => Rows - 1;
}

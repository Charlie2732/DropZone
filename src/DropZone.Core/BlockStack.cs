namespace DropZone.Core;

/// <summary>The landed cells of the play area, each holding the shape it came from.</summary>
public sealed class BlockStack
{
    private readonly PlayArea _playArea;
    private readonly ShapeKind?[,] _cells;

    public BlockStack(PlayArea playArea)
    {
        _playArea = playArea ?? throw new ArgumentNullException(nameof(playArea));
        _cells = new ShapeKind?[playArea.Columns, playArea.Rows];
    }

    public ShapeKind? this[int column, int row] => _cells[column, row];

    public bool IsFree(GridPosition position) =>
        _playArea.Contains(position) && _cells[position.Column, position.Row] is null;

    public bool Fits(FallingPiece piece) => piece.Cells.All(IsFree);

    public void Lock(FallingPiece piece)
    {
        if (!Fits(piece))
        {
            throw new InvalidOperationException("Cannot lock a piece that does not fit.");
        }

        foreach (var cell in piece.Cells)
        {
            _cells[cell.Column, cell.Row] = piece.Shape;
        }
    }

    /// <summary>
    /// Removes every full row. Each remaining row moves down by the number of removed rows below it.
    /// </summary>
    /// <returns>The number of rows removed (0–4 in normal play).</returns>
    public int ClearFullRows()
    {
        var removed = 0;
        for (var row = _playArea.BottomRow; row >= 0; row--)
        {
            if (IsRowFull(row))
            {
                removed++;
                continue;
            }

            if (removed > 0)
            {
                for (var col = 0; col < _playArea.Columns; col++)
                {
                    _cells[col, row + removed] = _cells[col, row];
                }
            }
        }

        for (var row = 0; row < removed; row++)
        {
            for (var col = 0; col < _playArea.Columns; col++)
            {
                _cells[col, row] = null;
            }
        }

        return removed;
    }

    /// <summary>The full rows and their cells, top row first, or <c>null</c> if no row is full. Changes nothing.</summary>
    public RowClear? FullRows()
    {
        int[] rows = [.. Enumerable.Range(0, _playArea.Rows).Where(IsRowFull)];
        if (rows.Length == 0)
        {
            return null;
        }

        return new RowClear(rows, [.. from row in rows
                                      from col in Enumerable.Range(0, _playArea.Columns)
                                      select new ClearedCell(new GridPosition(col, row), _cells[col, row]!.Value)]);
    }

    public void Clear() => Array.Clear(_cells);

    private bool IsRowFull(int row)
    {
        for (var col = 0; col < _playArea.Columns; col++)
        {
            if (_cells[col, row] is null)
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Test helper: sets a single cell directly.</summary>
    internal void Set(GridPosition position, ShapeKind? shape) =>
        _cells[position.Column, position.Row] = shape;
}

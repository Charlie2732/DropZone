namespace DropZone.Core;

/// <summary>A cell of a full row, with the shape it came from (feature 007).</summary>
public readonly record struct ClearedCell(GridPosition Position, ShapeKind Shape);

/// <summary>What one lock clears (feature 007, data-model.md RowClear).</summary>
/// <param name="Rows">Row numbers before removal, ascending.</param>
/// <param name="Cells">Every cell of those rows.</param>
public sealed record RowClear(IReadOnlyList<int> Rows, IReadOnlyList<ClearedCell> Cells);

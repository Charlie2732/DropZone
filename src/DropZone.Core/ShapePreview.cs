namespace DropZone.Core;

/// <summary>
/// A shape as it will appear (rotation 0), moved so that its leftmost column and top row are 0 (feature 006, C38).
/// </summary>
/// <param name="Width">Columns used.</param>
/// <param name="Height">Rows used.</param>
/// <param name="Cells">The shape's cells.</param>
public readonly record struct ShapePreview(int Width, int Height, IReadOnlyList<GridPosition> Cells);

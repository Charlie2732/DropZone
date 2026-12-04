namespace DropZone.Core;

/// <summary>A cell in the play area. Row 0 is the top row.</summary>
public readonly record struct GridPosition(int Column, int Row);

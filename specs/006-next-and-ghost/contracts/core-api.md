# Contract: Core (feature 006 additions)

Earlier core contracts (C1–C33) still hold.

```csharp
public sealed class FallingBlockGame
{
    public ShapeKind? NextShape { get; }
    public FallingPiece? Landing { get; }
}

public readonly record struct ShapePreview(int Width, int Height, IReadOnlyList<GridPosition> Cells);

public static class Shapes
{
    public static ShapePreview Preview(ShapeKind kind);
}
```

| Id | Guarantee |
|----|-----------|
| C34 | While running or paused, `NextShape` is the shape of the block that appears after the current one locks. It does not change on move, rotation, fall step, pause or resume. For a given shape source, blocks appear in the source's order, none skipped. |
| C35 | `NextShape` is `null` exactly when the game is over. After `Restart` the game has a current and a next shape; a shape queued in a running or paused game becomes the first block. |
| C36 | `Landing` has the current piece's shape, rotation and column; it fits, and one row lower does not. It is the first such position below the current one, so it never passes through landed cells. It equals `Current` when the piece rests. It is `null` when `Current` is `null`. |
| C37 | If the current piece is left to fall, the cells it locks in are those of `Landing`. Reading `Landing` changes no game state. |
| C38 | `Preview(kind)` has the four cells of rotation 0 shifted so the smallest column and row are 0, with `Width` ≤ 4 and `Height` ≤ 2 equal to the used extent. |

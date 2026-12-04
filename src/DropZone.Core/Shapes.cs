namespace DropZone.Core;

/// <summary>
/// Cell layouts of the seven shapes inside their square box, for rotations 0–3.
/// Each rotation is the previous one turned a quarter clockwise: (c, r) → (n − 1 − r, c).
/// </summary>
public static class Shapes
{
    private static readonly Dictionary<ShapeKind, string[]> Layouts = new()
    {
        [ShapeKind.Line] = ["####", "....", "....", "...."],
        [ShapeKind.Square] = ["##", "##"],
        [ShapeKind.Tee] = ["###", ".#.", "..."],
        [ShapeKind.LeftHook] = ["#..", "###", "..."],
        [ShapeKind.RightHook] = ["..#", "###", "..."],
        [ShapeKind.LeftStep] = ["##.", ".##", "..."],
        [ShapeKind.RightStep] = [".##", "##.", "..."],
    };

    private static readonly Dictionary<ShapeKind, IReadOnlyList<GridPosition>[]> Rotations =
        Layouts.ToDictionary(pair => pair.Key, pair => BuildRotations(pair.Value));

    public static IReadOnlyList<ShapeKind> All { get; } = Enum.GetValues<ShapeKind>();

    public static int BoxSize(ShapeKind kind) => Layouts[kind].Length;

    public static IReadOnlyList<GridPosition> Cells(ShapeKind kind, int rotation)
    {
        if (rotation is < 0 or > 3)
        {
            throw new ArgumentOutOfRangeException(nameof(rotation), rotation, "Rotation must be 0–3.");
        }

        return Rotations[kind][rotation];
    }

    /// <summary>Contract C38: the shape as it appears, trimmed to the cells it uses.</summary>
    public static ShapePreview Preview(ShapeKind kind)
    {
        var spawn = Cells(kind, 0);
        var left = spawn.Min(c => c.Column);
        var top = spawn.Min(c => c.Row);
        var cells = spawn.Select(c => new GridPosition(c.Column - left, c.Row - top)).ToArray();
        return new ShapePreview(cells.Max(c => c.Column) + 1, cells.Max(c => c.Row) + 1, cells);
    }

    private static IReadOnlyList<GridPosition>[] BuildRotations(string[] layout)
    {
        var n = layout.Length;
        var current = new List<GridPosition>();
        for (var r = 0; r < n; r++)
        {
            for (var c = 0; c < n; c++)
            {
                if (layout[r][c] == '#')
                {
                    current.Add(new GridPosition(c, r));
                }
            }
        }

        var result = new IReadOnlyList<GridPosition>[4];
        for (var i = 0; i < 4; i++)
        {
            result[i] = current.AsReadOnly();
            current = current.Select(p => new GridPosition(n - 1 - p.Row, p.Column)).ToList();
        }

        return result;
    }
}

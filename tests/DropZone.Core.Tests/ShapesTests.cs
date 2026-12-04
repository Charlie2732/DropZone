using DropZone.Core;

namespace DropZone.Core.Tests;

/// <summary>Contract C12 and data-model.md → Shapes.</summary>
public class ShapesTests
{
    public static TheoryData<ShapeKind> AllKinds()
    {
        var data = new TheoryData<ShapeKind>();
        foreach (var kind in Enum.GetValues<ShapeKind>())
        {
            data.Add(kind);
        }

        return data;
    }

    [Fact]
    public void There_are_exactly_seven_distinct_kinds()
    {
        Assert.Equal(7, Shapes.All.Count);
        Assert.Equal(7, Shapes.All.Distinct().Count());
        Assert.Equal(Enum.GetValues<ShapeKind>().OrderBy(k => k), Shapes.All.OrderBy(k => k));
    }

    [Theory]
    [InlineData(ShapeKind.Square, 2)]
    [InlineData(ShapeKind.Line, 4)]
    [InlineData(ShapeKind.Tee, 3)]
    [InlineData(ShapeKind.LeftHook, 3)]
    [InlineData(ShapeKind.RightHook, 3)]
    [InlineData(ShapeKind.LeftStep, 3)]
    [InlineData(ShapeKind.RightStep, 3)]
    public void Box_sizes(ShapeKind kind, int expected)
    {
        Assert.Equal(expected, Shapes.BoxSize(kind));
    }

    [Theory]
    [MemberData(nameof(AllKinds))]
    public void Every_rotation_has_four_distinct_connected_cells_inside_the_box(ShapeKind kind)
    {
        var n = Shapes.BoxSize(kind);
        for (var r = 0; r < 4; r++)
        {
            var cells = Shapes.Cells(kind, r);
            Assert.Equal(4, cells.Count);
            Assert.Equal(4, cells.Distinct().Count());
            Assert.All(cells, c =>
            {
                Assert.InRange(c.Column, 0, n - 1);
                Assert.InRange(c.Row, 0, n - 1);
            });
            Assert.True(IsConnected(cells), $"{kind} rotation {r} is not connected");
        }
    }

    [Theory]
    [MemberData(nameof(AllKinds))]
    public void Rotation_zero_has_a_cell_in_the_top_box_row(ShapeKind kind)
    {
        Assert.Contains(Shapes.Cells(kind, 0), c => c.Row == 0);
    }

    [Theory]
    [InlineData(ShapeKind.Line, "####")]
    [InlineData(ShapeKind.Square, "##|##")]
    [InlineData(ShapeKind.Tee, "###|.#.")]
    [InlineData(ShapeKind.LeftHook, "#..|###")]
    [InlineData(ShapeKind.RightHook, "..#|###")]
    [InlineData(ShapeKind.LeftStep, "##.|.##")]
    [InlineData(ShapeKind.RightStep, ".##|##.")]
    public void Rotation_zero_matches_data_model_layouts(ShapeKind kind, string layout)
    {
        var expected = new HashSet<GridPosition>();
        var rows = layout.Split('|');
        for (var r = 0; r < rows.Length; r++)
        {
            for (var c = 0; c < rows[r].Length; c++)
            {
                if (rows[r][c] == '#')
                {
                    expected.Add(new GridPosition(c, r));
                }
            }
        }

        Assert.Equal(expected, Shapes.Cells(kind, 0).ToHashSet());
    }

    [Theory]
    [MemberData(nameof(AllKinds))]
    public void Each_rotation_is_the_previous_turned_clockwise(ShapeKind kind)
    {
        var n = Shapes.BoxSize(kind);
        for (var r = 0; r < 4; r++)
        {
            var turned = Shapes.Cells(kind, r)
                .Select(c => new GridPosition(n - 1 - c.Row, c.Column))
                .ToHashSet();
            Assert.Equal(turned, Shapes.Cells(kind, (r + 1) % 4).ToHashSet());
        }
    }

    [Fact]
    public void Square_is_the_same_in_every_rotation()
    {
        var first = Shapes.Cells(ShapeKind.Square, 0).ToHashSet();
        for (var r = 1; r < 4; r++)
        {
            Assert.Equal(first, Shapes.Cells(ShapeKind.Square, r).ToHashSet());
        }
    }

    [Fact]
    public void No_two_kinds_are_equal_under_rotation_and_translation()
    {
        var signatures = Shapes.All.Select(kind =>
            Enumerable.Range(0, 4).Select(r => Normalize(Shapes.Cells(kind, r))).ToList()).ToList();

        for (var a = 0; a < signatures.Count; a++)
        {
            for (var b = a + 1; b < signatures.Count; b++)
            {
                foreach (var sa in signatures[a])
                {
                    foreach (var sb in signatures[b])
                    {
                        Assert.False(sa == sb, $"{Shapes.All[a]} equals {Shapes.All[b]}");
                    }
                }
            }
        }
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(4)]
    public void Invalid_rotation_throws(int rotation)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Shapes.Cells(ShapeKind.Tee, rotation));
    }

    private static string Normalize(IReadOnlyList<GridPosition> cells)
    {
        var minC = cells.Min(c => c.Column);
        var minR = cells.Min(c => c.Row);
        return string.Join(";", cells
            .Select(c => (c.Column - minC, c.Row - minR))
            .OrderBy(t => t.Item2).ThenBy(t => t.Item1));
    }

    private static bool IsConnected(IReadOnlyList<GridPosition> cells)
    {
        var set = cells.ToHashSet();
        var seen = new HashSet<GridPosition> { cells[0] };
        var queue = new Queue<GridPosition>(seen);
        while (queue.Count > 0)
        {
            var p = queue.Dequeue();
            foreach (var q in new[]
                     {
                         p with { Column = p.Column + 1 }, p with { Column = p.Column - 1 },
                         p with { Row = p.Row + 1 }, p with { Row = p.Row - 1 },
                     })
            {
                if (set.Contains(q) && seen.Add(q))
                {
                    queue.Enqueue(q);
                }
            }
        }

        return seen.Count == set.Count;
    }

    [Theory]
    [MemberData(nameof(AllKinds))]
    public void C38_the_preview_is_rotation_0_moved_to_the_top_left(ShapeKind kind)
    {
        var spawn = Shapes.Cells(kind, 0);
        var left = spawn.Min(c => c.Column);
        var top = spawn.Min(c => c.Row);

        var preview = Shapes.Preview(kind);

        Assert.Equal(4, preview.Cells.Distinct().Count());
        Assert.Equal(
            spawn.Select(c => new GridPosition(c.Column - left, c.Row - top)).OrderBy(c => (c.Row, c.Column)),
            preview.Cells.OrderBy(c => (c.Row, c.Column)));
        Assert.Equal(0, preview.Cells.Min(c => c.Column));
        Assert.Equal(0, preview.Cells.Min(c => c.Row));
    }

    [Theory]
    [MemberData(nameof(AllKinds))]
    public void C38_the_preview_size_is_the_used_extent_and_fits_4_by_2(ShapeKind kind)
    {
        var preview = Shapes.Preview(kind);

        Assert.Equal(preview.Cells.Max(c => c.Column) + 1, preview.Width);
        Assert.Equal(preview.Cells.Max(c => c.Row) + 1, preview.Height);
        Assert.InRange(preview.Width, 2, 4);
        Assert.InRange(preview.Height, 1, 2);
    }
}

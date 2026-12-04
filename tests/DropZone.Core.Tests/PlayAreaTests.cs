using DropZone.Core;

namespace DropZone.Core.Tests;

public class PlayAreaTests
{
    [Fact]
    public void Default_is_11_columns_by_21_rows()
    {
        var area = new PlayArea();

        Assert.Equal(11, area.Columns);
        Assert.Equal(21, area.Rows);
    }

    [Fact]
    public void Derived_values_for_default_area()
    {
        var area = new PlayArea();

        Assert.Equal(5, area.CenterColumn);
        Assert.Equal(20, area.BottomRow);
    }

    [Theory]
    [InlineData(1, 4, 0, 3)]
    [InlineData(5, 4, 2, 3)]
    [InlineData(9, 20, 4, 19)]
    public void Derived_values_follow_size(int columns, int rows, int center, int bottom)
    {
        var area = new PlayArea(columns, rows);

        Assert.Equal(center, area.CenterColumn);
        Assert.Equal(bottom, area.BottomRow);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(4)]
    [InlineData(10)]
    public void Non_positive_or_even_columns_throw(int columns)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new PlayArea(columns, 21));
    }

    [Theory]
    [InlineData(3)]
    [InlineData(2)]
    [InlineData(0)]
    [InlineData(-5)]
    public void Fewer_than_four_rows_throw(int rows)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new PlayArea(11, rows));
    }

    [Theory]
    [InlineData(0, 0, true)]
    [InlineData(10, 20, true)]
    [InlineData(5, 10, true)]
    [InlineData(-1, 0, false)]
    [InlineData(11, 0, false)]
    [InlineData(0, -1, false)]
    [InlineData(0, 21, false)]
    public void Contains_is_true_only_inside_the_area(int col, int row, bool expected)
    {
        var area = new PlayArea();

        Assert.Equal(expected, area.Contains(new GridPosition(col, row)));
    }
}

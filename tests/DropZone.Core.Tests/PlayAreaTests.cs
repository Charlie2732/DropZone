using DropZone.Core;

namespace DropZone.Core.Tests;

public class PlayAreaTests
{
    [Fact]
    public void Default_is_7_columns_by_11_rows()
    {
        var area = new PlayArea();

        Assert.Equal(7, area.Columns);
        Assert.Equal(11, area.Rows);
    }

    [Fact]
    public void Derived_values_for_default_area()
    {
        var area = new PlayArea();

        Assert.Equal(3, area.CenterColumn);
        Assert.Equal(10, area.BottomRow);
    }

    [Theory]
    [InlineData(1, 2, 0, 1)]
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
    [InlineData(-3)]
    [InlineData(2)]
    [InlineData(8)]
    public void Non_positive_or_even_columns_throw(int columns)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new PlayArea(columns, 11));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(0)]
    [InlineData(-5)]
    public void Fewer_than_two_rows_throw(int rows)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new PlayArea(7, rows));
    }
}

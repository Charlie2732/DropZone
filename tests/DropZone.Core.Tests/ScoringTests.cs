using DropZone.Core;

namespace DropZone.Core.Tests;

/// <summary>Contract C11 and data-model.md → Scoring.</summary>
public class ScoringTests
{
    [Theory]
    [InlineData(1, 500)]
    [InlineData(2, 455)]
    [InlineData(10, 95)]
    [InlineData(11, 95)]
    [InlineData(50, 95)]
    public void Step_interval_per_level(int level, int expectedMs)
    {
        Assert.Equal(TimeSpan.FromMilliseconds(expectedMs), Scoring.StepIntervalFor(level));
    }

    [Fact]
    public void Levels_one_to_ten_are_strictly_faster()
    {
        for (var level = 2; level <= 10; level++)
        {
            Assert.True(Scoring.StepIntervalFor(level) < Scoring.StepIntervalFor(level - 1));
        }
    }

    [Fact]
    public void Level_ten_is_at_least_five_times_faster_than_level_one()
    {
        Assert.True(Scoring.StepIntervalFor(1) >= Scoring.StepIntervalFor(10) * 5);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-3)]
    public void Step_interval_for_level_below_one_throws(int level)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Scoring.StepIntervalFor(level));
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(1, 100)]
    [InlineData(2, 400)]
    [InlineData(3, 900)]
    [InlineData(4, 1600)]
    public void Points_are_100_times_rows_squared(int rows, int expected)
    {
        Assert.Equal(expected, Scoring.PointsFor(rows));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(5)]
    public void Points_for_impossible_row_counts_throw(int rows)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Scoring.PointsFor(rows));
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(9, 1)]
    [InlineData(10, 2)]
    [InlineData(25, 3)]
    [InlineData(100, 11)]
    public void Level_rises_every_ten_rows(int clearedRows, int expected)
    {
        Assert.Equal(expected, Scoring.LevelFor(clearedRows));
    }

    [Fact]
    public void Level_for_negative_rows_throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Scoring.LevelFor(-1));
    }

    [Theory]
    [InlineData(500, 50)]
    [InlineData(95, 9.5)]
    public void Soft_drop_is_ten_times_faster(double normalMs, double expectedMs)
    {
        Assert.Equal(
            TimeSpan.FromMilliseconds(expectedMs),
            Scoring.SoftDropInterval(TimeSpan.FromMilliseconds(normalMs)));
    }
}

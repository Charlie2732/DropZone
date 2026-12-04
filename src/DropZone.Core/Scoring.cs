namespace DropZone.Core;

/// <summary>Points, levels and fall speeds (research.md R5, spec FR-009/FR-014/FR-016).</summary>
public static class Scoring
{
    private const int MaxSpeedLevel = 10;
    private static readonly TimeSpan LevelOneInterval = TimeSpan.FromMilliseconds(500);
    private static readonly TimeSpan IntervalDecreasePerLevel = TimeSpan.FromMilliseconds(45);

    private const int PointsPerRow = 100;
    private const int RowsPerLevel = 10;

    /// <summary>Points for one lock that clears <paramref name="rowsClearedAtOnce"/> rows: 100 × n².</summary>
    public static int PointsFor(int rowsClearedAtOnce)
    {
        if (rowsClearedAtOnce is < 0 or > 4)
        {
            throw new ArgumentOutOfRangeException(nameof(rowsClearedAtOnce), rowsClearedAtOnce, "A lock clears 0–4 rows.");
        }

        return PointsPerRow * rowsClearedAtOnce * rowsClearedAtOnce;
    }

    public static int LevelFor(int totalClearedRows)
    {
        if (totalClearedRows < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(totalClearedRows), totalClearedRows, "Cannot be negative.");
        }

        return 1 + totalClearedRows / RowsPerLevel;
    }

    public static TimeSpan StepIntervalFor(int level)
    {
        if (level < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(level), level, "Level starts at 1.");
        }

        return LevelOneInterval - IntervalDecreasePerLevel * (Math.Min(level, MaxSpeedLevel) - 1);
    }

    public static TimeSpan SoftDropInterval(TimeSpan normal) => normal / 10;
}

namespace DropZone.Core;

/// <summary>
/// Deterministic simulation of a single block falling stepwise through a <see cref="PlayArea"/>.
/// Time is supplied by the caller through <see cref="Advance"/>; there is no clock inside.
/// </summary>
public sealed class FallingBlockGame
{
    public static readonly TimeSpan DefaultStepInterval = TimeSpan.FromMilliseconds(500);

    private TimeSpan _accumulated;

    public FallingBlockGame(PlayArea? playArea = null, TimeSpan? stepInterval = null)
    {
        var interval = stepInterval ?? DefaultStepInterval;
        if (interval <= TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(nameof(stepInterval), interval, "Step interval must be positive.");
        }

        PlayArea = playArea ?? new PlayArea();
        StepInterval = interval;
        Restart();
    }

    public PlayArea PlayArea { get; }

    public TimeSpan StepInterval { get; }

    public GridPosition BlockPosition { get; private set; }

    public BlockState BlockState { get; private set; }

    public bool IsLanded => BlockState == BlockState.Landed;

    /// <summary>
    /// Moves time forward. Performs one step per whole <see cref="StepInterval"/> and keeps the
    /// remainder for the next call.
    /// </summary>
    /// <returns><c>true</c> if the block's position or state changed.</returns>
    public bool Advance(TimeSpan elapsed)
    {
        if (elapsed < TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(nameof(elapsed), elapsed, "Elapsed time cannot be negative.");
        }

        if (IsLanded)
        {
            return false;
        }

        _accumulated += elapsed;
        var changed = false;

        while (_accumulated >= StepInterval && !IsLanded)
        {
            _accumulated -= StepInterval;
            Step();
            changed = true;
        }

        if (IsLanded)
        {
            _accumulated = TimeSpan.Zero;
        }

        return changed;
    }

    /// <summary>Puts the block back at the spawn cell, falling, with no carried-over time.</summary>
    public void Restart()
    {
        BlockPosition = new GridPosition(PlayArea.CenterColumn, 0);
        BlockState = BlockState.Falling;
        _accumulated = TimeSpan.Zero;
    }

    private void Step()
    {
        if (BlockPosition.Row < PlayArea.BottomRow)
        {
            BlockPosition = BlockPosition with { Row = BlockPosition.Row + 1 };
        }
        else
        {
            BlockState = BlockState.Landed;
        }
    }
}
